namespace Polestar.Domain.Entities;

public sealed class WarrantyCase
{
    public int Id { get; set; }
    public int WorkshopId { get; set; }
    public int CreatedById { get; set; }
    public int? AssignedHandlerId { get; set; }
    public required string VIN { get; set; }
    public required string VehicleModel { get; set; }
    public DateTime FirstRegistrationDate { get; set; }
    public int Mileage { get; set; }
    public required string FaultDescription { get; set; }
    public decimal EstimatedCost { get; set; }
    public required string RequestedType { get; set; }
    public required string Status { get; set; }
    public bool VehicleAtWorkshop { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? SubmittedAt { get; set; }
    public Workshop Workshop { get; set; } = null!;
    public User CreatedBy { get; set; } = null!;
    public User? AssignedHandler { get; set; }
}
