using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace SmartEventWinApp
{
    public partial class StudentRegisterEventForm : Form
    {
        private User currentUser;

        public StudentRegisterEventForm(User user)
        {
            InitializeComponent();
            currentUser = user;

            LoadAvailableEvents();
            lblStudentName.Text = $"Student: {currentUser.Username}";
        }

        // Load all events into DataGridView
        private void LoadAvailableEvents()
        {
            string sql = @"SELECT EventId, Title, Description, EventDate, VenueName, MaxParticipants, Status
                           FROM Events
                           WHERE Status <> 'Completed'"; // Only upcoming/pending events
            DataTable dt = DbHelper.ExecuteSelect(sql);
            dgvEvents.DataSource = dt;
            dgvEvents.ClearSelection();
        }

        // Register button click
        private void btnRegister_Click(object sender, EventArgs e)
        {
            if (dgvEvents.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an event to register.", "No Event Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int eventId = Convert.ToInt32(dgvEvents.SelectedRows[0].Cells["EventId"].Value);

            // Check if already registered
            string checkSql = "SELECT COUNT(*) FROM Registrations WHERE EventId=@eventId AND UserId=@userId";
            SqlParameter[] checkParams =
            {
                new SqlParameter("@eventId", eventId),
                new SqlParameter("@userId", currentUser.UserId)
            };

            int exists = Convert.ToInt32(DbHelper.ExecuteScalar(checkSql, checkParams));

            if (exists > 0)
            {
                MessageBox.Show("You are already registered for this event.", "Duplicate Registration", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Insert registration
            string insertSql = @"INSERT INTO Registrations (EventId, UserId, Status)
                                 VALUES (@eventId, @userId, 'Pending')";
            SqlParameter[] insertParams =
            {
                new SqlParameter("@eventId", eventId),
                new SqlParameter("@userId", currentUser.UserId)
            };

            int rows = DbHelper.ExecuteNonQuery(insertSql, insertParams);

            if (rows > 0)
            {
                MessageBox.Show("Registration successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadAvailableEvents();
            }
            else
            {
                MessageBox.Show("Error while registering.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Back button
        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Hide();
            MainForm mf = new MainForm(currentUser);
            mf.Show();
        }
    }
}
