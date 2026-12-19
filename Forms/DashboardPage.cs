using FleetGuard.Services;

namespace FleetGuard.Forms.Pages;

public class DashboardPage : PageBase
{
    public override string Title => "Genel Bakış";

    private readonly Label _total = Value(), _active = Value(), _inService = Value(), _scrapped = Value(),
                           _owners = Value(), _alerts = Value(), _maintCost = Value(), _damageCost = Value(),
                           _fleetValue = Value();
    private readonly DataGridView _grid = new();

    public DashboardPage(FleetService service) : base(service)
    {
        var cards = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            WrapContents = true
        };
        cards.Controls.AddRange(new Control[]
        {
            Card("Toplam Araç", _total, Theme.Accent),
            Card("Aktif", _active, Theme.Success),
            Card("Serviste", _inService, Theme.Warning),
            Card("Hurda", _scrapped, Theme.Neutral),
            Card("Üye Sayısı", _owners, Theme.Accent),
            Card("Açık Uyarı", _alerts, Theme.Danger),
            Card("Filo Değeri", _fleetValue, Theme.Success),
            Card("Bu Yıl Bakım Maliyeti", _maintCost, Theme.Success),
            Card("Onarılmamış Hasar", _damageCost, Theme.Danger)
        });

        var heading = new Label
        {
            Text = "Acil Uyarılar (ilk 10)",
            Dock = DockStyle.Top,
            Height = 34,
            Font = Theme.BoldFont,
            TextAlign = ContentAlignment.MiddleLeft
        };

        Theme.StyleGrid(_grid);
        _grid.Dock = DockStyle.Fill;

        Controls.Add(_grid);
        Controls.Add(heading);
        Controls.Add(cards);
    }

    public override void RefreshData() => Run(() =>
    {
        var s = Service.GetDashboardStats();
        var alerts = Service.GetAlerts();

        _total.Text = s.TotalVehicles.ToString();
        _active.Text = s.Active.ToString();
        _inService.Text = s.InService.ToString();
        _scrapped.Text = s.Scrapped.ToString();
        _owners.Text = s.Owners.ToString();
        _alerts.Text = alerts.Count.ToString();
        _fleetValue.Text = s.FleetValue.ToString("C0");
        _maintCost.Text = s.MaintenanceCostThisYear.ToString("C0");
        _damageCost.Text = s.UnrepairedDamageCost.ToString("C0");

        _grid.DataSource = alerts.Take(10)
            .Select(a => new { Vehicle = a.Vehicle.ToString(), a.Rule, a.Message })
            .ToList();
        SetHeaders(_grid, ("Vehicle", "Araç"), ("Rule", "Kural"), ("Message", "Mesaj"));
    });

    private static Label Value() => new()
    {
        Dock = DockStyle.Fill,
        AutoSize = false,
        TextAlign = ContentAlignment.MiddleLeft,
        Font = Theme.BigNumberFont,
        ForeColor = Theme.TextDark,
        Padding = new Padding(14, 0, 0, 0),
        Text = "0"
    };

    private static Panel Card(string title, Label value, Color accent)
    {
        var card = new Panel { Size = new Size(205, 92), BackColor = Theme.Surface, Margin = new Padding(0, 0, 14, 14) };
        var stripe = new Panel { Dock = DockStyle.Left, Width = 5, BackColor = accent };
        var caption = new Label
        {
            Text = title,
            Dock = DockStyle.Top,
            Height = 30,
            ForeColor = Theme.TextMuted,
            Padding = new Padding(14, 8, 0, 0)
        };
        card.Controls.Add(value);
        card.Controls.Add(caption);
        card.Controls.Add(stripe);
        return card;
    }
}