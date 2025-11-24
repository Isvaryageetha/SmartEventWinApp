using System;
using System.Data;
using System.Windows.Forms;

namespace SmartEventWinApp
{
    public partial class EventForm : Form
    {
        private User currentUser;

        public EventForm(User user)
        {
            InitializeComponent();
            currentUser = user;

            LoadData();

            dgvEvents.CellClick += dgvEvents_CellClick;
            btnBack.Click += btnBack_Click;
        }

        private void LoadData()
        {
            if (DesignMode) return;

            string sql = "SELECT EventId, Title, Description, EventDate, VenueName, VenueCapacity, Status, Budget, MaxParticipants, OrganizerId FROM Events";
            DataTable dt = DbHelper.ExecuteSelect(sql);
            dgvEvents.DataSource = dt;
            dgvEvents.ClearSelection();
        }


        private void dgvEvents_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            txtTitle.Text = dgvEvents.Rows[e.RowIndex].Cells["Title"].Value.ToString();
            txtDescription.Text = dgvEvents.Rows[e.RowIndex].Cells["Description"].Value.ToString();
            dtpEventDate.Value = Convert.ToDateTime(dgvEvents.Rows[e.RowIndex].Cells["EventDate"].Value);
            txtVenue.Text = dgvEvents.Rows[e.RowIndex].Cells["VenueName"].Value.ToString();
            txtCapacity.Text = dgvEvents.Rows[e.RowIndex].Cells["VenueCapacity"].Value.ToString();
            cmbStatus.SelectedIndex = Convert.ToInt32(dgvEvents.Rows[e.RowIndex].Cells["Status"].Value) - 1;
            txtBudget.Text = dgvEvents.Rows[e.RowIndex].Cells["Budget"].Value.ToString();
            txtMaxParticipants.Text = dgvEvents.Rows[e.RowIndex].Cells["MaxParticipants"].Value.ToString();

        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Hide();
            MainForm mf = new MainForm(currentUser);
            mf.Show();
        }
    }
}
