using FleetGuard.Models;
using FleetGuard.Services;

namespace FleetGuard.Forms.Pages;

public record OwnerRow(int Id, string FullName, string NationalId, string Phone, string Email,
                       string LicenseNo, int VehicleCount, string MemberSince);

public class OwnersPage : PageBase
{
    public override string Title => "Üyeler (Araç Sahipleri)";

    private readonly Button _btnAdd = Theme.MakeButton("+ Üye Ekle", Theme.Success);
    private readonly Button _btnEdit = Theme.MakeButton("Düzenle");
    private readonly Button _btnDelete = Theme.MakeButton("Sil", Theme.Danger);
    private readonly TextBox _txtSearch = new() { Width = 240 };
    private readonly DataGridView _grid = new();

    public OwnersPage(FleetService service) : base(service)
    {
        Theme.StyleGrid(_grid);
        _grid.Dock = DockStyle.Fill;

        var top = Bar(DockStyle.Top);
        top.Controls.AddRange(new Control[]
        {
            _btnAdd, _btnEdit, _btnDelete, Lbl("Ara (ad, T.C., telefon):"), _txtSearch
        });

        var note = new Label
        {
            Text = "T.C. kimlik numaraları listede maskeli gösterilir (kişisel veri).",
            Dock = DockStyle.Bottom,
            Height = 28,
            ForeColor = Theme.TextMuted,
            TextAlign = ContentAlignment.MiddleLeft
        };

        Controls.Add(_grid);
        Controls.Add(note);
        Controls.Add(top);

        _btnAdd.Click += (_, _) => Run(AddOwner);
        _btnEdit.Click += (_, _) => Run(EditOwner);
        _btnDelete.Click += (_, _) => Run(DeleteOwner);
        _txtSearch.TextChanged += (_, _) => Run(LoadOwners);
    }

    public override void RefreshData() => Run(LoadOwners);

    private void LoadOwners()
    {
        var vehicles = Service.GetVehicles();
        string q = _txtSearch.Text.Trim().ToUpperInvariant();

        _grid.DataSource = Service.GetOwners()
            .Where(o => q == "" || o.FullName.ToUpperInvariant().Contains(q)
                        || o.NationalId.Contains(q) || o.Phone.Contains(q))
            .Select(o => new OwnerRow(o.Id, o.FullName, o.MaskedNationalId, o.Phone, o.Email,
                                      o.DriverLicenseNo, vehicles.Count(v => v.OwnerId == o.Id),
                                      o.MemberSince.ToString("dd.MM.yyyy")))
            .ToList();

        HideId(_grid);
        SetHeaders(_grid, ("FullName", "Ad Soyad"), ("NationalId", "T.C. Kimlik No"), ("Phone", "Telefon"),
                          ("Email", "E-posta"), ("LicenseNo", "Ehliyet No"),
                          ("VehicleCount", "Araç Sayısı"), ("MemberSince", "Üyelik Tarihi"));
    }

    private Owner? SelectedOwner =>
        SelectedId(_grid) is int id ? Service.GetOwner(id) : null;

    private void AddOwner()
    {
        using var form = new OwnerForm(Service);
        if (form.ShowDialog() != DialogResult.OK) return;
        LoadOwners();
        Changed();
    }

    private void EditOwner()
    {
        var o = SelectedOwner;
        if (o == null) { Info("Lütfen önce bir üye seçin."); return; }
        using var form = new OwnerForm(Service, o);
        if (form.ShowDialog() != DialogResult.OK) return;
        LoadOwners();
        Changed();
    }

    private void DeleteOwner()
    {
        var o = SelectedOwner;
        if (o == null) { Info("Lütfen önce bir üye seçin."); return; }
        if (!Confirm($"{o.FullName} adlı üye silinsin mi?")) return;
        Service.DeleteOwner(o.Id);
        LoadOwners();
        Changed();
    }
}