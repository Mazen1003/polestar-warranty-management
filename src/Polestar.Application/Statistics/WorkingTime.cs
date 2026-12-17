namespace Polestar.Application.Statistics;

/// <summary>
/// Mäter tid i arbetsdagar. Ett dygn måndag–fredag är en arbetsdag och helger räknas inte.
/// Helgdagar som infaller på en vardag räknas som vanliga arbetsdagar.
/// </summary>
public static class WorkingTime
{
    private static readonly TimeZoneInfo Sweden = TimeZoneInfo.FindSystemTimeZoneById("Europe/Stockholm");

    public static double DaysBetween(DateTime fromUtc, DateTime toUtc)
    {
        var from = ToSwedishTime(fromUtc);
        var to = ToSwedishTime(toUtc);
        var total = TimeSpan.Zero;
        for (var day = from.Date; day < to; day = day.AddDays(1))
        {
            if (day.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday) continue;
            var start = from > day ? from : day;
            var end = to < day.AddDays(1) ? to : day.AddDays(1);
            total += end - start;
        }
        return total.TotalDays;
    }

    private static DateTime ToSwedishTime(DateTime utc) =>
        TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(utc, DateTimeKind.Utc), Sweden);
}
