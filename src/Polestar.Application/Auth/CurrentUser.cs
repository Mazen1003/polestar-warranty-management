namespace Polestar.Application.Auth;

/// <summary>Den inloggade användaren, utan lösenordshash.</summary>
public sealed record CurrentUser(int Id, string Name, string Email, string Role, int? WorkshopId, string? WorkshopName);
