using FleetGuard.Models;
using Microsoft.Data.SqlClient;

namespace FleetGuard.Data;

public class DamageRepository : IRepository<DamageRecord>
{
    private const string Cols = "Id, VehicleId, Date, Description, Severity, RepairCost, IsRepaired";

    public List<DamageRecord> GetAll() =>
        Load($"SELECT {Cols} FROM DamageRecords ORDER BY Date DESC");

    public List<DamageRecord> GetByVehicle(int vehicleId) =>
        Load($"SELECT {Cols} FROM DamageRecords WHERE VehicleId = @vid ORDER BY Date DESC, Id DESC",
             ("@vid", vehicleId));

    public void Add(DamageRecord d) => d.Id = Database.Query(conn =>
    {
        using var cmd = Database.Cmd(conn,
            @"INSERT INTO DamageRecords (VehicleId, Date, Description, Severity, RepairCost, IsRepaired)
              VALUES (@vid, @date, @desc, @sev, @cost, @rep);
              SELECT CAST(SCOPE_IDENTITY() AS INT);",
            ("@vid", d.VehicleId), ("@date", d.Date.Date), ("@desc", d.Description),
            ("@sev", (int)d.Severity), ("@cost", d.RepairCost), ("@rep", d.IsRepaired));
        return Convert.ToInt32(cmd.ExecuteScalar());
    }, "Hasar kaydı kaydedilemedi.");

    public void SetRepaired(int id) => Database.Execute(conn =>
    {
        using var cmd = Database.Cmd(conn, "UPDATE DamageRecords SET IsRepaired = 1 WHERE Id = @id", ("@id", id));
        cmd.ExecuteNonQuery();
    }, "Hasar kaydı güncellenemedi.");

    public void Delete(int id) => Database.Execute(conn =>
    {
        using var cmd = Database.Cmd(conn, "DELETE FROM DamageRecords WHERE Id = @id", ("@id", id));
        cmd.ExecuteNonQuery();
    }, "Hasar kaydı silinemedi.");

    private static List<DamageRecord> Load(string sql, params (string, object?)[] args) =>
        Database.Query(conn =>
        {
            var list = new List<DamageRecord>();
            using var cmd = Database.Cmd(conn, sql, args);
            using var r = cmd.ExecuteReader();
            while (r.Read()) list.Add(Map(r));
            return list;
        }, "Hasar kayıtları yüklenemedi.");

    private static DamageRecord Map(SqlDataReader r) => new()
    {
        Id = r.GetInt32(0),
        VehicleId = r.GetInt32(1),
        Date = r.GetDateTime(2),
        Description = r.GetString(3),
        Severity = (DamageSeverity)r.GetInt32(4),
        RepairCost = r.GetDecimal(5),
        IsRepaired = r.GetBoolean(6)
    };
}