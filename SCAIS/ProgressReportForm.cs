using System.Data;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SCAIS
{
    public partial class ProgressReportForm : Form
    {
        public ProgressReportForm()
        {
            AuthenticatedUserContext.RequireReportRole();
            InitializeComponent();
            Round(btnSavePdf, 7);
            Round(btnNavDashboard, 6);
            Round(btnNavPlan, 6);
            Round(btnNavProgress, 6);
            Round(btnNavReport, 6);
            Round(lblSemester, 6);
            Round(btnSignOut, 7);
            Round(pnlProgress, 9);
            StartPosition = FormStartPosition.CenterScreen;
            lblSemester.Text = "All semesters";
            ShowNotice("Open this report with a student ID to load courses.");
        }

        public ProgressReportForm(int studentID) : this()
        {
            lblSubtitle.Text = "Student " + studentID;
            Shown += delegate
            {
                try
                {
                    LoadProgress(studentID);
                }
                catch (UnauthorizedAccessException)
                {
                    MessageBox.Show(
                        this,
                        "This report is not available for the selected student.",
                        "Access denied",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    Close();
                }
            };
        }

        public void LoadProgress(int studentID)
        {
            AuthenticatedUserContext.RequireReportAccess(
                studentID, adviserContext);
            lblSubtitle.Text = "Student " + studentID;
            try
            {
                var director = new ReportDirector();
                director.SetBuilder(new ProgressReportBuilder());
                var saved = director.ConstructReport(studentID).Snapshot;
                lblSubtitle.Text = saved.Get("Subtitle");
                using (var rows = saved.Courses()) DisplayCourses(rows);
                if (Generated != null) Generated(saved);
            }
            catch (System.Data.Common.DbException ex)
            {
                System.Diagnostics.Trace.TraceError(ex.ToString());
                ShowNotice("Unable to load courses. Check the database connection and reopen the report.");
            }
        }

        internal event Action<ReportSnapshot> Generated;

        internal ProgressReportForm(ReportSnapshot saved) : this()
        {
            lblSubtitle.Text = saved.Get("Subtitle");
            using (var rows = saved.Courses()) DisplayCourses(rows);
        }

        private void ClearCourses()
        {
            flowCourses.AutoScrollPosition = Point.Empty;
            while (flowCourses.Controls.Count > 0)
                flowCourses.Controls[flowCourses.Controls.Count - 1].Dispose();
        }

        private void ShowNotice(string message)
        {
            btnSavePdf.Enabled = false;
            ClearCourses();
            flowCourses.Controls.Add(new Label {
                Text = message, TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(flowCourses.ClientSize.Width, 60),
                Margin = Padding.Empty, ForeColor = lblSubtitle.ForeColor, Font = lblSubtitle.Font
            });
        }

        public void DisplayCourses(DataTable courses)
        {
            if (courses.Rows.Count == 0)
            {
                ShowNotice("No curriculum courses found for this student.");
                return;
            }

            pdfRows = ReportPdf.Courses(courses);
            btnSavePdf.Enabled = true;
            flowCourses.SuspendLayout();
            try
            {
                ClearCourses();
                int height = (int)Math.Round(pnlHeader.Height * 55.0 / 40);
                int width = flowCourses.Width;
                if (courses.Rows.Count * height > flowCourses.Height)
                    width -= SystemInformation.VerticalScrollBarWidth + 2;

                foreach (DataRow course in courses.Rows)
                {
                    var row = new Panel {
                        Size = new Size(width, height), Margin = Padding.Empty,
                        BackColor = flowCourses.Controls.Count % 2 == 0
                            ? Color.White : Color.FromArgb(248,250,252)
                    };
                    string title = course["CourseCode"] + " · " + course["Title"];
                    Cell(row, lblCourse0, title, btnNavReport.Font);
                    Cell(row, lblTerm0, course["Term"].ToString(), btnNavPlan.Font);
                    Cell(row, lblCredits0, course["Credits"].ToString(), btnNavPlan.Font);
                    string status = course["Status"].ToString().Trim();
                    var badge = Cell(row, lblStatus0, status.Length == 0 ? "Pending" : status, lblInstitute.Font);
                    badge.TextAlign = ContentAlignment.MiddleCenter;
                    badge.Height = height / 2;
                    badge.Top = (height - badge.Height) / 2;
                    badge.Width = Math.Min(badge.Width, TextRenderer.MeasureText(badge.Text, badge.Font).Width + 16);
                    switch (badge.Text.Replace(" ", "").ToLowerInvariant())
                    {
                        case "completed":
                            badge.BackColor = Color.FromArgb(221,243,236);
                            badge.ForeColor = Color.FromArgb(0,108,96);
                            break;
                        case "inprogress":
                            badge.BackColor = Color.FromArgb(225,237,252);
                            badge.ForeColor = Color.FromArgb(24,76,147);
                            break;
                        default:
                            badge.BackColor = Color.FromArgb(234,241,246);
                            badge.ForeColor = lblSubtitle.ForeColor;
                            break;
                    }
                    Round(badge, 6);
                    flowCourses.Controls.Add(row);
                }
            }
            finally { flowCourses.ResumeLayout(true); }
        }

        private Label Cell(Panel row, Label header, string text, Font font)
        {
            var label = new Label {
                Text = text, Font = font, ForeColor = lblTitle.ForeColor,
                Left = header.Left, Height = row.Height,
                Width = Math.Min(header.Width, row.Width - header.Left),
                UseMnemonic = false, AutoEllipsis = true, TextAlign = ContentAlignment.MiddleLeft
            };
            row.Controls.Add(label);
            return label;
        }

        private static GraphicsPath Outline(int width, int height, int radius)
        {
            int d = Math.Min(2 * radius, Math.Min(width, height));
            var path = new GraphicsPath();
            path.AddArc(0, 0, d, d, 180, 90);
            path.AddArc(width - d, 0, d, d, 270, 90);
            path.AddArc(width - d, height - d, d, d, 0, 90);
            path.AddArc(0, height - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        private void Round(Control control, int radius)
        {
            EventHandler resize = delegate
            {
                if (control.Width < 2 || control.Height < 2) return;
                using (var path = Outline(control.Width, control.Height, radius))
                    control.Region = new Region(path);
            };
            control.SizeChanged += resize;
            resize(control, EventArgs.Empty);
            if (!(control is Panel) && control != btnSignOut) return;

            control.Paint += delegate(object sender, PaintEventArgs e)
            {
                if (control.Width < 2 || control.Height < 2) return;
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var path = Outline(control.Width - 1, control.Height - 1, radius))
                using (var pen = new Pen(Color.FromArgb(220, 228, 235)))
                    e.Graphics.DrawPath(pen, path);
            };
        }

        public AdviserNavigationTarget NavigationTarget { get; private set; }
        private int adviserContext;

        internal void SetAdviser(int studentId, int adviserId)
        {
            AuthenticatedUserContext.RequireAdviser(adviserId);
            ReportsForm.VerifyAssignment(studentId, adviserId);
            adviserContext = adviserId;
            btnNavPlan.Text = "Advisee review";
            btnNavProgress.Visible = false;
            btnNavReport.Location = btnNavProgress.Location;
            lblRole.Text = "ADVISER";
            lblBreadcrumb.Text = "Academic Advising  /  Progression Report";
        }

        private void btnSignOut_Click(object sender, EventArgs e)
        {
            NavigationTarget = AdviserNavigationTarget.SignOut;
            Destination = "SignOut";
            if (adviserContext == 0) AdviserDashboardForm.ReturnToLogin(Owner);
            DialogResult = DialogResult.Abort;
            Close();
        }

        private void btnNavDashboard_Click(object sender, EventArgs e)
        {
            Destination = "Dashboard";
            NavigationTarget = AdviserNavigationTarget.Dashboard;
            Close();
        }

        private void btnNavPlan_Click(object sender, EventArgs e)
        {
            if (adviserContext > 0) NavigationTarget = AdviserNavigationTarget.AssignedAdvisees;
            else Destination = "Plan";
            Close();
        }

        private void btnNavProgress_Click(object sender, EventArgs e)
        {
            Destination = "Progress";
            Close();
        }

        public string Destination { get; private set; }

        public ProgressReportForm(int studentId, int adviserId) : this(studentId)
        {
            SetAdviser(studentId, adviserId);
        }

        private void btnNavReport_Click(object sender, EventArgs e)
        {
            Close();
        }

        private ReportPdf.Content pdfRows;

        private void btnSavePdf_Click(object sender, EventArgs e)
        {
            if (pdfRows != null)
                ReportPdf.Save(this, "ProgressionReport", lblTitle.Text, lblSubtitle.Text, pdfRows);
        }
    }
}
