using System.Linq.Expressions;
using Polestar.Application.Auth;
using Polestar.Domain.Entities;
using Polestar.Domain.Enums;

namespace Polestar.Application.Comments;

public static class CommentAccess
{
    /// <summary>Används som filter i databasfrågan, så att interna anteckningar aldrig hämtas för verkstaden.</summary>
    public static Expression<Func<CaseComment, bool>> VisibleTo(CurrentUser user) =>
        user.Role is RoleNames.Handlaggare or RoleNames.Teamledare ? c => true : c => !c.IsInternal;

    public static bool CanWriteInternal(CurrentUser user) => user.Role == RoleNames.Handlaggare;
}
