namespace FleetGuard.Models;

// Display texts for the UI. The database keeps the English values.
public static class Tr
{
    public static string Status(VehicleStatus s) => s switch
    {
        VehicleStatus.Active => "Aktif",
        VehicleStatus.InService => "Serviste",
        VehicleStatus.Scrapped => "Hurda",
        _ => s.ToString()
    };

    public static string Severity(DamageSeverity s) => s switch
    {
        DamageSeverity.Minor => "Hafif",
        DamageSeverity.Moderate => "Orta",
        DamageSeverity.Severe => "Ağır",
        _ => s.ToString()
    };

    public static string VehicleType(string type) => type switch
    {
        "Car" => "Otomobil",
        "Truck" => "Kamyon",
        "Motorcycle" => "Motosiklet",
        _ => type
    };
}