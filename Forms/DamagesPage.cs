using FleetGuard.Models;
using FleetGuard.Services;

namespace FleetGuard.Forms.Pages;

public record DamageRow(int Id, string Date, string Description,
                        string Severity, string RepairCost, string Repaired);

public class DamagesPage : RecordPageBase
{
    public override string Title => "Hasar Kayıtları";

    private readonly DateTimePicker _dtp = new() { Format = DateTimePickerFormat.Short, Width = 110 };
    private readonly ComboBox _cmbSeverity = new() { Width = 110, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly NumericUpDown _numCost = new() { Width = 110, Maximum = 10_000_000, DecimalPlaces = 2 };
    private readonly TextBox _txtDesc = new() { Width = 260 };
    private readonly Button _btnAdd = Theme.MakeButton("+ Hasar Ekle", Theme.Success);
    private readonly Button _btnRepaired = Theme.MakeButton("Onarıldı İşaretle", Theme.Neutral);

    public DamagesPage(FleetService service) : base(service)
    {
        _cmbSeverity.DisplayMember = "Text";
        _cmbSeverity.ValueMember = "Value";
        _cmbSeverity.DataSource = Enum.GetValues<DamageSeverity>()
            .Select(s => new { Text = Tr.Severity(s), Value = s }).ToList();

        InputBar.Controls.AddRange(new Control[]
        {
            Lbl("Tarih:"), _dtp, Lbl("Önem:"), _cmbSeverity, Lbl("Onarım maliyeti (₺):"), _numCost,
            Lbl("Açıklama:"), _txtDesc, _btnAdd, _btnRepaired
        });

        _btnAdd.Click += (_, _) => Run(Add);
        _btnRepaired.Click += (_, _) => Run(MarkRepaired);

        // Unrepaired damages are highlighted
        Grid.CellFormatting += (_, e) =>
        {
            if (e.RowIndex < 0 || Grid.Rows[e.RowIndex].DataBoundItem is not DamageRow row) return;
            Grid.Rows[e.RowIndex].DefaultCellStyle.BackColor =
                row.Repaired == "Hayır" ? Color.FromArgb(254, 226, 226) : Color.Empty;
        };
    }

    protected override void LoadRecords()
    {
        if (SelectedVehicle is not Vehicle v) { Grid.DataSource = null; return; }

        Grid.DataSource = Service.GetDamages(v.Id)
            .Select(d => new DamageRow(d.Id, d.Date.ToString("dd.MM.yyyy"), d.Description,
                                       Tr.Severity(d.Severity), d.RepairCost.ToString("N2"),
                                       d.IsRepaired ? "Evet" : "Hayır"))
            .ToList();

        HideId(Grid);
        SetHeaders(Grid, ("Date", "Tarih"), ("Description", "Açıklama"), ("Severity", "Önem"),
                         ("RepairCost", "Onarım Maliyeti (₺)"), ("Repaired", "Onarıldı"));
    }

    protected override void DeleteRecord(int id) => Service.DeleteDamage(id);

    private void Add()
    {
        if (SelectedVehicle is not Vehicle v) { Info("Lütfen önce bir araç seçin."); return; }
        var before = v.Status;

        Service.AddDamage(new DamageRecord
        {
            VehicleId = v.Id,
            Date = _dtp.Value.Date,
            Description = _txtDesc.Text.Trim(),
            Severity = (DamageSeverity)_cmbSeverity.SelectedValue!,
            RepairCost = _numCost.Value
        });
        _txtDesc.Clear();
        _numCost.Value = 0;

        var after = Service.GetVehicle(v.Id);
        RefreshData();
        Changed();
        if (after != null && after.Status != before)
            Info($"Ağır hasar nedeniyle {v.Plate} plakalı araç otomatik olarak '{Tr.Status(after.Status)}' durumuna alındı.");
    }

    private void MarkRepaired()
    {
        int? id = SelectedId(Grid);
        if (id == null) { Info("Lütfen önce bir hasar kaydı seçin."); return; }
        Service.MarkDamageRepaired(id.Value);
        LoadRecords();
        Changed();
    }
}