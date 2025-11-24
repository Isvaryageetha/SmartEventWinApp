using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace SmartEventWinApp
{
    public partial class OrganizerEventForm : Form
    {
        private User currentUser;
        private string mode; // "Create" or "View"

        // Parameterless constructor for Designer
        public OrganizerEventForm()
        {
            InitializeComponent();
        }

        // Runtime constructor with User
        public OrganizerEventForm(User user, string formMode = "View") : this()
        {
            currentUser = user;
            mode = formMode;

            SetupFormByMode();
            LoadData();

            // Event handlers
            dgvEvents.CellClick += dgvEvents_CellClick;
            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnBack.Click += btnBack_Click;
        }

        private void SetupFormByMode()
        {
            txtOrganizerId.Text = currentUser.UserId.ToString();
            txtOrganizerId.Enabled = false;

            if (mode == "Create")
            {
                btnUpdate.Visible = false;
                btnDelete.Visible = false;
            }
            else if (mode == "View")
            {
                btnAdd.Visible = false;
            }
        }

        private void LoadData()
        {
            if (mode == "View")
            {
                try
                {
                    string sql = @"SELECT EventId, Title, Description, EventDate, VenueName, 
                                   VenueCapacity, Status, Budget, MaxParticipants 
                                   FROM Events 
                                   WHERE OrganizerId=@orgId";

                    DataTable dt = DbHelper.ExecuteSelect(sql, new SqlParameter("@orgId", currentUser.UserId));
                    dgvEvents.DataSource = dt;
                    dgvEvents.ClearSelection();
                    ClearFields();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading events: " + ex.Message);
                }
            }
        }

        private void ClearFields()
        {
            txtTitle.Text = "";
            txtDescription.Text = "";
            dtpEventDate.Value = DateTime.Now;
            txtVenue.Text = "";
            txtCapacity.Text = "";
            cmbStatus.SelectedIndex = -1;
            txtBudget.Text = "";
            txtMaxParticipants.Text = "";
            dgvEvents.ClearSelection();
        }

        private void dgvEvents_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvEvents.Rows[e.RowIndex];
                txtTitle.Text = row.Cells["Title"].Value.ToString();
                txtDescription.Text = row.Cells["Description"].Value.ToString();
                dtpEventDate.Value = Convert.ToDateTime(row.Cells["EventDate"].Value);
                txtVenue.Text = row.Cells["VenueName"].Value.ToString();
                txtCapacity.Text = row.Cells["VenueCapacity"].Value.ToString();
                cmbStatus.SelectedIndex = Convert.ToInt32(row.Cells["Status"].Value) - 1;
                txtBudget.Text = row.Cells["Budget"].Value.ToString();
                txtMaxParticipants.Text = row.Cells["MaxParticipants"].Value.ToString();
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                string sql = @"INSERT INTO Events
                               (Title, Description, EventDate, VenueName, VenueCapacity, Status, Budget, MaxParticipants, OrganizerId)
                               VALUES
                               (@title, @desc, @date, @venue, @cap, @status, @budget, @maxP, @org)";

                SqlParameter[] p =
                {
                    new SqlParameter("@title", txtTitle.Text),
                    new SqlParameter("@desc", txtDescription.Text),
                    new SqlParameter("@date", dtpEventDate.Value),
                    new SqlParameter("@venue", txtVenue.Text),
                    new SqlParameter("@cap", Convert.ToInt32(txtCapacity.Text)),
                    new SqlParameter("@status", Convert.ToInt32(cmbStatus.SelectedIndex + 1)),
                    new SqlParameter("@budget", Convert.ToDecimal(txtBudget.Text)),
                    new SqlParameter("@maxP", Convert.ToInt32(txtMaxParticipants.Text)),
                    new SqlParameter("@org", currentUser.UserId)
                };

                int rows = DbHelper.ExecuteNonQuery(sql, p);
                if (rows > 0)
                {
                    MessageBox.Show("Event Added Successfully!");
                    ClearFields();
                    LoadData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvEvents.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select an event to update.");
                return;
            }

            int id = Convert.ToInt32(dgvEvents.SelectedRows[0].Cells["EventId"].Value);

            try
            {
                string sql = @"UPDATE Events SET
                               Title=@title,
                               Description=@desc,
                               EventDate=@date,
                               VenueName=@venue,
                               VenueCapacity=@cap,
                               Status=@status,
                               Budget=@budget,
                               MaxParticipants=@maxP
                               WHERE EventId=@id AND OrganizerId=@org";

                SqlParameter[] p =
                {
                    new SqlParameter("@title", txtTitle.Text),
                    new SqlParameter("@desc", txtDescription.Text),
                    new SqlParameter("@date", dtpEventDate.Value),
                    new SqlParameter("@venue", txtVenue.Text),
                    new SqlParameter("@cap", Convert.ToInt32(txtCapacity.Text)),
                    new SqlParameter("@status", Convert.ToInt32(cmbStatus.SelectedIndex + 1)),
                    new SqlParameter("@budget", Convert.ToDecimal(txtBudget.Text)),
                    new SqlParameter("@maxP", Convert.ToInt32(txtMaxParticipants.Text)),
                    new SqlParameter("@id", id),
                    new SqlParameter("@org", currentUser.UserId)
                };

                int rows = DbHelper.ExecuteNonQuery(sql, p);
                if (rows > 0)
                {
                    MessageBox.Show("Event Updated Successfully!");
                    LoadData();
                    ClearFields();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvEvents.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select an event to delete.");
                return;
            }

            int id = Convert.ToInt32(dgvEvents.SelectedRows[0].Cells["EventId"].Value);

            if (MessageBox.Show("Are you sure you want to delete?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.No)
                return;

            try
            {
                string sql = "DELETE FROM Events WHERE EventId=@id AND OrganizerId=@org";
                SqlParameter[] p =
                {
                    new SqlParameter("@id", id),
                    new SqlParameter("@org", currentUser.UserId)
                };

                int rows = DbHelper.ExecuteNonQuery(sql, p);
                if (rows > 0)
                {
                    MessageBox.Show("Event Deleted Successfully!");
                    LoadData();
                    ClearFields();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
