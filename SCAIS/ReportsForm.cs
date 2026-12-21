using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SCAIS
{
    public partial class ReportsForm : Form
    {
        public ReportsForm() : this(0) { }

        public ReportsForm(int studentId)
        {
            InitializeComponent();
            student = studentId;
            lblSemester.Text = "Student reports";
            lblSubtitle.Text = student > 0 ? "Student " + student : "Open Reports with a student ID.";
            btnGenerateAdvising.Enabled = btnGenerateProgression.Enabled = student > 0;
            btnViewAdvising.Click += ViewSaved;
            btnViewProgression.Click += ViewSaved;
            btnNavDashboard.Click += delegate
            {
                NavigationTarget = AdviserNavigationTarget.Dashboard;
                Close();
            };
            btnNavPlan.Click += delegate
            {
                NavigationTarget = AdviserNavigationTarget.AssignedAdvisees;
                Close();
            };
            btnNavReport.Click += delegate { Close(); };
            btnSignOut.Click += delegate
            {
                NavigationTarget = AdviserNavigationTarget.SignOut;
                Close();
            };
            ShowHistory(null);
            if (student > 0) Shown += delegate { RefreshHistory(); };
            Round(btnNavDashboard, 6);
            Round(btnNavPlan, 6);
            Round(btnNavReport, 6);
            Round(lblSemester, 6);
            Round(btnSignOut, 7);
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
        private int adviserId;
        private int semesterId;
        public AdviserNavigationTarget NavigationTarget { get; private set; }

        private void btnGenerateAdvising_Click_1(object sender, EventArgs e)
        {
            using (var report = adviserId > 0
                ? new AdvisingReportForm(student, adviserId, semesterId)
                : new AdvisingReportForm(student))
            {
                report.Generated += SaveReport;
                report.ShowDialog(this);
                if (PropagateNavigation(report))
                {
                    return;
                }
            }
            RefreshHistory();
        }

        private void btnGenerateProgression_Click(object sender, EventArgs e)
        {
            using (var report = adviserId > 0
                ? new ProgressReportForm(student, adviserId)
                : new ProgressReportForm(student))
            {
                report.Generated += SaveReport;
                report.ShowDialog(this);
                if (PropagateNavigation(report))
                {
                    return;
                }
            }
            RefreshHistory();
        }

        private void SaveReport(ReportSnapshot report)
        {
            try
            {
                if (adviserId > 0)
                {
                    ReportHistory.SaveForAdviser(
                        student,
                        adviserId,
                        report);
                }
                else
                {
                    ReportHistory.Save(student,report);
                }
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

        private void RefreshHistory()
        {
            try
            {
                using (var rows = adviserId > 0
                    ? ReportHistory.RecentForAdviser(student, adviserId)
                    : ReportHistory.Recent(student))
                {
                    ShowHistory(rows);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError(ex.ToString());
                ShowHistory(null);
                lblRecentAdvising.Text = "Unable to load report history.";
            }
        }

        private void ShowHistory(System.Data.DataTable rows)
        {
            var titles = new[] {lblRecentAdvising,lblRecentProgression};
            var dates = new[] {lblDateAdvising,lblDateProgression};
            var buttons = new[] {btnViewAdvising,btnViewProgression};
            for (int i=0; i<2; i++)
            {
                bool found = rows != null && i < rows.Rows.Count;
                buttons[i].Visible = dates[i].Visible = found;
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

        private void ViewSaved(object sender, EventArgs e)
        {
            var button = (Button)sender;
            if (button.Tag == null) return;
            try
            {
                var saved = adviserId > 0
                    ? ReportHistory.LoadForAdviser(
                        student,
                        (int)button.Tag,
                        adviserId)
                    : ReportHistory.Load(student,(int)button.Tag);
                using (Form report = saved.Kind == "Advising"
                    ? (Form)new AdvisingReportForm(saved) : new ProgressReportForm(saved))
                {
                    report.ShowDialog(this);
                    PropagateNavigation(report);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError(ex.ToString());
                MessageBox.Show(this,"Unable to open this saved report. Check Setup.sql and database access.");
                RefreshHistory();
            }
        }

        public ReportsForm(int studentId, int adviserId, int semesterId)
            : this(studentId)
        {
            if (studentId <= 0 || adviserId <= 0 || semesterId <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    studentId <= 0 ? "studentId" :
                    adviserId <= 0 ? "adviserId" : "semesterId");
            }

            this.adviserId = adviserId;
            this.semesterId = semesterId;
            lblSemester.Text = "Semester " + semesterId;
            lblSubtitle.Text = "Adviser reports for student " + studentId;
        }

        private bool PropagateNavigation(Form report)
        {
            AdviserNavigationTarget target = report is AdvisingReportForm
                ? ((AdvisingReportForm)report).NavigationTarget
                : report is ProgressReportForm
                    ? ((ProgressReportForm)report).NavigationTarget
                    : AdviserNavigationTarget.None;
            if (target == AdviserNavigationTarget.None)
            {
                return false;
            }

            NavigationTarget = target;
            Close();
            return true;
        }

        private void pnlRecent_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
