using System.Text;
using Sdn.Shared;
using HostIdentifier;

const string FloodlightBaseUrl = "http://127.0.0.1:8080";
const int ListenPort = 8504;
const string NetworkStructureUrl = "http://127.0.0.1:8506/ingest/hosts";

using var floodlightClient = new HttpClient { BaseAddress = new Uri(FloodlightBaseUrl), Timeout = TimeSpan.FromSeconds(5) };
using var downstreamClient = new HttpClient();
var poster = new RetryPoster(downstreamClient);

using var cts = new CancellationTokenSource();
Console.CancelKeyPress += (_, e) => { e.Cancel = true; cts.Cancel(); };

var listener = new ChoreographyListener(ListenPort);
var listenerTask = listener.RunAsync(cts.Token);

var pollTask = PollLoop.RunAsync(async (cycleId, ct) =>
{
    var devices = await FloodlightClient.GetDevicesAsync(floodlightClient, ct);

    var hosts = devices
        .Where(d => d.Ipv4.Count > 0 && d.AttachmentPoint.Count > 0)
        .Select(d => new HostRecord
        {
            Mac = d.Mac,
            Ipv4 = d.Ipv4,
            AttachmentSwitch = d.AttachmentPoint[0].Switch,
            AttachmentPort = d.AttachmentPoint[0].Port,
            LastSeen = d.LastSeen
        })
        .ToList();

    var message = new HostIdentifierMessage
    {
        CycleId = cycleId,
        ProducedAtUtc = DateTime.UtcNow,
        Hosts = hosts
    };

    Console.WriteLine($"[цикл {cycleId}] {message.Hosts.Count} хостів -> Network Structure");

    var report = new StringBuilder();
    report.AppendLine($"Цикл: {message.CycleId}");
    report.AppendLine($"Час: {message.ProducedAtUtc:dd.MM.yyyy HH:mm:ss} UTC");
    report.AppendLine($"Кількість хостів: {message.Hosts.Count}");
    report.AppendLine();
    foreach (var h in message.Hosts)
    {
        var lastSeen = DateTimeOffset.FromUnixTimeMilliseconds(h.LastSeen).UtcDateTime;
        report.AppendLine($"MAC {string.Join(", ", h.Mac)}, IP {string.Join(", ", h.Ipv4)}, підключення: комутатор {h.AttachmentSwitch}, порт {h.AttachmentPort}, востаннє бачений: {lastSeen:dd.MM.yyyy HH:mm:ss} UTC");
    }
    MonitoringSnapshotWriter.Write("HostIdentifier", report.ToString());

    await poster.PostUntilAcceptedAsync(NetworkStructureUrl, message, ct);
}, cts.Token);

Console.WriteLine($"=== Host Identifier === слухає :{ListenPort}, опитує Floodlight кожні {CycleClock.PollIntervalSeconds}с");
await Task.WhenAll(listenerTask, pollTask);
