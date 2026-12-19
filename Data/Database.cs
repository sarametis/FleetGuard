using System.Globalization;
using FleetGuard.Exceptions;
using Microsoft.Data.SqlClient;

namespace FleetGuard.Data;

public static class Database
{
    private const string ConnectionString =
        @"Server=localhost\SQLEXPRESS;Database=FleetGuardDB1;Trusted_Connection=True;TrustServerCertificate=True;";

    public static SqlConnection CreateConnection()
    {
        var conn = new SqlConnection(ConnectionString);
        conn.Open();
        return conn;
    }

    public static T Query<T>(Func<SqlConnection, T> work, string errorMessage)
    {
        try
        {
            using var conn = CreateConnection();
            return work(conn);
        }
        catch (SqlException ex)
        {
            throw new DatabaseException(errorMessage, ex);
        }
    }

    public static void Execute(Action<SqlConnection> work, string errorMessage)
    {
        try
        {
            using var conn = CreateConnection();
            work(conn);
        }
        catch (SqlException ex)
        {
            throw new DatabaseException(errorMessage, ex);
        }
    }

    public static SqlCommand Cmd(SqlConnection conn, string sql,
                                 params (string Name, object? Value)[] args)
    {
        var cmd = conn.CreateCommand();
        cmd.CommandText = sql;
        foreach (var (name, value) in args)
            cmd.Parameters.AddWithValue(name, value ?? DBNull.Value);
        return cmd;
    }

    public static string ToDb(DateTime d) => d.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
    public static DateTime FromDb(string s) => DateTime.ParseExact(s, "yyyy-MM-dd", CultureInfo.InvariantCulture);

    public static void Initialize()
    {
        // Tablolar SSMS'te oluşturuldu; bağlantı erişimini doğrular
        Execute(_ => { }, "Veritabanına bağlanılamadı.");
    }
}