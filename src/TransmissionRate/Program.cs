using System.Text;
using Sdn.Shared;
using TransmissionRate;

const string FloodlightBaseUrl = "http://127.0.0.1:8080";
const int ListenPort = 8505;
const string SpeedMatrixUrl = "http://127.0.0.1:8508/ingest/rates";
const int StatisticsPeriodSeconds = 10;

using var floodlightClient = new HttpClient { BaseAddress = new Uri(FloodlightBaseUrl), Timeout = TimeSpan.FromSeconds(5) };
using var downstreamClient = new HttpClient();
var poster = new RetryPoster(downstreamClient);

using var cts = new CancellationTokenSource();
Console.CancelKeyPress += (_, e) => { e.Cancel = true; cts.Cancel(); };

var listener = new ChoreographyListener(ListenPort);
var listenerTask = listener.RunAsync(cts.Token);

var statsWarmedUp = false;

var pollTask = PollLoop.RunAsync(async (cycleId, ct) =>
{
    var wasAlreadyCollecting = await FloodlightClient.EnsureStatisticsCollectionAsync(floodlightClient, StatisticsPeriodSeconds, ct);
    if (!wasAlreadyCollecting && !statsWarmedUp)
    {
        await Task.Delay(TimeSpan.FromSeconds(StatisticsPeriodSeconds * 2), ct);
    }
    statsWarmedUp = true;

    var bandwidth = await FloodlightClient.GetBandwidthAsync(floodlightClient, ct);

    var message = new TransmissionRateMessage
    {
        CycleId = cycleId,
        ProducedAtUtc = DateTime.UtcNow,
        Rates = bandwidth.Select(b => new RateRecord
        {
            Dpid = b.Dpid,
            Port = b.Port,
            BitsPerSecondRx = b.BitsPerSecondRx,
            BitsPerSecondTx = b.BitsPerSecondTx
        }).ToList()
    };

    Console.WriteLine($"[цикл {cycleId}] {message.Rates.Count} замірів швидкості -> Speed Matrix");

    var report = new StringBuilder();
    report.AppendLine($"Цикл: {message.CycleId}");
    report.AppendLine($"Час: {message.ProducedAtUtc:dd.MM.yyyy HH:mm:ss} UTC");
    report.AppendLine($"Кількість замірів: {message.Rates.Count}");
    report.AppendLine();
    foreach (var r in message.Rates)
    {
        report.AppendLine($"Комутатор {r.Dpid}, порт {r.Port}: вхідна {UnitFormat.BitsPerSecond(r.BitsPerSecondRx)}, вихідна {UnitFormat.BitsPerSecond(r.BitsPerSecondTx)}");
    }
    MonitoringSnapshotWriter.Write("TransmissionRate", report.ToString());

    await poster.PostUntilAcceptedAsync(SpeedMatrixUrl, message, ct);
}, cts.Token);

Console.WriteLine($"=== Transmission Rate === слухає :{ListenPort}, опитує Floodlight кожні {CycleClock.PollIntervalSeconds}с");
await Task.WhenAll(listenerTask, pollTask);
