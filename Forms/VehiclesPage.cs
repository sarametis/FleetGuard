using FleetGuard.Models;
using FleetGuard.Services;

namespace FleetGuard.Forms.Pages;

public record VehicleRow(int Id, string Plate, string Type, string Brand, string Model,
                         string Owner, int Year, int Mileage, decimal PurchasePrice,
                         decimal CurrentValue, string Status);

public class VehiclesPage : PageBase
{
    public override string Title => "Araç Envanteri";

    private readonly Button _btnAdd = Theme.MakeButton("+ Araç Ekle", Theme.Success);
    private readonly Button _btnEdit = Theme.MakeButton("Düzenle");
    private readonly Button _btnDelete = Theme.MakeButton("Sil", Theme.Danger);
    private readonly Button _btnHistory = Theme.MakeButton("Durum Geçmişi", Theme.Neutral);
    private readonly TextBox _txtSearch = new() { Width = 220 };
    private readonly ComboBox _cmbFilter = new() { Width = 130, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly ComboBox _cmbNewStatus = new() { Width = 130, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly Button _btnStatus = Theme.MakeButton("Durumu Uygula", Theme.Warning);
    private readonly NumericUpDown _numMileage = new() { Width = 120, Maximum = 5_000_000 };
    private readonly Button _btnMileage = Theme.MakeButton("Kilometreyi Güncelle", Theme.Neutral);
    private readonly Label _lblTotal = new()
    {
        AutoSize = true,
        Font = Theme.BoldFont,
        Margin = new Padding(20, 9, 0, 0)
    };
    private readonly DataGridView _grid = new();

    public VehiclesPage(FleetService service) : base(service)
    {
        Theme.StyleGrid(_grid);
        _grid.Dock = DockStyle.Fill;

        // 0 = tümü; 1-3 sırasıyla VehicleStatus değerlerine karşılık gelir
        _cmbFilter.Items.AddRange(new object[] { "Tümü", "Aktif", "Serviste", "Hurda" });
        _cmbFilter.SelectedIndex = 0;

        _cmbNewStatus.DisplayMember = "Text";
        _cmbNewStatus.ValueMember = "Value";
        _cmbNewStatus.DataSource = Enum.GetValues<VehicleStatus>()
            .Select(s => new { Text = Tr.Status(s), Value = s }).ToList();

        var top = Bar(DockStyle.Top);
        top.Controls.AddRange(new Control[]
        {
            _btnAdd, _btnEdit, _btnDelete, _btnHistory,
            Lbl("Ara (plaka, marka, sahip):"), _txtSearch, Lbl("Durum:"), _cmbFilter
        });

        var bottom = Bar(DockStyle.Bottom);
        bottom.Controls.AddRange(new Control[]
        {
            Lbl("Seçili araç için  ·  Yeni durum:"), _cmbNewStatus, _btnStatus,
            Lbl("Yeni kilometre:"), _numMileage, _btnMileage, _lblTotal
        });

        Controls.Add(_grid);
        Controls.Add(bottom);
        Controls.Add(top);

        _btnAdd.Click += (_, _) => Run(AddVehicle);
        _btnEdit.Click += (_, _) => Run(EditVehicle);
        _btnDelete.Click += (_, _) => Run(DeleteVehicle);
        _btnHistory.Click += (_, _) => Run(ShowHistory);
        _btnStatus.Click += (_, _) => Run(ApplyStatus);
        _btnMileage.Click += (_, _) => Run(ApplyMileage);
        _txtSearch.TextChanged += (_, _) => Run(LoadVehicles);
        _cmbFilter.SelectedIndexChanged += (_, _) => Run(LoadVehicles);
        _grid.SelectionChanged += (_, _) => SyncMileageBox();
        _grid.CellFormatting += Grid_CellFormatting;
    }

    public override void RefreshData() => Run(LoadVehicles);

    private Vehicle? SelectedVehicle =>
        _grid.CurrentRow?.DataBoundItem is VehicleRow row ? Service.GetVehicle(row.Id) : null;

    private void LoadVehicles()
    {
        var owners = Service.GetOwners().ToDictionary(o => o.Id, o => o.FullName);
        string q = _txtSearch.Text.Trim().ToUpperInvariant();
        VehicleStatus? status = _cmbFilter.SelectedIndex > 0 ? (VehicleStatus)_cmbFilter.SelectedIndex : null;

        string OwnerName(Vehicle v) =>
            v.OwnerId.HasValue && owners.TryGetValue(v.OwnerId.Value, out var name) ? name : "-";

        var rows = Service.GetVehicles()
            .Where(v => q == "" || v.Plate.Contains(q) || v.Brand.ToUpperInvariant().Contains(q)
                        || v.Model.ToUpperInvariant().Contains(q) || OwnerName(v).ToUpperInvariant().Contains(q))
            .Where(v => status == null || v.Status == status)
            .Select(v => new VehicleRow(v.Id, v.Plate, Tr.VehicleType(v.VehicleType), v.Brand, v.Model,
                                        OwnerName(v), v.Year, v.Mileage, v.PurchasePrice,
                                        v.CurrentValue, Tr.Status(v.Status)))
            .ToList();

        _grid.DataSource = rows;

        HideId(_grid);
        SetHeaders(_grid, ("Plate", "Plaka"), ("Type", "Tip"), ("Brand", "Marka"), ("Model", "Model"),
                          ("Owner", "Sahip"), ("Year", "Yıl"), ("Mileage", "Kilometre"),
                          ("PurchasePrice", "Alış Fiyatı (₺)"), ("CurrentValue", "Güncel Değer (₺)"),
                          ("Status", "Durum"));

        foreach (var column in new[] { "PurchasePrice", "CurrentValue" })
            if (_grid.Columns[column] != null) _grid.Columns[column]!.DefaultCellStyle.Format = "N2";

        _lblTotal.Text = $"Toplam filo değeri: {rows.Sum(r => r.CurrentValue):N2} ₺  ({rows.Count} araç)";
    }

    private void Grid_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || _grid.Rows[e.RowIndex].DataBoundItem is not VehicleRow row) return;

        Color color = Color.Empty;
        if (row.Status == Tr.Status(VehicleStatus.InService)) color = Color.FromArgb(254, 243, 199);
        else if (row.Status == Tr.Status(VehicleStatus.Scrapped)) color = Color.FromArgb(229, 231, 235);
        _grid.Rows[e.RowIndex].DefaultCellStyle.BackColor = color;
    }

