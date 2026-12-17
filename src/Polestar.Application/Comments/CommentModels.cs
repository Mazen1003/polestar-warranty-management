namespace Polestar.Application.Comments;

public sealed record CommentInput(string? Message, bool IsInternal);

public sealed record CommentItem(int Id, string Message, bool IsInternal, string UserRole, string? UserName, DateTime CreatedAt);
