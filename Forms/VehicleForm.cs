using FleetGuard.Exceptions;
using FleetGuard.Models;
using FleetGuard.Services;

namespace FleetGuard.Forms;

public partial class VehicleForm : Form
{
    private record OwnerChoice(int? Id, string Text);

    private readonly FleetService _service;
    private readonly Vehicle? _editing;

    private readonly ComboBox cmbType = new() { DropDownStyle = ComboBoxStyle.DropDownList, Dock = DockStyle.Fill };
    private readonly TextBox txtPlate = new() { Dock = DockStyle.Fill };
    private readonly TextBox txtBrand = new() { Dock = DockStyle.Fill };
    private readonly TextBox txtModel = new() { Dock = DockStyle.Fill };
    private readonly NumericUpDown numYear = new() { Dock = DockStyle.Fill };
    private readonly NumericUpDown numMileage = new() { Dock = DockStyle.Fill };
    private readonly DateTimePicker dtpPurchase = new() { Format = DateTimePickerFormat.Short, Dock = DockStyle.Fill };
    private readonly NumericUpDown numPrice = new() { Dock = DockStyle.Fill, DecimalPlaces = 2, ThousandsSeparator = true, Maximum = 100_000_000 };
    private readonly NumericUpDown numValue = new() { Dock = DockStyle.Fill, DecimalPlaces = 2, ThousandsSeparator = true, Maximum = 100_000_000 };
    private readonly ComboBox cmbOwner = new() { DropDownStyle = ComboBoxStyle.DropDownList, Dock = DockStyle.Fill };
    private readonly Button btnSave = Theme.MakeButton("Kaydet", Theme.Success);
    private readonly Button btnCancel = Theme.MakeButton("İptal", Theme.Neutral);

    public VehicleForm(FleetService service, Vehicle? editing = null)
    {
        InitializeComponent();
        _service = service;
        _editing = editing;
        Font = Theme.BaseFont;

        BuildLayout();

        cmbType.DisplayMember = "Text";
        cmbType.ValueMember = "Value";
        cmbType.DataSource = VehicleFactory.AvailableTypes
            .Select(t => new { Text = Tr.VehicleType(t), Value = t }).ToList();

        var choices = new List<OwnerChoice> { new(null, "— Sahipsiz —") };
        choices.AddRange(service.GetOwners().Select(o => new OwnerChoice(o.Id, $"{o.FullName} ({o.MaskedNationalId})")));
        cmbOwner.DisplayMember = "Text";
        cmbOwner.DataSource = choices;

        numYear.Minimum = 1950;
        numYear.Maximum = DateTime.Today.Year + 1;
        numYear.Value = DateTime.Today.Year;
        numMileage.Maximum = 5_000_000;
        dtpPurchase.MaxDate = DateTime.Today;

        if (editing != null)
        {
            cmbType.SelectedValue = editing.VehicleType;
            cmbType.Enabled = false;                      // mevcut aracın tipi değiştirilemez
            txtPlate.Text = editing.Plate;
            txtBrand.Text = editing.Brand;
            txtModel.Text = editing.Model;
            numYear.Value = Math.Clamp(editing.Year, (int)numYear.Minimum, (int)numYear.Maximum);
            numMileage.Value = Math.Min(editing.Mileage, (int)numMileage.Maximum);
            dtpPurchase.Value = editing.PurchaseDate;
            numPrice.Value = Math.Min(editing.PurchasePrice, numPrice.Maximum);
            numValue.Value = Math.Min(editing.CurrentValue, numValue.Maximum);
            int index = choices.FindIndex(c => c.Id == editing.OwnerId);
            cmbOwner.SelectedIndex = index < 0 ? 0 : index;
        }

        btnSave.Click += BtnSave_Click;
        btnCancel.DialogResult = DialogResult.Cancel;
    }

    private void BuildLayout()
    {
        Text = _editing == null ? "Araç Ekle" : "Aracı Düzenle";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(430, 470);

        var table = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, Padding = new Padding(14) };
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130));
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        AddRow(table, "Tip:", cmbType);
        AddRow(table, "Plaka:", txtPlate);
        AddRow(table, "Marka:", txtBrand);
        AddRow(table, "Model:", txtModel);
        AddRow(table, "Yıl:", numYear);
        AddRow(table, "Kilometre:", numMileage);
        AddRow(table, "Satın alma tarihi:", dtpPurchase);
        AddRow(table, "Alış fiyatı (₺):", numPrice);
        AddRow(table, "Güncel değer (₺):", numValue);
        AddRow(table, "Sahip (üye):", cmbOwner);

        var buttons = new FlowLayoutPanel
        {
            FlowDirection = FlowDirection.RightToLeft,
            Dock = DockStyle.Fill,
            AutoSize = true
        };
        buttons.Controls.Add(btnCancel);
        buttons.Controls.Add(btnSave);
        table.Controls.Add(new Label());
        table.Controls.Add(buttons);

        Controls.Add(table);
        AcceptButton = btnSave;
        CancelButton = btnCancel;
    }

    private static void AddRow(TableLayoutPanel table, string label, Control control)
    {
        table.Controls.Add(new Label
        {
            Text = label,
            AutoSize = true,
            Anchor = AnchorStyles.Left,
            Margin = new Padding(3, 8, 3, 3)
        });
        table.Controls.Add(control);
    }

    private void BtnSave_Click(object? sender, EventArgs e)
    {
        try
        {
            Vehicle v = _editing ?? VehicleFactory.Create(cmbType.SelectedValue!.ToString()!);
            v.Plate = txtPlate.Text;
            v.Brand = txtBrand.Text.Trim();
            v.Model = txtModel.Text.Trim();
            v.Year = (int)numYear.Value;
            v.PurchaseDate = dtpPurchase.Value.Date;
            v.PurchasePrice = numPrice.Value;
            v.CurrentValue = numValue.Value;
            v.OwnerId = (cmbOwner.SelectedItem as OwnerChoice)?.Id;

            int km = (int)numMileage.Value;
            if (_editing == null) v.Mileage = km;
            else v.UpdateMileage(km);                        // düzenlerken kilometre düşürülemez

            if (_editing == null) _service.AddVehicle(v);
            else _service.UpdateVehicle(v);

            DialogResult = DialogResult.OK;
        }
        catch (FleetException ex)
        {
            MessageBox.Show(ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void VehicleForm_Load(object sender, EventArgs e)
    {

    }
}