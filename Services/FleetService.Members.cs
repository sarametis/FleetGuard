using FleetGuard.Data;
using FleetGuard.Exceptions;
using FleetGuard.Models;

namespace FleetGuard.Services;

public partial class FleetService
{
    private readonly OwnerRepository _owners = new();

    public List<Owner> GetOwners() => _owners.GetAll();
    public Owner? GetOwner(int id) => _owners.GetById(id);

    public void AddOwner(Owner o)
    {
        ValidateOwner(o);
        _owners.Add(o);
    }

    public void UpdateOwner(Owner o)
    {
        ValidateOwner(o);
        _owners.Update(o);
    }

    public void DeleteOwner(int id)
    {
        int count = _vehicles.GetAll().Count(v => v.OwnerId == id);
        if (count > 0)
            throw new FleetException($"Bu üyeye kayıtlı {count} araç var. Önce araçların sahibini değiştirin.");
        _owners.Delete(id);
    }

    public DashboardStats GetDashboardStats()
    {
        var vehicles = _vehicles.GetAll();
        int year = DateTime.Today.Year;
        return new DashboardStats(
            vehicles.Count,
            vehicles.Count(v => v.Status == VehicleStatus.Active),
            vehicles.Count(v => v.Status == VehicleStatus.InService),
            vehicles.Count(v => v.Status == VehicleStatus.Scrapped),
            _owners.GetAll().Count,
            _maintenance.GetAll().Where(m => m.Date.Year == year).Sum(m => m.Cost),
            _damages.GetAll().Where(d => !d.IsRepaired).Sum(d => d.RepairCost),
            vehicles.Where(v => v.Status != VehicleStatus.Scrapped).Sum(v => v.CurrentValue));
    }

    // ---------- Raporlar ----------
    public List<VehicleCostRow> GetCostReport()
    {
        var owners = _owners.GetAll().ToDictionary(o => o.Id, o => o.FullName);
        var maintenance = _maintenance.GetAll().ToLookup(m => m.VehicleId);
        var damages = _damages.GetAll().ToLookup(d => d.VehicleId);

        return _vehicles.GetAll().Select(v => new VehicleCostRow(
            v.Plate,
            $"{v.Brand} {v.Model}",
            v.OwnerId.HasValue && owners.TryGetValue(v.OwnerId.Value, out var name) ? name : "-",
            v.PurchasePrice, v.CurrentValue,
            maintenance[v.Id].Count(), maintenance[v.Id].Sum(m => m.Cost),
            damages[v.Id].Count(), damages[v.Id].Sum(d => d.RepairCost))).ToList();
    }

    private static void ValidateOwner(Owner o)
    {
        if (string.IsNullOrWhiteSpace(o.FirstName) || string.IsNullOrWhiteSpace(o.LastName))
            throw new FleetException("Ad ve soyad zorunludur.");
        if (o.NationalId.Length == 0)
            throw new FleetException("T.C. kimlik numarası zorunludur.");
        if (o.Phone.Length == 0)
            throw new FleetException("Telefon numarası zorunludur.");
        if (o.BirthDate > DateTime.Today.AddYears(-18))
            throw new FleetException("Üye en az 18 yaşında olmalıdır.");
    }
}