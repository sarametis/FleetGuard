using FleetGuard.Models;
using FleetGuard.Services;

namespace FleetGuard.Forms;

public class HistoryForm : Form
{
    public HistoryForm(FleetService service, Vehicle vehicle)
    {
        Text = $"Durum Geçmişi - {vehicle.Plate}";
        Size = new Size(650, 400);
        StartPosition = FormStartPosition.CenterParent;

        var grid = new DataGridView
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            RowHeadersVisible = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        };
        Controls.Add(grid);

        grid.DataSource = service.GetStatusHistory(vehicle.Id)
            .Select(h => new
            {
                Date = h.ChangedAt.ToString("dd.MM.yyyy HH:mm"),
                From = Tr.Status(h.OldStatus),
                To = Tr.Status(h.NewStatus),
                h.Reason
            }).ToList();

        grid.Columns["Date"]!.HeaderText = "Tarih";
        grid.Columns["From"]!.HeaderText = "Önceki Durum";
        grid.Columns["To"]!.HeaderText = "Yeni Durum";
        grid.Columns["Reason"]!.HeaderText = "Neden";
    }

    private void InitializeComponent()
    {
        SuspendLayout();
       
        ClientSize = new Size(851, 502);
        Name = "HistoryForm";
        Load += HistoryForm_Load;
        ResumeLayout(false);

    }

    private void HistoryForm_Load(object? sender, EventArgs e)
    {

    }
}