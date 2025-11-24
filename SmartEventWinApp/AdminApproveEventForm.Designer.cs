namespace SmartEventWinApp
{
    partial class AdminApproveEventForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dgvPending;
        private System.Windows.Forms.Button btnApprove;
        private System.Windows.Forms.Button btnReject;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.dgvPending = new System.Windows.Forms.DataGridView();
            this.btnApprove = new System.Windows.Forms.Button();
            this.btnReject = new System.Windows.Forms.Button();

            ((System.ComponentModel.ISupportInitialize)(this.dgvPending)).BeginInit();

            // GRID
            this.dgvPending.Location = new System.Drawing.Point(20, 20);
            this.dgvPending.Size = new System.Drawing.Size(700, 300);
            this.dgvPending.ReadOnly = true;

            // APPROVE
            this.btnApprove.Text = "Approve";
            this.btnApprove.Location = new System.Drawing.Point(150, 340);
            this.btnApprove.Click += btnApprove_Click;

            // REJECT
            this.btnReject.Text = "Reject";
            this.btnReject.Location = new System.Drawing.Point(350, 340);
            this.btnReject.Click += btnReject_Click;

            // FORM
            this.Controls.Add(this.dgvPending);
            this.Controls.Add(this.btnApprove);
            this.Controls.Add(this.btnReject);

            this.Text = "Approve Events";
            this.Size = new System.Drawing.Size(760, 440);

            ((System.ComponentModel.ISupportInitialize)(this.dgvPending)).EndInit();
        }
    }
}
