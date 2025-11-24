namespace SmartEventWinApp
{
    partial class RegisterForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblTitle;

        private System.Windows.Forms.Panel panelMain;

        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.Label lblType;

        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.TextBox txtPassword;

        private System.Windows.Forms.ComboBox cmbType;

        private System.Windows.Forms.Button btnCreate;
        private System.Windows.Forms.Button btnBack;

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
            this.panelHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();

            this.panelMain = new System.Windows.Forms.Panel();

            this.lblName = new System.Windows.Forms.Label();
            this.lblEmail = new System.Windows.Forms.Label();
            this.lblPassword = new System.Windows.Forms.Label();
            this.lblType = new System.Windows.Forms.Label();

            this.txtName = new System.Windows.Forms.TextBox();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.txtPassword = new System.Windows.Forms.TextBox();

            this.cmbType = new System.Windows.Forms.ComboBox();

            this.btnCreate = new System.Windows.Forms.Button();
            this.btnBack = new System.Windows.Forms.Button();

            this.panelHeader.SuspendLayout();
            this.panelMain.SuspendLayout();
            this.SuspendLayout();

            // ================================
            // HEADER
            // ================================
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(123, 31, 162);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Height = 80;
            this.panelHeader.Controls.Add(this.lblTitle);

            this.lblTitle.Text = "Create New Account";
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.AutoSize = true;
            this.lblTitle.Location = new System.Drawing.Point(80, 20);

            // ================================
            // MAIN PANEL
            // ================================
            this.panelMain.BackColor = System.Drawing.Color.White;
            this.panelMain.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelMain.Size = new System.Drawing.Size(380, 350);
            this.panelMain.Location = new System.Drawing.Point(60, 110);

            // FULL NAME
            this.lblName.Text = "Full Name:";
            this.lblName.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblName.Location = new System.Drawing.Point(25, 35);

            this.txtName.Location = new System.Drawing.Point(150, 33);
            this.txtName.Width = 190;

            // EMAIL
            this.lblEmail.Text = "Email:";
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblEmail.Location = new System.Drawing.Point(25, 90);

            this.txtEmail.Location = new System.Drawing.Point(150, 88);
            this.txtEmail.Width = 190;

            // PASSWORD
            this.lblPassword.Text = "Password:";
            this.lblPassword.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblPassword.Location = new System.Drawing.Point(25, 145);

            this.txtPassword.Location = new System.Drawing.Point(150, 143);
            this.txtPassword.Width = 190;
            this.txtPassword.PasswordChar = '*';

            // USER ROLE (CORRECT ORDER)
            this.lblType.Text = "User Type:";
            this.lblType.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblType.Location = new System.Drawing.Point(25, 200);

            this.cmbType.Location = new System.Drawing.Point(150, 198);
            this.cmbType.Width = 190;
            this.cmbType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

            // CORRECT MAPPING:
            // 0 = Admin → UserType = 1
            // 1 = Organizer → UserType = 2
            // 2 = Student → UserType = 3
            this.cmbType.Items.AddRange(new object[] {
                "Admin",
                "Organizer",
                "Student"
            });

            // CREATE ACCOUNT
            this.btnCreate.Text = "Create Account";
            this.btnCreate.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnCreate.BackColor = System.Drawing.Color.FromArgb(94, 53, 177);
            this.btnCreate.ForeColor = System.Drawing.Color.White;
            this.btnCreate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCreate.Width = 140;
            this.btnCreate.Height = 35;
            this.btnCreate.Location = new System.Drawing.Point(60, 260);
            this.btnCreate.Click += new System.EventHandler(this.btnCreate_Click);

            // BACK BUTTON
            this.btnBack.Text = "Back";
            this.btnBack.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnBack.BackColor = System.Drawing.Color.FromArgb(179, 136, 255);
            this.btnBack.ForeColor = System.Drawing.Color.White;
            this.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBack.Width = 140;
            this.btnBack.Height = 35;
            this.btnBack.Location = new System.Drawing.Point(210, 260);
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);

            // ADD CONTROLS TO MAIN PANEL
            this.panelMain.Controls.Add(this.lblName);
            this.panelMain.Controls.Add(this.txtName);

            this.panelMain.Controls.Add(this.lblEmail);
            this.panelMain.Controls.Add(this.txtEmail);

            this.panelMain.Controls.Add(this.lblPassword);
            this.panelMain.Controls.Add(this.txtPassword);

            this.panelMain.Controls.Add(this.lblType);
            this.panelMain.Controls.Add(this.cmbType);

            this.panelMain.Controls.Add(this.btnCreate);
            this.panelMain.Controls.Add(this.btnBack);

            // ================================
            // FORM SETTINGS
            // ================================
            this.BackColor = System.Drawing.Color.FromArgb(232, 234, 246);
            this.ClientSize = new System.Drawing.Size(500, 500);
            this.Controls.Add(this.panelHeader);
            this.Controls.Add(this.panelMain);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Register";

            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.panelMain.ResumeLayout(false);
            this.panelMain.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion
    }
}
