namespace FleetGuard.Models;

public record DashboardStats(int TotalVehicles, int Active, int InService, int Scrapped,
                             int Owners, decimal MaintenanceCostThisYear, decimal UnrepairedDamageCost,
                             decimal FleetValue);

public record VehicleCostRow(string Plate, string VehicleName, string Owner,
                             decimal PurchasePrice, decimal CurrentValue,
                             int MaintenanceCount, decimal MaintenanceCost,
                             int DamageCount, decimal DamageCost)
{
    public decimal Depreciation => PurchasePrice - CurrentValue;
    public decimal Total => MaintenanceCost + DamageCost;
}