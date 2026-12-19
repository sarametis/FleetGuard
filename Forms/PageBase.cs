using FleetGuard.Exceptions;
using FleetGuard.Services;

namespace FleetGuard.Forms.Pages;

[System.ComponentModel.DesignerCategory("Code")]
public abstract class PageBase : UserControl
{
    protected FleetService Service { get; }

    public abstract string Title { get; }

    public event EventHandler? DataChanged;

    protected PageBase(FleetService service)
    {
        Service = service;
        Dock = DockStyle.Fill;
        BackColor = Theme.Background;
        Font = Theme.BaseFont;
        Padding = new Padding(16);
    }

    public virtual void RefreshData() { }

    protected void Changed() => DataChanged?.Invoke(this, EventArgs.Empty);

    protected void Run(Action action)
    {
        try { action(); }
        catch (DatabaseException ex)
        {
            Logger.Error(ex);
            MessageBox.Show("Veritabanı işlemi sırasında bir hata oluştu. Ayrıntılar error.log dosyasına yazıldı.",
                "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        catch (FleetException ex)
        {
            MessageBox.Show(ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            Logger.Error(ex);
            MessageBox.Show("Beklenmeyen hata: " + ex.Message, "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    protected static void Info(string text) =>
        MessageBox.Show(text, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

    protected static bool Confirm(string text) =>
        MessageBox.Show(text, "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;

    protected static FlowLayoutPanel Bar(DockStyle dock) => new()
    {
        Dock = dock,
        AutoSize = true,
        AutoSizeMode = AutoSizeMode.GrowAndShrink,
        Padding = new Padding(0, 4, 0, 4)
    };

    protected static Label Lbl(string text) =>
        new() { Text = text, AutoSize = true, Margin = new Padding(10, 9, 2, 0) };

    protected static int? SelectedId(DataGridView grid) =>
        grid.CurrentRow != null && grid.Columns["Id"] != null
            ? Convert.ToInt32(grid.CurrentRow.Cells["Id"].Value)
            : null;

    protected static void SetHeaders(DataGridView grid, params (string Column, string Text)[] map)
    {
        foreach (var (column, text) in map)
            if (grid.Columns[column] != null) grid.Columns[column]!.HeaderText = text;
    }

    protected static void HideId(DataGridView grid)
    {
        if (grid.Columns["Id"] != null) grid.Columns["Id"]!.Visible = false;
    }
}