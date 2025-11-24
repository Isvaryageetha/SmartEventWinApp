namespace SmartEventWinApp
{
    partial class AdminEventListForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dgvEvents;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.dgvEvents = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEvents)).BeginInit();

            // GRID
            this.dgvEvents.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvEvents.ReadOnly = true;
            this.dgvEvents.AllowUserToAddRows = false;

            // FORM
            this.Controls.Add(this.dgvEvents);
            this.Text = "All Events - Admin";
            this.Size = new System.Drawing.Size(900, 550);

            ((System.ComponentModel.ISupportInitialize)(this.dgvEvents)).EndInit();
        }
    }
}
