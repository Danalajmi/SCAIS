using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SCAIS
{
    public enum AdviserAdviseeAction
    {
        None,
        Reports,
        Progression,
        Status
    }

    public partial class AssignedAdviseesForm : Form
    {
        private int adviserId;
        private int semesterId;
        private readonly string adviserFullName;
        private AdviserAdviseeAction action;
        private AdviseeProfileForm activeProfile;
        private readonly CoursePlanService coursePlanService;
        private readonly AdvisingService advisingService;

        public AdviserNavigationTarget NavigationTarget { get; private set; }

        public AssignedAdviseesForm()
            : this(null, null)
        {
        }

        public AssignedAdviseesForm(CoursePlanService coursePlanService)
            : this(coursePlanService, null)
        {
        }

        public AssignedAdviseesForm(
            CoursePlanService coursePlanService,
            AdvisingService advisingService)
            : this(
                coursePlanService,
                advisingService,
                AdviserAdviseeAction.None,
                string.Empty)
        {
        }

        public AssignedAdviseesForm(
            CoursePlanService coursePlanService,
            AdvisingService advisingService,
            AdviserAdviseeAction action,
            string adviserFullName)
        {
            InitializeComponent();
            AdviserDashboardForm.AdviserFormStyling.Apply(this);
            StyleAdvisees();
            this.coursePlanService = coursePlanService;
            this.action = action;
            this.adviserFullName = adviserFullName ?? string.Empty;
            if (coursePlanService != null &&
                coursePlanService.CurrentAdviserId > 0 &&
                coursePlanService.CurrentSemesterId > 0)
            {
                adviserId = coursePlanService.CurrentAdviserId;
                semesterId = coursePlanService.CurrentSemesterId;
            }
            this.advisingService = advisingService ??
                (semesterId > 0
                    ? new AdvisingService(semesterId)
                    : null);
            btnAdviseeReview.Click += btnAdviseeReview_Click;
            btnReports.Click += btnReports_Click;
            btnSignOut.Click += btnSignOut_Click;
            btnOpenAdvisingReport.Click += btnOpenAdvisingReport_Click;
            dgvAdvisees.SelectionChanged += dgvAdvisees_SelectionChanged;
            ApplyActionContext();
        }

        private void StyleAdvisees()
        {
            var grid = dgvAdvisees;
            grid.EnableHeadersVisualStyles = false;
            grid.BorderStyle = BorderStyle.None;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.None;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.ColumnHeadersHeight = 40;
            grid.RowTemplate.Height = 52;
            grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
            grid.AllowUserToResizeColumns = false;
            var ink = Color.FromArgb(22, 41, 67);
            var header = Color.FromArgb(233, 240, 245);
            var padding = new Padding(15, 0, 4, 0);
            grid.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle {
                BackColor = header, SelectionBackColor = header, Padding = padding,
                ForeColor = Color.FromArgb(77, 100, 128),
                SelectionForeColor = Color.FromArgb(77, 100, 128),
                Alignment = DataGridViewContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 8.25f, FontStyle.Bold)
            };
            grid.DefaultCellStyle = new DataGridViewCellStyle {
                ForeColor = ink, BackColor = Color.White, Padding = padding,
                SelectionBackColor = Color.FromArgb(221, 236, 249), SelectionForeColor = ink,
                Font = new Font("Segoe UI", 9.75f),
                Alignment = DataGridViewContentAlignment.MiddleLeft
            };
            grid.RowsDefaultCellStyle = new DataGridViewCellStyle();
            grid.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle {
                BackColor = Color.FromArgb(248, 250, 252)
            };
            colStudent.DefaultCellStyle.Font = new Font("Segoe UI", 9.75f, FontStyle.Bold);
            colStudent.FillWeight = 248;
            colSpecialization.FillWeight = 170;
            colStatus.FillWeight = 190;
            colAction.FillWeight = 250;
            colAction.DefaultCellStyle.Padding = new Padding(15, 5, 15, 5);
            foreach (DataGridViewColumn column in grid.Columns)
                column.SortMode = DataGridViewColumnSortMode.NotSortable;
            grid.CellPainting += PaintProfileButton;
            grid.DataBindingComplete += delegate { FitAdvisees(); };
            pnlContent.Resize += delegate { FitAdvisees(); };
            pnlContent.Paint += delegate(object sender, PaintEventArgs e) {
                var bounds = grid.Bounds;
                bounds.Inflate(1, 1);
                bounds.Width--;
                bounds.Height--;
                e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                using (var path = TableOutline(bounds, 8))
                using (var pen = new Pen(Color.FromArgb(213, 225, 239)))
                    e.Graphics.DrawPath(pen, path);
            };
            FitAdvisees();
        }

        private static System.Drawing.Drawing2D.GraphicsPath TableOutline(Rectangle r, int radius)
        {
            var path = new System.Drawing.Drawing2D.GraphicsPath();
            int d = radius * 2;
            path.AddArc(r.Left, r.Top, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Top, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.Left, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        private void FitAdvisees()
        {
            var grid = dgvAdvisees;
            int top = lblAdviserDetails.Bottom + 16;
            int rows = Math.Max(1, (pnlContent.ClientSize.Height - top - 116) / 52);
            grid.SetBounds(lblTitle.Left + 1, top, Math.Max(540, Math.Min(858,
                pnlContent.ClientSize.Width - 64)), 40 + 52 * Math.Min(rows, Math.Max(1, grid.RowCount)));
            using (var path = TableOutline(grid.ClientRectangle, 7))
                grid.Region = new Region(path);
            btnOpenAdvisingReport.Location = new Point(grid.Left - 1, grid.Bottom + 17);
            pnlContent.Invalidate();
        }

        private void PaintProfileButton(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.ColumnIndex < 0) return;
            if (e.RowIndex < 0)
            {
                using (var fill = new SolidBrush(Color.FromArgb(233, 240, 245)))
                    e.Graphics.FillRectangle(fill, e.CellBounds);
                var label = e.CellBounds;
                label.X += 15;
                label.Width -= 18;
                TextRenderer.DrawText(e.Graphics, dgvAdvisees.Columns[e.ColumnIndex].HeaderText,
                    dgvAdvisees.ColumnHeadersDefaultCellStyle.Font, label, Color.FromArgb(77, 100, 128),
                    TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
                e.Handled = true;
                return;
            }
            if (e.ColumnIndex != colAction.Index) return;
            Color background = (e.State & DataGridViewElementStates.Selected) != 0
                ? e.CellStyle.SelectionBackColor : e.CellStyle.BackColor;
            using (var fill = new SolidBrush(background))
                e.Graphics.FillRectangle(fill, e.CellBounds);
            var box = new Rectangle(e.CellBounds.Left + 15, e.CellBounds.Top + 5,
                Math.Min(144, e.CellBounds.Width - 30), e.CellBounds.Height - 11);
            var state = e.Graphics.Save();
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using (var path = TableOutline(box, 6))
            using (var pen = new Pen(Color.FromArgb(211, 225, 242)))
            {
                e.Graphics.FillPath(Brushes.White, path);
                e.Graphics.DrawPath(pen, path);
            }
            e.Graphics.Restore(state);
            TextRenderer.DrawText(e.Graphics, "View profile", colStudent.DefaultCellStyle.Font,
                box, Color.FromArgb(22, 41, 67), TextFormatFlags.HorizontalCenter |
                TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
            if (dgvAdvisees.Focused && dgvAdvisees.CurrentCellAddress == new Point(e.ColumnIndex, e.RowIndex))
                ControlPaint.DrawFocusRectangle(e.Graphics, Rectangle.Inflate(box, -4, -4));
            e.Handled = true;
        }

        private void LoadAdvisees()
        {
            try
            {
                if (adviserId <= 0 ||
                    semesterId <= 0 ||
                    advisingService == null)
                {
                    throw new InvalidOperationException(
                        "Authenticated adviser context is unavailable.");
                }

                List<Student> advisees =
                    advisingService.ViewAssignedAdvisees(
                        new Adviser { AdviserId = adviserId });
                DataTable dt = CreateAdviseeDataTable(advisees);

                dgvAdvisees.AutoGenerateColumns = false;

                colStudent.DataPropertyName = "StudentName";
                colSpecialization.DataPropertyName = "Specialization";
                colStatus.DataPropertyName = "PlanStatus";
                colStudentID.DataPropertyName = "StudentID";
                colCoursePlanID.DataPropertyName = "CoursePlanID";
                colAction.DataPropertyName = "ActionText";

                dgvAdvisees.DataSource = dt;
                dgvAdvisees.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load assigned advisees: " + ex.Message,
                    "Advisee list",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private static DataTable CreateAdviseeDataTable(
            IList<Student> advisees)
        {
            DataTable table = new DataTable();
            table.Columns.Add("StudentName", typeof(string));
            table.Columns.Add("Specialization", typeof(string));
            table.Columns.Add("StudentID", typeof(int));
            table.Columns.Add("CoursePlanID", typeof(int));
            table.Columns.Add("PlanStatus", typeof(string));
            table.Columns.Add("ActionText", typeof(string));

            foreach (Student advisee in advisees)
            {
                DataRow row = table.NewRow();
                row["StudentName"] = advisee.FullName + " · BIT-" + advisee.StudentId;
                row["Specialization"] =
                    advisee.m_Specialization.Name;
                row["StudentID"] = advisee.StudentId;
                row["CoursePlanID"] = advisee.m_CoursePlan == null
                    ? (object)DBNull.Value
                    : advisee.m_CoursePlan.PlanId;
                row["PlanStatus"] = GetPlanStatusLabel(advisee);
                row["ActionText"] = "View profile";
                table.Rows.Add(row);
            }

            return table;
        }

        private static string GetPlanStatusLabel(Student advisee)
        {
            if (AdvisingService.IsNotSubmitted(advisee))
            {
                return "Not submitted";
            }
            if (advisee.m_CoursePlan.Status == PlanStatus.Submitted)
            {
                return "Awaiting review";
            }

            return advisee.m_CoursePlan.Status.ToString();
        }

        private void dgvAdvisees_CellContentClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            if (e.ColumnIndex == colAction.Index)
            {
                DataGridViewRow row = dgvAdvisees.Rows[e.RowIndex];

                int studentId = Convert.ToInt32(
                    row.Cells["colStudentID"].Value);
                OpenProfile(studentId);
            }
        }

        private void OpenProfile(int studentId)
        {
            using (AdviseeProfileForm form = new AdviseeProfileForm(
                studentId,
                adviserId,
                semesterId,
                coursePlanService))
            {
                activeProfile = form;
                form.ReviewPlan += OpenCoursePlan;
                Hide();
                form.ShowDialog(this);
                activeProfile = null;

                if (form.NavigationTarget == AdviserNavigationTarget.Dashboard ||
                    form.NavigationTarget == AdviserNavigationTarget.SignOut)
                {
                    NavigationTarget = form.NavigationTarget;
                    Close();
                    return;
                }

                Show();
                LoadAdvisees();
            }
        }

        private void OpenCoursePlan(int planId)
        {
            using (ReviewCoursePlanForm form =
                new ReviewCoursePlanForm(planId, coursePlanService))
            {
                IWin32Window owner = activeProfile == null
                    ? (IWin32Window)this
                    : activeProfile;
                form.ShowDialog(owner);
                if (form.NavigationTarget == AdviserNavigationTarget.Dashboard ||
                    form.NavigationTarget == AdviserNavigationTarget.SignOut)
                {
                    if (activeProfile != null)
                    {
                        activeProfile.NavigateTo(form.NavigationTarget);
                    }
                    else
                    {
                        NavigationTarget = form.NavigationTarget;
                    }
                }
            }
        }

        private void btnNavDashboard_Click(object sender, EventArgs e)
        {
            NavigationTarget = AdviserNavigationTarget.Dashboard;
            this.Close();
        }

        private void btnSignOut_Click(object sender, EventArgs e)
        {
            NavigationTarget = AdviserNavigationTarget.SignOut;
            Close();
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            action = AdviserAdviseeAction.Reports;
            ApplyActionContext();
        }

        private void btnAdviseeReview_Click(object sender, EventArgs e)
        {
            action = AdviserAdviseeAction.None;
            ApplyActionContext();
            LoadAdvisees();
            this.Activate();
        }

        private void ApplyActionContext()
        {
            lblAdviserDetails.Text =
                (string.IsNullOrWhiteSpace(adviserFullName)
                    ? "Assigned advisees"
                    : adviserFullName + " · Assigned advisees") +
                " · Semester " + semesterId;
            lblSemester.Text = "Semester " + semesterId;

            switch (action)
            {
                case AdviserAdviseeAction.Reports:
                    lblTitle.Text = "Student reports";
                    btnOpenAdvisingReport.Text = "Open reports";
                    btnOpenAdvisingReport.Visible = true;
                    break;
                case AdviserAdviseeAction.Progression:
                    lblTitle.Text = "Select a student";
                    btnOpenAdvisingReport.Text = "Open progression report";
                    btnOpenAdvisingReport.Visible = true;
                    break;
                case AdviserAdviseeAction.Status:
                    lblTitle.Text = "Semester advising status";
                    btnOpenAdvisingReport.Visible = false;
                    break;
                default:
                    lblTitle.Text = "Assigned Advisees";
                    btnOpenAdvisingReport.Text = "Open advising report";
                    btnOpenAdvisingReport.Visible = true;
                    break;
            }

            btnOpenAdvisingReport.Enabled = false;
        }

        private void dgvAdvisees_SelectionChanged(object sender, EventArgs e)
        {
            btnOpenAdvisingReport.Enabled =
                dgvAdvisees.SelectedRows.Count > 0;
        }

        private void btnOpenAdvisingReport_Click(object sender, EventArgs e)
        {
            if (dgvAdvisees.SelectedRows.Count == 0 ||
                dgvAdvisees.SelectedRows[0].Cells["colStudentID"].Value == null)
            {
                return;
            }

            int studentId = Convert.ToInt32(
                dgvAdvisees.SelectedRows[0].Cells["colStudentID"].Value);
            Form report;
            switch (action)
            {
                case AdviserAdviseeAction.Reports:
                    report = new ReportsForm(
                        studentId,
                        adviserId,
                        semesterId);
                    break;
                case AdviserAdviseeAction.Progression:
                    var progression = new ProgressReportForm(
                        studentId,
                        adviserId);
                    progression.Generated += delegate(ReportSnapshot snapshot)
                    {
                        SaveReport(studentId, snapshot);
                    };
                    report = progression;
                    break;
                default:
                    var advising = new AdvisingReportForm(
                        studentId,
                        adviserId,
                        semesterId);
                    advising.Generated += delegate(ReportSnapshot snapshot)
                    {
                        SaveReport(studentId, snapshot);
                    };
                    report = advising;
                    break;
            }

            using (report)
            {
                report.ShowDialog(this);
            }

            AdviserNavigationTarget target =
                report is ReportsForm
                    ? ((ReportsForm)report).NavigationTarget
                    : report is ProgressReportForm
                        ? ((ProgressReportForm)report).NavigationTarget
                        : report is AdvisingReportForm
                            ? ((AdvisingReportForm)report).NavigationTarget
                            : AdviserNavigationTarget.None;
            if (target != AdviserNavigationTarget.None)
            {
                if (target == AdviserNavigationTarget.AssignedAdvisees)
                {
                    action = AdviserAdviseeAction.None;
                    ApplyActionContext();
                    return;
                }

                NavigationTarget = target;
                Close();
            }
        }

        private void SaveReport(int studentId, ReportSnapshot report)
        {
            try
            {
                ReportHistory.SaveForAdviser(
                    studentId,
                    adviserId,
                    report);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError(ex.ToString());
                MessageBox.Show(
                    this,
                    "The report was displayed but could not be saved to adviser report history.");
            }
        }

        private void AssignedAdviseesForm_Load_1(object sender, EventArgs e)
        {
            LoadAdvisees();

        }
    }
}
