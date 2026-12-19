using FleetGuard.Exceptions;
using FleetGuard.Models;
using Microsoft.Data.SqlClient;

namespace FleetGuard.Data;

public class OwnerRepository : IRepository<Owner>
{
    private const string Cols =
        "Id, FirstName, LastName, NationalId, BirthDate, Phone, Email, Address, DriverLicenseNo, MemberSince";

    public List<Owner> GetAll() => Database.Query(conn =>
    {
        var list = new List<Owner>();
        using var cmd = Database.Cmd(conn, $"SELECT {Cols} FROM Owners ORDER BY LastName, FirstName");
        using var r = cmd.ExecuteReader();
        while (r.Read()) list.Add(Map(r));
        return list;
    }, "Üyeler yüklenemedi.");

    public Owner? GetById(int id) => Database.Query(conn =>
    {
        using var cmd = Database.Cmd(conn, $"SELECT {Cols} FROM Owners WHERE Id = @id", ("@id", id));
        using var r = cmd.ExecuteReader();
        return r.Read() ? Map(r) : null;
    }, "Üye yüklenemedi.");

    public void Add(Owner o)
    {
        try
        {
            o.Id = Database.Query(conn =>
            {
                using var cmd = Database.Cmd(conn,
                    @"INSERT INTO Owners (FirstName, LastName, NationalId, BirthDate, Phone, Email, Address, DriverLicenseNo, MemberSince)
                      VALUES (@first, @last, @tc, @birth, @phone, @email, @address, @license, @since);
                      SELECT CAST(SCOPE_IDENTITY() AS INT);", Args(o));
                return Convert.ToInt32(cmd.ExecuteScalar());
            }, "Üye kaydedilemedi.");
        }
        catch (DatabaseException ex) when (IsDuplicate(ex))
        {
            throw new DuplicateOwnerException(o.MaskedNationalId);
        }
    }

    public void Update(Owner o)
    {
        var args = Args(o, includeId: true);
        try
        {
            Database.Execute(conn =>
            {
                using var cmd = Database.Cmd(conn,
                    @"UPDATE Owners SET FirstName=@first, LastName=@last, NationalId=@tc, BirthDate=@birth,
                             Phone=@phone, Email=@email, Address=@address, DriverLicenseNo=@license, MemberSince=@since
                      WHERE Id=@id", args);
                cmd.ExecuteNonQuery();
            }, "Üye güncellenemedi.");
        }
        catch (DatabaseException ex) when (IsDuplicate(ex))
        {
            throw new DuplicateOwnerException(o.MaskedNationalId);
        }
    }

    public void Delete(int id) => Database.Execute(conn =>
    {
        using var cmd = Database.Cmd(conn, "DELETE FROM Owners WHERE Id = @id", ("@id", id));
        cmd.ExecuteNonQuery();
    }, "Üye silinemedi.");

    // SQL Server hata kodları 2627 ve 2601 = unique / primary key kısıt ihlali (ör. benzersiz T.C./kimlik)
    private static bool IsDuplicate(DatabaseException ex) =>
        ex.InnerException is SqlException { Number: 2627 or 2601 };

    private static (string, object?)[] Args(Owner o, bool includeId = false)
    {
        var list = new List<(string, object?)>
        {
            ("@first", o.FirstName),
            ("@last", o.LastName),
            ("@tc", o.NationalId),
            ("@birth", o.BirthDate.Date),
            ("@phone", o.Phone),
            ("@email", o.Email),
            ("@address", o.Address),
            ("@license", o.DriverLicenseNo),
            ("@since", o.MemberSince.Date)
        };
        if (includeId) list.Add(("@id", o.Id));
        return list.ToArray();
    }

    private static Owner Map(SqlDataReader r) => new()
    {
        Id = r.GetInt32(0),
        FirstName = r.GetString(1),
        LastName = r.GetString(2),
        NationalId = r.GetString(3),
        BirthDate = r.GetDateTime(4),
        Phone = r.GetString(5),
        Email = r.GetString(6),
        Address = r.GetString(7),
        DriverLicenseNo = r.GetString(8),
        MemberSince = r.GetDateTime(9)
    };
}