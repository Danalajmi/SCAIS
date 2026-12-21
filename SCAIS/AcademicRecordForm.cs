using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace SCAIS
{
    // "My progress" screen (Figma: My progress).
    // Layout changes from the old Designer UI are made here in code,
    // so the Designer file stays untouched.
    public partial class AcademicRecordForm : Form
    {
        private static readonly Font ChipFont =
            new Font("Segoe UI", 8.25F, FontStyle.Bold);

        private readonly int studentId;
        private readonly StudentSession session;
        private readonly StudentDashboardService dashboardService =
            new StudentDashboardService();
        private readonly AcademicRecordService recordService =
            new AcademicRecordService();

        private Panel pnlPlanBanner;
        private Label lblBannerTitle;
        private Label lblBannerText;

        // The designer needs a parameterless constructor to open this form.
        public AcademicRecordForm() : this((StudentSession)null)
        {
        }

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

            ApplyFigmaLayout();

            btnNavDashboard.Click += btnNavDashboard_Click;
            btnNavPlan.Click += delegate
            {
                DialogResult = DialogResult.Retry;
                Close();
            };
            btnSignOut.Click += btnSignOut_Click;
            dgvCourses.CellPainting += dgvCourses_CellPainting;
            Load += AcademicRecordForm_Load;

            if (session != null)
                session.Observer.RefreshDashboardAction += ShowAcademicRecord;
            Disposed += AcademicRecordForm_Disposed;
        }

        private void AcademicRecordForm_Disposed(object sender, EventArgs e)
        {
            if (session != null)
                session.Observer.RefreshDashboardAction -= ShowAcademicRecord;
        }

        private void AcademicRecordForm_Load(object sender, EventArgs e)
        {
            ShowAcademicRecord();
        }

        // Turns the old Designer layout into the Figma layout:
        // no summary cards, a plan banner, and the columns
        // COURSE / TERM / STATUS / CREDITS.
        private void ApplyFigmaLayout()
        {
            lblBreadcrumb.Text = "Student  /  My progress";
            lblTitle.Text = "My progress";

            pnlCard1.Visible = false;
            pnlCard2.Visible = false;
            pnlCard3.Visible = false;

            // Plan banner: a light blue box above the table.
            pnlPlanBanner = new Panel();
            pnlPlanBanner.BackColor = Color.FromArgb(225, 237, 251);
            pnlPlanBanner.Location = new Point(32, 120);
            pnlPlanBanner.Size = new Size(858, 81);
            pnlPlanBanner.Visible = false;

            lblBannerTitle = new Label();
            lblBannerTitle.AutoSize = true;
            lblBannerTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblBannerTitle.ForeColor = Color.FromArgb(7, 103, 94);
            lblBannerTitle.Location = new Point(14, 12);

            lblBannerText = new Label();
            lblBannerText.AutoSize = false;
            lblBannerText.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            lblBannerText.ForeColor = Color.FromArgb(22, 39, 61);
            lblBannerText.Location = new Point(14, 36);
            lblBannerText.Size = new Size(830, 38);

            pnlPlanBanner.Controls.Add(lblBannerTitle);
            pnlPlanBanner.Controls.Add(lblBannerText);
            pnlContent.Controls.Add(pnlPlanBanner);

            // Table: the old "Grade" column is not in the design.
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

        private void ShowAcademicRecord()
        {
            StudentDashboardData header;
            AcademicRecordData record;

            try
            {
                header = dashboardService.Load(studentId);
                record = recordService.Load(studentId);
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

        // The banner tells the student what happened to the latest course plan.
        private void ShowPlanBanner(AcademicRecordData record)
        {
            pnlPlanBanner.Visible = record.HasPlan;
            dgvCourses.Top = record.HasPlan ? 214 : 120;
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

        // Draws the STATUS cell as a small rounded chip (as in the design).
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
                // Not in the design: a soft red so a failed course is not missed.
                back = Color.FromArgb(252, 228, 228);
                fore = Color.FromArgb(155, 44, 44);
            }
            else
            {
                // Pending, and Pending with the plan state.
                back = Color.FromArgb(234, 240, 245);
                fore = Color.FromArgb(80, 99, 121);
            }
        }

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

        // Back to the Student Dashboard.
        private void btnNavDashboard_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnNavReports_Click(object sender, EventArgs e)
        {
            using (ReportsForm form = new ReportsForm(studentId))
            {
                if (form.ShowDialog(this) == DialogResult.Abort)
                {
                    DialogResult = DialogResult.Abort;
                    Close();
                }
                else if (form.Destination == "Dashboard")
                {
                    DialogResult = DialogResult.OK;
                    Close();
                }
                else if (form.Destination == "Plan")
                {
                    DialogResult = DialogResult.Retry;
                    Close();
                }
            }
        }

        // Abort tells the Student Dashboard to close too (back to the login form).
        private void btnSignOut_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Abort;
            Close();
        }
    }
}
