using System.Text;
using Sdn.Shared;
using SwitchIdentifier;

const string FloodlightBaseUrl = "http://127.0.0.1:8080";
const int ListenPort = 8501;
const string NetworkStructureUrl = "http://127.0.0.1:8506/ingest/switches";

using var floodlightClient = new HttpClient { BaseAddress = new Uri(FloodlightBaseUrl), Timeout = TimeSpan.FromSeconds(5) };
using var downstreamClient = new HttpClient();
var poster = new RetryPoster(downstreamClient);

using var cts = new CancellationTokenSource();
Console.CancelKeyPress += (_, e) => { e.Cancel = true; cts.Cancel(); };

var listener = new ChoreographyListener(ListenPort);
var listenerTask = listener.RunAsync(cts.Token);

var pollTask = PollLoop.RunAsync(async (cycleId, ct) =>
{
    var switches = await FloodlightClient.GetSwitchesAsync(floodlightClient, ct);

    var message = new SwitchSnapshotMessage
    {
        CycleId = cycleId,
        ProducedAtUtc = DateTime.UtcNow,
        Switches = switches.Select(s => new SwitchRecord { Dpid = s.SwitchDPID, OpenFlowVersion = s.OpenFlowVersion }).ToList()
    };

    Console.WriteLine($"[цикл {cycleId}] {message.Switches.Count} комутаторів -> Network Structure");

    var report = new StringBuilder();
    report.AppendLine($"Цикл: {message.CycleId}");
    report.AppendLine($"Час: {message.ProducedAtUtc:dd.MM.yyyy HH:mm:ss} UTC");
    report.AppendLine($"Кількість комутаторів: {message.Switches.Count}");
    report.AppendLine();
    foreach (var s in message.Switches)
    {
        report.AppendLine($"{s.Dpid}  —  OpenFlow {s.OpenFlowVersion}");
    }
    MonitoringSnapshotWriter.Write("SwitchIdentifier", report.ToString());

    await poster.PostUntilAcceptedAsync(NetworkStructureUrl, message, ct);
}, cts.Token);

Console.WriteLine($"=== Switch Identifier === слухає :{ListenPort}, опитує Floodlight кожні {CycleClock.PollIntervalSeconds}с");
await Task.WhenAll(listenerTask, pollTask);
