using FleetGuard.Models;
using FleetGuard.Services;

namespace FleetGuard.Forms.Pages;

public class MaintenancePage : RecordPageBase
{
    public override string Title => "Bakım Kayıtları";

    private readonly DateTimePicker _dtp = new() { Format = DateTimePickerFormat.Short, Width = 110 };
    private readonly NumericUpDown _numKm = new() { Width = 110, Maximum = 5_000_000 };
    private readonly NumericUpDown _numCost = new() { Width = 110, Maximum = 10_000_000, DecimalPlaces = 2 };
    private readonly TextBox _txtDesc = new() { Width = 260 };
    private readonly Button _btnAdd = Theme.MakeButton("+ Bakım Ekle", Theme.Success);

    public MaintenancePage(FleetService service) : base(service)
    {
        InputBar.Controls.AddRange(new Control[]
        {
            Lbl("Tarih:"), _dtp, Lbl("Bakım km:"), _numKm, Lbl("Tutar (₺):"), _numCost,
            Lbl("Açıklama:"), _txtDesc, _btnAdd
        });
        _btnAdd.Click += (_, _) => Run(Add);
    }

    protected override void LoadRecords()
    {
        if (SelectedVehicle is not Vehicle v) { Grid.DataSource = null; return; }

        Grid.DataSource = Service.GetMaintenance(v.Id)
            .Select(m => new
            {
                m.Id,
                Date = m.Date.ToString("dd.MM.yyyy"),
                Mileage = m.MileageAtService,
                m.Description,
                Cost = m.Cost.ToString("N2")
            }).ToList();

        HideId(Grid);
        SetHeaders(Grid, ("Date", "Tarih"), ("Mileage", "Kilometre"),
                         ("Description", "Açıklama"), ("Cost", "Tutar (₺)"));
        _numKm.Value = Math.Min(v.Mileage, (int)_numKm.Maximum);
    }

    protected override void DeleteRecord(int id) => Service.DeleteMaintenance(id);

    private void Add()
    {
        if (SelectedVehicle is not Vehicle v) { Info("Lütfen önce bir araç seçin."); return; }

        Service.AddMaintenance(new MaintenanceRecord
        {
            VehicleId = v.Id,
            Date = _dtp.Value.Date,
            MileageAtService = (int)_numKm.Value,
            Description = _txtDesc.Text.Trim(),
            Cost = _numCost.Value
        });
        _txtDesc.Clear();
        _numCost.Value = 0;
        RefreshData();      // the vehicle's mileage may have changed
        Changed();
    }
}