using FleetGuard.Exceptions;

namespace FleetGuard.Models;

public class Owner
{
    private string _nationalId = string.Empty;
    private string _phone = string.Empty;
    private string _email = string.Empty;

    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public DateTime BirthDate { get; set; }
    public string Address { get; set; } = string.Empty;
    public string DriverLicenseNo { get; set; } = string.Empty;
    public DateTime MemberSince { get; set; } = DateTime.Today;

    // Kapsülleme: geçersiz değerler nesnede asla saklanamaz
    public string NationalId
    {
        get => _nationalId;
        set
        {
            string v = (value ?? string.Empty).Trim();
            if (!Validators.IsValidNationalId(v))
                throw new FleetException("Geçersiz T.C. kimlik numarası.");
            _nationalId = v;
        }
    }

    public string Phone
    {
        get => _phone;
        set => _phone = Validators.NormalizePhone(value)
            ?? throw new FleetException("Geçersiz telefon numarası (örn. 0532 123 45 67).");
    }

    public string Email
    {
        get => _email;
        set
        {
            string v = (value ?? string.Empty).Trim();
            if (v.Length > 0 && !Validators.IsValidEmail(v))
                throw new FleetException("Geçersiz e-posta adresi.");
            _email = v;
        }
    }

    public string FullName => $"{FirstName} {LastName}".Trim();

    public string MaskedNationalId =>
        _nationalId.Length == 11 ? $"{_nationalId[..3]}******{_nationalId[^2..]}" : _nationalId;

    public override string ToString() => FullName;
}