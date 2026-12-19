using System;
using System.Collections.Generic;
using System.Text;

namespace FleetGuard.Models;

public class MaintenanceRecord
{
    public int Id { get; set; }
    public int VehicleId { get; set; }
    public DateTime Date { get; set; }
    public int MileageAtService { get; set; }
    public string Description { get; set; } = string.Empty;
    public decimal Cost { get; set; }
}

public class DamageRecord
{
    public int Id { get; set; }
    public int VehicleId { get; set; }
    public DateTime Date { get; set; }
    public string Description { get; set; } = string.Empty;
    public DamageSeverity Severity { get; set; }
    public decimal RepairCost { get; set; }
    public bool IsRepaired { get; set; }
}

public class InspectionRecord
{
    public int Id { get; set; }
    public int VehicleId { get; set; }
    public DateTime Date { get; set; }
    public DateTime NextDueDate { get; set; }
    public bool Passed { get; set; }
    public string Notes { get; set; } = string.Empty;
}

public record MaintenanceAlert(Vehicle Vehicle, string Rule, string Message);