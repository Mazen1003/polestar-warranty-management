namespace Polestar.Domain.Entities;

/// <summary>En händelse i ett ärende: vem som gjorde vad och när. Raderna ändras aldrig i efterhand.</summary>
public sealed class CaseHistory
{
    public int Id { get; set; }
    public int WarrantyCaseId { get; set; }
    public int UserId { get; set; }
    public required string PreviousStatus { get; set; }
    public required string NewStatus { get; set; }
    public required string Description { get; set; }
    public DateTime CreatedAt { get; set; }
    public WarrantyCase WarrantyCase { get; set; } = null!;
    public User User { get; set; } = null!;
}
