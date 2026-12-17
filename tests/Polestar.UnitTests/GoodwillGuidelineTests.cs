using Polestar.Application.Cases;
using Xunit;

namespace Polestar.UnitTests;

public sealed class GoodwillGuidelineTests
{
    private static readonly DateTime Today = new(2026, 12, 15);

    [Theory]
    [InlineData("2021-12-16", 99_999, 4, true)]
    [InlineData("2021-12-15", 99_999, 5, false)]
    [InlineData("2024-01-01", 100_000, 2, false)]
    public void Assess_ComparesAgeAndMileageWithGuideline(string registered, int mileage, int expectedAge, bool expected)
    {
        var result = GoodwillGuideline.Assess(DateTime.Parse(registered), mileage, Today);
        Assert.Equal(new GoodwillAssessment(expectedAge, expected), result);
    }

    [Fact]
    public void Assess_WithoutRegistrationDate_CannotBeCalculated() =>
        Assert.Equal(new GoodwillAssessment(null, null), GoodwillGuideline.Assess(null, 50_000, Today));
}
