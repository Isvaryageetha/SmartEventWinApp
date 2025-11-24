using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace SmartEventWinApp
{
    public partial class AdminApproveEventForm : Form
    {
        public AdminApproveEventForm()
        {
            InitializeComponent();
            LoadPendingEvents();
        }

        private void LoadPendingEvents()
        {
            string sql = "SELECT EventId, Title, OrganizerId, Status FROM Events WHERE Status = 1";
            // status 1 = Pending

            DataTable dt = DbHelper.ExecuteSelect(sql);
            dgvPending.DataSource = dt;
        }

        private void btnApprove_Click(object sender, EventArgs e)
        {
            if (dgvPending.SelectedRows.Count == 0)
                return;

            int id = Convert.ToInt32(dgvPending.SelectedRows[0].Cells["EventId"].Value);

            string sql = "UPDATE Events SET Status = 2 WHERE EventId = @id"; // 2 = Approved
            DbHelper.ExecuteNonQuery(sql, new SqlParameter("@id", id));

            MessageBox.Show("Approved!");
            LoadPendingEvents();
        }

        private void btnReject_Click(object sender, EventArgs e)
        {
            if (dgvPending.SelectedRows.Count == 0)
                return;

            int id = Convert.ToInt32(dgvPending.SelectedRows[0].Cells["EventId"].Value);

            string sql = "UPDATE Events SET Status = 3 WHERE EventId = @id"; // 3 = Rejected
            DbHelper.ExecuteNonQuery(sql, new SqlParameter("@id", id));

            MessageBox.Show("Rejected!");
            LoadPendingEvents();
        }
    }
}
