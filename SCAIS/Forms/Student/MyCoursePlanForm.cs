using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace SCAIS
{
    /// <summary>Displays saved plans, approved courses and adviser feedback for the signed-in student.</summary>
    public partial class MyCoursePlanForm : Form, IStudentPage
    {
        private readonly StudentSession session;
        private DataTable plans;
        private bool loading;

        /// <summary>Where the student asked to go when this form closed.</summary>
        public StudentNavigationTarget NavigationTarget { get; private set; }

        /// <summary>
        /// Designer-only constructor; the app uses the StudentSession overload.
        /// </summary>
        public MyCoursePlanForm()
            : this(null)
        {
        }

        /// <summary>
        /// Opens My course plan for the signed-in student and loads their plans.
        /// </summary>
        public MyCoursePlanForm(StudentSession session)
        {
            if (!AuthenticatedUserContext.IsDesignTime)
            {
                if (session == null)
                    throw new UnauthorizedAccessException(
                        "An authenticated student session is required.");
                AuthenticatedUserContext.RequireStudent(session.StudentId);
            }
            InitializeComponent();
            ReportStyle.Sidebar(pnlSidebar);
            StudentUi.EnableScrolling(this, pnlContent);
            ReportStyle.Card(pnlDetail);
            ReportStyle.Card(pnlRemarks);
            pnlRemarks.Parent = pnlDetail;
            pnlRemarks.SetBounds(16, 94, 558, 82);
            lblRemarksTitle.Location = new Point(2, 2);
            txtRemarks.SetBounds(3, 26, 550, 50);
            dgvPlanCourses.SetBounds(16, 184, 558, 118);
            AdminManagementUi.RoundButton(btnEditPlan, false);
            AdminManagementUi.RoundButton(btnDeletePlan, true);
            ReportStyle.SignOut(btnSignOut);
            CourseDetailsCard.Bind(pnlCourseDetails, dgvPlanCourses, ReportStyle.Blue);
            colCourse.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dgvPlanCourses.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders;
            lblStatusBadge.SizeChanged += delegate { RoundStatusBadge(); };
            RoundStatusBadge();
            Shown += delegate { ReportStyle.Table(dgvPlans); ReportStyle.Table(dgvPlanCourses); };
            this.session = session;
            dgvPlans.AutoGenerateColumns = false;
            dgvPlanCourses.AutoGenerateColumns = false;

            FormClosing += delegate
            {
                NavigationTarget = StudentUi.TargetOnClose(NavigationTarget);
            };
            Load += MyCoursePlanForm_Load;
            FormClosed += MyCoursePlanForm_FormClosed;
            dgvPlans.SelectionChanged += dgvPlans_SelectionChanged;
            btnEditPlan.Click += delegate { OpenEditor(); };
            btnDeletePlan.Click += btnDeletePlan_Click;
            btnNavDashboard.Click += delegate { Navigate(StudentNavigationTarget.Dashboard); };
            btnNavEligible.Click += delegate { Navigate(StudentNavigationTarget.EligibleCourses); };
            btnNavSelection.Click += delegate { Navigate(StudentNavigationTarget.CourseSelection); };
            btnNavProgress.Click += delegate { Navigate(StudentNavigationTarget.Progress); };
            btnNavReports.Click += delegate { Navigate(StudentNavigationTarget.Reports); };
            btnSignOut.Click += delegate { Navigate(StudentNavigationTarget.SignOut); };
        }

        /// <summary>Loads the plan list and selects a changed plan when the service notifies this form.</summary>
        private void MyCoursePlanForm_Load(object sender, EventArgs e)
        {
            if (session == null)
            {
                MessageBox.Show(
                    "No authenticated student context is available.",
                    "My course plan",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                Close();
                return;
            }

            lblSubtitle.Text = session.FullName + " \u00b7 " +
                session.Profile.SpecializationName + " \u00b7 Student ID " +
                session.StudentId;
            lblSemester.Text = session.SemesterLabel;

            session.Observer.StatusChanged = delegate (int changedPlanId, PlanStatus status)
            {
                LoadPlans(status == PlanStatus.Deleted ? 0 : changedPlanId);
            };
            int selectedPlanId = session.SelectedPlanId;
            session.SelectedPlanId = 0;
            LoadPlans(selectedPlanId);
        }

        /// <summary>
        /// Releases the active page’s status callback before the next planning page opens.
        /// </summary>
        private void MyCoursePlanForm_FormClosed(
            object sender,
            FormClosedEventArgs e)
        {
            if (session != null)
            {
                session.Observer.StatusChanged = null;
            }
        }

        /// <summary>
        /// Returns the stored id of the plan selected in the list, or 0.
        /// </summary>
        private int GetSelectedPlanId()
        {
            DataRow row = GetSelectedRow();
            return row == null ? 0 : Convert.ToInt32(row["CoursePlanID"]);
        }

        /// <summary>
        /// Returns the data row behind the selected plan, or null.
        /// </summary>
        private DataRow GetSelectedRow()
        {
            if (dgvPlans.CurrentRow == null)
            {
                return null;
            }
            DataRowView view = dgvPlans.CurrentRow.DataBoundItem as DataRowView;
            return view == null ? null : view.Row;
        }

        /// <summary>
        /// Loads the student's plans and selects <paramref name="selectPlanId"/>,
        /// or the current semester's plan when that is 0.
        /// </summary>
        private void LoadPlans(int selectPlanId)
        {
            try
            {
                plans = session.Planner.GetStudentPlans(session.StudentId);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    StudentUi.ReportError(
                        ex,
                        "Your plans could not be loaded."),
                    "My course plan",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            plans.Columns.Add("PlanLabel", typeof(string));
            plans.Columns.Add("StatusText", typeof(string));
            plans.Columns.Add("SubmittedText", typeof(string));
            plans.Columns.Add("ReviewedText", typeof(string));
            foreach (DataRow row in plans.Rows)
            {
                // Plan 1 is the student's oldest plan, 2 the next, and so on.
                int ownId = Convert.ToInt32(row["CoursePlanID"]);
                int number = 0;
                foreach (DataRow other in plans.Rows)
                {
                    if (Convert.ToInt32(other["CoursePlanID"]) <= ownId)
                    {
                        number++;
                    }
                }
                row["PlanLabel"] = "#" + number;
                row["StatusText"] =
                    StudentUi.StatusText(Convert.ToString(row["Status"]));
                row["SubmittedText"] = FormatDate(row["SubmittedDate"]);
                row["ReviewedText"] = FormatDate(row["ReviewedDate"]);
            }

            loading = true;
            dgvPlans.DataSource = plans;
            loading = false;

            int index = -1;
            for (int i = 0; i < plans.Rows.Count; i++)
            {
                int id = Convert.ToInt32(plans.Rows[i]["CoursePlanID"]);
                int semester = Convert.ToInt32(plans.Rows[i]["SemesterID"]);
                if (selectPlanId > 0 && id == selectPlanId)
                {
                    index = i;
                    break;
                }
                if (selectPlanId <= 0 && index < 0 &&
                    semester == session.SemesterId)
                {
                    index = i;
                }
            }
            if (index < 0 && plans.Rows.Count > 0)
            {
                index = 0;
            }

            if (index >= 0)
            {
                dgvPlans.CurrentCell =
                    dgvPlans.Rows[index].Cells[colSemester.Index];
            }
            ShowSelectedPlan();
        }

        /// <summary>
        /// Formats a date for display; empty when there is none.
        /// </summary>
        private static string FormatDate(object value)
        {
            return value == DBNull.Value
                ? "-"
                : Convert.ToDateTime(value).ToString("dd MMM yyyy");
        }

        /// <summary>Updates plan details when the student selects a different row.</summary>
        private void dgvPlans_SelectionChanged(object sender, EventArgs e)
        {
            if (!loading)
            {
                ShowSelectedPlan();
            }
        }

        /// <summary>Clips the status label to a pill at the current display scale.</summary>
        private void RoundStatusBadge()
        {
            int height = lblStatusBadge.Height;
            if (height < 2) return;
            using (var path = AdminManagementUi.RoundedPath(0, 0, lblStatusBadge.Width, height, height / 2))
                lblStatusBadge.Region = new Region(path);
        }

        /// <summary>Shows the courses, dates and remarks of the selected plan.</summary>
        private void ShowSelectedPlan()
        {
            DataRow plan = GetSelectedRow();
            btnDeletePlan.Enabled = plan != null;
            if (plan == null)
            {
                lblPlanTitle.Text = "Plan details";
                lblStatusBadge.Text = "No plan";
                lblStatusBadge.ForeColor = StudentUi.StatusColor("Draft");
                lblStatusBadge.BackColor = Color.FromArgb(234, 241, 246);
                lblAdviser.Text = "Adviser: " + AdviserText();
                lblDates.Text = string.Empty;
                dgvPlanCourses.DataSource = null;
                lblTotal.Text = "Total: 0 credit hours";
                txtRemarks.Text = "You have not created a course plan yet.";
                lblMessage.ForeColor = Color.FromArgb(80, 99, 121);
                lblMessage.Text = "Create a plan from the eligible courses.";
                btnEditPlan.Text = "Start a new plan";
                btnEditPlan.Enabled = true;
                return;
            }

            int planId = Convert.ToInt32(plan["CoursePlanID"]);
            string status = Convert.ToString(plan["Status"]);
            bool isCurrentSemester =
                Convert.ToInt32(plan["SemesterID"]) == session.SemesterId;

            lblPlanTitle.Text = "Plan " + Convert.ToString(plan["PlanLabel"]) + " \u00b7 " +
                Convert.ToString(plan["SemesterName"]);
            lblStatusBadge.Text = StudentUi.StatusText(status);
            lblStatusBadge.ForeColor = StudentUi.StatusColor(status);
            lblStatusBadge.BackColor = status == "Approved" ? Color.FromArgb(220, 242, 236)
                : status == "NeedsRevision" ? Color.FromArgb(255, 242, 214)
                : status == "Rejected" ? Color.FromArgb(253, 231, 228)
                : status == "Submitted" ? Color.FromArgb(225, 237, 251)
                : Color.FromArgb(234, 241, 246);
            lblAdviser.Text = "Adviser: " + (plan["AdviserName"] == DBNull.Value
                ? AdviserText()
                : Convert.ToString(plan["AdviserName"]));
            lblDates.Text = "Submitted: " + Convert.ToString(plan["SubmittedText"]) +
                "     Reviewed: " + Convert.ToString(plan["ReviewedText"]);

            DataTable courses = session.Planner.GetStudentPlanCourses(
                planId,
                session.StudentId, includeDetails: true);
            dgvPlanCourses.DataSource = courses;
            int credits = 0;
            foreach (DataRow row in courses.Rows)
            {
                credits += Convert.ToInt32(row["Credits"]);
            }
            lblTotal.Text = "Total: " + credits + " credit hours \u00b7 " +
                courses.Rows.Count + " course(s)";

            string remarks = plan["AdviserRemarks"] == DBNull.Value
                ? string.Empty
                : Convert.ToString(plan["AdviserRemarks"]).Trim();
            if (remarks.Length > 0)
            {
                txtRemarks.Text = remarks;
            }
            else if (status == "Submitted")
            {
                txtRemarks.Text = "Your adviser has not reviewed this plan yet.";
            }
            else if (status == "Draft")
            {
                txtRemarks.Text = "This plan has not been submitted.";
            }
            else
            {
                txtRemarks.Text = "Your adviser left no remarks.";
            }

            lblMessage.ForeColor = Color.FromArgb(80, 99, 121);
            lblMessage.Text = status == "Approved"
                ? "These are your approved courses, including any changes " +
                    "your adviser made."
                : string.Empty;

            if (isCurrentSemester && StudentUi.IsEditable(status))
            {
                btnEditPlan.Text = status == "NeedsRevision"
                    ? "Revise and resubmit"
                    : "Continue editing";
                btnEditPlan.Enabled = true;
            }
            else if (isCurrentSemester)
            {
                // Approved or awaiting review: it cannot be changed, but its
                // courses can start a new plan.
                btnEditPlan.Text = "Copy to new plan";
                btnEditPlan.Enabled = true;
            }
            else
            {
                btnEditPlan.Text = "Past semester";
                btnEditPlan.Enabled = false;
            }
        }

        /// <summary>Warns when deletion also removes the plan from the adviser’s view, then requests confirmation.</summary>
        private void btnDeletePlan_Click(object sender, EventArgs e)
        {
            DataRow plan = GetSelectedRow();
            if (plan == null)
            {
                return;
            }

            int planId = Convert.ToInt32(plan["CoursePlanID"]);
            string label = Convert.ToString(plan["PlanLabel"]);
            string status = Convert.ToString(plan["Status"]);
            DialogResult confirm = MessageBox.Show(
                status == "Draft"
                    ? "Delete plan " + label + "? This cannot be undone."
                    : "Delete plan " + label + "? It has already been sent " +
                        "to your adviser, and deleting it removes it for " +
                        "them too. This cannot be undone.",
                "Delete plan",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);
            if (confirm != DialogResult.Yes)
            {
                return;
            }

            string error;
            bool deleted;
            try
            {
                deleted = session.Planner.DeletePlan(
                    planId,
                    session.StudentId,
                    out error);
            }
            catch (Exception ex)
            {
                lblMessage.ForeColor = Color.FromArgb(154, 52, 18);
                lblMessage.Text = StudentUi.ReportError(
                    ex,
                    "The plan could not be deleted.");
                return;
            }

            if (deleted && (session.EditPlanId == planId || session.CopyFromPlanId == planId))
            {
                session.PendingOfferings = null;
                session.EditPlanId = session.CopyFromPlanId = 0;
            }
            if (!deleted) LoadPlans(0);
            lblMessage.ForeColor = deleted
                ? Color.FromArgb(7, 103, 94)
                : Color.FromArgb(154, 52, 18);
            lblMessage.Text = deleted
                ? "Plan " + label + " was deleted."
                : error;
        }

        /// <summary>
        /// Opens Course Selection with the selected plan's courses ticked.
        /// A draft or a plan the adviser returned is modified in place; any
        /// other plan is copied into a new plan and left untouched.
        /// </summary>
        private void OpenEditor()
        {
            // A plan from another semester must start with an empty selection.
            session.PendingOfferings = null;
            session.EditPlanId = 0;
            session.CopyFromPlanId = 0;
            DataRow plan = GetSelectedRow();
            if (plan != null &&
                Convert.ToInt32(plan["SemesterID"]) == session.SemesterId)
            {
                int selectedPlanId = Convert.ToInt32(plan["CoursePlanID"]);
                if (StudentUi.IsEditable(Convert.ToString(plan["Status"])))
                {
                    session.EditPlanId = selectedPlanId;
                }
                else
                {
                    session.CopyFromPlanId = selectedPlanId;
                }
            }
            Navigate(StudentNavigationTarget.CourseSelection);
        }

        /// <summary>
        /// Text shown for the adviser remarks of the selected plan.
        /// </summary>
        private string AdviserText()
        {
            return string.IsNullOrEmpty(session.Profile.AdviserName)
                ? "not assigned"
                : session.Profile.AdviserName;
        }

        /// <summary>
        /// Asks the navigator to open another student page and closes this one.
        /// </summary>
        private void Navigate(StudentNavigationTarget target)
        {
            NavigationTarget = target;
            Close();
        }
    }
}
