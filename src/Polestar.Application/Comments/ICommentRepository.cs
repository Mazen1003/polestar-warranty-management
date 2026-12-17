using Polestar.Application.Auth;

namespace Polestar.Application.Comments;

public interface ICommentRepository
{
    /// <summary>Kommentarerna som användaren får se, äldst först, eller null om användaren inte får se ärendet.</summary>
    Task<IReadOnlyList<CommentItem>?> ListAsync(int caseId, CurrentUser user, CancellationToken cancellationToken);

    /// <summary>Returnerar false om användaren inte får se ärendet.</summary>
    Task<bool> AddAsync(int caseId, string message, bool isInternal, CurrentUser user, CancellationToken cancellationToken);
}
