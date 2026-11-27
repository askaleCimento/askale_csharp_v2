namespace AskalePortal.API.Jobs;

internal static class DailyJobSchedule
{
    private static readonly TimeSpan DefaultRunAt = TimeSpan.FromHours(5);

    public static TimeSpan DelayUntilNextRun(TimeSpan configuredRunAt)
    {
        TimeSpan runAt = configuredRunAt >= TimeSpan.Zero &&
                         configuredRunAt < TimeSpan.FromDays(1)
            ? configuredRunAt
            : DefaultRunAt;

        DateTime now = DateTime.Now;
        DateTime nextRun = now.Date.Add(runAt);
        if (nextRun <= now)
        {
            nextRun = nextRun.AddDays(1);
        }

        return nextRun - now;
    }
}
