using FleetGuard.Exceptions;
using FleetGuard.Models;
using FleetGuard.Services;

namespace FleetGuard.Forms;

[System.ComponentModel.DesignerCategory("Code")]
public class OwnerForm : Form
{
    private readonly FleetService _service;
    private readonly Owner? _editing;

    private readonly TextBox _txtFirst = new() { Dock = DockStyle.Fill };
    private readonly TextBox _txtLast = new() { Dock = DockStyle.Fill };
    private readonly TextBox _txtNationalId = new() { Dock = DockStyle.Fill, MaxLength = 11 };
    private readonly DateTimePicker _dtpBirth = new() { Format = DateTimePickerFormat.Short, Dock = DockStyle.Fill };
    private readonly TextBox _txtPhone = new() { Dock = DockStyle.Fill, MaxLength = 16 };
    private readonly TextBox _txtEmail = new() { Dock = DockStyle.Fill };
    private readonly TextBox _txtAddress = new() { Dock = DockStyle.Fill, Multiline = true, Height = 60 };
    private readonly TextBox _txtLicense = new() { Dock = DockStyle.Fill };
    private readonly Button _btnSave = Theme.MakeButton("Kaydet", Theme.Success);
    private readonly Button _btnCancel = Theme.MakeButton("İptal", Theme.Neutral);

    public OwnerForm(FleetService service, Owner? editing = null)
    {
        _service = service;
        _editing = editing;

        Font = Theme.BaseFont;
        Text = editing == null ? "Üye Ekle" : "Üyeyi Düzenle";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(430, 470);

        _dtpBirth.MinDate = new DateTime(1900, 1, 1);
        _dtpBirth.MaxDate = DateTime.Today.AddYears(-18);     // üyeler reşit olmalı
        _dtpBirth.Value = DateTime.Today.AddYears(-30);

        BuildLayout();

        if (editing != null)
        {
            _txtFirst.Text = editing.FirstName;
            _txtLast.Text = editing.LastName;
            _txtNationalId.Text = editing.NationalId;
            _dtpBirth.Value = editing.BirthDate < _dtpBirth.MinDate ? _dtpBirth.MinDate
                            : editing.BirthDate > _dtpBirth.MaxDate ? _dtpBirth.MaxDate
                            : editing.BirthDate;
            _txtPhone.Text = editing.Phone;
            _txtEmail.Text = editing.Email;
            _txtAddress.Text = editing.Address;
            _txtLicense.Text = editing.DriverLicenseNo;
        }

        _btnSave.Click += BtnSave_Click;
        _btnCancel.DialogResult = DialogResult.Cancel;
        AcceptButton = _btnSave;
        CancelButton = _btnCancel;
    }

    private void BuildLayout()
    {
        var table = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, Padding = new Padding(14) };
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130));
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        AddRow(table, "Ad:", _txtFirst);
        AddRow(table, "Soyad:", _txtLast);
        AddRow(table, "T.C. Kimlik No:", _txtNationalId);
        AddRow(table, "Doğum tarihi:", _dtpBirth);
        AddRow(table, "Telefon:", _txtPhone);
        AddRow(table, "E-posta:", _txtEmail);
        AddRow(table, "Adres:", _txtAddress);
        AddRow(table, "Ehliyet No:", _txtLicense);

        var buttons = new FlowLayoutPanel
        {
            FlowDirection = FlowDirection.RightToLeft,
            Dock = DockStyle.Fill,
            AutoSize = true
        };
        buttons.Controls.Add(_btnCancel);
        buttons.Controls.Add(_btnSave);
        table.Controls.Add(new Label());
        table.Controls.Add(buttons);

        Controls.Add(table);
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
            Owner o = _editing ?? new Owner();
            o.FirstName = _txtFirst.Text.Trim();
            o.LastName = _txtLast.Text.Trim();
            o.NationalId = _txtNationalId.Text;       
            o.BirthDate = _dtpBirth.Value.Date;
            o.Phone = _txtPhone.Text;                 
            o.Email = _txtEmail.Text;
            o.Address = _txtAddress.Text.Trim();
            o.DriverLicenseNo = _txtLicense.Text.Trim();

            if (_editing == null) _service.AddOwner(o);
            else _service.UpdateOwner(o);

            DialogResult = DialogResult.OK;
        }
        catch (FleetException ex)
        {
            MessageBox.Show(ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}