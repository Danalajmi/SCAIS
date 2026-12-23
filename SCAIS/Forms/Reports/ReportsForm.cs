using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SCAIS
{
    /// <summary>Generates reports and reopens saved snapshots for students and their assigned advisers.</summary>
    public partial class ReportsForm : Form
    {
        /// <summary>Provides the parameterless entry point for the form designer.</summary>
        public ReportsForm() : this(0, false)
        {
            AuthenticatedUserContext.RequireStudent(0);
        }

        /// <summary>Opens report history under the student’s own identity.</summary>
        public ReportsForm(int studentId) : this(studentId, false)
        {
        }

        /// <summary>Checks the entry role before enabling report generation.</summary>
        private ReportsForm(int studentId, bool adviserEntry, StudentSession session = null)
        {
            if (adviserEntry)
                AuthenticatedUserContext.RequireRole(UserRole.Adviser);
            else
                AuthenticatedUserContext.RequireStudent(studentId);
            InitializeComponent();
            student = studentId;
            lblSemester.Text = "Student reports";
            lblSubtitle.Text = student > 0 ? "Student " + student : "Open Reports with a student ID.";
            if (!adviserEntry && student > 0)
            {
                var profile = session?.Profile ?? new StudentRepository().GetProfile(student);
                if (profile != null)
                    lblSubtitle.Text = (session?.FullName ?? profile.FullName) + " · " +
                        profile.SpecializationName + " · Student ID " + student;
            }
            btnGenerateAdvising.Enabled = btnGenerateProgression.Enabled = student > 0;
            ShowHistory(null);
            if (student > 0) Shown += delegate { RefreshHistory(); };
            Round(btnNavDashboard, 6);
            Round(btnNavPlan, 6);
            Round(btnNavProgress, 6);
            Round(btnNavReport, 6);
            Round(lblSemester, 6);
            ReportStyle.SignOut(btnSignOut);
            Round(pnlCard1, 10);
            Round(pnlAdvising, 9);
            Round(btnGenerateAdvising, 7);
            Round(pnlProgression, 9);
            Round(btnGenerateProgression, 7);
            Round(pnlRecent, 10);
            Round(btnViewAdvising, 7);
            Round(btnViewProgression, 7);
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        /// <summary>Builds a rounded path with a diameter that fits the control.</summary>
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

        /// <summary>Updates the control’s rounded region when its dimensions change.</summary>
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

                if (control == pnlAdvising || control == pnlProgression)
                {
                    Color accent = control == pnlAdvising
                        ? Color.FromArgb(37, 102, 202) : Color.FromArgb(23, 124, 98);
                    using (var brush = new SolidBrush(accent))
                        e.Graphics.FillRectangle(brush, 0, 0, 5, control.Height);
                }
            };
        }

        private void lblCard1Value_Click(object sender, EventArgs e)
        {
        }



        private readonly int student;


        /// <summary>Generates an advising snapshot for the current semester context.</summary>
        private void btnGenerateAdvising_Click_1(object sender, EventArgs e)
        {
            RequestReport("Advising", null);
        }

        /// <summary>Requests a fresh progression report.</summary>
        private void btnGenerateProgression_Click(object sender, EventArgs e)
        {
            RequestReport("Progress", null);
        }

        private string requestedKind;
        private ReportSnapshot requestedSnapshot;

        /// <summary>A saved snapshot bypasses generation and must not be saved a second time.</summary>
        private void RequestReport(string kind, ReportSnapshot snapshot)
        {
            requestedKind = kind;
            requestedSnapshot = snapshot;
            Close();
        }

        /// <summary>Stores a generated snapshot under the current role without blocking viewing if storage fails.</summary>
        private static void SaveReport(int student, ReportSnapshot report)
        {
            try
            {
                ReportHistory.Save(student, report);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError(ex.ToString());
                var sql = ex as System.Data.SqlClient.SqlException;
                MessageBox.Show(sql != null && sql.Number == 50001
                    ? "This report was not saved. Check that the student has an assigned adviser."
                    : "Report displayed but not saved. Check Setup.sql and database access.", "Recent reports");
            }
        }

        /// <summary>Reloads recent reports and clears stale links if the query fails.</summary>
        private void RefreshHistory()
        {
            try
            {
                using (var rows = ReportHistory.Recent(student)) ShowHistory(rows);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError(ex.ToString());
                ShowHistory(null);
                lblRecentAdvising.Text = "Unable to load report history.";
            }
        }

        /// <summary>Binds the two most recent snapshots to their view buttons by report ID.</summary>
        private void ShowHistory(System.Data.DataTable rows)
        {
            var titles = new[] {lblRecentAdvising,lblRecentProgression};
            var dates = new[] {lblDateAdvising,lblDateProgression};
            var buttons = new[] {btnViewAdvising,btnViewProgression};
            for (int i=0; i<2; i++)
            {
                bool found = rows != null && i < rows.Rows.Count;
                buttons[i].Visible = dates[i].Visible = found;
                // History is ordered by date, so either slot can hold either report type.
                buttons[i].Tag = found ? rows.Rows[i]["ReportID"] : null;
                titles[i].Text = i == 0 ? "No reports generated yet." : "";
                dates[i].Text = "";
                if (!found) continue;
                var row = rows.Rows[i];
                titles[i].Text = row["Kind"].ToString()=="Advising"
                    ? "Course advising report" : "Student progression report";
                dates[i].Text = row.IsNull("GeneratedDate") ? "Date unavailable" :
                    ((DateTime)row["GeneratedDate"]).ToString("dd MMM yyyy  HH:mm",System.Globalization.CultureInfo.InvariantCulture);
            }
            pnlRuleProgression.Visible = rows != null && rows.Rows.Count > 1;
        }

        /// <summary>Opens the selected snapshot without generating a new history entry.</summary>
        private void ViewSaved(object sender, EventArgs e)
        {
            var button = (Button)sender;
            if (button.Tag == null) return;
            try
            {
                var saved = ReportHistory.Load(student,(int)button.Tag);
                RequestReport(saved.Kind, saved);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError(ex.ToString());
                MessageBox.Show(this,"Unable to open this saved report. Check Setup.sql and database access.");
                RefreshHistory();
            }
        }

        private void pnlRecent_Paint(object sender, PaintEventArgs e)
        {

        }

        public AdviserNavigationTarget NavigationTarget { get; private set; }
        private int adviserContext;

        /// <summary>Verifies the adviser assignment and switches the sidebar to adviser navigation.</summary>
        internal void SetAdviser(int studentId, int adviserId)
        {
            AuthenticatedUserContext.RequireAdviser(adviserId);
            ReportsForm.VerifyAssignment(studentId, adviserId);
            adviserContext = adviserId;
            btnNavPlan.Text = "Advisee Review";
            btnNavProgress.Visible = false;
            btnNavReport.Visible = false;
            btnNavPlan.BackColor = btnNavReport.BackColor;
            btnNavPlan.ForeColor = btnNavReport.ForeColor;
            btnNavPlan.Font = btnNavReport.Font;
            lblRole.Text = "ADVISER";
            lblBreadcrumb.Text = "Academic Advising  /  Student Reports";
        }

        /// <summary>Propagates sign-out to the owning window.</summary>
        private void btnSignOut_Click(object sender, EventArgs e)
        {
            NavigationTarget = AdviserNavigationTarget.SignOut;
            Destination = "SignOut";
            DialogResult = DialogResult.Abort;
            Close();
        }

        /// <summary>Returns to the dashboard for the current role.</summary>
        private void btnNavDashboard_Click(object sender, EventArgs e)
        {
            Destination = "Dashboard";
            NavigationTarget = AdviserNavigationTarget.Dashboard;
            Close();
        }

        /// <summary>Routes students to their plans and advisers to their assigned advisees.</summary>
        private void btnNavPlan_Click(object sender, EventArgs e)
        {
            if (adviserContext > 0) NavigationTarget = AdviserNavigationTarget.AssignedAdvisees;
            else Destination = "Plan";
            Close();
        }

        /// <summary>Requests the academic record through the student navigation flow.</summary>
        private void btnNavProgress_Click(object sender, EventArgs e)
        {
            Destination = "Progress";
            Close();
        }

        public string Destination { get; private set; }

        /// <summary>Refreshes history when Reports is selected again.</summary>
        private void btnNavReport_Click(object sender, EventArgs e)
        {
            if (student > 0) RefreshHistory();
        }

        /// <summary>Opens reports for an assigned advisee and a specific semester.</summary>
        public ReportsForm(int studentId, int adviserId, int semesterId)
            : this(studentId, true)
        {
            AuthenticatedUserContext.RequireAdviser(adviserId);
            if (semesterId <= 0)
                throw new ArgumentOutOfRangeException("semesterId");
            SetAdviser(studentId, adviserId);
        }

        /// <summary>Rejects access unless the student is assigned to the specified adviser.</summary>
        internal static void VerifyAssignment(int studentId, int adviserId)
        {
            if (adviserId <= 0 || studentId <= 0) throw new UnauthorizedAccessException();
            using (var connection = new System.Data.SqlClient.SqlConnection(Properties.Settings.Default.SCAISConnectionString))
            using (var command = connection.CreateCommand())
            {
                command.CommandText = "SELECT 1 FROM dbo.Student WHERE StudentID=@student AND AdviserID=@adviser";
                command.Parameters.Add("@student", System.Data.SqlDbType.Int).Value = studentId;
                command.Parameters.Add("@adviser", System.Data.SqlDbType.Int).Value = adviserId;
                connection.Open();
                if (command.ExecuteScalar() == null) throw new UnauthorizedAccessException();
            }
        }

        /// <summary>Closes history before opening a report. Returning creates a fresh history list.</summary>
        internal static async Task<StudentNavigationTarget> Run(ApplicationWindow window, StudentSession session)
        {
            int studentId = session.StudentId;
            while (true)
            {
                string kind, destination;
                ReportSnapshot snapshot;
                using (var history = new ReportsForm(studentId, false, session))
                {
                    await window.ShowPage(history);
                    destination = history.Destination;
                    kind = history.requestedKind;
                    snapshot = history.requestedSnapshot;
                }
                if (kind == null) return Resolve(destination);
                if (kind == "Advising")
                {
                    using (var page = snapshot == null ? new AdvisingReportForm(studentId) : new AdvisingReportForm(snapshot))
                    {
                        if (snapshot == null) page.Generated += report => SaveReport(studentId, report);
                        await window.ShowPage(page);
                        destination = page.Destination;
                    }
                }
                else
                {
                    using (var page = snapshot == null ? new ProgressReportForm(studentId) : new ProgressReportForm(snapshot))
                    {
                        if (snapshot == null) page.Generated += report => SaveReport(studentId, report);
                        await window.ShowPage(page);
                        destination = page.Destination;
                    }
                }
                if (destination != null) return Resolve(destination);
            }
        }

        /// <summary>Converts report actions to the destinations used by the student session.</summary>
        private static StudentNavigationTarget Resolve(string destination)
        {
            switch (destination)
            {
                case "SignOut": return StudentNavigationTarget.SignOut;
                case "Progress": return StudentNavigationTarget.Progress;
                case "Plan": return StudentNavigationTarget.MyCoursePlan;
                default: return StudentNavigationTarget.Dashboard;
            }
        }

    }
}
