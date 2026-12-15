using Xunit;
using Polestar.Domain.Enums;

namespace Polestar.UnitTests;

public sealed class RoleNamesTests
{
    [Fact]
    public void All_ContainsTheThreeRolesDefinedInTheRequirements()
    {
        Assert.Equal(3, RoleNames.All.Length);
        Assert.Contains(RoleNames.Serviceradgivare, RoleNames.All);
        Assert.Contains(RoleNames.Handlaggare, RoleNames.All);
        Assert.Contains(RoleNames.Teamledare, RoleNames.All);
    }
}
