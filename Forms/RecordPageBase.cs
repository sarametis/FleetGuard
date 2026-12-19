using FleetGuard.Models;
using FleetGuard.Services;

namespace FleetGuard.Forms.Pages;

public abstract class RecordPageBase : PageBase
{
    protected readonly ComboBox CmbVehicle = new() { Width = 380, DropDownStyle = ComboBoxStyle.DropDownList };
    protected readonly DataGridView Grid = new();
    protected readonly FlowLayoutPanel InputBar = Bar(DockStyle.Bottom);

    protected RecordPageBase(FleetService service) : base(service)
    {
        Theme.StyleGrid(Grid);
        Grid.Dock = DockStyle.Fill;

        var btnDelete = Theme.MakeButton("Seçili Kaydı Sil", Theme.Danger);
        var top = Bar(DockStyle.Top);
        top.Controls.AddRange(new Control[] { Lbl("Araç:"), CmbVehicle, btnDelete });

        Controls.Add(Grid);
        Controls.Add(InputBar);
        Controls.Add(top);

        CmbVehicle.SelectedIndexChanged += (_, _) => Run(LoadRecords);
        btnDelete.Click += (_, _) => Run(DeleteSelected);
    }

    protected Vehicle? SelectedVehicle => CmbVehicle.SelectedItem as Vehicle;

    // Her kayıt sayfasının sağlaması gereken iki parça
    protected abstract void LoadRecords();
    protected abstract void DeleteRecord(int id);

    public override void RefreshData() => Run(() =>
    {
        int? previous = SelectedVehicle?.Id;
        var vehicles = Service.GetVehicles();
        CmbVehicle.DataSource = vehicles;
        int index = vehicles.FindIndex(v => v.Id == previous);
        if (index >= 0) CmbVehicle.SelectedIndex = index;
        if (vehicles.Count == 0) Grid.DataSource = null;
    });

    private void DeleteSelected()
    {
        int? id = SelectedId(Grid);
        if (id == null) { Info("Lütfen önce bir kayıt seçin."); return; }
        if (!Confirm("Seçili kayıt silinsin mi?")) return;
        DeleteRecord(id.Value);
        LoadRecords();
        Changed();
    }
}