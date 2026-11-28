using System.Text;
using Sdn.Shared;
using SpeedMatrix;

const int ListenPort = 8508;
const string RoutingMatrixUrl = "http://127.0.0.1:8509/ingest/speedmatrix";

using var downstreamClient = new HttpClient();
var poster = new RetryPoster(downstreamClient);

var gate = new CycleGate(new[] { "rates", "structure" });

using var cts = new CancellationTokenSource();
Console.CancelKeyPress += (_, e) => { e.Cancel = true; cts.Cancel(); };

async Task OnCompleteAsync(long cycleId, IReadOnlyDictionary<string, object> slot, CancellationToken ct)
{
    var rates = ((TransmissionRateInboundMessage)slot["rates"]).Rates;
    var structure = (StructureMessage)slot["structure"];

    var message = MatrixBuilder.Build(structure, rates);
    Console.WriteLine($"[цикл {cycleId}] матриця R ({message.N}x{message.N}) -> Routing Matrix");

    var report = new StringBuilder();
    report.AppendLine($"Цикл: {message.CycleId}");
    report.AppendLine($"Час: {message.ProducedAtUtc:dd.MM.yyyy HH:mm:ss} UTC");
    report.AppendLine($"Матриця швидкості передачі трафіку R ({message.N}x{message.N}), асиметрична (r_ij ≠ r_ji):");
    report.AppendLine();
    report.Append(MatrixTextFormatter.Render(message.N, (i, j) => message.R[i][j] is null ? "—" : UnitFormat.BitsPerSecond(message.R[i][j]!.Value)));
    MonitoringSnapshotWriter.Write("SpeedMatrix", report.ToString());

    await poster.PostUntilAcceptedAsync(RoutingMatrixUrl, message, ct);
}

var listener = new ChoreographyListener(ListenPort)
    .MapFireAndForget<TransmissionRateInboundMessage>("/ingest/rates", async msg =>
    {
        var complete = gate.TryAdd(msg.CycleId, "rates", msg);
        if (complete != null) await OnCompleteAsync(msg.CycleId, complete, cts.Token);
    })
    .MapFireAndForget<StructureMessage>("/ingest/structure", async msg =>
    {
        var complete = gate.TryAdd(msg.CycleId, "structure", msg);
        if (complete != null) await OnCompleteAsync(msg.CycleId, complete, cts.Token);
    });

Console.WriteLine($"=== Speed Matrix === слухає :{ListenPort}, чекає rates+structure на cycleId");
await listener.RunAsync(cts.Token);
