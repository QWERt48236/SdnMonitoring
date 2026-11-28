using System.Text;
using Microsoft.AspNetCore.Http;
using Sdn.Shared;
using RoutingMatrix;

const int ListenPort = 8509;
const string FloodlightBaseUrl = "http://127.0.0.1:8080";

using var floodlightClient = new HttpClient { BaseAddress = new Uri(FloodlightBaseUrl), Timeout = TimeSpan.FromSeconds(1.5) };

var gate = new CycleGate(new[] { "structure", "capacitymatrix" });

using var cts = new CancellationTokenSource();
Console.CancelKeyPress += (_, e) => { e.Cancel = true; cts.Cancel(); };

void OnComplete(long cycleId, IReadOnlyDictionary<string, object> slot)
{
    var structure = (StructureMessage)slot["structure"];
    var capacity = (ChannelCapacityMatrixMessage)slot["capacitymatrix"];
    var speed = slot.TryGetValue("speedmatrix", out var s) ? (SpeedMatrixMessage)s : null;

    if (speed == null)
    {
        Console.WriteLine($"[цикл {cycleId}] R відсутній цього циклу — c_ij = 1/v_ij");
    }

    var c = MatrixBuilder.BuildC(structure.N, capacity.V, speed?.R);
    var graph = Graph.FromMatrix(c, structure.N);

    var report = new StringBuilder();
    report.AppendLine($"Цикл: {cycleId}");
    report.AppendLine($"Час: {DateTime.UtcNow:dd.MM.yyyy HH:mm:ss} UTC");
    report.AppendLine($"Зважена матриця маршрутизації C ({structure.N}x{structure.N}):");
    report.AppendLine();
    report.Append(MatrixTextFormatter.Render(structure.N, (i, j) => c[i][j] is null ? "—" : c[i][j]!.Value.ToString("0.###E+00")));
    MonitoringSnapshotWriter.Write("RoutingMatrix", report.ToString());

    var dpidToIndex = structure.SwitchIndex.ToDictionary(kv => kv.Value, kv => int.Parse(kv.Key));

    RoutingState.Update(new RoutingSnapshot
    {
        CycleId = cycleId,
        SwitchIndex = structure.SwitchIndex,
        DpidToIndex = dpidToIndex,
        N = structure.N,
        C = c,
        Graph = graph,
        Hosts = structure.Hosts
    });

    Console.WriteLine($"[цикл {cycleId}] матриця C ({structure.N}x{structure.N}) готова, {structure.Hosts.Count} хостів");
}

var listener = new ChoreographyListener(ListenPort)
    .MapFireAndForget<StructureMessage>("/ingest/structure", async msg =>
    {
        var complete = gate.TryAdd(msg.CycleId, "structure", msg);
        if (complete != null) OnComplete(msg.CycleId, complete);
        await Task.CompletedTask;
    })
    .MapFireAndForget<ChannelCapacityMatrixMessage>("/ingest/capacitymatrix", async msg =>
    {
        var complete = gate.TryAdd(msg.CycleId, "capacitymatrix", msg);
        if (complete != null) OnComplete(msg.CycleId, complete);
        await Task.CompletedTask;
    })
    .MapFireAndForget<SpeedMatrixMessage>("/ingest/speedmatrix", async msg =>
    {
        var complete = gate.TryAdd(msg.CycleId, "speedmatrix", msg);
        if (complete != null) OnComplete(msg.CycleId, complete);
        await Task.CompletedTask;
    })
    .MapGetSync("/path", async request =>
    {
        var srcIp = request.Query["srcIp"].ToString();
        var dstIp = request.Query["dstIp"].ToString();

        var snapshot = RoutingState.Current;
        if (snapshot == null)
        {
            return Results.NotFound(new { error = "no-matrix-yet" });
        }

        var srcHost = snapshot.Hosts.FirstOrDefault(h => h.Ipv4.Contains(srcIp));
        var dstHost = snapshot.Hosts.FirstOrDefault(h => h.Ipv4.Contains(dstIp));

        var switchUnknown = false;
        if (srcHost == null || dstHost == null)
        {
            var devices = new List<Device>();
            try
            {
                devices = await FloodlightClient.GetDevicesAsync(floodlightClient, request.HttpContext.RequestAborted);
            }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
            {
                Console.WriteLine($"[/path] жива перевірка Floodlight не вдалася для {srcIp}/{dstIp}: {ex.Message}");
            }

            srcHost ??= TryResolveLive(snapshot, devices, srcIp, ref switchUnknown);
            dstHost ??= TryResolveLive(snapshot, devices, dstIp, ref switchUnknown);
        }

        if (srcHost == null || dstHost == null)
        {
            return Results.NotFound(new { error = switchUnknown ? "switch-unknown" : "host-unknown" });
        }

        var pathIndices = DijkstraPathFinder.FindPath(snapshot.Graph, srcHost.AttachmentIndex, dstHost.AttachmentIndex);
        if (pathIndices == null)
        {
            return Results.NotFound(new { error = "no-path" });
        }

        var path = pathIndices.Select(idx => new { dpid = snapshot.SwitchIndex[idx.ToString()], index = idx }).ToList();

        return Results.Ok(new
        {
            cycleId = snapshot.CycleId,
            srcIp,
            dstIp,
            path,
            srcAttachment = new { dpid = srcHost.AttachmentSwitch, port = srcHost.AttachmentPort },
            dstAttachment = new { dpid = dstHost.AttachmentSwitch, port = dstHost.AttachmentPort }
        });
    });

static HostAttachmentRecord? TryResolveLive(RoutingSnapshot snapshot, List<Device> devices, string ip, ref bool switchUnknown)
{
    var device = devices.FirstOrDefault(d => d.Ipv4.Contains(ip) && d.AttachmentPoint.Count > 0);
    if (device == null)
    {
        return null;
    }

    var attachmentSwitch = device.AttachmentPoint[0].Switch;
    if (!snapshot.DpidToIndex.TryGetValue(attachmentSwitch, out var attachmentIndex))
    {
        Console.WriteLine($"[/path] {ip} з'явився у Floodlight на комутаторі {attachmentSwitch}, невідомому поточній структурі (цикл {snapshot.CycleId}).");
        switchUnknown = true;
        return null;
    }

    HostAttachmentRecord? matched = null;
    foreach (var mac in device.Mac)
    {
        var record = new HostAttachmentRecord
        {
            Mac = mac,
            Ipv4 = device.Ipv4,
            AttachmentSwitch = attachmentSwitch,
            AttachmentPort = device.AttachmentPoint[0].Port,
            AttachmentIndex = attachmentIndex
        };
        RoutingState.MergeHost(record);
        matched = record;
    }

    Console.WriteLine($"[/path] {ip} знайдено живим запитом до Floodlight (комутатор {attachmentSwitch}) — кеш оновлено.");
    return matched;
}

Console.WriteLine($"=== Routing Matrix === слухає :{ListenPort}, чекає structure+capacitymatrix (+ опційно speedmatrix), /path синхронно");
await listener.RunAsync(cts.Token);
