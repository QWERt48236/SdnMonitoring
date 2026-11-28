using Sdn.Shared;
using RoutingRequestProcessing;

const int ListenPort = 8500;
const string FloodlightBaseUrl = "http://127.0.0.1:8080";

using var floodlightClient = new HttpClient { BaseAddress = new Uri(FloodlightBaseUrl), Timeout = TimeSpan.FromSeconds(5) };
using var routingMatrixClient = new HttpClient { Timeout = TimeSpan.FromSeconds(5) };
var orchestrator = new RequestOrchestrator(routingMatrixClient, floodlightClient);

using var cts = new CancellationTokenSource();
Console.CancelKeyPress += (_, e) => { e.Cancel = true; cts.Cancel(); };

var listener = new ChoreographyListener(ListenPort)
    .MapPostSync<PacketInNotification>("/packet-in", async evt =>
    {
        var result = await orchestrator.HandleNotificationAsync(evt);
        return Results.Ok(new { route = result.HasRoute, outPort = result.OutPort });
    })
    .MapFireAndForget<StructureMessage>("/ingest/structure", msg =>
    {
        StructureCache.Update(msg.EdgePorts);
        Console.WriteLine($"[структура] цикл {msg.CycleId}: {msg.EdgePorts.Count} каналів оновлено в кеші");
        return Task.CompletedTask;
    });

Console.WriteLine("=== Routing Request Processing === (мікросервіс №10)");
Console.WriteLine($"Слухає вебхук Floodlight на :{ListenPort}/packet-in та розсилку структури на :{ListenPort}/ingest/structure");
await listener.RunAsync(cts.Token);
