using System.Text;
using Sdn.Shared;
using ChannelCapacity;

const string FloodlightBaseUrl = "http://127.0.0.1:8080";
const int ListenPort = 8503;
const string ChannelCapacityMatrixUrl = "http://127.0.0.1:8507/ingest/portspeeds";

using var floodlightClient = new HttpClient { BaseAddress = new Uri(FloodlightBaseUrl), Timeout = TimeSpan.FromSeconds(5) };
using var downstreamClient = new HttpClient();
var poster = new RetryPoster(downstreamClient);

using var cts = new CancellationTokenSource();
Console.CancelKeyPress += (_, e) => { e.Cancel = true; cts.Cancel(); };

var listener = new ChoreographyListener(ListenPort);
var listenerTask = listener.RunAsync(cts.Token);

var pollTask = PollLoop.RunAsync(async (cycleId, ct) =>
{
    var portDescByDpid = await FloodlightClient.GetAllPortDescriptionsAsync(floodlightClient, ct);

    var ports = new List<PortSpeedRecord>();
    foreach (var (dpid, container) in portDescByDpid)
    {
        foreach (var port in container.PortDesc.Where(p => !p.IsLocal))
        {
            ports.Add(new PortSpeedRecord
            {
                Dpid = dpid,
                Port = port.PortNumber,
                CurrSpeedBps = port.CurrSpeed * 1000,
                MaxSpeedBps = port.MaxSpeed * 1000
            });
        }
    }

    var message = new ChannelCapacityMessage
    {
        CycleId = cycleId,
        ProducedAtUtc = DateTime.UtcNow,
        Ports = ports
    };

    Console.WriteLine($"[цикл {cycleId}] {message.Ports.Count} портів -> Channel Capacity Matrix");

    var report = new StringBuilder();
    report.AppendLine($"Цикл: {message.CycleId}");
    report.AppendLine($"Час: {message.ProducedAtUtc:dd.MM.yyyy HH:mm:ss} UTC");
    report.AppendLine($"Кількість портів: {message.Ports.Count}");
    report.AppendLine();
    foreach (var p in message.Ports)
    {
        report.AppendLine($"Комутатор {p.Dpid}, порт {p.Port}: поточна {UnitFormat.BitsPerSecond(p.CurrSpeedBps)}, максимальна {UnitFormat.BitsPerSecond(p.MaxSpeedBps)}");
    }
    MonitoringSnapshotWriter.Write("ChannelCapacity", report.ToString());

    await poster.PostUntilAcceptedAsync(ChannelCapacityMatrixUrl, message, ct);
}, cts.Token);

Console.WriteLine($"=== Channel Capacity === слухає :{ListenPort}, опитує Floodlight кожні {CycleClock.PollIntervalSeconds}с");
await Task.WhenAll(listenerTask, pollTask);
