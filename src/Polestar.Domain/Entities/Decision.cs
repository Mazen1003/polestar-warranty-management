namespace Polestar.Domain.Entities;

/// <summary>Handläggarens beslut. Ett nytt beslut blir en ny rad, så att tidigare beslut bevaras.</summary>
public sealed class Decision
{
    public int Id { get; set; }
    public int WarrantyCaseId { get; set; }
    public int DecidedById { get; set; }
    public required string CaseType { get; set; }
    public required string Outcome { get; set; }
    public decimal ApprovedAmount { get; set; }
    public required string Motivation { get; set; }
    public required string ApprovalStatus { get; set; }

    /// <summary>Teamledaren som godkände eller avslog beloppet.</summary>
    public int? ApprovedById { get; set; }
    public DateTime DecidedAt { get; set; }

    /// <summary>När beslutet blev slutgiltigt. Null medan det väntar på teamledaren eller om beloppet avslogs.</summary>
    public DateTime? FinalizedAt { get; set; }
    public WarrantyCase WarrantyCase { get; set; } = null!;
    public User DecidedBy { get; set; } = null!;
    public User? ApprovedBy { get; set; }
}
