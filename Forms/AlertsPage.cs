using FleetGuard.Services;

namespace FleetGuard.Forms.Pages;

public class AlertsPage : PageBase
{
    public override string Title => "Uyarılar";

    private readonly Button _btnRefresh = Theme.MakeButton("Yenile");
    private readonly Label _lblCount = Lbl("Uyarı sayısı: 0");
    private readonly DataGridView _grid = new();

    public AlertsPage(FleetService service) : base(service)
    {
        Theme.StyleGrid(_grid);
        _grid.Dock = DockStyle.Fill;

        var top = Bar(DockStyle.Top);
        top.Controls.AddRange(new Control[] { _btnRefresh, _lblCount });

        Controls.Add(_grid);
        Controls.Add(top);

        _btnRefresh.Click += (_, _) => Run(LoadAlerts);
    }

    public override void RefreshData() => Run(LoadAlerts);

    private void LoadAlerts()
    {
        var alerts = Service.GetAlerts();
        _grid.DataSource = alerts
            .Select(a => new { Vehicle = a.Vehicle.ToString(), a.Rule, a.Message })
            .ToList();
        SetHeaders(_grid, ("Vehicle", "Araç"), ("Rule", "Kural"), ("Message", "Mesaj"));
        _lblCount.Text = $"Uyarı sayısı: {alerts.Count}";
    }
}