    private void SyncMileageBox()
    {
        if (_grid.CurrentRow?.DataBoundItem is VehicleRow row)
            _numMileage.Value = Math.Min(row.Mileage, (int)_numMileage.Maximum);
    }

    private void AddVehicle()
    {
        using var form = new VehicleForm(Service);
        if (form.ShowDialog() != DialogResult.OK) return;
        LoadVehicles();
        Changed();
    }

    private void EditVehicle()
    {
        var v = SelectedVehicle;
        if (v == null) { Info("Lütfen önce bir araç seçin."); return; }
        using var form = new VehicleForm(Service, v);
        if (form.ShowDialog() != DialogResult.OK) return;
        LoadVehicles();
        Changed();
    }

    private void DeleteVehicle()
    {
        var v = SelectedVehicle;
        if (v == null) { Info("Lütfen önce bir araç seçin."); return; }
        if (!Confirm($"{v.Plate} plakalı aracı ve TÜM kayıtlarını silmek istiyor musunuz?")) return;
        Service.DeleteVehicle(v.Id);
        LoadVehicles();
        Changed();
    }

    private void ShowHistory()
    {
        var v = SelectedVehicle;
        if (v == null) { Info("Lütfen önce bir araç seçin."); return; }
        using var form = new HistoryForm(Service, v);
        form.ShowDialog(this);
    }

    private void ApplyStatus()
    {
        var v = SelectedVehicle;
        if (v == null) { Info("Lütfen önce bir araç seçin."); return; }
        Service.ChangeStatus(v.Id, (VehicleStatus)_cmbNewStatus.SelectedValue!);
        LoadVehicles();
        Changed();
    }

    private void ApplyMileage()
    {
        var v = SelectedVehicle;
        if (v == null) { Info("Lütfen önce bir araç seçin."); return; }
        Service.UpdateMileage(v.Id, (int)_numMileage.Value);
        LoadVehicles();
        Changed();
    }
}