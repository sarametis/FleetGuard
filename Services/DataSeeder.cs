using FleetGuard.Models;

namespace FleetGuard.Services;

public static class DataSeeder
{
    public static void SeedIfEmpty()
    {
        var service = new FleetService();
        var owners = SeedOwners(service);

        if (service.GetVehicles().Count > 0) return;

        Vehicle Add<T>(string plate, string brand, string model, int year, int km, DateTime bought, int ownerId)
            where T : Vehicle, new()
        {
            var v = new T
            {
                Plate = plate,
                Brand = brand,
                Model = model,
                Year = year,
                Mileage = km,
                PurchaseDate = bought,
                OwnerId = ownerId
            };
            service.AddVehicle(v);
            return v;
        }

        Add<Car>("06 ABC 123", "Toyota", "Corolla", 2021, 48_000, new DateTime(2021, 3, 10), owners[0].Id);
        Add<Car>("06 FLT 007", "Renault", "Clio", 2023, 12_500, new DateTime(2023, 6, 1), owners[1].Id);
        Add<Truck>("34 TRK 450", "Ford", "Cargo", 2019, 210_000, new DateTime(2019, 9, 15), owners[2].Id);
        var moto = Add<Motorcycle>("35 MTR 77", "Honda", "PCX", 2022, 9_800, new DateTime(2022, 4, 20), owners[0].Id);

        // The motorcycle is up to date (no alerts); the other vehicles have alerts.
        service.AddMaintenance(new MaintenanceRecord
        {
            VehicleId = moto.Id,
            Date = DateTime.Today.AddMonths(-2),
            MileageAtService = 9_000,
            Description = "Yağ değişimi",
            Cost = 1500
        });
        service.AddInspection(moto.Id, DateTime.Today.AddMonths(-3), true, "Sorun yok");
    }

    private static List<Owner> SeedOwners(FleetService service)
    {
        var existing = service.GetOwners();
        if (existing.Count > 0) return existing;

        service.AddOwner(new Owner
        {
            FirstName = "Ahmet",
            LastName = "Yılmaz",
            NationalId = "10000000146",
            BirthDate = new DateTime(1985, 4, 12),
            Phone = "0532 123 45 67",
            Email = "ahmet.yilmaz@ornek.com",
            Address = "Çankaya / Ankara",
            DriverLicenseNo = "A123456",
            MemberSince = DateTime.Today.AddMonths(-8)
        });
        service.AddOwner(new Owner
        {
            FirstName = "Ayşe",
            LastName = "Demir",
            NationalId = "10000000214",
            BirthDate = new DateTime(1990, 9, 30),
            Phone = "0533 765 43 21",
            Email = "ayse.demir@ornek.com",
            Address = "Kadıköy / İstanbul",
            DriverLicenseNo = "B654321",
            MemberSince = DateTime.Today.AddMonths(-5)
        });
        service.AddOwner(new Owner
        {
            FirstName = "Mehmet",
            LastName = "Kaya",
            NationalId = "10000000382",
            BirthDate = new DateTime(1978, 1, 5),
            Phone = "0544 111 22 33",
            Email = "",
            Address = "Konak / İzmir",
            DriverLicenseNo = "C112233",
            MemberSince = DateTime.Today.AddMonths(-2)
        });

        return service.GetOwners();
    }
}