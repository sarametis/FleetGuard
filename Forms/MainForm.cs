using FleetGuard.Forms.Pages;
using FleetGuard.Services;

namespace FleetGuard.Forms;

public partial class MainForm : Form
{
    private readonly FleetService _service = new();
    private readonly Dictionary<Button, PageBase> _pages = new();

    public MainForm()
    {
        InitializeComponent();
        Font = Theme.BaseFont;

        Register(btnNavDashboard, new DashboardPage(_service));
        Register(btnNavVehicles, new VehiclesPage(_service));
        Register(btnNavOwners, new OwnersPage(_service));
        Register(btnNavMaintenance, new MaintenancePage(_service));
        Register(btnNavDamages, new DamagesPage(_service));
        Register(btnNavInspections, new InspectionsPage(_service));
        Register(btnNavAlerts, new AlertsPage(_service));
        Register(btnNavReports, new ReportsPage(_service));

        Load += (_, _) => ShowPage(btnNavDashboard);
    }

    private void Register(Button button, PageBase page)
    {
        StyleNav(button);
        _pages[button] = page;
        button.Click += (_, _) => ShowPage(button);
        page.DataChanged += (_, _) => UpdateStatusBar();
    }

    private static void StyleNav(Button b)
    {
        b.FlatStyle = FlatStyle.Flat;
        b.FlatAppearance.BorderSize = 0;
        b.BackColor = Theme.Sidebar;
        b.ForeColor = Color.White;
        b.Font = Theme.BaseFont;
        b.TextAlign = ContentAlignment.MiddleLeft;
        b.Padding = new Padding(22, 0, 0, 0);
        b.Cursor = Cursors.Hand;
        b.UseVisualStyleBackColor = false;
    }

    private void ShowPage(Button button)
    {
        foreach (var b in _pages.Keys)
        {
            bool active = b == button;
            b.BackColor = active ? Theme.Accent : Theme.Sidebar;
            b.FlatAppearance.MouseOverBackColor = active ? Theme.Accent : Theme.SidebarHover;
        }

        var page = _pages[button];
        pnlContent.Controls.Clear();
        pnlContent.Controls.Add(page);
        lblTitle.Text = page.Title;

        page.RefreshData();
        UpdateStatusBar();
    }

    private void UpdateStatusBar()
    {
        try
        {
            var s = _service.GetDashboardStats();
            int alerts = _service.GetAlerts().Count;

            lblStatus.Text =
                $"Araç: {s.TotalVehicles}   |   Aktif: {s.Active}   |   Serviste: {s.InService}" +
                $"   |   Hurda: {s.Scrapped}   |   Üye: {s.Owners}   |   Uyarı: {alerts}";
            btnNavAlerts.Text = alerts > 0 ? $"Uyarılar ({alerts})" : "Uyarılar";
        }
        catch (Exception ex)
        {
            Logger.Error(ex);
            lblStatus.Text = "Durum bilgisi okunamadı.";
        }
    }

    private void pnlContent_Paint(object sender, PaintEventArgs e)
    {

    }
}