namespace Sdn.Shared;

public static class PollLoop
{
    public static async Task RunAsync(Func<long, CancellationToken, Task> tick, CancellationToken cancellationToken)
    {
        while (!cancellationToken.IsCancellationRequested)
        {
            var cycleId = CycleClock.CurrentCycleId();
            try
            {
                await tick(cycleId, cancellationToken);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[poll] помилка циклу {cycleId}: {ex.Message}");
            }

            await Task.Delay(TimeSpan.FromSeconds(CycleClock.PollIntervalSeconds), cancellationToken);
        }
    }
}
