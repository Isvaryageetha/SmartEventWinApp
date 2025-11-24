using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace SmartEventWinApp
{
    partial class OrganizerEventForm
    {
        private IContainer components = null;

        private Panel panelHeader;
        private Label lblTitle;
        private Label lblEventTitle, lblDescription, lblDate, lblVenue, lblCapacity, lblStatus, lblBudget, lblMaxP, lblOrganizer;
        private TextBox txtTitle, txtDescription, txtVenue, txtCapacity, txtBudget, txtMaxParticipants, txtOrganizerId;
        private ComboBox cmbStatus;
        private DateTimePicker dtpEventDate;
        private Button btnAdd, btnUpdate, btnDelete, btnBack;
        private DataGridView dgvEvents;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblEventTitle = new System.Windows.Forms.Label();
            this.lblDescription = new System.Windows.Forms.Label();
            this.lblDate = new System.Windows.Forms.Label();
            this.lblVenue = new System.Windows.Forms.Label();
            this.lblCapacity = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.lblBudget = new System.Windows.Forms.Label();
            this.lblMaxP = new System.Windows.Forms.Label();
            this.lblOrganizer = new System.Windows.Forms.Label();
            this.txtTitle = new System.Windows.Forms.TextBox();
            this.txtDescription = new System.Windows.Forms.TextBox();
            this.txtVenue = new System.Windows.Forms.TextBox();
            this.txtCapacity = new System.Windows.Forms.TextBox();
            this.txtBudget = new System.Windows.Forms.TextBox();
            this.txtMaxParticipants = new System.Windows.Forms.TextBox();
            this.txtOrganizerId = new System.Windows.Forms.TextBox();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.dtpEventDate = new System.Windows.Forms.DateTimePicker();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnBack = new System.Windows.Forms.Button();
            this.dgvEvents = new System.Windows.Forms.DataGridView();
            this.panelHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEvents)).BeginInit();
            this.SuspendLayout();
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(123)))), ((int)(((byte)(31)))), ((int)(((byte)(162)))));
            this.panelHeader.Controls.Add(this.lblTitle);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(1263, 70);
            this.panelHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(20, 15);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(284, 50);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Manage Events";
            // 
            // lblEventTitle
            // 
            this.lblEventTitle.Location = new System.Drawing.Point(30, 90);
            this.lblEventTitle.Name = "lblEventTitle";
            this.lblEventTitle.Size = new System.Drawing.Size(100, 23);
            this.lblEventTitle.TabIndex = 1;
            this.lblEventTitle.Text = "Event Title:";
            // 
            // lblDescription
            // 
            this.lblDescription.Location = new System.Drawing.Point(30, 140);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(100, 23);
            this.lblDescription.TabIndex = 2;
            this.lblDescription.Text = "Description:";
            // 
            // lblDate
            // 
            this.lblDate.Location = new System.Drawing.Point(30, 210);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(100, 23);
            this.lblDate.TabIndex = 3;
            this.lblDate.Text = "Event Date:";
            // 
            // lblVenue
            // 
            this.lblVenue.Location = new System.Drawing.Point(30, 250);
            this.lblVenue.Name = "lblVenue";
            this.lblVenue.Size = new System.Drawing.Size(100, 23);
            this.lblVenue.TabIndex = 4;
            this.lblVenue.Text = "Venue Name:";
            // 
            // lblCapacity
            // 
            this.lblCapacity.Location = new System.Drawing.Point(30, 290);
            this.lblCapacity.Name = "lblCapacity";
            this.lblCapacity.Size = new System.Drawing.Size(100, 23);
            this.lblCapacity.TabIndex = 5;
            this.lblCapacity.Text = "Venue Capacity:";
            // 
            // lblStatus
            // 
            this.lblStatus.Location = new System.Drawing.Point(30, 330);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(100, 23);
            this.lblStatus.TabIndex = 6;
            this.lblStatus.Text = "Status:";
            // 
            // lblBudget
            // 
            this.lblBudget.Location = new System.Drawing.Point(30, 370);
            this.lblBudget.Name = "lblBudget";
            this.lblBudget.Size = new System.Drawing.Size(100, 23);
            this.lblBudget.TabIndex = 7;
            this.lblBudget.Text = "Budget:";
            // 
            // lblMaxP
            // 
            this.lblMaxP.Location = new System.Drawing.Point(30, 410);
            this.lblMaxP.Name = "lblMaxP";
            this.lblMaxP.Size = new System.Drawing.Size(100, 23);
            this.lblMaxP.TabIndex = 8;
            this.lblMaxP.Text = "Max Participants:";
            // 
            // lblOrganizer
            // 
            this.lblOrganizer.Location = new System.Drawing.Point(30, 450);
            this.lblOrganizer.Name = "lblOrganizer";
            this.lblOrganizer.Size = new System.Drawing.Size(100, 23);
            this.lblOrganizer.TabIndex = 9;
            this.lblOrganizer.Text = "Organizer ID:";
            // 
            // txtTitle
            // 
            this.txtTitle.Location = new System.Drawing.Point(180, 90);
            this.txtTitle.Name = "txtTitle";
            this.txtTitle.Size = new System.Drawing.Size(220, 22);
            this.txtTitle.TabIndex = 10;
            // 
            // txtDescription
            // 
            this.txtDescription.Location = new System.Drawing.Point(180, 140);
            this.txtDescription.Multiline = true;
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.Size = new System.Drawing.Size(220, 50);
            this.txtDescription.TabIndex = 11;
            // 
            // txtVenue
            // 
            this.txtVenue.Location = new System.Drawing.Point(180, 250);
            this.txtVenue.Name = "txtVenue";
            this.txtVenue.Size = new System.Drawing.Size(220, 22);
            this.txtVenue.TabIndex = 12;
            // 
            // txtCapacity
            // 
            this.txtCapacity.Location = new System.Drawing.Point(180, 290);
            this.txtCapacity.Name = "txtCapacity";
            this.txtCapacity.Size = new System.Drawing.Size(220, 22);
            this.txtCapacity.TabIndex = 13;
            // 
            // txtBudget
            // 
            this.txtBudget.Location = new System.Drawing.Point(180, 370);
            this.txtBudget.Name = "txtBudget";
            this.txtBudget.Size = new System.Drawing.Size(220, 22);
            this.txtBudget.TabIndex = 15;
            // 
            // txtMaxParticipants
            // 
            this.txtMaxParticipants.Location = new System.Drawing.Point(180, 410);
            this.txtMaxParticipants.Name = "txtMaxParticipants";
            this.txtMaxParticipants.Size = new System.Drawing.Size(220, 22);
            this.txtMaxParticipants.TabIndex = 16;
            // 
            // txtOrganizerId
            // 
            this.txtOrganizerId.Enabled = false;
            this.txtOrganizerId.Location = new System.Drawing.Point(180, 450);
            this.txtOrganizerId.Name = "txtOrganizerId";
            this.txtOrganizerId.Size = new System.Drawing.Size(220, 22);
            this.txtOrganizerId.TabIndex = 17;
            // 
            // cmbStatus
            // 
            this.cmbStatus.Location = new System.Drawing.Point(180, 330);
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.Size = new System.Drawing.Size(220, 24);
            this.cmbStatus.TabIndex = 14;
            // 
            // dtpEventDate
            // 
            this.dtpEventDate.Location = new System.Drawing.Point(180, 210);
            this.dtpEventDate.Name = "dtpEventDate";
            this.dtpEventDate.Size = new System.Drawing.Size(220, 22);
            this.dtpEventDate.TabIndex = 18;
            // 
            // btnAdd
            // 
            this.btnAdd.BackColor = System.Drawing.Color.Green;
            this.btnAdd.ForeColor = System.Drawing.Color.White;
            this.btnAdd.Location = new System.Drawing.Point(180, 490);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(80, 30);
            this.btnAdd.TabIndex = 19;
            this.btnAdd.Text = "Add";
            this.btnAdd.UseVisualStyleBackColor = false;
            // 
            // btnUpdate
            // 
            this.btnUpdate.BackColor = System.Drawing.Color.Orange;
            this.btnUpdate.ForeColor = System.Drawing.Color.White;
            this.btnUpdate.Location = new System.Drawing.Point(270, 490);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(80, 30);
            this.btnUpdate.TabIndex = 20;
            this.btnUpdate.Text = "Update";
            this.btnUpdate.UseVisualStyleBackColor = false;
            // 
            // btnDelete
            // 
            this.btnDelete.BackColor = System.Drawing.Color.Red;
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.Location = new System.Drawing.Point(360, 490);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(80, 30);
            this.btnDelete.TabIndex = 21;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = false;
            // 
            // btnBack
            // 
            this.btnBack.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(64)))), ((int)(((byte)(251)))));
            this.btnBack.ForeColor = System.Drawing.Color.White;
            this.btnBack.Location = new System.Drawing.Point(459, 490);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(87, 30);
            this.btnBack.TabIndex = 22;
            this.btnBack.Text = "Back";
            this.btnBack.UseVisualStyleBackColor = false;
            // 
            // dgvEvents
            // 
            this.dgvEvents.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvEvents.ColumnHeadersHeight = 29;
            this.dgvEvents.Location = new System.Drawing.Point(450, 90);
            this.dgvEvents.Name = "dgvEvents";
            this.dgvEvents.RowHeadersWidth = 51;
            this.dgvEvents.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvEvents.Size = new System.Drawing.Size(801, 183);
            this.dgvEvents.TabIndex = 23;
            // 
            // OrganizerEventForm
            // 
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(234)))), ((int)(((byte)(246)))));
            this.ClientSize = new System.Drawing.Size(1263, 719);
            this.Controls.Add(this.panelHeader);
            this.Controls.Add(this.lblEventTitle);
            this.Controls.Add(this.lblDescription);
            this.Controls.Add(this.lblDate);
            this.Controls.Add(this.lblVenue);
            this.Controls.Add(this.lblCapacity);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.lblBudget);
            this.Controls.Add(this.lblMaxP);
            this.Controls.Add(this.lblOrganizer);
            this.Controls.Add(this.txtTitle);
            this.Controls.Add(this.txtDescription);
            this.Controls.Add(this.txtVenue);
            this.Controls.Add(this.txtCapacity);
            this.Controls.Add(this.cmbStatus);
            this.Controls.Add(this.txtBudget);
            this.Controls.Add(this.txtMaxParticipants);
            this.Controls.Add(this.txtOrganizerId);
            this.Controls.Add(this.dtpEventDate);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.dgvEvents);
            this.Name = "OrganizerEventForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Manage Events";
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEvents)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}
