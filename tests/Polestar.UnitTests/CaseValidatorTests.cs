using Polestar.Application.Cases;
using Polestar.Domain.Entities;
using Polestar.Domain.Enums;
using Xunit;

namespace Polestar.UnitTests;

public sealed class CaseValidatorTests
{
    [Fact]
    public void Submit_WithAllRequiredFields_IsValid() =>
        Assert.Empty(CaseValidator.ValidateForSubmit(CompleteCase()));

    [Theory]
    [InlineData("vin")]
    [InlineData("mileage")]
    [InlineData("faultDescription")]
    [InlineData("estimatedCost")]
    [InlineData("requestedType")]
    public void Submit_WithMissingRequiredField_IsInvalid(string field)
    {
        var warrantyCase = CompleteCase();
        switch (field)
        {
            case "vin": warrantyCase.VIN = null; break;
            case "mileage": warrantyCase.Mileage = null; break;
            case "faultDescription": warrantyCase.FaultDescription = null; break;
            case "estimatedCost": warrantyCase.EstimatedCost = null; break;
            case "requestedType": warrantyCase.RequestedType = null; break;
        }

        Assert.Equal(new[] { field }, CaseValidator.ValidateForSubmit(warrantyCase).Keys.ToArray());
    }

    [Fact]
    public void Draft_WithoutInformation_IsValid() =>
        Assert.Empty(CaseValidator.ValidateDraft(new CaseInput(null, null, null, null, null, null, null, false)));

    [Fact]
    public void Draft_WithInvalidValues_IsInvalid()
    {
        var input = new CaseInput(null, null, new DateOnly(9999, 1, 1), -1, null, -1m, "Okänd", false);
        Assert.Equal(4, CaseValidator.ValidateDraft(input).Count);
    }

    private static WarrantyCase CompleteCase() => new()
    {
        Status = CaseStatuses.Utkast, VIN = "TEST", Mileage = 0, FaultDescription = "Test",
        EstimatedCost = 0m, RequestedType = CaseTypes.Garanti
    };
}
