using FleetGuard.Models;

namespace FleetGuard.Rules;

public interface IMaintenanceRule
{
    string Name { get; }
    MaintenanceAlert? Evaluate(Vehicle vehicle, MaintenanceRecord? lastService);
}

public class MileageRule : IMaintenanceRule
{
    public string Name => "Kilometre bazlı";

    public MaintenanceAlert? Evaluate(Vehicle v, MaintenanceRecord? last)
    {
        int lastKm = last?.MileageAtService ?? 0;
        int driven = v.Mileage - lastKm;
        if (driven >= v.ServiceIntervalKm)
            return new MaintenanceAlert(v, Name,
                $"Son bakımdan beri {driven:N0} km yapıldı (sınır {v.ServiceIntervalKm:N0} km).");
        return null;
    }
}

public class TimeRule : IMaintenanceRule
{
    public string Name => "Zaman bazlı";

    public MaintenanceAlert? Evaluate(Vehicle v, MaintenanceRecord? last)
    {
        DateTime lastDate = last?.Date ?? v.PurchaseDate;
        DateTime due = lastDate.AddMonths(v.ServiceIntervalMonths);
        if (DateTime.Today >= due)
            return new MaintenanceAlert(v, Name,
                $"Bakım tarihi {due:dd.MM.yyyy} idi ({v.ServiceIntervalMonths} aylık periyot).");
        return null;
    }
}