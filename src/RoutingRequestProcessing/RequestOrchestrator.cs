using System.Collections.Concurrent;
using System.Net.Http.Json;
using System.Linq;
using Sdn.Shared;

namespace RoutingRequestProcessing;

public class RequestOrchestrator
{
    private const string RoutingMatrixBaseUrl = "http://127.0.0.1:8509";

    private readonly HttpClient _routingMatrixClient;
    private readonly HttpClient _floodlightClient;

    private readonly ConcurrentDictionary<string, Task<PacketInResult>> _pending = new();

    public RequestOrchestrator(HttpClient routingMatrixClient, HttpClient floodlightClient)
    {
        _routingMatrixClient = routingMatrixClient;
        _routingMatrixClient.BaseAddress = new Uri(RoutingMatrixBaseUrl);
        _floodlightClient = floodlightClient;
    }

    public async Task<PacketInResult> HandleNotificationAsync(PacketInNotification evt)
    {
        if (IsMulticastOrBroadcast(evt.EthDst))
        {
            Console.WriteLine($"Пропуск: {evt.EthSrc} -> {evt.EthDst} (multicast/broadcast), поза межами MVP.");
            return PacketInResult.NoRoute;
        }

        if (evt.Ipv4Src == null || evt.Ipv4Dst == null)
        {
            Console.WriteLine($"Пропуск: {evt.EthSrc} -> {evt.EthDst} (немає IPv4, маршрутизація йде за IP).");
            return PacketInResult.NoRoute;
        }

        var key = $"{evt.EthSrc}>{evt.EthDst}";
        var task = _pending.GetOrAdd(key, _ => ResolveAndInstallAsync(evt));
        try
        {
            return await task;
        }
        finally
        {
            _pending.TryRemove(key, out _);
        }
    }

    private async Task<PacketInResult> ResolveAndInstallAsync(PacketInNotification evt)
    {
        PathResponse? pathResponse;
        try
        {
            var response = await _routingMatrixClient.GetAsync($"/path?srcIp={evt.Ipv4Src}&dstIp={evt.Ipv4Dst}");
            if (!response.IsSuccessStatusCode)
            {
                Console.WriteLine($"Routing Matrix не дав шлях для {evt.Ipv4Src} -> {evt.Ipv4Dst} ({(int)response.StatusCode}), пропуск.");
                return PacketInResult.NoRoute;
            }

            pathResponse = await response.Content.ReadFromJsonAsync<PathResponse>();
        }
        catch (HttpRequestException ex)
        {
            Console.WriteLine($"Routing Matrix недоступний: {ex.Message}, пропуск цього пакета.");
            return PacketInResult.NoRoute;
        }

        if (pathResponse == null || pathResponse.Path.Count == 0 || pathResponse.DstAttachment == null)
        {
            Console.WriteLine($"Порожня відповідь від Routing Matrix для {evt.Ipv4Src} -> {evt.Ipv4Dst}, пропуск.");
            return PacketInResult.NoRoute;
        }

        var path = pathResponse.Path;
        var hops = new List<(string SwitchDpid, int Port)>();

        for (var i = 0; i < path.Count - 1; i++)
        {
            var currentDpid = path[i].Dpid;
            var nextDpid = path[i + 1].Dpid;
            var egressPort = StructureCache.EgressPort(currentDpid, nextDpid);
            if (egressPort == null)
            {
                Console.WriteLine($"Немає порту від {currentDpid} до {nextDpid} у кеші Network Structure, пропуск решти шляху.");
                return PacketInResult.NoRoute;
            }

            hops.Add((currentDpid, egressPort.Value));
        }

        hops.Add((path[^1].Dpid, pathResponse.DstAttachment.Port));

        await Task.WhenAll(hops.Select(hop => PushHopAsync(hop.SwitchDpid, evt, hop.Port)));

        var ingressHop = hops.FirstOrDefault(h => h.SwitchDpid == evt.Dpid);
        if (ingressHop.SwitchDpid == null)
        {
            Console.WriteLine($"Комутатор {evt.Dpid}, де прийшов пакет, відсутній у розрахованому шляху для {evt.Ipv4Src} -> {evt.Ipv4Dst}.");
            return PacketInResult.NoRoute;
        }

        return new PacketInResult(true, ingressHop.Port);
    }

    private static bool IsMulticastOrBroadcast(string mac)
    {
        var firstByteHex = mac.Split(':')[0];
        var firstByte = Convert.ToInt32(firstByteHex, 16);
        return (firstByte & 0x01) != 0;
    }

    private async Task PushHopAsync(string switchDpid, PacketInNotification evt, int outPort)
    {
        var name = $"relay-{evt.EthSrc}-{evt.EthDst}-{switchDpid}";
        var actions = $"output={outPort}";

        await FloodlightClient.PushStaticFlowAsync(
            _floodlightClient,
            switchDpid: switchDpid,
            name: name,
            actions: actions,
            ethSrc: evt.EthSrc,
            ethDst: evt.EthDst,
            ethType: evt.Ipv4Src != null ? evt.EthType : null,
            ipv4Src: evt.Ipv4Src,
            ipv4Dst: evt.Ipv4Dst);

        Console.WriteLine($"Flow встановлено: {switchDpid} {evt.EthSrc} -> {evt.EthDst} ({actions})");
    }
}

public readonly record struct PacketInResult(bool HasRoute, int OutPort = 0)
{
    public static readonly PacketInResult NoRoute = new(false);
}
