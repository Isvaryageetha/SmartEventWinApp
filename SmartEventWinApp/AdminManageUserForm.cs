using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace SmartEventWinApp
{
    public partial class AdminManageUserForm : Form
    {
        public AdminManageUserForm()
        {
            InitializeComponent();
            LoadUsers();
        }

        private void LoadUsers()
        {
            string sql = "SELECT UserId, Username, Email, UserType FROM Users";
            DataTable dt = DbHelper.ExecuteSelect(sql);
            dgvUsers.DataSource = dt;
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvUsers.SelectedRows.Count == 0)
                return;

            int id = Convert.ToInt32(dgvUsers.SelectedRows[0].Cells["UserId"].Value);

            string sql = "DELETE FROM Users WHERE UserId = @id";
            DbHelper.ExecuteNonQuery(sql, new SqlParameter("@id", id));

            MessageBox.Show("User Deleted");
            LoadUsers();
        }
    }
}
