namespace Polestar.Domain.Entities;

/// <summary>Uppgifter som kan saknas i ett utkast är nullbara. De obligatoriska kontrolleras vid inskickning.</summary>
public sealed class WarrantyCase
{
    public int Id { get; set; }
    public int WorkshopId { get; set; }
    public int CreatedById { get; set; }
    public int? AssignedHandlerId { get; set; }
    public string? VIN { get; set; }
    public string? VehicleModel { get; set; }
    public DateTime? FirstRegistrationDate { get; set; }
    public int? Mileage { get; set; }
    public string? FaultDescription { get; set; }
    public decimal? EstimatedCost { get; set; }
    public string? RequestedType { get; set; }
    public required string Status { get; set; }
    public bool VehicleAtWorkshop { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? SubmittedAt { get; set; }
    public Workshop Workshop { get; set; } = null!;
    public User CreatedBy { get; set; } = null!;
    public User? AssignedHandler { get; set; }
    public ICollection<CaseHistory> History { get; set; } = new List<CaseHistory>();
    public ICollection<Decision> Decisions { get; set; } = new List<Decision>();

    /// <summary>Ändrar status och registrerar vem som gjorde det och när. Statusen ska aldrig ändras på annat sätt.</summary>
    public void ChangeStatus(string newStatus, string description, int userId, DateTime now)
    {
        History.Add(new CaseHistory
        {
            UserId = userId,
            PreviousStatus = Status,
            NewStatus = newStatus,
            Description = description,
            CreatedAt = now
        });
        Status = newStatus;
    }
}
