#nullable disable
namespace FleetGuard.Forms
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            pnlSidebar = new Panel();
            btnNavReports = new Button();
            btnNavAlerts = new Button();
            btnNavInspections = new Button();
            btnNavDamages = new Button();
            btnNavMaintenance = new Button();
            btnNavOwners = new Button();
            btnNavVehicles = new Button();
            btnNavDashboard = new Button();
            lblBrand = new Label();
            pnlHeader = new Panel();
            lblTitle = new Label();
            pnlContent = new Panel();
            statusStrip = new StatusStrip();
            lblStatus = new ToolStripStatusLabel();
            pnlSidebar.SuspendLayout();
            pnlHeader.SuspendLayout();
            statusStrip.SuspendLayout();
            SuspendLayout();
            // 
            // pnlSidebar
            // 
            pnlSidebar.BackColor = Color.FromArgb(30, 41, 59);
            pnlSidebar.Controls.Add(btnNavReports);
            pnlSidebar.Controls.Add(btnNavAlerts);
            pnlSidebar.Controls.Add(btnNavInspections);
            pnlSidebar.Controls.Add(btnNavDamages);
            pnlSidebar.Controls.Add(btnNavMaintenance);
            pnlSidebar.Controls.Add(btnNavOwners);
            pnlSidebar.Controls.Add(btnNavVehicles);
            pnlSidebar.Controls.Add(btnNavDashboard);
            pnlSidebar.Controls.Add(lblBrand);
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Location = new Point(0, 0);
            pnlSidebar.Margin = new Padding(3, 4, 3, 4);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new Size(240, 961);
            pnlSidebar.TabIndex = 0;
            // 
            // btnNavReports
            // 
            btnNavReports.Dock = DockStyle.Top;
            btnNavReports.ForeColor = Color.White;
            btnNavReports.Location = new Point(0, 523);
            btnNavReports.Margin = new Padding(3, 4, 3, 4);
            btnNavReports.Name = "btnNavReports";
            btnNavReports.Size = new Size(240, 61);
            btnNavReports.TabIndex = 8;
            btnNavReports.Text = "Raporlar";
            // 
            // btnNavAlerts
            // 
            btnNavAlerts.Dock = DockStyle.Top;
            btnNavAlerts.ForeColor = Color.White;
            btnNavAlerts.Location = new Point(0, 462);
            btnNavAlerts.Margin = new Padding(3, 4, 3, 4);
            btnNavAlerts.Name = "btnNavAlerts";
            btnNavAlerts.Size = new Size(240, 61);
            btnNavAlerts.TabIndex = 7;
            btnNavAlerts.Text = "Uyarılar";
            // 
            // btnNavInspections
            // 
            btnNavInspections.Dock = DockStyle.Top;
            btnNavInspections.ForeColor = Color.White;
            btnNavInspections.Location = new Point(0, 401);
            btnNavInspections.Margin = new Padding(3, 4, 3, 4);
            btnNavInspections.Name = "btnNavInspections";
            btnNavInspections.Size = new Size(240, 61);
            btnNavInspections.TabIndex = 6;
            btnNavInspections.Text = "Muayene";
            // 
            // btnNavDamages
            // 
            btnNavDamages.Dock = DockStyle.Top;
            btnNavDamages.ForeColor = Color.White;
            btnNavDamages.Location = new Point(0, 340);
            btnNavDamages.Margin = new Padding(3, 4, 3, 4);
            btnNavDamages.Name = "btnNavDamages";
            btnNavDamages.Size = new Size(240, 61);
            btnNavDamages.TabIndex = 5;
            btnNavDamages.Text = "Hasarlar";
            // 
            // btnNavMaintenance
            // 
            btnNavMaintenance.Dock = DockStyle.Top;
            btnNavMaintenance.ForeColor = Color.White;
            btnNavMaintenance.Location = new Point(0, 279);
            btnNavMaintenance.Margin = new Padding(3, 4, 3, 4);
            btnNavMaintenance.Name = "btnNavMaintenance";
            btnNavMaintenance.Size = new Size(240, 61);
            btnNavMaintenance.TabIndex = 4;
            btnNavMaintenance.Text = "Bakım";
            // 
            // btnNavOwners
            // 
            btnNavOwners.Dock = DockStyle.Top;
            btnNavOwners.ForeColor = Color.White;
            btnNavOwners.Location = new Point(0, 218);
            btnNavOwners.Margin = new Padding(3, 4, 3, 4);
            btnNavOwners.Name = "btnNavOwners";
            btnNavOwners.Size = new Size(240, 61);
            btnNavOwners.TabIndex = 3;
            btnNavOwners.Text = "Üyeler";
            // 
            // btnNavVehicles
            // 
            btnNavVehicles.Dock = DockStyle.Top;
            btnNavVehicles.ForeColor = Color.White;
            btnNavVehicles.Location = new Point(0, 157);
            btnNavVehicles.Margin = new Padding(3, 4, 3, 4);
            btnNavVehicles.Name = "btnNavVehicles";
            btnNavVehicles.Size = new Size(240, 61);
            btnNavVehicles.TabIndex = 2;
            btnNavVehicles.Text = "Araçlar";
            // 
            // btnNavDashboard
            // 
            btnNavDashboard.Dock = DockStyle.Top;
            btnNavDashboard.ForeColor = Color.White;
            btnNavDashboard.Location = new Point(0, 96);
            btnNavDashboard.Margin = new Padding(3, 4, 3, 4);
            btnNavDashboard.Name = "btnNavDashboard";
            btnNavDashboard.Size = new Size(240, 61);
            btnNavDashboard.TabIndex = 1;
            btnNavDashboard.Text = "Genel Bakış";
            // 
            // lblBrand
            // 
            lblBrand.Dock = DockStyle.Top;
            lblBrand.Font = new Font("Segoe UI Semibold", 15F);
            lblBrand.ForeColor = Color.White;
            lblBrand.Location = new Point(0, 0);
            lblBrand.Name = "lblBrand";
            lblBrand.Size = new Size(240, 96);
            lblBrand.TabIndex = 0;
            lblBrand.Text = "FleetGuard";
            lblBrand.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.White;
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(240, 0);
            pnlHeader.Margin = new Padding(3, 4, 3, 4);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1131, 80);
            pnlHeader.TabIndex = 1;
            // 
            // lblTitle
            // 
            lblTitle.Dock = DockStyle.Fill;
            lblTitle.Font = new Font("Segoe UI Semibold", 16F);
            lblTitle.ForeColor = Color.FromArgb(17, 24, 39);
            lblTitle.Location = new Point(0, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Padding = new Padding(23, 0, 0, 0);
            lblTitle.Size = new Size(1131, 80);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Genel Bakış";
            lblTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlContent
            // 
            pnlContent.BackColor = Color.FromArgb(243, 244, 246);
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(240, 80);
            pnlContent.Margin = new Padding(3, 4, 3, 4);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(1131, 881);
            pnlContent.TabIndex = 2;
            pnlContent.Paint += pnlContent_Paint;
            // 
            // statusStrip
            // 
            statusStrip.ImageScalingSize = new Size(20, 20);
            statusStrip.Items.AddRange(new ToolStripItem[] { lblStatus });
            statusStrip.Location = new Point(0, 961);
            statusStrip.Name = "statusStrip";
            statusStrip.Padding = new Padding(1, 0, 16, 0);
            statusStrip.Size = new Size(1371, 26);
            statusStrip.TabIndex = 3;
            // 
            // lblStatus
            // 
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(44, 20);
            lblStatus.Text = "Hazır";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1371, 987);
            Controls.Add(pnlContent);
            Controls.Add(pnlHeader);
            Controls.Add(pnlSidebar);
            Controls.Add(statusStrip);
            Margin = new Padding(3, 4, 3, 4);
            MinimumSize = new Size(1140, 838);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FleetGuard - Filo Yönetimi";
            pnlSidebar.ResumeLayout(false);
            pnlHeader.ResumeLayout(false);
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlSidebar;
        private Label lblBrand;
        private Button btnNavDashboard;
        private Button btnNavVehicles;
        private Button btnNavOwners;
        private Button btnNavMaintenance;
        private Button btnNavDamages;
        private Button btnNavInspections;
        private Button btnNavAlerts;
        private Button btnNavReports;
        private Panel pnlHeader;
        private Label lblTitle;
        private Panel pnlContent;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel lblStatus;
    }
}