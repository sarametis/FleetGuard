using FleetGuard.Exceptions;
using FleetGuard.Models;
using Microsoft.Data.SqlClient;

namespace FleetGuard.Data;

public class VehicleRepository : IRepository<Vehicle>
{
    private const string Cols =
        "Id, Plate, VehicleType, Brand, Model, Year, Mileage, Status, PurchaseDate, OwnerId, PurchasePrice, CurrentValue";

    public List<Vehicle> GetAll() => Database.Query(conn =>
    {
        var list = new List<Vehicle>();
        using var cmd = Database.Cmd(conn, $"SELECT {Cols} FROM Vehicles ORDER BY Plate");
        using var r = cmd.ExecuteReader();
        while (r.Read()) list.Add(Map(r));
        return list;
    }, "Araçlar yüklenemedi.");

    public Vehicle? GetById(int id) => Database.Query(conn =>
    {
        using var cmd = Database.Cmd(conn, $"SELECT {Cols} FROM Vehicles WHERE Id = @id", ("@id", id));
        using var r = cmd.ExecuteReader();
        return r.Read() ? Map(r) : null;
    }, "Araç yüklenemedi.");

    public void Add(Vehicle v)
    {
        try
        {
            v.Id = Database.Query(conn =>
            {
                using var cmd = Database.Cmd(conn,
                    @"INSERT INTO Vehicles (Plate, VehicleType, Brand, Model, Year, Mileage, Status, PurchaseDate, OwnerId, PurchasePrice, CurrentValue)
                      VALUES (@plate, @type, @brand, @model, @year, @mileage, @status, @purchase, @owner, @price, @value);
                      SELECT CAST(SCOPE_IDENTITY() AS INT);", Args(v));
                return Convert.ToInt32(cmd.ExecuteScalar());
            }, "Araç kaydedilemedi.");
        }
        catch (DatabaseException ex) when (IsDuplicate(ex))
        {
            throw new DuplicatePlateException(v.Plate);
        }
    }

    public void Update(Vehicle v)
    {
        var args = Args(v, includeId: true);
        try
        {
            Database.Execute(conn =>
            {
                using var cmd = Database.Cmd(conn,
                    @"UPDATE Vehicles SET Plate=@plate, VehicleType=@type, Brand=@brand, Model=@model,
                             Year=@year, Mileage=@mileage, Status=@status, PurchaseDate=@purchase, OwnerId=@owner,
                             PurchasePrice=@price, CurrentValue=@value
                      WHERE Id=@id", args);
                cmd.ExecuteNonQuery();
            }, "Araç güncellenemedi.");
        }
        catch (DatabaseException ex) when (IsDuplicate(ex))
        {
            throw new DuplicatePlateException(v.Plate);
        }
    }

    public void Delete(int id) => Database.Execute(conn =>
    {
        using var cmd = Database.Cmd(conn, "DELETE FROM Vehicles WHERE Id = @id", ("@id", id));
        cmd.ExecuteNonQuery();
    }, "Araç silinemedi.");

    // SQL Server hata kodları 2627 ve 2601 = unique / primary key kısıt ihlali (benzersiz plaka)
    private static bool IsDuplicate(DatabaseException ex) =>
        ex.InnerException is SqlException { Number: 2627 or 2601 };

    private static (string, object?)[] Args(Vehicle v, bool includeId = false)
    {
        var list = new List<(string, object?)>
        {
            ("@plate", v.Plate),
            ("@type", v.VehicleType),
            ("@brand", v.Brand),
            ("@model", v.Model),
            ("@year", v.Year),
            ("@mileage", v.Mileage),
            ("@status", (int)v.Status),
            ("@purchase", v.PurchaseDate.Date),
            ("@owner", v.OwnerId),
            ("@price", v.PurchasePrice),
            ("@value", v.CurrentValue)
        };
        if (includeId) list.Add(("@id", v.Id));
        return list.ToArray();
    }

    private static Vehicle Map(SqlDataReader r)
    {
        Vehicle v = VehicleFactory.Create(r.GetString(2));
        v.Id = r.GetInt32(0);
        v.Plate = r.GetString(1);
        v.Brand = r.GetString(3);
        v.Model = r.GetString(4);
        v.Year = r.GetInt32(5);
        v.Mileage = r.GetInt32(6);
        v.LoadStatus((VehicleStatus)r.GetInt32(7));
        v.PurchaseDate = r.GetDateTime(8);
        v.OwnerId = r.IsDBNull(9) ? null : r.GetInt32(9);
        v.PurchasePrice = r.GetDecimal(10);
        v.CurrentValue = r.GetDecimal(11);
        return v;
    }
}