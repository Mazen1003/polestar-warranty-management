using System.Linq.Expressions;
using Polestar.Application.Auth;
using Polestar.Domain.Entities;
using Polestar.Domain.Enums;

namespace Polestar.Application.Cases;

public static class CaseAccess
{
    /// <summary>
    /// Avgör vilka ärenden användaren får se, enligt behörighetsmatrisen i den tekniska planen.
    /// Regeln används som filter i databasfrågan, så att otillåtna ärenden aldrig hämtas.
    /// </summary>
    public static Expression<Func<WarrantyCase, bool>> VisibleTo(CurrentUser user)
    {
        switch (user.Role)
        {
            case RoleNames.Serviceradgivare when user.WorkshopId is int workshopId:
                return c => c.WorkshopId == workshopId;
            case RoleNames.Handlaggare:
                return c => c.Status != CaseStatuses.Utkast;
            case RoleNames.Teamledare:
                return c => true;
            default:
                return c => false;
        }
    }

    /// <summary>Verkstaden ser att ärendet hanteras, men inte vilken handläggare som gör det.</summary>
    public static bool CanSeeHandlerNames(CurrentUser user) => IsPolestarStaff(user);

    /// <summary>Verkstaden ser bara slutgiltiga beslut, inte förslag som väntar på eller har avslagits av teamledaren.</summary>
    public static bool CanSeeUnfinishedDecisions(CurrentUser user) => IsPolestarStaff(user);

    private static bool IsPolestarStaff(CurrentUser user) => user.Role is RoleNames.Handlaggare or RoleNames.Teamledare;
}
