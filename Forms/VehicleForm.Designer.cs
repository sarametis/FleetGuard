namespace FleetGuard.Forms
{
    partial class VehicleForm
    {
      
        private System.ComponentModel.IContainer components = null;

        
        /// <param name="disposing"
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
            SuspendLayout();
            // 
            // VehicleForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Name = "VehicleForm";
            Text = "VehicleForm";
            Load += VehicleForm_Load;
            ResumeLayout(false);
        }

        #endregion
    }
}