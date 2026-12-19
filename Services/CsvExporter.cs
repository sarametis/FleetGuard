using System.Text;
using FleetGuard.Exceptions;

namespace FleetGuard.Services;

// Writes CSV files that open correctly in Turkish Excel (semicolon separated, UTF-8 with BOM)
public static class CsvExporter
{
    public static void Write(string path, IEnumerable<string> headers, IEnumerable<IEnumerable<string>> rows)
    {
        var sb = new StringBuilder();
        sb.AppendLine(string.Join(';', headers.Select(Escape)));
        foreach (var row in rows)
            sb.AppendLine(string.Join(';', row.Select(Escape)));

        try
        {
            File.WriteAllText(path, sb.ToString(), new UTF8Encoding(true));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new FleetException("Dosya kaydedilemedi: " + ex.Message, ex);
        }
    }

    private static string Escape(string value) =>
        value.Contains(';') || value.Contains('"') || value.Contains('\n')
            ? $"\"{value.Replace("\"", "\"\"")}\""
            : value;
}