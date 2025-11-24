using System;
using System.Data;
using System.Windows.Forms;

namespace SmartEventWinApp
{
    public partial class AdminEventListForm : Form
    {
        public AdminEventListForm()
        {
            InitializeComponent();
            LoadEvents();
        }

        private void LoadEvents()
        {
            string sql = "SELECT * FROM Events ORDER BY EventDate DESC";
            DataTable dt = DbHelper.ExecuteSelect(sql);
            dgvEvents.DataSource = dt;
        }
    }
}
