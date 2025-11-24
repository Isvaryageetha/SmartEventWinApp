using System;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace SmartEventWinApp
{
    public partial class RegisterForm : Form
    {
        public RegisterForm()
        {
            InitializeComponent();
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            string email = txtEmail.Text.Trim();
            string pass = txtPassword.Text.Trim();
            int typeIndex = cmbType.SelectedIndex;

            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(pass) || typeIndex < 0)
            {
                MessageBox.Show("Please fill all fields.", "Missing Fields", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Basic email validation
            if (!email.Contains("@") || email.Length < 5)
            {
                MessageBox.Show("Enter a valid email address.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Check if user already exists
            if (UserRepository.GetByEmail(email) != null)
            {
                MessageBox.Show("Email already registered. Please login.", "Duplicate Email", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Map dropdown to user type
            byte userType = (byte)(typeIndex + 1);
            // 0 -> 1 Admin
            // 1 -> 2 Organizer
            // 2 -> 3 Student

            // Save to database directly
            string sql = @"INSERT INTO Users (Username, Email, PasswordHash, UserType)
                           VALUES (@name, @email, @pass, @type)";

            SqlParameter[] p =
            {
                new SqlParameter("@name", name),
                new SqlParameter("@email", email),
                new SqlParameter("@pass", SecurityHelper.HashPassword(pass)),
                new SqlParameter("@type", userType)
            };

            int rows = DbHelper.ExecuteNonQuery(sql, p);

            if (rows > 0)
            {
                MessageBox.Show("Account Created Successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoginForm lf = new LoginForm();
                lf.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Error while creating account.", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            LoginForm lf = new LoginForm();
            lf.Show();
            this.Hide();
        }
    }
}
