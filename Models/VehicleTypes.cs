using System;
using System.Collections.Generic;
using System.Text;

namespace FleetGuard.Models;

public class Car : Vehicle
{
    public override string VehicleType => "Car";
    public override int ServiceIntervalKm => 10_000;
    public override int ServiceIntervalMonths => 12;
}

public class Truck : Vehicle
{
    public override string VehicleType => "Truck";
    public override int ServiceIntervalKm => 25_000;
    public override int ServiceIntervalMonths => 6;
    public override int InspectionIntervalMonths => 12;
}

public class Motorcycle : Vehicle
{
    public override string VehicleType => "Motorcycle";
    public override int ServiceIntervalKm => 6_000;
    public override int ServiceIntervalMonths => 12;
}