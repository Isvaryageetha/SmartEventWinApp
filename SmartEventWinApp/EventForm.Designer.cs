using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace SmartEventWinApp
{
    partial class EventForm
    {
        private IContainer components = null;
        private Panel panelHeader;
        private Label lblTitle;
        private Label lblEventTitle, lblDescription, lblDate, lblVenue, lblCapacity, lblStatus, lblBudget, lblMaxP, lblOrganizer;
        private TextBox txtTitle, txtDescription, txtVenue, txtCapacity, txtBudget, txtMaxParticipants, txtOrganizerId;
        private ComboBox cmbStatus;
        private DateTimePicker dtpEventDate;
        private Button btnBack;
        private DataGridView dgvEvents;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelHeader = new Panel();
            this.lblTitle = new Label();
            this.lblEventTitle = new Label();
            this.lblDescription = new Label();
            this.lblDate = new Label();
            this.lblVenue = new Label();
            this.lblCapacity = new Label();
            this.lblStatus = new Label();
            this.lblBudget = new Label();
            this.lblMaxP = new Label();
            this.lblOrganizer = new Label();

            this.txtTitle = new TextBox();
            this.txtDescription = new TextBox();
            this.txtVenue = new TextBox();
            this.txtCapacity = new TextBox();
            this.txtBudget = new TextBox();
            this.txtMaxParticipants = new TextBox();
            this.txtOrganizerId = new TextBox();

            this.cmbStatus = new ComboBox();
            this.dtpEventDate = new DateTimePicker();
            this.btnBack = new Button();
            this.dgvEvents = new DataGridView();

            ((ISupportInitialize)(this.dgvEvents)).BeginInit();
            this.panelHeader.SuspendLayout();
            this.SuspendLayout();

            // panelHeader
            this.panelHeader.BackColor = Color.FromArgb(123, 31, 162);
            this.panelHeader.Dock = DockStyle.Top;
            this.panelHeader.Size = new Size(900, 70);
            this.panelHeader.Controls.Add(this.lblTitle);

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            this.lblTitle.ForeColor = Color.White;
            this.lblTitle.Location = new Point(20, 15);
            this.lblTitle.Text = "View Events";

            // Labels
            int left = 30, top = 90, lblWidth = 140, lblHeight = 23, gap = 50;
            lblEventTitle.Location = new Point(left, top); lblEventTitle.Text = "Event Title:";
            lblDescription.Location = new Point(left, top + gap); lblDescription.Text = "Description:";
            lblDate.Location = new Point(left, top + 2 * gap); lblDate.Text = "Event Date:";
            lblVenue.Location = new Point(left, top + 3 * gap); lblVenue.Text = "Venue Name:";
            lblCapacity.Location = new Point(left, top + 4 * gap); lblCapacity.Text = "Venue Capacity:";
            lblStatus.Location = new Point(left, top + 5 * gap); lblStatus.Text = "Status:";
            lblBudget.Location = new Point(left, top + 6 * gap); lblBudget.Text = "Budget:";
            lblMaxP.Location = new Point(left, top + 7 * gap); lblMaxP.Text = "Max Participants:";
            lblOrganizer.Location = new Point(left, top + 8 * gap); lblOrganizer.Text = "Organizer ID:";

            // TextBoxes & DatePicker
            int txtLeft = 180, txtWidth = 220;
            txtTitle.Location = new Point(txtLeft, top); txtTitle.Width = txtWidth; txtTitle.Enabled = false;
            txtDescription.Location = new Point(txtLeft, top + gap); txtDescription.Size = new Size(txtWidth, 50); txtDescription.Multiline = true; txtDescription.Enabled = false;
            dtpEventDate.Location = new Point(txtLeft, top + 2 * gap); dtpEventDate.Enabled = false;
            txtVenue.Location = new Point(txtLeft, top + 3 * gap); txtVenue.Width = txtWidth; txtVenue.Enabled = false;
            txtCapacity.Location = new Point(txtLeft, top + 4 * gap); txtCapacity.Width = txtWidth; txtCapacity.Enabled = false;
            cmbStatus.Location = new Point(txtLeft, top + 5 * gap); cmbStatus.Width = txtWidth; cmbStatus.Enabled = false;
            txtBudget.Location = new Point(txtLeft, top + 6 * gap); txtBudget.Width = txtWidth; txtBudget.Enabled = false;
            txtMaxParticipants.Location = new Point(txtLeft, top + 7 * gap); txtMaxParticipants.Width = txtWidth; txtMaxParticipants.Enabled = false;
            txtOrganizerId.Location = new Point(txtLeft, top + 8 * gap); txtOrganizerId.Width = txtWidth; txtOrganizerId.Enabled = false;

            // Back Button
            btnBack.Text = "Back"; btnBack.Location = new Point(txtLeft, top + 9 * gap); btnBack.Size = new Size(100, 30);
            btnBack.BackColor = Color.FromArgb(224, 64, 251); btnBack.ForeColor = Color.White;

            // DataGridView
            dgvEvents.Location = new Point(450, top);
            dgvEvents.Size = new Size(400, 500);
            dgvEvents.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEvents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Add controls
            this.Controls.AddRange(new Control[] {
                panelHeader, lblEventTitle, lblDescription, lblDate, lblVenue, lblCapacity,
                lblStatus, lblBudget, lblMaxP, lblOrganizer,
                txtTitle, txtDescription, txtVenue, txtCapacity, cmbStatus, txtBudget, txtMaxParticipants, txtOrganizerId,
                dtpEventDate, btnBack, dgvEvents
            });

            this.BackColor = Color.FromArgb(232, 234, 246);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.ClientSize = new Size(900, 650);
            this.Text = "View Events";

            ((ISupportInitialize)(this.dgvEvents)).EndInit();
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
