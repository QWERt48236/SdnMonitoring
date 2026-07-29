using System.Globalization;
using SdnMonitoring.Services;

const string BaseUrl = "http://127.0.0.1:8080";

using var httpClient = new HttpClient
{
    BaseAddress = new Uri(BaseUrl),
    Timeout = TimeSpan.FromSeconds(5)
};

var api = new FloodlightApiService(httpClient);

Console.WriteLine("=== Канальна ємкість портів комутаторів ===");
Console.WriteLine();

try
{
    var switches = await api.GetSwitchesAsync();

    if (switches.Count == 0)
    {
        Console.WriteLine("Комутатори не знайдено. Перевірте, чи піднята топологія в Mininet і чи підключена вона до контролера.");
        return;
    }

    var portDescByDpid = await api.GetAllPortDescriptionsAsync();

    foreach (var sw in switches.OrderBy(s => s.SwitchDPID, StringComparer.Ordinal))
    {
        if (!portDescByDpid.TryGetValue(sw.SwitchDPID, out var container))
        {
            continue;
        }

        var ports = container.PortDesc
            .Where(p => !p.IsLocal)
            .OrderBy(p => p.PortNumber);

        foreach (var port in ports)
        {
            var speedKbps = port.MaxSpeed > 0 ? port.MaxSpeed : port.CurrSpeed;
            var speedMbps = speedKbps / 1000;
            var speedGbps = speedMbps / 1000.0;

            var mbpsText = speedMbps.ToString("#,0", CultureInfo.InvariantCulture).Replace(",", " ");
            var gbpsText = speedGbps == Math.Floor(speedGbps)
                ? speedGbps.ToString("0", CultureInfo.InvariantCulture)
                : speedGbps.ToString("0.##", CultureInfo.InvariantCulture);

            Console.WriteLine($"Комутатор: {sw.SwitchDPID}");
            Console.WriteLine($"Порт: {port.PortNumber}");
            Console.WriteLine($"Канальна ємкість: {mbpsText} Мбіт/с ({gbpsText} Гбіт/с)");
            Console.WriteLine();
        }
    }
}
catch (HttpRequestException ex)
{
    Console.Error.WriteLine($"Помилка: не вдалося підключитися до контролера Floodlight за адресою {BaseUrl}.");
    Console.Error.WriteLine($"Перевірте, що контролер Floodlight запущений. Деталі: {ex.Message}");
    Environment.Exit(1);
}
catch (TaskCanceledException)
{
    Console.Error.WriteLine($"Помилка: тайм-аут підключення до контролера Floodlight за адресою {BaseUrl}.");
    Environment.Exit(1);
}
