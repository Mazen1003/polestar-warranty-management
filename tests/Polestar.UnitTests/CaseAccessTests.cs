using Polestar.Application.Auth;
using Polestar.Application.Cases;
using Polestar.Domain.Entities;
using Polestar.Domain.Enums;
using Xunit;

namespace Polestar.UnitTests;

public sealed class CaseAccessTests
{
    private static readonly WarrantyCase[] Cases =
    [
        CreateCase(1, workshopId: 1, CaseStatuses.Inskickat),
        CreateCase(2, workshopId: 1, CaseStatuses.Utkast),
        CreateCase(3, workshopId: 2, CaseStatuses.Inskickat),
        CreateCase(4, workshopId: 2, CaseStatuses.Utkast)
    ];

    [Fact]
    public void Serviceradgivare_SeesOnlyOwnWorkshop() =>
        Assert.Equal(new[] { 1, 2 }, VisibleIds(RoleNames.Serviceradgivare, workshopId: 1));

    [Fact]
    public void Serviceradgivare_WithoutWorkshop_SeesNothing() =>
        Assert.Empty(VisibleIds(RoleNames.Serviceradgivare));

    [Fact]
    public void Handlaggare_SeesSubmittedCasesFromAllWorkshops() =>
        Assert.Equal(new[] { 1, 3 }, VisibleIds(RoleNames.Handlaggare));

    [Fact]
    public void Teamledare_SeesAllCases() =>
        Assert.Equal(new[] { 1, 2, 3, 4 }, VisibleIds(RoleNames.Teamledare));

    [Fact]
    public void UnknownRole_SeesNothing() =>
        Assert.Empty(VisibleIds("Okänd"));

    private static int[] VisibleIds(string role, int? workshopId = null)
    {
        var user = new CurrentUser(1, "Test", "test@example.com", role, workshopId, null);
        return Cases.AsQueryable().Where(CaseAccess.VisibleTo(user)).Select(c => c.Id).ToArray();
    }

    private static WarrantyCase CreateCase(int id, int workshopId, string status) => new()
    {
        Id = id, WorkshopId = workshopId, Status = status, VIN = "TEST", VehicleModel = "Test",
        FaultDescription = "Test", RequestedType = CaseTypes.Garanti
    };
}
