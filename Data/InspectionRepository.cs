using FleetGuard.Models;
using Microsoft.Data.SqlClient;

namespace FleetGuard.Data;

public class InspectionRepository : IRepository<InspectionRecord>
{
    private const string Cols = "Id, VehicleId, Date, NextDueDate, Passed, Notes";

    public List<InspectionRecord> GetAll() =>
        Load($"SELECT {Cols} FROM InspectionRecords ORDER BY Date DESC");

    public List<InspectionRecord> GetByVehicle(int vehicleId) =>
        Load($"SELECT {Cols} FROM InspectionRecords WHERE VehicleId = @vid ORDER BY Date DESC, Id DESC",
             ("@vid", vehicleId));

    public InspectionRecord? GetLastForVehicle(int vehicleId) =>
        GetByVehicle(vehicleId).FirstOrDefault();

    public void Add(InspectionRecord i) => i.Id = Database.Query(conn =>
    {
        using var cmd = Database.Cmd(conn,
            @"INSERT INTO InspectionRecords (VehicleId, Date, NextDueDate, Passed, Notes)
              VALUES (@vid, @date, @next, @passed, @notes);
              SELECT CAST(SCOPE_IDENTITY() AS INT);",
            ("@vid", i.VehicleId), ("@date", i.Date.Date), ("@next", i.NextDueDate.Date),
            ("@passed", i.Passed), ("@notes", i.Notes));
        return Convert.ToInt32(cmd.ExecuteScalar());
    }, "Muayene kaydı kaydedilemedi.");

    public void Delete(int id) => Database.Execute(conn =>
    {
        using var cmd = Database.Cmd(conn, "DELETE FROM InspectionRecords WHERE Id = @id", ("@id", id));
        cmd.ExecuteNonQuery();
    }, "Muayene kaydı silinemedi.");

    private static List<InspectionRecord> Load(string sql, params (string, object?)[] args) =>
        Database.Query(conn =>
        {
            var list = new List<InspectionRecord>();
            using var cmd = Database.Cmd(conn, sql, args);
            using var r = cmd.ExecuteReader();
            while (r.Read()) list.Add(Map(r));
            return list;
        }, "Muayene kayıtları yüklenemedi.");

    private static InspectionRecord Map(SqlDataReader r) => new()
    {
        Id = r.GetInt32(0),
        VehicleId = r.GetInt32(1),
        Date = r.GetDateTime(2),
        NextDueDate = r.GetDateTime(3),
        Passed = r.GetBoolean(4),
        Notes = r.GetString(5)
    };
}