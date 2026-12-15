namespace Polestar.Domain.Entities;

public sealed class User
{
    public int Id { get; set; }
    public int RoleId { get; set; }
    public int? WorkshopId { get; set; }
    public required string Name { get; set; }
    public required string Email { get; set; }
    public required string PasswordHash { get; set; }
    public Role Role { get; set; } = null!;
    public Workshop? Workshop { get; set; }
}
