using FleetGuard.Data;
using FleetGuard.Exceptions;
using FleetGuard.Models;
using FleetGuard.Rules;

namespace FleetGuard.Services;

public partial class FleetService
{
    private readonly VehicleRepository _vehicles = new();
    private readonly MaintenanceRepository _maintenance = new();
    private readonly DamageRepository _damages = new();
    private readonly InspectionRepository _inspections = new();
    private readonly StatusHistoryRepository _history = new();


    private readonly List<IMaintenanceRule> _rules = new()
    {
        new MileageRule(),
        new TimeRule()
    };
    public List<Vehicle> GetVehicles() => _vehicles.GetAll();
    public Vehicle? GetVehicle(int id) => _vehicles.GetById(id);

    public void AddVehicle(Vehicle v)
    {
        ValidateVehicle(v);
        _vehicles.Add(v);
    }

    public void UpdateVehicle(Vehicle v)
    {
        ValidateVehicle(v);
        _vehicles.Update(v);
    }

    public void DeleteVehicle(int id) => _vehicles.Delete(id);

    public void ChangeStatus(int vehicleId, VehicleStatus newStatus, string reason = "Kullanıcı değişikliği") =>
        ApplyStatusChange(GetExisting(vehicleId), newStatus, reason);

    public List<StatusChange> GetStatusHistory(int vehicleId) => _history.GetByVehicle(vehicleId);

    public void UpdateMileage(int vehicleId, int newMileage)
    {
        var v = GetExisting(vehicleId);
        v.UpdateMileage(newMileage);
        _vehicles.Update(v);
    }

    public List<MaintenanceRecord> GetMaintenance(int vehicleId) => _maintenance.GetByVehicle(vehicleId);

    public void AddMaintenance(MaintenanceRecord rec)
    {
        var v = GetExisting(rec.VehicleId);
        EnsureNotScrapped(v);
        if (rec.Cost < 0) throw new FleetException("Tutar negatif olamaz.");
        if (rec.Date > DateTime.Today)
            throw new FleetException("Bakım tarihi gelecekte olamaz.");
        if (string.IsNullOrWhiteSpace(rec.Description))
            throw new FleetException("Lütfen bakım açıklaması girin.");

        _maintenance.Add(rec);
        if (rec.MileageAtService > v.Mileage)
        {
            v.UpdateMileage(rec.MileageAtService);
            _vehicles.Update(v);
        }
    }

    public void DeleteMaintenance(int id) => _maintenance.Delete(id);

    public List<DamageRecord> GetDamages(int vehicleId) => _damages.GetByVehicle(vehicleId);

    public void AddDamage(DamageRecord rec)
    {
        var v = GetExisting(rec.VehicleId);
        EnsureNotScrapped(v);
        if (string.IsNullOrWhiteSpace(rec.Description))
            throw new FleetException("Lütfen hasar açıklaması girin.");

        _damages.Add(rec);


        if (rec.Severity == DamageSeverity.Severe && v.Status == VehicleStatus.Active)
            ApplyStatusChange(v, VehicleStatus.InService, "Ağır hasar kaydı");
    }

    public void MarkDamageRepaired(int damageId) => _damages.SetRepaired(damageId);
    public void DeleteDamage(int id) => _damages.Delete(id);

    public List<InspectionRecord> GetInspections(int vehicleId) => _inspections.GetByVehicle(vehicleId);

    public void AddInspection(int vehicleId, DateTime date, bool passed, string notes)
    {
        var v = GetExisting(vehicleId);
        EnsureNotScrapped(v);
        _inspections.Add(new InspectionRecord
        {
            VehicleId = vehicleId,
            Date = date,
            Passed = passed,
            Notes = notes,

            NextDueDate = passed ? date.AddMonths(v.InspectionIntervalMonths) : date.AddMonths(2)
        });
    }

    public void DeleteInspection(int id) => _inspections.Delete(id);


    public List<MaintenanceAlert> GetAlerts()
    {
        var alerts = new List<MaintenanceAlert>();
        foreach (var v in _vehicles.GetAll().Where(x => x.Status == VehicleStatus.Active))
        {
            var lastService = _maintenance.GetLastForVehicle(v.Id);
            foreach (var rule in _rules)
            {
                var alert = rule.Evaluate(v, lastService);
                if (alert != null) alerts.Add(alert);
            }

            var lastInspection = _inspections.GetLastForVehicle(v.Id);
            DateTime due = lastInspection?.NextDueDate ?? v.PurchaseDate.AddMonths(v.InspectionIntervalMonths);
            if (DateTime.Today >= due.AddDays(-30))
            {
                string msg = DateTime.Today > due
                    ? $"Muayene süresi {due:dd.MM.yyyy} tarihinde doldu!"
                    : $"Muayene tarihi: {due:dd.MM.yyyy}.";
                alerts.Add(new MaintenanceAlert(v, "Muayene", msg));
            }
        }
        return alerts;
    }

    private void ApplyStatusChange(Vehicle v, VehicleStatus newStatus, string reason)
    {
        var old = v.Status;
        v.ChangeStatus(newStatus);
        _vehicles.Update(v);
        _history.Add(new StatusChange
        {
            VehicleId = v.Id,
            ChangedAt = DateTime.Now,
            OldStatus = old,
            NewStatus = newStatus,
            Reason = reason
        });
    }

    private Vehicle GetExisting(int id) =>
        _vehicles.GetById(id) ?? throw new FleetException("Araç bulunamadı.");

    private static void EnsureNotScrapped(Vehicle v)
    {
        if (v.Status == VehicleStatus.Scrapped)
            throw new InvalidStatusChangeException("Hurdaya ayrılmış araca kayıt eklenemez.");
    }

    private static void ValidateVehicle(Vehicle v)
    {
        if (string.IsNullOrWhiteSpace(v.Brand) || string.IsNullOrWhiteSpace(v.Model))
            throw new FleetException("Marka ve model zorunludur.");
        if (v.Year < 1950 || v.Year > DateTime.Today.Year + 1)
            throw new FleetException("Lütfen geçerli bir model yılı girin.");
        if (v.PurchaseDate > DateTime.Today)
            throw new FleetException("Satın alma tarihi gelecekte olamaz.");
        if (v.PurchasePrice < 0 || v.CurrentValue < 0)
            throw new FleetException("Alış fiyatı ve güncel değer negatif olamaz.");
    }
}