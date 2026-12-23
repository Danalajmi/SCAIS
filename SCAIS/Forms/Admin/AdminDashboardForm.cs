using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SCAIS
{
    public partial class AdminDashboardForm : Form
    {
        private readonly int administratorId;
        private ManageCoursesForm coursesForm;
        private ManageSpecializationsForm specializationsForm;
        private readonly AdminstrationService service = new AdminstrationService();
        private AdminManagementPresenter presenter;
        private DateTime dashboardRefreshedAt = DateTime.MinValue;
        private bool dashboardNeedsRefresh = true;

        // The parameterless constructor is also used by the Windows Forms Designer.
        public AdminDashboardForm()
        {
            InitializeComponent();
            btnDashboard.Font = btnCatalog.Font;
            // Dashboard metrics use the green value and bold caption defined in the designer.
            // The planning semester is shown as plain text in the dashboard content.
            lblSemester.Visible = false;

            foreach (Button button in new Button[] { btnDashboard, btnCatalog, btnOfferings, btnSpecializations, btnUsers })
                AdminManagementUi.RoundButton(button, false);

            foreach (Button button in new Button[]
            {
                btnManageUsers, btnAssignAdviser,
                btnViewOfferings, btnCourseCatalog, btnManageSpecializations
            })
            {
                AdminManagementUi.CenterActionButton(button);
                AdminManagementUi.RoundButton(button, true);
            }
            ReportStyle.SignOut(btnSignOut);
            AdminManagementUi.CenterActionButton(btnSetOffering);
            AdminManagementUi.RoundButton(btnSetOffering, false);

            foreach (Panel panel in new Panel[]
            {
                pnlOfferedCoursesCard, pnlCatalogCoursesCard, pnlSpecializationCard, pnlSemesterSetup, pnlAccounts
            })
                RoundCard(panel);

            btnDashboard.Click += delegate { NavigateToSection("Dashboard"); };
            btnCatalog.Click += delegate { NavigateToSection("Catalog"); };
            btnOfferings.Click += delegate { NavigateToSection("Offerings"); };
            btnSpecializations.Click += delegate { NavigateToSection("Specializations"); };
            btnCourseCatalog.Click += delegate { NavigateToSection("Catalog"); };
            btnManageSpecializations.Click += delegate { NavigateToSection("Specializations"); };
            btnSetOffering.Click += delegate
            {
                NavigateToSection("Offerings");
                if (coursesForm != null)
                    coursesForm.OpenOfferingEditor(null);
            };
            btnViewOfferings.Click += delegate { NavigateToSection("Offerings"); };
            btnSignOut.Click += delegate { Close(); };
            btnUsers.Click += OpenUserManagement;
            btnManageUsers.Click += OpenUserManagement;
            btnAssignAdviser.Click += OpenUserManagement;

            // Account management requires the authenticated administrator ID.
            btnUsers.Enabled = btnManageUsers.Enabled = btnAssignAdviser.Enabled = false;
            lblPlanningSemester.AutoEllipsis = true;
            lblPlanningSemesterDetails.AutoEllipsis = true;
            UpdateNavigation("Dashboard");
        }

        public AdminDashboardForm(int administratorId) : this()
        {
            if (administratorId <= 0)
                throw new ArgumentOutOfRangeException("administratorId");

            this.administratorId = administratorId;
            btnUsers.Enabled = btnManageUsers.Enabled = btnAssignAdviser.Enabled = true;
            presenter = new AdminManagementPresenter(service, delegate { dashboardNeedsRefresh = true; });
            this.Load += AdminDashboardForm_Load;
        }

        // Every management page shares the dashboard's sidebar, header and authenticated session.
        private void NavigateToSection(string section)
        {
            if (administratorId <= 0) return;
            if (section != "Specializations" && specializationsForm != null && !specializationsForm.DiscardDraft())
                return;

            pnlContent.SuspendLayout();
            try
            {
                CloseOtherSections(section);
                tlpDashboard.Visible = section == "Dashboard";
                if (section == "Catalog" || section == "Offerings")
                {
                    if (coursesForm == null)
                    {
                        coursesForm = new ManageCoursesForm();
                        presenter.Connect(coursesForm);
                        coursesForm.SectionChanged += delegate
                        {
                            UpdateNavigation(coursesForm.CurrentSection);
                        };
                        AddManagementPage(coursesForm);
                    }
                    if (section == "Catalog")
                        coursesForm.ShowCatalog();
                    else
                        coursesForm.ShowOfferings();
                    coursesForm.Show();
                    coursesForm.BringToFront();
                }
                else if (section == "Specializations")
                {
                    if (specializationsForm == null)
                    {
                        specializationsForm = new ManageSpecializationsForm();
                        presenter.Connect(specializationsForm);
                        AddManagementPage(specializationsForm);
                    }
                    specializationsForm.ShowSpecializations();
                    specializationsForm.Show();
                    specializationsForm.BringToFront();
                }
                pnlContent.AutoScrollPosition = Point.Empty;
                UpdateNavigation(section);
                if (section == "Dashboard" &&
                    (dashboardNeedsRefresh || DateTime.UtcNow - dashboardRefreshedAt >= TimeSpan.FromSeconds(15)))
                    RefreshDashboard();
            }
            finally { pnlContent.ResumeLayout(); }
        }

        private void AddManagementPage(Form form)
        {
            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(form);
        }

        /// <summary>Catalog and offerings share a control. Dispose it when another section replaces it.</summary>
        private void CloseOtherSections(string section)
        {
            if (coursesForm != null && section != "Catalog" && section != "Offerings")
            {
                coursesForm.Dispose();
                coursesForm = null;
            }
            if (specializationsForm != null && section != "Specializations")
            {
                specializationsForm.Dispose();
                specializationsForm = null;
            }
        }

        private void UpdateNavigation(string section)
        {
            Color sidebar = Color.FromArgb(16, 37, 57);
            Color selected = Color.FromArgb(33, 62, 85);
            Button current = section == "Catalog" ? btnCatalog :
                section == "Offerings" ? btnOfferings :
                section == "Specializations" ? btnSpecializations : btnDashboard;
            foreach (Button button in new Button[] { btnDashboard, btnCatalog, btnOfferings, btnSpecializations, btnUsers })
            {
                bool active = button == current;
                button.BackColor = active ? selected : sidebar;
                button.ForeColor = active ? Color.White : Color.FromArgb(214, 226, 237);
                button.FlatAppearance.MouseOverBackColor = selected;
                button.FlatAppearance.MouseDownBackColor = selected;
            }

            string title = section == "Catalog" ? "Course catalog" :
                section == "Offerings" ? "Semester offerings" :
                section == "Specializations" ? "Specializations" : "Dashboard";
            lblBreadcrumb.Text = "Academic Advising / " + title;
            Text = "SCAIS - " + title;
        }

        private bool openUsers;

        /// <summary>Ends the dashboard page before opening account management.</summary>
        private void OpenUserManagement(object sender, EventArgs e)
        {
            openUsers = true;
            Close();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (specializationsForm != null && !specializationsForm.DiscardDraft())
            {
                e.Cancel = true;
                openUsers = false;
            }
            base.OnFormClosing(e);
        }

        /// <summary>Returns to the selected administrative section with fresh data.</summary>
        internal static async Task Run(ApplicationWindow window, int administratorId)
        {
            string section = "Dashboard";
            while (true)
            {
                using (var dashboard = new AdminDashboardForm(administratorId))
                {
                    if (section != "Dashboard")
                        dashboard.Load += delegate { dashboard.NavigateToSection(section); };
                    await window.ShowPage(dashboard);
                    if (!dashboard.openUsers) return;
                }
                using (var users = new ManageUsersForm(administratorId))
                {
                    await window.ShowPage(users);
                    if (users.Destination == "SignOut") return;
                    section = users.Destination ?? "Dashboard";
                }
            }
        }

        // Draw panel outlines inside the region so the border is not clipped.
        private static void RoundCard(Panel panel)
        {
            EventHandler apply = delegate
            {
                if (panel.Width <= 16 || panel.Height <= 16) return;
                using (GraphicsPath outline = AdminManagementUi.RoundedPath(0, 0, panel.Width, panel.Height, 8))
                    panel.Region = new Region(outline);
            };
            panel.SizeChanged += apply;
            apply(panel, EventArgs.Empty);

            panel.Paint += delegate(object sender, PaintEventArgs e)
            {
                if (panel.Width <= 16 || panel.Height <= 16) return;
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (GraphicsPath outline = AdminManagementUi.RoundedPath(1, 1, panel.Width - 3, panel.Height - 3, 7))
                using (Pen border = new Pen(AdminManagementUi.Border))
                    e.Graphics.DrawPath(border, outline);
            };
        }

        private void btnCatalog_Click(object sender, EventArgs e)
        {

        }

        private void AdminDashboardForm_Load(object sender, EventArgs e)
        {
            RefreshDashboard();
        }

        // Refresh on entry when data has changed or the short-lived dashboard snapshot expires.
        private void RefreshDashboard()
        {
            try
            {
                AdminDashboardData data = service.LoadDashboard();
                if (presenter != null) presenter.RememberPlanningSemester(data);
                lblSpecializationCount.Text = data.SpecializationCount.ToString();
                lblCatalogCoursesCount.Text = data.CatalogCourseCount.ToString();
                bool hasSemester = data.SemesterId > 0;
                lblOfferedCoursesCount.Text = hasSemester ? data.OfferedCourseCount.ToString() : "—";
                lblSemesterSetupDescription.Text = "Set up and manage courses for the planning semester.";
                lblPlanningSemester.Text = hasSemester
                    ? data.SemesterName + " · " + data.AcademicYear
                    : "No planning semester";
                lblPlanningSemesterDetails.Text = hasSemester
                    ? "Manage which courses are offered in this semester."
                    : "Define a semester before scheduling courses.";
                btnSetOffering.Enabled = hasSemester;
                dashboardRefreshedAt = DateTime.UtcNow;
                dashboardNeedsRefresh = false;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);
                dashboardNeedsRefresh = true;
                lblSemesterSetupDescription.Text = "Semester data unavailable.";
                lblOfferedCoursesCount.Text = lblCatalogCoursesCount.Text = lblSpecializationCount.Text = "—";
                lblPlanningSemester.Text = "Dashboard data unavailable";
                lblPlanningSemesterDetails.Text = "Refresh the dashboard after checking the database.";
                btnSetOffering.Enabled = false;
                MessageBox.Show(this, "Unable to load dashboard data: " + ex.Message,
                    "SCAIS", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
