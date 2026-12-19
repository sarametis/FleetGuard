using FleetGuard.Models;
using Microsoft.Data.SqlClient;

namespace FleetGuard.Data;

public class StatusHistoryRepository
{
    private const string Cols = "Id, VehicleId, ChangedAt, OldStatus, NewStatus, Reason";

    public List<StatusChange> GetByVehicle(int vehicleId) => Database.Query(conn =>
    {
        var list = new List<StatusChange>();
        using var cmd = Database.Cmd(conn,
            $"SELECT {Cols} FROM StatusHistory WHERE VehicleId = @vid ORDER BY Id DESC",
            ("@vid", vehicleId));
        using var r = cmd.ExecuteReader();
        while (r.Read()) list.Add(Map(r));
        return list;
    }, "Durum geçmişi yüklenemedi.");

    public void Add(StatusChange c) => c.Id = Database.Query(conn =>
    {
        using var cmd = Database.Cmd(conn,
            @"INSERT INTO StatusHistory (VehicleId, ChangedAt, OldStatus, NewStatus, Reason)
              VALUES (@vid, @at, @old, @newStatus, @reason);
              SELECT CAST(SCOPE_IDENTITY() AS INT);",
            ("@vid", c.VehicleId),
            ("@at", c.ChangedAt),
            ("@old", (int)c.OldStatus),
            ("@newStatus", (int)c.NewStatus),
            ("@reason", c.Reason));
        return Convert.ToInt32(cmd.ExecuteScalar());
    }, "Durum değişikliği kaydedilemedi.");

    private static StatusChange Map(SqlDataReader r) => new()
    {
        Id = r.GetInt32(0),
        VehicleId = r.GetInt32(1),
        ChangedAt = r.GetDateTime(2),
        OldStatus = (VehicleStatus)r.GetInt32(3),
        NewStatus = (VehicleStatus)r.GetInt32(4),
        Reason = r.GetString(5)
    };
}