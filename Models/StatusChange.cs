namespace FleetGuard.Models;

// One entry of a vehicle's status history
public class StatusChange
{
    public int Id { get; set; }
    public int VehicleId { get; set; }
    public DateTime ChangedAt { get; set; }
    public VehicleStatus OldStatus { get; set; }
    public VehicleStatus NewStatus { get; set; }
    public string Reason { get; set; } = string.Empty;
}