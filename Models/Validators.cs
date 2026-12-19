using System.Net.Mail;

namespace FleetGuard.Models;

// Reusable validation rules for member data
public static class Validators
{
    // Official Turkish national ID checksum algorithm
    public static bool IsValidNationalId(string? id)
    {
        if (id is null || id.Length != 11 || !id.All(char.IsAsciiDigit)) return false;

        int[] d = id.Select(c => c - '0').ToArray();
        if (d[0] == 0) return false;

        int odd = d[0] + d[2] + d[4] + d[6] + d[8];
        int even = d[1] + d[3] + d[5] + d[7];
        int tenth = ((odd * 7) - even) % 10;
        if (tenth < 0) tenth += 10;
        int eleventh = d.Take(10).Sum() % 10;

        return d[9] == tenth && d[10] == eleventh;
    }

    // Returns 11 digits like 05321234567, or null if the number is not a mobile number
    public static string? NormalizePhone(string? input)
    {
        string digits = new((input ?? string.Empty).Where(char.IsDigit).ToArray());
        if (digits.Length == 10) digits = "0" + digits;
        return digits.Length == 11 && digits.StartsWith("05") ? digits : null;
    }

    public static bool IsValidEmail(string email)
    {
        try
        {
            var address = new MailAddress(email);
            return address.Address == email.Trim();
        }
        catch (FormatException)
        {
            return false;
        }
    }
}