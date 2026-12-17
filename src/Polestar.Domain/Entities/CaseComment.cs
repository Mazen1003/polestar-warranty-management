namespace Polestar.Domain.Entities;

public sealed class CaseComment
{
    public int Id { get; set; }
    public int WarrantyCaseId { get; set; }
    public int UserId { get; set; }
    public required string Message { get; set; }

    /// <summary>Interna anteckningar får aldrig visas för verkstaden.</summary>
    public bool IsInternal { get; set; }
    public DateTime CreatedAt { get; set; }
    public WarrantyCase WarrantyCase { get; set; } = null!;
    public User User { get; set; } = null!;
}
