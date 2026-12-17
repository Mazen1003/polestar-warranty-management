namespace Polestar.Application.Cases;

/// <summary>MeetsGuideline är null när registreringsdatum eller mätarställning saknas.</summary>
public sealed record GoodwillAssessment(int? VehicleAgeYears, bool? MeetsGuideline);

/// <summary>Kundens riktlinje för goodwill. Den är ett stöd: handläggaren gör den slutliga bedömningen.</summary>
public static class GoodwillGuideline
{
    private const int MaxAgeYears = 5;
    private const int MaxMileage = 100_000;

    public static GoodwillAssessment Assess(DateTime? firstRegistrationDate, int? mileage, DateTime today)
    {
        if (firstRegistrationDate is not DateTime registered) return new GoodwillAssessment(null, null);

        var age = today.Year - registered.Year;
        if (registered.Date > today.Date.AddYears(-age)) age--;
        return new GoodwillAssessment(age, mileage is null ? null : age < MaxAgeYears && mileage < MaxMileage);
    }
}
