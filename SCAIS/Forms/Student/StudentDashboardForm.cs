using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace SCAIS
{
    /// <summary>Displays the latest plan and academic record.</summary>
    public partial class StudentDashboardForm : Form, IStudentPage
    {
        private static readonly Font ChipFont =
            new Font("Segoe UI", 8.25F, FontStyle.Bold);
        private static readonly Color Ink = Color.FromArgb(22, 39, 61);
        private static readonly Color Muted = Color.FromArgb(80, 99, 121);
        private static readonly Color Line = Color.FromArgb(217, 226, 235);
        private static readonly Color Green = Color.FromArgb(7, 103, 94);

        private readonly int studentId;
        private readonly StudentDashboard dashboard;
        private readonly StudentDashboardService dashboardService =
            new StudentDashboardService();

        public StudentNavigationTarget NavigationTarget { get; private set; }
        internal int RequestedPlanId { get; private set; }

        private Label lblCard1Note;
        private Label lblCard2Note;
        private Label lblCard3Note;

        private Panel pnlPlan;
        private Label lblPlanChip;
        private Label lblPlanText;
        private Panel pnlPlanRows;
        private Button btnContinuePlanning;

        private FlowLayoutPanel activityRows;

        /// <summary>Provides the parameterless entry point required by the WinForms designer.</summary>
        public StudentDashboardForm() : this(0)
        {
        }

        /// <summary>Initializes the dashboard for the authenticated student.</summary>
        public StudentDashboardForm(int studentId) : this(studentId, null) { }

        internal StudentDashboardForm(int studentId, StudentDashboard observer)
        {
            AuthenticatedUserContext.RequireStudent(studentId);
            this.studentId = studentId;
            dashboard = observer ?? new StudentDashboard { m_Student = new Student { StudentId = studentId } };
            InitializeComponent();
            ReportStyle.Sidebar(pnlSidebar);
            ReportStyle.SignOut(btnSignOut);
            ApplyFigmaLayout();
            Load += StudentDashboard_Load;

        }

        /// <summary>Loads the initial dashboard for the signed-in student.</summary>
        private void StudentDashboard_Load(object sender, EventArgs e)
        {
            RefreshDashboard();
        }

        /// <summary>Configures the runtime layout before student data is loaded.</summary>
        private void ApplyFigmaLayout()
        {
            lblBreadcrumb.Text = "Student  /  Dashboard";
            lblTitle.Text = "Student dashboard";

            pnlAdviser.Visible = false;

            Panel[] cards = { pnlCard1, pnlCard2, pnlCard3 };
            Label[] titles = { lblCard1Caption, lblCard2Caption, lblCard3Caption };
            Label[] values = { lblCard1Value, lblCard2Value, lblCard3Value };
            string[] titleTexts =
                { "Completed credits", "In-progress credits", "Planned credits" };
            int[] cardX = { 32, 323, 614 };

            lblCard1Note = NewLabel(8.25F, FontStyle.Regular, Muted, 14, 76);
            lblCard2Note = NewLabel(8.25F, FontStyle.Regular, Muted, 14, 76);
            lblCard3Note = NewLabel(8.25F, FontStyle.Regular, Muted, 14, 76);
            Label[] notes = { lblCard1Note, lblCard2Note, lblCard3Note };

            for (int i = 0; i < cards.Length; i++)
            {
                cards[i].Location = new Point(cardX[i], 122);
                cards[i].Size = new Size(278, 108);

                titles[i].Text = titleTexts[i];
                ReportStyle.DashboardMetric(cards[i], titles[i], values[i], notes[i]);
                cards[i].Controls.Add(notes[i]);
            }

            BuildPlanPanel();
            BuildActivityPanel();
        }

        /// <summary>Creates the plan preview and its course selection shortcut.</summary>
        private void BuildPlanPanel()
        {
            pnlPlan = NewCard(32, 248, 524, 370);

            pnlPlan.Controls.Add(NewLabel(
                14.25F, FontStyle.Bold, Ink, 18, 16, "Next semester plan"));

            lblPlanChip = new Label();
            lblPlanChip.Location = new Point(18, 57);
            pnlPlan.Controls.Add(lblPlanChip);

            lblPlanText = NewLabel(9.75F, FontStyle.Regular, Muted, 18, 96);
            lblPlanText.AutoSize = false;
            lblPlanText.Size = new Size(486, 36);
            pnlPlan.Controls.Add(lblPlanText);

            pnlPlan.Controls.Add(NewDivider(18, 143, 486));

            pnlPlanRows = new Panel();
            pnlPlanRows.BackColor = Color.White;
            pnlPlanRows.Location = new Point(18, 144);
            pnlPlanRows.Size = new Size(486, 0);
            pnlPlan.Controls.Add(pnlPlanRows);

            btnContinuePlanning = NewButton(
                "Continue planning", 168, true);
            btnContinuePlanning.Location = new Point(18, 144);
            btnContinuePlanning.Click += btnContinuePlanning_Click;
            pnlPlan.Controls.Add(btnContinuePlanning);

            pnlContent.Controls.Add(pnlPlan);
        }

        /// <summary>Uses the existing right-hand dashboard card for scrollable plan history.</summary>
        private void BuildActivityPanel()
        {
            Panel card = NewCard(572, 248, 320, 370);
            card.Controls.Add(NewLabel(14.25F, FontStyle.Bold, Ink, 18, 16, "Recent Activity"));
            activityRows = new FlowLayoutPanel {
                Bounds = new Rectangle(18, 54, 292, 246), AutoScroll = true,
                WrapContents = false, FlowDirection = FlowDirection.TopDown
            };
            card.Controls.Add(activityRows);
            var progress = NewButton("View my progress", 164, false);
            progress.Location = new Point(18, 310);
            progress.Click += btnNavProgress_Click;
            card.Controls.Add(progress);
            pnlContent.Controls.Add(card);
        }

        /// <summary>Reloads the student profile and academic record before updating the dashboard panels.</summary>
        private void RefreshDashboard()
        {
            StudentDashboardData header;
            AcademicRecordData record;
            try
            {
                header = dashboardService.Load(studentId);
                dashboard.ViewAcademicRecord();
                record = dashboard.Record;
            }
            catch (SqlException)
            {
                MessageBox.Show(
                    "Cannot reach the database. Please try again.",
                    "Dashboard",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (header == null)
            {
                MessageBox.Show(
                    "Student record was not found.",
                    "Dashboard",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            lblSubtitle.Text = header.FullName + " \u00B7 BIT-" +
                header.StudentId + " \u00B7 " + header.SpecializationName;
            lblSemester.Text = header.SemesterLabel;

            ShowCards(record);
            ShowPlan(record);
            ShowActivity();
        }

        /// <summary>Populates the summary cards from the academic record.</summary>
        private void ShowCards(AcademicRecordData record)
        {
            lblCard1Value.Text =
                record.CompletedCredits + " / " + record.RequiredCredits;
            lblCard1Note.Text = "Program requirement";

            AcademicRecordRow current = record.CurrentCourse;
            lblCard2Value.Text = record.InProgressCredits.ToString();
            lblCard2Note.Text = current == null
                ? "No course in progress" : current.Term;

            lblCard3Value.Text = record.PlannedCredits.ToString();
            lblCard3Note.Text = record.HasPlan
                ? "Plan: " + record.PlanStateLabel : "No plan yet";
        }

        /// <summary>Displays the latest plan, its status and up to three courses.</summary>
        private void ShowPlan(AcademicRecordData record)
        {
            Color back;
            Color fore;
            GetPlanChipColors(record, out back, out fore);
            StyleChip(lblPlanChip, record.PlanStateLabel, back, fore);

            List<AcademicRecordRow> planned = record.PlannedCourses;
            lblPlanText.Text = PlanText(record, planned.Count);

            // Course rows (at most three fit in the panel).
            pnlPlanRows.Controls.Clear();
            int shown = Math.Min(3, planned.Count);
            for (int i = 0; i < shown; i++)
            {
                AddPlanRow(planned[i], i * 60, record.PlanStateLabel, back, fore);
            }
            pnlPlanRows.Height = shown * 60;

            PlanStatus? status = record.HasPlan ? (PlanStatus?)dashboard.ViewPlanStatus() : null;
            bool editable = !status.HasValue || status == PlanStatus.Draft || status == PlanStatus.NeedsRevision;
            btnContinuePlanning.Visible = editable;
            btnContinuePlanning.Text = record.HasPlan
                ? "Continue planning" : "Start planning";
            btnContinuePlanning.Top = pnlPlanRows.Top + pnlPlanRows.Height;
        }

        /// <summary>Formats the plan summary for the current status and course count.</summary>
        private static string PlanText(AcademicRecordData record, int courseCount)
        {
            string adviser = string.IsNullOrWhiteSpace(record.AdviserName)
                ? "Your adviser" : record.AdviserName;
            string more = courseCount > 3
                ? " (" + (courseCount - 3) + " more in My progress)" : string.Empty;

            if (!record.HasPlan)
            {
                return "You have not started a plan for next semester yet.";
            }

            switch (record.PlanStatus)
            {
                case PlanStatus.Draft:
                    return "Your plan is saved as a draft. Review your choices "
                        + "before sending it to your adviser." + more;
                case PlanStatus.Submitted:
                    return adviser + " is reviewing your submitted plan. "
                        + "The result will appear here." + more;
                case PlanStatus.Approved:
                    return adviser + " approved your plan." + more;
                case PlanStatus.Rejected:
                    return adviser + " rejected your plan. Open My Progress to read the remarks.";
                case PlanStatus.NeedsRevision:
                    return adviser + " returned your plan for revision. "
                        + "Open My progress to read the remarks." + more;
                default:
                    return string.Empty;
            }
        }

        /// <summary>Positions a course in the dashboard preview.</summary>
        private void AddPlanRow(
            AcademicRecordRow course, int top, string chipText, Color back, Color fore)
        {
            Label name = NewLabel(
                9F, FontStyle.Regular, ReportStyle.Ink, 0, top + 2, course.Title);
            Label detail = NewLabel(
                9F, FontStyle.Regular, ReportStyle.Blue, 0, top + 24,
                course.CourseCode + " \u00B7 " + course.Credits + " credits");

            Label chip = new Label();
            StyleChip(chip, chipText, back, fore);
            chip.Location = new Point(pnlPlanRows.Width - chip.Width, top + 10);

            pnlPlanRows.Controls.Add(name);
            pnlPlanRows.Controls.Add(detail);
            pnlPlanRows.Controls.Add(chip);
        }

        /// <summary>Displays the latest plan events without blocking the rest of the dashboard on a query error.</summary>
        private void ShowActivity()
        {
            while (activityRows.Controls.Count > 0) activityRows.Controls[0].Dispose();
            try
            {
                using (DataTable rows = dashboardService.RecentActivity(studentId))
                {
                    if (rows.Rows.Count == 0)
                        activityRows.Controls.Add(NewLabel(9.5F, FontStyle.Regular, Muted, 0, 0, "No plan activity yet."));
                    foreach (DataRow row in rows.Rows) AddActivity(row);
                }
            }
            catch (SqlException ex)
            {
                System.Diagnostics.Trace.TraceError(ex.ToString());
                activityRows.Controls.Add(NewLabel(9.5F, FontStyle.Regular, Muted, 0, 0, "Activity is unavailable."));
            }
        }

        /// <summary>Pairs each colour with a text label and wraps long adviser comments.</summary>
        private void AddActivity(DataRow row)
        {
            string title;
            Color colour;
            switch (Convert.ToString(row["EventKind"]))
            {
                case "Approved": title = "Approved"; colour = Green; break;
                case "Submitted": title = "Submitted"; colour = Color.FromArgb(37, 102, 202); break;
                case "Rejected": title = "Rejected"; colour = Color.FromArgb(172, 53, 45); break;
                case "NeedsRevision": title = "Needs revision"; colour = Color.FromArgb(164, 92, 4); break;
                default: title = "Draft saved"; colour = Muted; break;
            }
            var item = new Panel { Width = 268, Height = 62, Margin = Padding.Empty };
            item.Controls.Add(NewLabel(11F, FontStyle.Regular, colour, 0, 7, "●"));
            int planId = Convert.ToInt32(row["CoursePlanID"]);
            EventHandler openPlan = delegate {
                RequestedPlanId = planId;
                Navigate(StudentNavigationTarget.MyCoursePlan);
            };
            var link = new LinkLabel {
                AutoSize = true, Location = new Point(20, 8),
                LinkBehavior = LinkBehavior.NeverUnderline,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                LinkColor = Ink, ActiveLinkColor = ReportStyle.Blue,
                Text = "Plan #" + row["PlanNumber"] + " · " + title,
                AccessibleDescription = "Open this course plan"
            };
            link.LinkClicked += delegate { openPlan(link, EventArgs.Empty); };
            item.Controls.Add(link);
            item.Controls.Add(NewLabel(12F, FontStyle.Bold, Green, item.Width - 24, 5, "→"));
            string date = row.IsNull("OccurredAt") ? "Date unavailable"
                : Convert.ToDateTime(row["OccurredAt"]).ToString("dd MMM yyyy  ·  HH:mm");
            var detail = NewLabel(9F, FontStyle.Regular, Muted, 20, 30);
            detail.UseMnemonic = false;
            detail.MaximumSize = new Size(244, 0);
            string remarks = Convert.ToString(row["Remarks"]).Trim();
            detail.Text = date + (remarks.Length == 0 ? "" : Environment.NewLine + "Adviser: " + remarks);
            item.Controls.Add(detail);
            item.Height = Math.Max(62, detail.Top + detail.GetPreferredSize(new Size(244, 0)).Height + 12);
            item.Controls.Add(NewDivider(0, item.Height - 1, item.Width));
            item.Cursor = Cursors.Hand;
            item.Click += openPlan;
            foreach (Control child in item.Controls)
            {
                child.Cursor = Cursors.Hand;
                if (child != link) child.Click += openPlan;
            }
            activityRows.Controls.Add(item);
        }

        /// <summary>Creates a dashboard label with the requested typography.</summary>
        private static Label NewLabel(
            float size, FontStyle style, Color color, int x, int y, string text = "")
        {
            Label label = new Label();
            label.AutoSize = true;
            label.BackColor = Color.Transparent;
            label.Font = new Font("Segoe UI", size, style);
            label.ForeColor = color;
            label.Location = new Point(x, y);
            label.Text = text;
            return label;
        }

        /// <summary>Creates a dashboard panel at the specified bounds.</summary>
        private static Panel NewCard(int x, int y, int width, int height)
        {
            Panel card = new Panel();
            card.BackColor = Color.White;
            ReportStyle.Card(card);
            card.Location = new Point(x, y);
            card.Size = new Size(width, height);
            return card;
        }

        /// <summary>Creates a horizontal separator between dashboard sections.</summary>
        private static Panel NewDivider(int x, int y, int width)
        {
            Panel line = new Panel();
            line.BackColor = Line;
            line.Location = new Point(x, y);
            line.Size = new Size(width, 1);
            return line;
        }

        /// <summary>Applies the primary or secondary dashboard action style.</summary>
        private static Button NewButton(string text, int width, bool primary)
        {
            Button button = new Button();
            button.Text = text;
            button.Size = new Size(width, 40);
            button.Cursor = Cursors.Hand;
            button.FlatStyle = FlatStyle.Flat;
            button.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            if (primary)
            {
                button.BackColor = Green;
                button.ForeColor = Color.White;
                button.FlatAppearance.BorderSize = 0;
            }
            else
            {
                button.BackColor = Color.White;
                button.ForeColor = Ink;
                button.FlatAppearance.BorderColor = Line;
            }
            button.UseVisualStyleBackColor = false;
            return button;
        }

        /// <summary>Sizes the status label to its text and rounds its corners.</summary>
        private static void StyleChip(Label chip, string text, Color back, Color fore)
        {
            chip.AutoSize = false;
            chip.Text = text;
            chip.Font = ChipFont;
            chip.BackColor = back;
            chip.ForeColor = fore;
            chip.TextAlign = ContentAlignment.MiddleCenter;

            Size textSize = TextRenderer.MeasureText(
                text, ChipFont, new Size(int.MaxValue, int.MaxValue),
                TextFormatFlags.NoPadding);
            chip.Size = new Size(textSize.Width + 20, 26);

            using (GraphicsPath path = new GraphicsPath())
            {
                int d = 12;
                Rectangle r = new Rectangle(0, 0, chip.Width, chip.Height);
                path.AddArc(r.Left, r.Top, d, d, 180, 90);
                path.AddArc(r.Right - d, r.Top, d, d, 270, 90);
                path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
                path.AddArc(r.Left, r.Bottom - d, d, d, 90, 90);
                path.CloseFigure();
                chip.Region = new Region(path);
            }
        }

        /// <summary>Maps the plan status to its background and text colours.</summary>
        private static void GetPlanChipColors(
            AcademicRecordData record, out Color back, out Color fore)
        {
            if (!record.HasPlan)
            {
                back = Color.FromArgb(234, 240, 245);
                fore = Muted;
            }
            else if (record.PlanStatus == PlanStatus.Approved)
            {
                back = Color.FromArgb(221, 242, 236);
                fore = Green;
            }
            else if (record.PlanStatus == PlanStatus.NeedsRevision || record.PlanStatus == PlanStatus.Rejected)
            {
                back = Color.FromArgb(252, 228, 228);
                fore = Color.FromArgb(155, 44, 44);
            }
            else
            {
                back = Color.FromArgb(225, 237, 251);
                fore = Color.FromArgb(36, 77, 129);
            }
        }

        /// <summary>The login loop disposes this dashboard before displaying the requested page.</summary>
        private void Navigate(StudentNavigationTarget target)
        {
            NavigationTarget = target;
            Close();
        }

        /// <summary>Opens course selection directly from the plan preview.</summary>
        private void btnContinuePlanning_Click(object sender, EventArgs e)
        {
            Navigate(StudentNavigationTarget.CourseSelection);
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void lblSubtitle_Click(object sender, EventArgs e)
        {

        }

        private void pnlContent_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lblBrand_Click(object sender, EventArgs e)
        {

        }

        private void lblInstitute_Click(object sender, EventArgs e)
        {

        }

        private void lblRole_Click(object sender, EventArgs e)
        {

        }

        private void btnNavDashboard_Click(object sender, EventArgs e)
        {

        }

        /// <summary>Opens My Course Plan as the starting page for planning.</summary>
        private void btnNavPlan_Click(object sender, EventArgs e)
        {
            Navigate(StudentNavigationTarget.MyCoursePlan);
        }

        /// <summary>Requests the academic record through the student navigation flow.</summary>
        private void btnNavProgress_Click(object sender, EventArgs e)
        {
            Navigate(StudentNavigationTarget.Progress);
        }

        /// <summary>Opens the student’s saved reports.</summary>
        private void btnNavReports_Click(object sender, EventArgs e)
        {
            Navigate(StudentNavigationTarget.Reports);
        }

        private void pnlTopBar_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lblBreadcrumb_Click(object sender, EventArgs e)
        {

        }

        private void lblSemester_Click(object sender, EventArgs e)
        {

        }

        /// <summary>Propagates sign-out to the owning window.</summary>
        private void btnSignOut_Click(object sender, EventArgs e)
        {
            Navigate(StudentNavigationTarget.SignOut);
        }

        private void pnlSidebar_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }

        private void lblSubtitle_Click_1(object sender, EventArgs e)
        {

        }

        private void pnlCard1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lblCard1Value_Click(object sender, EventArgs e)
        {

        }

        private void lblCard1Caption_Click(object sender, EventArgs e)
        {

        }

        private void pnlCard2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lblCard2Value_Click(object sender, EventArgs e)
        {

        }

        private void lblCard2Caption_Click(object sender, EventArgs e)
        {

        }

        private void pnlCard3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lblCard3Value_Click(object sender, EventArgs e)
        {

        }

        private void lblCard3Caption_Click(object sender, EventArgs e)
        {

        }

        private void pnlAdviser_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lblAdviserTitle_Click(object sender, EventArgs e)
        {

        }

        private void lblAdviserName_Click(object sender, EventArgs e)
        {

        }

        private void lblAdviserEmail_Click(object sender, EventArgs e)
        {

        }
    }
}