using Microsoft.EntityFrameworkCore;
using Polestar.Application.Auth;
using Polestar.Application.Cases;
using Polestar.Application.Comments;
using Polestar.Domain.Entities;
using Polestar.Domain.Enums;
using Polestar.Infrastructure.Persistence;

namespace Polestar.Infrastructure.Repositories;

public sealed class CommentRepository(PolestarDbContext db) : ICommentRepository
{
    public async Task<IReadOnlyList<CommentItem>?> ListAsync(int caseId, CurrentUser user, CancellationToken cancellationToken)
    {
        if (!await CanSeeCaseAsync(caseId, user, cancellationToken)) return null;

        var showNames = CaseAccess.CanSeeHandlerNames(user);
        return await db.CaseComments.AsNoTracking()
            .Where(c => c.WarrantyCaseId == caseId)
            .Where(CommentAccess.VisibleTo(user))
            .OrderBy(c => c.Id)
            .Select(c => new CommentItem(
                c.Id, c.Message, c.IsInternal, c.User.Role.Name,
                showNames || c.User.Role.Name == RoleNames.Serviceradgivare ? c.User.Name : null, c.CreatedAt))
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> AddAsync(int caseId, string message, bool isInternal, CurrentUser user, CancellationToken cancellationToken)
    {
        if (!await CanSeeCaseAsync(caseId, user, cancellationToken)) return false;

        db.CaseComments.Add(new CaseComment
        {
            WarrantyCaseId = caseId, UserId = user.Id, Message = message, IsInternal = isInternal, CreatedAt = DateTime.UtcNow
        });
        await db.SaveChangesAsync(cancellationToken);
        return true;
    }

    private Task<bool> CanSeeCaseAsync(int caseId, CurrentUser user, CancellationToken cancellationToken) =>
        db.WarrantyCases.Where(CaseAccess.VisibleTo(user)).AnyAsync(c => c.Id == caseId, cancellationToken);
}
