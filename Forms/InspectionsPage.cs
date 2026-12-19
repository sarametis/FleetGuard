using FleetGuard.Models;
using FleetGuard.Services;

namespace FleetGuard.Forms.Pages;

public record InspectionRow(int Id, string Date, string NextDue, string Result, string Notes);

public class InspectionsPage : RecordPageBase
{
    public override string Title => "Muayene Kayıtları";

    private readonly DateTimePicker _dtp = new() { Format = DateTimePickerFormat.Short, Width = 110 };
    private readonly CheckBox _chkPassed = new()
    {
        Text = "Geçti",
        Checked = true,
        AutoSize = true,
        Margin = new Padding(12, 8, 3, 0)
    };
    private readonly TextBox _txtNotes = new() { Width = 300 };
    private readonly Button _btnAdd = Theme.MakeButton("+ Muayene Ekle", Theme.Success);

    public InspectionsPage(FleetService service) : base(service)
    {
        InputBar.Controls.AddRange(new Control[]
        {
            Lbl("Tarih:"), _dtp, _chkPassed, Lbl("Notlar:"), _txtNotes, _btnAdd
        });
        _btnAdd.Click += (_, _) => Run(Add);

        // Failed inspections are highlighted
        Grid.CellFormatting += (_, e) =>
        {
            if (e.RowIndex < 0 || Grid.Rows[e.RowIndex].DataBoundItem is not InspectionRow row) return;
            Grid.Rows[e.RowIndex].DefaultCellStyle.BackColor =
                row.Result == "Kaldı" ? Color.FromArgb(254, 226, 226) : Color.Empty;
        };
    }

    protected override void LoadRecords()
    {
        if (SelectedVehicle is not Vehicle v) { Grid.DataSource = null; return; }

        Grid.DataSource = Service.GetInspections(v.Id)
            .Select(i => new InspectionRow(i.Id, i.Date.ToString("dd.MM.yyyy"),
                                           i.NextDueDate.ToString("dd.MM.yyyy"),
                                           i.Passed ? "Geçti" : "Kaldı", i.Notes))
            .ToList();

        HideId(Grid);
        SetHeaders(Grid, ("Date", "Tarih"), ("NextDue", "Sonraki Muayene"),
                         ("Result", "Sonuç"), ("Notes", "Notlar"));
    }

    protected override void DeleteRecord(int id) => Service.DeleteInspection(id);

    private void Add()
    {
        if (SelectedVehicle is not Vehicle v) { Info("Lütfen önce bir araç seçin."); return; }
        Service.AddInspection(v.Id, _dtp.Value.Date, _chkPassed.Checked, _txtNotes.Text.Trim());
        _txtNotes.Clear();
        LoadRecords();
        Changed();
    }
}