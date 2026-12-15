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
}
