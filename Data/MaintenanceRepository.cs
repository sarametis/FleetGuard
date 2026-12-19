using FleetGuard.Models;
using Microsoft.Data.SqlClient;

namespace FleetGuard.Data;

public class MaintenanceRepository : IRepository<MaintenanceRecord>
{
    private const string Cols = "Id, VehicleId, Date, MileageAtService, Description, Cost";

    public List<MaintenanceRecord> GetAll() =>
        Load($"SELECT {Cols} FROM MaintenanceRecords ORDER BY Date DESC");

    public List<MaintenanceRecord> GetByVehicle(int vehicleId) =>
        Load($"SELECT {Cols} FROM MaintenanceRecords WHERE VehicleId = @vid ORDER BY Date DESC, Id DESC",
             ("@vid", vehicleId));

    public MaintenanceRecord? GetLastForVehicle(int vehicleId) =>
        GetByVehicle(vehicleId).FirstOrDefault();

    public void Add(MaintenanceRecord m) => m.Id = Database.Query(conn =>
    {
        using var cmd = Database.Cmd(conn,
            @"INSERT INTO MaintenanceRecords (VehicleId, Date, MileageAtService, Description, Cost)
              VALUES (@vid, @date, @km, @desc, @cost);
              SELECT CAST(SCOPE_IDENTITY() AS INT);",
            ("@vid", m.VehicleId), ("@date", m.Date.Date), ("@km", m.MileageAtService),
            ("@desc", m.Description), ("@cost", m.Cost));
        return Convert.ToInt32(cmd.ExecuteScalar());
    }, "Bakım kaydı kaydedilemedi.");

    public void Delete(int id) => Database.Execute(conn =>
    {
        using var cmd = Database.Cmd(conn, "DELETE FROM MaintenanceRecords WHERE Id = @id", ("@id", id));
        cmd.ExecuteNonQuery();
    }, "Bakım kaydı silinemedi.");

    private static List<MaintenanceRecord> Load(string sql, params (string, object?)[] args) =>
        Database.Query(conn =>
        {
            var list = new List<MaintenanceRecord>();
            using var cmd = Database.Cmd(conn, sql, args);
            using var r = cmd.ExecuteReader();
            while (r.Read()) list.Add(Map(r));
            return list;
        }, "Bakım kayıtları yüklenemedi.");

    private static MaintenanceRecord Map(SqlDataReader r) => new()
    {
        Id = r.GetInt32(0),
        VehicleId = r.GetInt32(1),
        Date = r.GetDateTime(2),
        MileageAtService = r.GetInt32(3),
        Description = r.GetString(4),
        Cost = r.GetDecimal(5)
    };
}