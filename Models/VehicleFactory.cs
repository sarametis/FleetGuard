using FleetGuard.Exceptions;

namespace FleetGuard.Models;

public static class VehicleFactory
{
    public static string[] AvailableTypes => new[] { "Car", "Truck", "Motorcycle" };

    public static Vehicle Create(string type) => type switch
    {
        "Car" => new Car(),
        "Truck" => new Truck(),
        "Motorcycle" => new Motorcycle(),
        _ => throw new FleetException($"Bilinmeyen araç tipi: {type}")
    };
}