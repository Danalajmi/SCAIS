using System;
using System.Drawing;
using System.Drawing.Drawing2D;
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
        private int? unpublishedOfferingId;
        private int unpublishedOfferingCount;
        private DateTime dashboardRefreshedAt = DateTime.MinValue;
        private bool dashboardNeedsRefresh = true;

        // The parameterless constructor is also used by the Windows Forms Designer.
        public AdminDashboardForm()
        {
            InitializeComponent();
            ReportStyle.Metric(lblPublishedTitle, lblPublishedCount);
            ReportStyle.Metric(lblDraftTitle, lblDraftCount);
            ReportStyle.Metric(lblSpecializationTitle, lblSpecializationCount);
            // The planning semester is shown as plain text in the dashboard content.
            lblSemester.Visible = false;

            foreach (Button button in new Button[] { btnDashboard, btnCatalog, btnOfferings, btnSpecializations, btnUsers })
                AdminManagementUi.RoundButton(button, false);

            foreach (Button button in new Button[]
            {
                btnSignOut, btnManageUsers, btnAssignAdviser,
                btnViewOfferings, btnCourseCatalog, btnManageSpecializations
            })
                AdminManagementUi.RoundButton(button, true);
            AdminManagementUi.RoundButton(btnReviewDraft, false);

            foreach (Panel panel in new Panel[]
            {
                pnlPublishedCard, pnlDraftCard, pnlSpecializationCard, pnlSemesterSetup, pnlAccounts
            })
                RoundCard(panel);

            btnDashboard.Click += delegate { NavigateToSection("Dashboard"); };
            btnCatalog.Click += delegate { NavigateToSection("Catalog"); };
            btnOfferings.Click += delegate { NavigateToSection("Offerings"); };
            btnSpecializations.Click += delegate { NavigateToSection("Specializations"); };
            btnCourseCatalog.Click += delegate { NavigateToSection("Catalog"); };
            btnManageSpecializations.Click += delegate { NavigateToSection("Specializations"); };
            btnReviewDraft.Click += delegate
            {
                NavigateToSection("Offerings");
                // With several unpublished offerings, let the administrator choose from the list.
                if (coursesForm != null && unpublishedOfferingCount <= 1)
                    coursesForm.OpenOfferingEditor(unpublishedOfferingId);
            };
            btnViewOfferings.Click += delegate { NavigateToSection("Offerings"); };
            btnSignOut.Click += delegate { Close(); };
            btnUsers.Click += OpenUserManagement;
            btnManageUsers.Click += OpenUserManagement;
            btnAssignAdviser.Click += OpenUserManagement;

            // Account management requires the authenticated administrator ID.
            btnUsers.Enabled = btnManageUsers.Enabled = btnAssignAdviser.Enabled = false;
            lblDraftTitle.Text = "Unpublished offerings";
            lblDraftHint.Text = "Not available to students";
            lblDraftCourse.AutoEllipsis = true;
            lblDraftCourseDetails.AutoEllipsis = true;
            lblDraftStatus.Left -= 22;
            lblDraftStatus.Width += 22;
            lblSemesterSetupDescription.Text = "Review unpublished offerings and prepare the semester for the student planner.";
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
        internal static void Run(int administratorId)
        {
            string section = "Dashboard";
            while (true)
            {
                using (var dashboard = new AdminDashboardForm(administratorId))
                {
                    if (section != "Dashboard")
                        dashboard.Load += delegate { dashboard.NavigateToSection(section); };
                    dashboard.ShowDialog();
                    if (!dashboard.openUsers) return;
                }
                using (var users = new ManageUsersForm(administratorId))
                {
                    users.ShowDialog();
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
                bool hasSemester = data.SemesterId > 0;
                lblSemesterSetupDescription.Text = hasSemester
                    ? data.SemesterName + " · " + data.AcademicYear + " — Review unavailable offerings."
                    : "Define a semester before scheduling courses.";
                lblPublishedCount.Text = hasSemester ? data.PublishedOfferings.ToString() : "—";
                lblDraftCount.Text = hasSemester ? data.UnavailableOfferings.ToString() : "—";
                unpublishedOfferingId = data.UnavailableOfferingId;
                unpublishedOfferingCount = data.UnavailableOfferings;
                bool multiple = unpublishedOfferingCount > 1;
                lblDraftCourse.Text = multiple ? unpublishedOfferingCount + " unpublished offerings" :
                    unpublishedOfferingId.HasValue ? data.UnavailableCourse : "No unpublished offering";
                lblDraftCourseDetails.Text = hasSemester
                    ? (multiple ? "Select an offering from the list to review." :
                        unpublishedOfferingId.HasValue ? "Not available in the student planner" : "Create or review semester offerings.")
                    : "Define a semester before scheduling courses.";
                lblDraftStatus.Visible = unpublishedOfferingCount > 0;
                lblDraftStatus.Text = multiple ? unpublishedOfferingCount + " total" : "Unpublished";
                btnReviewDraft.Text = multiple ? "Review offerings" :
                    unpublishedOfferingId.HasValue ? "Review offering" : "Set offering";
                dashboardRefreshedAt = DateTime.UtcNow;
                dashboardNeedsRefresh = false;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);
                unpublishedOfferingId = null;
                unpublishedOfferingCount = 0;
                dashboardNeedsRefresh = true;
                lblSemesterSetupDescription.Text = "Semester data unavailable.";
                lblPublishedCount.Text = lblDraftCount.Text = lblSpecializationCount.Text = "—";
                lblDraftCourse.Text = "Dashboard data unavailable";
                lblDraftCourseDetails.Text = "Refresh the dashboard after checking the database.";
                lblDraftStatus.Visible = false;
                btnReviewDraft.Text = "Set offering";
                MessageBox.Show(this, "Unable to load dashboard data: " + ex.Message,
                    "SCAIS", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
