using FleetGuard.Exceptions;

namespace FleetGuard.Models;

public abstract class Vehicle
{
    private int _mileage;
    private string _plate = string.Empty;

    public int Id { get; set; }
    public int? OwnerId { get; set; }

    public string Plate
    {
        get => _plate;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new FleetException("Plaka boş olamaz.");
            _plate = value.Trim().ToUpperInvariant();
        }
    }

    public string Brand { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public int Year { get; set; }
    public DateTime PurchaseDate { get; set; }
    public decimal PurchasePrice { get; set; }   // alış fiyatı
    public decimal CurrentValue { get; set; }    // güncel değer

    public int Mileage
    {
        get => _mileage;
        set
        {
            if (value < 0)
                throw new InvalidMileageException("Kilometre negatif olamaz.");
            _mileage = value;
        }
    }

    // Sadece ChangeStatus() ile değişir => kapsülleme
    public VehicleStatus Status { get; private set; } = VehicleStatus.Active;

    // Her araç tipi kendi değerlerini tanımlar => çok biçimlilik (polimorfizm)
    public abstract string VehicleType { get; }
    public abstract int ServiceIntervalKm { get; }
    public abstract int ServiceIntervalMonths { get; }
    public virtual int InspectionIntervalMonths => 24;

    // Veritabanından yüklerken repository tarafından kullanılır
    public void LoadStatus(VehicleStatus status) => Status = status;

    public void UpdateMileage(int newMileage)
    {
        if (newMileage < Mileage)
            throw new InvalidMileageException(
                $"Yeni kilometre ({newMileage:N0}) mevcut kilometreden ({Mileage:N0}) düşük olamaz.");
        Mileage = newMileage;
    }

    public void ChangeStatus(VehicleStatus newStatus)
    {
        if (Status == VehicleStatus.Scrapped)
            throw new InvalidStatusChangeException("Hurdaya ayrılmış aracın durumu değiştirilemez.");
        if (Status == newStatus)
            throw new InvalidStatusChangeException($"Araç zaten {Tr.Status(newStatus)} durumunda.");
        Status = newStatus;
    }

    public override string ToString() => $"{Plate} - {Brand} {Model} ({VehicleType})";
}