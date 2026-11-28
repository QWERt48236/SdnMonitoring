namespace Sdn.Shared;

public static class CycleClock
{
    public const int PollIntervalSeconds = 3;

    public static long CurrentCycleId() =>
        DateTimeOffset.UtcNow.ToUnixTimeSeconds() / PollIntervalSeconds;
}
