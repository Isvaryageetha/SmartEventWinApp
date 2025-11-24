using System;
using System.Windows.Forms;

namespace SmartEventWinApp
{
    public partial class MainForm : Form
    {
        private User currentUser;

        public MainForm(User user)
        {
            InitializeComponent();
            currentUser = user;

            lblTitle.Text = $"Welcome, {user.Username}!";

            LoadDashboardBasedOnRole();
        }

        private void LoadDashboardBasedOnRole()
        {
            panelSidebar.Controls.Clear();
            panelContent.Controls.Clear();

            // ===================== STUDENT =====================
            if (currentUser.UserType == 3) // Student
            {
                AddMenuButton("View Events", BtnStudentViewEvents_Click);
                AddMenuButton("My Registrations", BtnStudentMyRegistrations_Click);
            }

            // ===================== ADMIN =====================
            else if (currentUser.UserType == 2) // Admin
            {
                AddMenuButton("All Events", BtnAdminViewEvents_Click);
                AddMenuButton("Approve Events", BtnAdminApproveEvents_Click);
                AddMenuButton("Manage Users", BtnAdminManageUsers_Click);
            }

            // ===================== ORGANIZER =====================
            else if (currentUser.UserType == 1) // Organizer
            {
                AddMenuButton("Create Event", BtnOrganizerCreateEvent_Click);
                AddMenuButton("My Events", BtnOrganizerMyEvents_Click);
            }

            // ===================== COMMON =====================
            AddMenuButton("Logout", BtnLogout_Click, true);
        }

        private void AddMenuButton(string text, EventHandler handler, bool dockBottom = false)
        {
            Button btn = new Button
            {
                Text = text,
                Width = panelSidebar.Width - 10,
                Height = 40,
                Font = new System.Drawing.Font("Segoe UI", 10),
                BackColor = System.Drawing.Color.FromArgb(100, 149, 237),
                ForeColor = System.Drawing.Color.White,
                FlatStyle = FlatStyle.Flat
            };

            btn.Click += handler;

            if (dockBottom)
                btn.Dock = DockStyle.Bottom;
            else
                btn.Dock = DockStyle.Top;

            panelSidebar.Controls.Add(btn);
        }

        // ===================== STUDENT =====================
        private void BtnStudentViewEvents_Click(object sender, EventArgs e)
        {
            StudentEventForm sf = new StudentEventForm(currentUser); // Read-only for student
            OpenForm(sf);
        }

        private void BtnStudentMyRegistrations_Click(object sender, EventArgs e)
        {
            StudentRegisterEventForm rf = new StudentRegisterEventForm(currentUser);
            OpenForm(rf);
        }

        // ===================== ADMIN =====================
        private void BtnAdminViewEvents_Click(object sender, EventArgs e)
        {
            EventForm af = new EventForm(currentUser); // Admin full view
            OpenForm(af);
        }

        private void BtnAdminApproveEvents_Click(object sender, EventArgs e)
        {
            AdminApproveEventForm approve = new AdminApproveEventForm();
            OpenForm(approve);
        }

        private void BtnAdminManageUsers_Click(object sender, EventArgs e)
        {
            AdminManageUserForm mf = new AdminManageUserForm();
            OpenForm(mf);
        }

        // ===================== ORGANIZER =====================
        private void BtnOrganizerCreateEvent_Click(object sender, EventArgs e)
        {
            OrganizerEventForm createForm = new OrganizerEventForm(currentUser, "Create");
            OpenForm(createForm);
        }


        private void BtnOrganizerMyEvents_Click(object sender, EventArgs e)
        {
            OrganizerEventForm viewForm = new OrganizerEventForm(currentUser, "View");
            OpenForm(viewForm);
        }

        // ===================== COMMON =====================
        private void BtnLogout_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void OpenForm(Form childForm)
        {
            panelContent.Controls.Clear();
            childForm.TopLevel = false;
            childForm.Dock = DockStyle.Fill;
            panelContent.Controls.Add(childForm);
            childForm.Show();
        }
    }
}
