using System.Text;
using Sdn.Shared;
using ChannelIdentification;

const string FloodlightBaseUrl = "http://127.0.0.1:8080";
const int ListenPort = 8502;
const string NetworkStructureUrl = "http://127.0.0.1:8506/ingest/links";

using var floodlightClient = new HttpClient { BaseAddress = new Uri(FloodlightBaseUrl), Timeout = TimeSpan.FromSeconds(5) };
using var downstreamClient = new HttpClient();
var poster = new RetryPoster(downstreamClient);

using var cts = new CancellationTokenSource();
Console.CancelKeyPress += (_, e) => { e.Cancel = true; cts.Cancel(); };

var listener = new ChoreographyListener(ListenPort);
var listenerTask = listener.RunAsync(cts.Token);

var pollTask = PollLoop.RunAsync(async (cycleId, ct) =>
{
    var links = await FloodlightClient.GetLinksAsync(floodlightClient, ct);
    var portDescByDpid = await FloodlightClient.GetAllPortDescriptionsAsync(floodlightClient, ct);

    var message = new ChannelIdentificationMessage
    {
        CycleId = cycleId,
        ProducedAtUtc = DateTime.UtcNow,
        Links = links.Select(l => new LinkRecord
        {
            SrcDpid = l.SrcSwitch,
            SrcPort = l.SrcPort,
            SrcMac = FloodlightClient.GetMacAddress(portDescByDpid, l.SrcSwitch, l.SrcPort),
            DstDpid = l.DstSwitch,
            DstPort = l.DstPort,
            DstMac = FloodlightClient.GetMacAddress(portDescByDpid, l.DstSwitch, l.DstPort),
            Type = l.Type,
            Direction = l.Direction
        }).ToList()
    };

    Console.WriteLine($"[цикл {cycleId}] {message.Links.Count} каналів -> Network Structure");

    var report = new StringBuilder();
    report.AppendLine($"Цикл: {message.CycleId}");
    report.AppendLine($"Час: {message.ProducedAtUtc:dd.MM.yyyy HH:mm:ss} UTC");
    report.AppendLine($"Кількість каналів: {message.Links.Count}");
    report.AppendLine();
    foreach (var l in message.Links)
    {
        report.AppendLine($"{l.SrcDpid} порт {l.SrcPort} (MAC {l.SrcMac})  <->  {l.DstDpid} порт {l.DstPort} (MAC {l.DstMac})   тип: {l.Type}, напрямок: {l.Direction}");
    }
    MonitoringSnapshotWriter.Write("ChannelIdentification", report.ToString());

    await poster.PostUntilAcceptedAsync(NetworkStructureUrl, message, ct);
}, cts.Token);

Console.WriteLine($"=== Channel Identification === слухає :{ListenPort}, опитує Floodlight кожні {CycleClock.PollIntervalSeconds}с");
await Task.WhenAll(listenerTask, pollTask);
