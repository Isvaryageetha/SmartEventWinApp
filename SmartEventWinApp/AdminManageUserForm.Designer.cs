using System.Windows.Forms;

namespace SmartEventWinApp
{
    partial class AdminManageUserForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dgvUsers;
        private System.Windows.Forms.Button btnDelete;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.dgvUsers = new System.Windows.Forms.DataGridView();
            this.btnDelete = new System.Windows.Forms.Button();

            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).BeginInit();

            // GRID
            this.dgvUsers.Dock = DockStyle.Top;
            this.dgvUsers.Height = 350;

            // DELETE BUTTON
            this.btnDelete.Text = "Delete User";
            this.btnDelete.Dock = DockStyle.Bottom;
            this.btnDelete.Height = 40;
            this.btnDelete.Click += btnDelete_Click;

            // FORM
            this.Controls.Add(this.dgvUsers);
            this.Controls.Add(this.btnDelete);
            this.Size = new System.Drawing.Size(700, 450);
            this.Text = "Manage Users";

            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).EndInit();
        }
    }
}
