using System;
using System.Windows.Forms;

namespace SmartEventWinApp
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string pass = txtPassword.Text;

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(pass))
            {
                MessageBox.Show("Please enter email and password.", "Missing Fields", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var user = UserRepository.GetByEmail(email);
            if (user == null)
            {
                MessageBox.Show("No account found with this email.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string hashed = SecurityHelper.HashPassword(pass);
            if (user.PasswordHash != hashed)
            {
                MessageBox.Show("Invalid password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Success: open MainForm and pass user
            MessageBox.Show($"Welcome {user.Username}!", "Login Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
            MainForm mf = new MainForm(user);
            mf.Show();
            this.Hide();
            
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            RegisterForm rf = new RegisterForm();
            rf.Show();
            this.Hide();
           
        }
    }
}
