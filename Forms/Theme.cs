namespace FleetGuard.Forms;

public static class Theme
{
    // ===== Renk paleti =====
    public static readonly Color Sidebar = Color.FromArgb(17, 24, 39);
    public static readonly Color SidebarHover = Color.FromArgb(31, 41, 55);
    public static readonly Color SidebarActive = Color.FromArgb(30, 41, 59);
    public static readonly Color NavText = Color.FromArgb(156, 163, 175);

    public static readonly Color Background = Color.FromArgb(243, 244, 246);
    public static readonly Color Surface = Color.White;
    public static readonly Color Border = Color.FromArgb(229, 231, 235);
    public static readonly Color RowAlt = Color.FromArgb(249, 250, 251);

    public static readonly Color Accent = Color.FromArgb(59, 130, 246);
    public static readonly Color Success = Color.FromArgb(16, 185, 129);
    public static readonly Color Danger = Color.FromArgb(239, 68, 68);
    public static readonly Color Warning = Color.FromArgb(245, 158, 11);
    public static readonly Color Neutral = Color.FromArgb(107, 114, 128);

    public static readonly Color TextDark = Color.FromArgb(17, 24, 39);
    public static readonly Color TextMuted = Color.FromArgb(107, 114, 128);

    // ===== Yazı tipleri =====
    public static readonly Font BaseFont = new("Segoe UI", 10F);
    public static readonly Font BoldFont = new("Segoe UI Semibold", 10.5F, FontStyle.Bold);
    public static readonly Font BigNumberFont = new("Segoe UI Semibold", 20F, FontStyle.Bold);

    // ===== Modern düz buton =====
    public static Button MakeButton(string text, Color? color = null)
    {
        Color back = color ?? Accent;
        var btn = new Button
        {
            Text = text,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            MinimumSize = new Size(0, 36),
            Padding = new Padding(12, 0, 12, 0),
            Margin = new Padding(0, 3, 8, 3),
            FlatStyle = FlatStyle.Flat,
            BackColor = back,
            ForeColor = Color.White,
            Font = new Font("Segoe UI Semibold", 10F),
            Cursor = Cursors.Hand,
            UseVisualStyleBackColor = false
        };
        btn.FlatAppearance.BorderSize = 0;
        btn.FlatAppearance.MouseOverBackColor = ControlPaint.Dark(back, 0.08f);
        btn.FlatAppearance.MouseDownBackColor = ControlPaint.Dark(back, 0.18f);
        return btn;
    }

    // ===== Modern tablo =====
    public static void StyleGrid(DataGridView g)
    {
        g.BorderStyle = BorderStyle.None;
        g.BackgroundColor = Surface;
        g.GridColor = Border;
        g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        g.EnableHeadersVisualStyles = false;
        g.RowHeadersVisible = false;
        g.ReadOnly = true;
        g.AllowUserToAddRows = false;
        g.AllowUserToDeleteRows = false;
        g.AllowUserToResizeRows = false;
        g.MultiSelect = false;
        g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

        g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        g.ColumnHeadersHeight = 40;
        g.ColumnHeadersDefaultCellStyle.BackColor = Sidebar;
        g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        g.ColumnHeadersDefaultCellStyle.SelectionBackColor = Sidebar;
        g.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
        g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 10F);
        g.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 0, 0);

        g.RowTemplate.Height = 36;
        g.DefaultCellStyle.BackColor = Surface;
        g.DefaultCellStyle.ForeColor = TextDark;
        g.DefaultCellStyle.Font = new Font("Segoe UI", 10F);
        g.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
        g.DefaultCellStyle.SelectionForeColor = TextDark;
        g.DefaultCellStyle.Padding = new Padding(8, 0, 0, 0);
        g.AlternatingRowsDefaultCellStyle.BackColor = RowAlt;
    }
}