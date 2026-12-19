using FleetGuard.Models;
using FleetGuard.Services;

namespace FleetGuard.Forms.Pages;

public class ReportsPage : PageBase
{
    public override string Title => "Maliyet Raporu";

    private readonly DataGridView _grid = new();
    private readonly Label _lblTotal = new()
    {
        AutoSize = true,
        Font = Theme.BoldFont,
        Margin = new Padding(14, 11, 0, 0)
    };
    private readonly Button _btnExportCost = Theme.MakeButton("Maliyet Raporunu Aktar (CSV)", Theme.Success);
    private readonly Button _btnExportVehicles = Theme.MakeButton("Araç Listesini Aktar (CSV)", Theme.Neutral);

    public ReportsPage(FleetService service) : base(service)
    {
        Theme.StyleGrid(_grid);
        _grid.Dock = DockStyle.Fill;

        var top = Bar(DockStyle.Top);
        top.Controls.AddRange(new Control[] { _btnExportCost, _btnExportVehicles, _lblTotal });

        Controls.Add(_grid);
        Controls.Add(top);

        _btnExportCost.Click += (_, _) => Run(ExportCost);
        _btnExportVehicles.Click += (_, _) => Run(ExportVehicles);
    }

    public override void RefreshData() => Run(() =>
    {
        var rows = Service.GetCostReport();
        _grid.DataSource = rows;

        SetHeaders(_grid, ("Plate", "Plaka"), ("VehicleName", "Araç"), ("Owner", "Sahip"),
                          ("MaintenanceCount", "Bakım Sayısı"), ("MaintenanceCost", "Bakım Maliyeti (₺)"),
                          ("DamageCount", "Hasar Sayısı"), ("DamageCost", "Hasar Maliyeti (₺)"),
                          ("Total", "Toplam (₺)"));
        foreach (var column in new[] { "MaintenanceCost", "DamageCost", "Total" })
            if (_grid.Columns[column] != null) _grid.Columns[column]!.DefaultCellStyle.Format = "N2";

        _lblTotal.Text = $"Genel toplam: {rows.Sum(r => r.Total):C2}";
    });

    private static string? AskPath(string baseName)
    {
        using var dialog = new SaveFileDialog
        {
            Title = "Dışa aktar",
            Filter = "CSV dosyası (*.csv)|*.csv",
            FileName = $"{baseName}-{DateTime.Today:yyyyMMdd}.csv"
        };
        return dialog.ShowDialog() == DialogResult.OK ? dialog.FileName : null;
    }

    private void ExportCost()
    {
        string? path = AskPath("maliyet-raporu");
        if (path == null) return;

        CsvExporter.Write(path,
            new[] { "Plaka", "Araç", "Sahip", "Bakım Sayısı", "Bakım Maliyeti", "Hasar Sayısı", "Hasar Maliyeti", "Toplam" },
            Service.GetCostReport().Select(r => new[]
            {
                r.Plate, r.VehicleName, r.Owner, r.MaintenanceCount.ToString(), r.MaintenanceCost.ToString("N2"),
                r.DamageCount.ToString(), r.DamageCost.ToString("N2"), r.Total.ToString("N2")
            }));
        Info("Rapor kaydedildi:\n" + path);
    }

    private void ExportVehicles()
    {
        string? path = AskPath("arac-listesi");
        if (path == null) return;

        var owners = Service.GetOwners().ToDictionary(o => o.Id, o => o.FullName);
        CsvExporter.Write(path,
            new[] { "Plaka", "Tip", "Marka", "Model", "Yıl", "Kilometre", "Durum", "Sahip" },
            Service.GetVehicles().Select(v => new[]
            {
                v.Plate, Tr.VehicleType(v.VehicleType), v.Brand, v.Model, v.Year.ToString(),
                v.Mileage.ToString(), Tr.Status(v.Status),
                v.OwnerId.HasValue && owners.TryGetValue(v.OwnerId.Value, out var name) ? name : "-"
            }));
        Info("Liste kaydedildi:\n" + path);
    }
}