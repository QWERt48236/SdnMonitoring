using System.Text;
using Sdn.Shared;
using ChannelCapacityMatrix;

const int ListenPort = 8507;
const string RoutingMatrixUrl = "http://127.0.0.1:8509/ingest/capacitymatrix";

using var downstreamClient = new HttpClient();
var poster = new RetryPoster(downstreamClient);

var gate = new CycleGate(new[] { "portspeeds", "structure" });

using var cts = new CancellationTokenSource();
Console.CancelKeyPress += (_, e) => { e.Cancel = true; cts.Cancel(); };

async Task OnCompleteAsync(long cycleId, IReadOnlyDictionary<string, object> slot, CancellationToken ct)
{
    var ports = ((ChannelCapacityInboundMessage)slot["portspeeds"]).Ports;
    var structure = (StructureMessage)slot["structure"];

    var message = MatrixBuilder.Build(structure, ports);
    Console.WriteLine($"[цикл {cycleId}] матриця V ({message.N}x{message.N}) -> Routing Matrix");

    var report = new StringBuilder();
    report.AppendLine($"Цикл: {message.CycleId}");
    report.AppendLine($"Час: {message.ProducedAtUtc:dd.MM.yyyy HH:mm:ss} UTC");
    report.AppendLine($"Матриця пропускної здатності каналів V ({message.N}x{message.N}):");
    report.AppendLine();
    report.Append(MatrixTextFormatter.Render(message.N, (i, j) => message.V[i][j] is null ? "—" : UnitFormat.BitsPerSecond(message.V[i][j]!.Value)));
    MonitoringSnapshotWriter.Write("ChannelCapacityMatrix", report.ToString());

    await poster.PostUntilAcceptedAsync(RoutingMatrixUrl, message, ct);
}

var listener = new ChoreographyListener(ListenPort)
    .MapFireAndForget<ChannelCapacityInboundMessage>("/ingest/portspeeds", async msg =>
    {
        var complete = gate.TryAdd(msg.CycleId, "portspeeds", msg);
        if (complete != null) await OnCompleteAsync(msg.CycleId, complete, cts.Token);
    })
    .MapFireAndForget<StructureMessage>("/ingest/structure", async msg =>
    {
        var complete = gate.TryAdd(msg.CycleId, "structure", msg);
        if (complete != null) await OnCompleteAsync(msg.CycleId, complete, cts.Token);
    });

Console.WriteLine($"=== Channel Capacity Matrix === слухає :{ListenPort}, чекає portspeeds+structure на cycleId");
await listener.RunAsync(cts.Token);
