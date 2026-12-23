using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace SCAIS
{
    /// <summary>Displays course history and plan status for the current student session.</summary>
    public partial class AcademicRecordForm : Form, IStudentPage
    {
        private static readonly Font ChipFont =
            new Font("Segoe UI", 8.25F, FontStyle.Bold);

        private readonly int studentId;
        private readonly StudentSession session;
        private readonly StudentDashboardService dashboardService =
            new StudentDashboardService();


        private Panel pnlPlanBanner;
        private Label lblBannerTitle;
        private TextBox lblBannerText;

        /// <summary>Provides the design-time entry point without creating a student session.</summary>
        public AcademicRecordForm() : this((StudentSession)null)
        {
        }

        /// <summary>Shares the dashboard session and listens for changes to the academic record.</summary>
        public AcademicRecordForm(StudentSession session)
        {
            if (!AuthenticatedUserContext.IsDesignTime)
            {
                if (session == null)
                    throw new UnauthorizedAccessException(
                        "An authenticated student session is required.");
                AuthenticatedUserContext.RequireStudent(session.StudentId);
            }
            this.session = session;
            studentId = session == null ? 0 : session.StudentId;
            InitializeComponent();
            ReportStyle.Sidebar(pnlSidebar);
            ReportStyle.SignOut(btnSignOut);
            Shown += delegate { ReportStyle.Table(dgvCourses); };

            ApplyFigmaLayout();

            btnNavDashboard.Click += btnNavDashboard_Click;
            btnNavPlan.Click += delegate { Navigate(StudentNavigationTarget.MyCoursePlan); };
            btnSignOut.Click += btnSignOut_Click;
            dgvCourses.CellPainting += dgvCourses_CellPainting;
            Load += AcademicRecordForm_Load;

            if (session != null)
                session.Observer.RefreshDashboardAction += ShowAcademicRecord;
            Disposed += AcademicRecordForm_Disposed;
        }

        /// <summary>Removes this form’s refresh callback while leaving the dashboard subscribed.</summary>
        private void AcademicRecordForm_Disposed(object sender, EventArgs e)
        {
            if (session != null)
                session.Observer.RefreshDashboardAction -= ShowAcademicRecord;
        }

        /// <summary>Loads the student’s course history when the form opens.</summary>
        private void AcademicRecordForm_Load(object sender, EventArgs e)
        {
            ShowAcademicRecord();
        }

        /// <summary>Configures the runtime layout before student data is loaded.</summary>
        private void ApplyFigmaLayout()
        {
            lblBreadcrumb.Text = "Student  /  My progress";
            lblTitle.Text = "My progress";

            pnlCard1.Visible = false;
            pnlCard2.Visible = false;
            pnlCard3.Visible = false;

            pnlPlanBanner = new Panel();
            pnlPlanBanner.BackColor = Color.FromArgb(225, 237, 251);
            pnlPlanBanner.Location = new Point(32, 120);
            pnlPlanBanner.Size = new Size(858, 140);
            pnlPlanBanner.Visible = false;

            lblBannerTitle = new Label();
            lblBannerTitle.AutoSize = true;
            lblBannerTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblBannerTitle.ForeColor = Color.FromArgb(7, 103, 94);
            lblBannerTitle.Location = new Point(14, 12);

            lblBannerText = new TextBox();
            lblBannerText.Multiline = true;
            lblBannerText.ReadOnly = true;
            lblBannerText.BorderStyle = BorderStyle.None;
            lblBannerText.ScrollBars = ScrollBars.Vertical;
            lblBannerText.BackColor = pnlPlanBanner.BackColor;
            lblBannerText.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            lblBannerText.ForeColor = Color.FromArgb(22, 39, 61);
            lblBannerText.Location = new Point(14, 36);
            lblBannerText.Size = new Size(830, 90);

            pnlPlanBanner.Controls.Add(lblBannerTitle);
            pnlPlanBanner.Controls.Add(lblBannerText);
            pnlContent.Controls.Add(pnlPlanBanner);

            dgvCourses.Columns.Remove(colGrade);
            dgvCourses.RowTemplate.Height = 55;
            dgvCourses.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.FromArgb(80, 99, 121);

            colCode.HeaderText = "COURSE";
            colCode.Width = 330;
            colCode.DefaultCellStyle.Font =
                new Font("Segoe UI", 9.5F, FontStyle.Bold);

            colTitle.HeaderText = "TERM";
            colTitle.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            colTitle.Width = 195;

            colStatus.HeaderText = "STATUS";
            colStatus.Width = 205;

            colCredits.HeaderText = "CREDITS";
            colCredits.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

            // Screen order. Rows.Add keeps the creation order:
            // colCode, colTitle, colCredits, colStatus.
            colCode.DisplayIndex = 0;
            colTitle.DisplayIndex = 1;
            colStatus.DisplayIndex = 2;
            colCredits.DisplayIndex = 3;
        }

        /// <summary>Reloads the course grid and the latest plan banner.</summary>
        private void ShowAcademicRecord()
        {
            StudentDashboardData header;
            AcademicRecordData record;

            try
            {
                header = dashboardService.Load(studentId);
                session.Observer.ViewAcademicRecord(true);
                record = session.Observer.Record;
            }
            catch (SqlException)
            {
                MessageBox.Show(
                    "Cannot reach the database. Please try again.",
                    "My progress",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (header == null)
            {
                MessageBox.Show(
                    "Student record was not found.",
                    "My progress",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            lblSubtitle.Text = header.FullName + " \u00B7 " +
                header.SpecializationName + " specialization \u00B7 Student BIT-" +
                header.StudentId;
            lblSemester.Text = header.SemesterLabel;

            ShowPlanBanner(record);

            dgvCourses.Rows.Clear();
            foreach (AcademicRecordRow row in record.Rows)
            {
                dgvCourses.Rows.Add(
                    row.CourseName,
                    row.Term,
                    row.Credits,
                    row.Status);
            }
            dgvCourses.ClearSelection();
        }

        /// <summary>Explains the latest plan decision when a status is available.</summary>
        private void ShowPlanBanner(AcademicRecordData record)
        {
            pnlPlanBanner.Visible = record.HasPlan;
            dgvCourses.Top = record.HasPlan ? pnlPlanBanner.Bottom + 13 : 120;
            dgvCourses.Height = pnlContent.Height - dgvCourses.Top - 24;
            if (!record.HasPlan)
            {
                return;
            }

            string adviser = string.IsNullOrWhiteSpace(record.AdviserName)
                ? "Your adviser" : record.AdviserName;
            string remarks = string.IsNullOrWhiteSpace(record.AdviserRemarks)
                ? string.Empty
                : " Adviser remarks: " + record.AdviserRemarks;

            switch (record.PlanStatus)
            {
                case PlanStatus.Draft:
                    lblBannerTitle.Text = "Draft saved";
                    lblBannerText.Text = "Your selections are saved. Return to "
                        + "Plan courses to continue editing and submit your "
                        + "draft when ready.";
                    break;
                case PlanStatus.Submitted:
                    lblBannerTitle.Text = "Course plan awaiting review";
                    lblBannerText.Text = adviser + " is reviewing your submitted "
                        + "plan. Approved courses and remarks will appear here "
                        + "once the review is complete.";
                    break;
                case PlanStatus.Approved:
                    lblBannerTitle.Text = "Course plan approved";
                    lblBannerText.Text = adviser + " approved your plan." + remarks;
                    break;
                case PlanStatus.Rejected:
                    lblBannerTitle.Text = "Course plan rejected";
                    lblBannerText.Text = adviser + " rejected your plan." + remarks;
                    break;
                case PlanStatus.NeedsRevision:
                    lblBannerTitle.Text = "Course plan needs revision";
                    lblBannerText.Text = adviser + " returned your plan for "
                        + "revision." + remarks;
                    break;
                default:
                    pnlPlanBanner.Visible = false;
                    dgvCourses.Top = 120;
                    dgvCourses.Height = pnlContent.Height - dgvCourses.Top - 24;
                    break;
            }
        }

        /// <summary>Draws the status badge while preserving the grid’s selection background.</summary>
        private void dgvCourses_CellPainting(
            object sender,
            DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != colStatus.Index)
            {
                return;
            }

            // Background first (the selected row keeps its selection color),
            // then the border, then the chip on top.
            bool selected = (e.State & DataGridViewElementStates.Selected) != 0;
            using (SolidBrush background = new SolidBrush(selected
                ? e.CellStyle.SelectionBackColor
                : e.CellStyle.BackColor))
            {
                e.Graphics.FillRectangle(background, e.CellBounds);
            }
            e.Paint(e.CellBounds, DataGridViewPaintParts.Border);

            string text = Convert.ToString(e.Value);
            Color back;
            Color fore;
            GetChipColors(text, out back, out fore);

            Size textSize = TextRenderer.MeasureText(
                e.Graphics, text, ChipFont,
                new Size(int.MaxValue, int.MaxValue), TextFormatFlags.NoPadding);
            Rectangle chip = new Rectangle(
                e.CellBounds.Left + 10,
                e.CellBounds.Top + (e.CellBounds.Height - 27) / 2,
                textSize.Width + 20,
                27);

            SmoothingMode oldMode = e.Graphics.SmoothingMode;
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (GraphicsPath path = RoundedRectangle(chip, 6))
            using (SolidBrush brush = new SolidBrush(back))
            {
                e.Graphics.FillPath(brush, path);
            }
            e.Graphics.SmoothingMode = oldMode;

            TextRenderer.DrawText(
                e.Graphics, text, ChipFont, chip, fore,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter
                | TextFormatFlags.NoPadding);

            e.Handled = true;
        }

        /// <summary>Selects badge colours for the course outcome or pending plan state.</summary>
        private static void GetChipColors(
            string status, out Color back, out Color fore)
        {
            if (status == AcademicRecordRow.Completed)
            {
                back = Color.FromArgb(221, 242, 236);
                fore = Color.FromArgb(7, 103, 94);
            }
            else if (status == AcademicRecordRow.InProgress)
            {
                back = Color.FromArgb(225, 237, 251);
                fore = Color.FromArgb(36, 77, 129);
            }
            else if (status == AcademicRecordRow.Failed)
            {
                back = Color.FromArgb(252, 228, 228);
                fore = Color.FromArgb(155, 44, 44);
            }
            else
            {
                back = Color.FromArgb(234, 240, 245);
                fore = Color.FromArgb(80, 99, 121);
            }
        }

        /// <summary>Builds the outline used to paint a course status badge.</summary>
        private static GraphicsPath RoundedRectangle(Rectangle bounds, int radius)
        {
            int d = radius * 2;
            GraphicsPath path = new GraphicsPath();
            path.AddArc(bounds.Left, bounds.Top, d, d, 180, 90);
            path.AddArc(bounds.Right - d, bounds.Top, d, d, 270, 90);
            path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
            path.AddArc(bounds.Left, bounds.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        public StudentNavigationTarget NavigationTarget { get; private set; }

        /// <summary>Returns a destination without opening another modal window.</summary>
        private void Navigate(StudentNavigationTarget target)
        {
            NavigationTarget = target;
            Close();
        }

        /// <summary>Returns to the student dashboard.</summary>
        private void btnNavDashboard_Click(object sender, EventArgs e)
        {
            Navigate(StudentNavigationTarget.Dashboard);
        }

        /// <summary>Opens report history.</summary>
        private void btnNavReports_Click(object sender, EventArgs e)
        {
            Navigate(StudentNavigationTarget.Reports);
        }

        /// <summary>Ends the current student session.</summary>
        private void btnSignOut_Click(object sender, EventArgs e)
        {
            Navigate(StudentNavigationTarget.SignOut);
        }
    }
}
