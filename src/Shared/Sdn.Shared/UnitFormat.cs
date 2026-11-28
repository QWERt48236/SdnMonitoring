namespace Sdn.Shared;

public static class UnitFormat
{
    public static string BitsPerSecond(long bps) => bps switch
    {
        >= 1_000_000_000 => $"{bps / 1_000_000_000.0:0.##} Гбіт/с",
        >= 1_000_000 => $"{bps / 1_000_000.0:0.##} Мбіт/с",
        >= 1_000 => $"{bps / 1_000.0:0.##} Кбіт/с",
        _ => $"{bps} біт/с"
    };
}
