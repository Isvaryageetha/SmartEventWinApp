using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace SmartEventWinApp
{
    public partial class StudentEventForm : Form
    {
        private User currentUser;

        public StudentEventForm(User user)
        {
            InitializeComponent();
            currentUser = user;

            LoadData();
        }

        private void LoadData()
        {
            string sql = "SELECT EventId, Title, Description, EventDate, VenueName, VenueCapacity, Status, Budget, MaxParticipants FROM Events";
            DataTable dt = DbHelper.ExecuteSelect(sql);
            dgvEvents.DataSource = dt;
            dgvEvents.ClearSelection();
            ClearFields();
        }

        private void dgvEvents_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtTitle.Text = dgvEvents.Rows[e.RowIndex].Cells["Title"].Value.ToString();
                txtDescription.Text = dgvEvents.Rows[e.RowIndex].Cells["Description"].Value.ToString();
                dtpEventDate.Value = Convert.ToDateTime(dgvEvents.Rows[e.RowIndex].Cells["EventDate"].Value);
                txtVenue.Text = dgvEvents.Rows[e.RowIndex].Cells["VenueName"].Value.ToString();
                txtCapacity.Text = dgvEvents.Rows[e.RowIndex].Cells["VenueCapacity"].Value.ToString();
                cmbStatus.SelectedIndex = Convert.ToInt32(dgvEvents.Rows[e.RowIndex].Cells["Status"].Value) - 1;
                txtBudget.Text = dgvEvents.Rows[e.RowIndex].Cells["Budget"].Value.ToString();
                txtMaxParticipants.Text = dgvEvents.Rows[e.RowIndex].Cells["MaxParticipants"].Value.ToString();
            }
        }

        private void ClearFields()
        {
            txtTitle.Text = "";
            txtDescription.Text = "";
            txtVenue.Text = "";
            txtCapacity.Text = "";
            txtBudget.Text = "";
            txtMaxParticipants.Text = "";
            cmbStatus.SelectedIndex = -1;
            dtpEventDate.Value = DateTime.Now;
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            MainForm mf = new MainForm(currentUser);
            mf.Show();
            this.Hide();
        }
    }
}
