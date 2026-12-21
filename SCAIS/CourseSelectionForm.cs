using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace SCAIS
{
    /// <summary>
    /// Student screen 5: the student ticks preferred courses and can save a
    /// draft or submit the plan to the adviser. A new plan starts with
    /// nothing ticked and each save or submit creates another plan. When the
    /// student opens a draft or a plan the adviser returned, that plan's
    /// courses are shown and saving or submitting updates the same plan. The prerequisite and
    /// corequisite rules are checked when the plan is submitted; a plan that
    /// breaks a rule is not submitted and the problems are listed.
    /// Submitting notifies the observer (StudentDashboard).
    /// </summary>
    public partial class CourseSelectionForm : Form, IStudentPage
    {
        private readonly StudentSession session;
        private readonly EligibilityService eligibilityService =
            new EligibilityService();
        private DataTable options;
        private List<int> selectedIds = new List<int>();
        private int planId;
        private int editPlanId;
        private int copyFromPlanId;
        private int pendingPlanId;
        private string planStatus = string.Empty;
        private string adviserRemarks = string.Empty;
        private bool editable = true;
        private string submitIssues = string.Empty;
        private string pendingNotice = string.Empty;

        /// <summary>Where the student asked to go when this form closed.</summary>
        public StudentNavigationTarget NavigationTarget { get; private set; }

        /// <summary>
        /// Designer-only constructor; the app uses the StudentSession overload.
        /// </summary>
        public CourseSelectionForm()
            : this(null)
        {
        }

        /// <summary>
        /// Opens the selection page for the signed-in student and loads the plan being edited, if any.
        /// </summary>
        public CourseSelectionForm(StudentSession session)
        {
            if (!AuthenticatedUserContext.IsDesignTime)
            {
                if (session == null)
                    throw new UnauthorizedAccessException(
                        "An authenticated student session is required.");
                AuthenticatedUserContext.RequireStudent(session.StudentId);
            }
            InitializeComponent();
            this.session = session;
            dgvCourses.AutoGenerateColumns = false;

            FormClosing += delegate
            {
                NavigationTarget = StudentUi.TargetOnClose(NavigationTarget);
            };
            Load += CourseSelectionForm_Load;
            FormClosed += CourseSelectionForm_FormClosed;
            dgvCourses.CellClick += dgvCourses_CellClick;
            dgvCourses.DataBindingComplete += dgvCourses_DataBindingComplete;
            dgvCourses.CellFormatting += dgvCourses_CellFormatting;
            btnSaveDraft.Click += btnSaveDraft_Click;
            btnSubmit.Click += btnSubmit_Click;
            btnNavDashboard.Click += delegate { Navigate(StudentNavigationTarget.Dashboard); };
            btnNavEligible.Click += delegate { Navigate(StudentNavigationTarget.EligibleCourses); };
            btnNavPlan.Click += delegate { Navigate(StudentNavigationTarget.MyCoursePlan); };
            btnNavProgress.Click += delegate
            {
                StudentNavigationTarget target = StudentUi.OpenProgress(this, session);
                if (target != StudentNavigationTarget.None)
                    Navigate(target);
            };
            btnNavReports.Click += delegate
            {
                StudentNavigationTarget target = StudentUi.OpenReports(this, session);
                if (target != StudentNavigationTarget.None)
                {
                    Navigate(target);
                }
            };
            btnSignOut.Click += delegate { Navigate(StudentNavigationTarget.SignOut); };
        }

        private void CourseSelectionForm_Load(object sender, EventArgs e)
        {
            if (session == null)
            {
                MessageBox.Show(
                    "No authenticated student context is available.",
                    "Course selection",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                Close();
                return;
            }

            lblSubtitle.Text = session.FullName + " \u00b7 " +
                session.Profile.SpecializationName + " \u00b7 Student ID " +
                session.StudentId;
            lblSemester.Text = session.SemesterLabel;

            // Observer: the subject calls Update() when the plan changes.
            session.Observer.StatusChanged = OnPlanStatusChanged;

            editPlanId = session.EditPlanId;
            copyFromPlanId = session.CopyFromPlanId;
            session.EditPlanId = 0;
            session.CopyFromPlanId = 0;

            try
            {
                LoadPlanToEdit();
                LoadOptions();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    StudentUi.ReportError(
                        ex,
                        "The course selection could not be loaded."),
                    "Course selection",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                Close();
            }
        }

        /// <summary>
        /// Records Exit when the window is closed with the X button, so the app quits.
        /// </summary>
        private void CourseSelectionForm_FormClosed(
            object sender,
            FormClosedEventArgs e)
        {
            if (session != null)
            {
                session.Observer.StatusChanged = null;
            }
        }

        /// <summary>Observer callback: the plan changed status.</summary>
        private void OnPlanStatusChanged(int changedPlanId, PlanStatus status)
        {
            if (status == PlanStatus.Submitted)
            {
                string adviser = string.IsNullOrEmpty(session.Profile.AdviserName)
                    ? "your adviser"
                    : session.Profile.AdviserName;
                pendingNotice = "Your course plan was submitted to " + adviser +
                    ". You can follow its status under My course plan.";
            }
            else if (status == PlanStatus.Draft)
            {
                pendingNotice = "Your draft was saved. It has not been sent " +
                    "to your adviser yet.";
            }
        }

        /// <summary>
        /// Prepares the page for the plan the student opened: modifies a draft
        /// or returned plan in place, pre-fills a new plan from a copied plan,
        /// or starts empty. Also notes a plan still waiting for the adviser.
        /// </summary>
        private void LoadPlanToEdit()
        {
            pendingPlanId = 0;
            int sourceId = editPlanId > 0 ? editPlanId : copyFromPlanId;
            bool found = false;

            foreach (CoursePlan stored in session.Planner.ViewPlans(
                session.StudentId,
                session.SemesterId))
            {
                if (stored.Status == PlanStatus.Submitted &&
                    stored.PlanId != editPlanId &&
                    pendingPlanId == 0)
                {
                    pendingPlanId = stored.PlanId;
                }

                if (sourceId <= 0 || stored.PlanId != sourceId || found)
                {
                    continue;
                }

                found = true;
                if (editPlanId > 0)
                {
                    if (!StudentUi.IsEditable(stored.Status.ToString()))
                    {
                        // No longer modifiable: copy it into a new plan.
                        copyFromPlanId = editPlanId;
                        editPlanId = 0;
                    }
                    else
                    {
                        planId = stored.PlanId;
                        planStatus = stored.Status.ToString();
                        adviserRemarks = stored.AdviserRemarks ?? string.Empty;
                    }
                }

                selectedIds = new List<int>();
                if (stored.ProposedOfferings != null)
                {
                    foreach (CourseOffering offering in stored.ProposedOfferings)
                    {
                        selectedIds.Add(offering.OfferingId);
                    }
                }
            }

            if (!found)
            {
                editPlanId = 0;
                copyFromPlanId = 0;
            }
        }

        /// <summary>Loads every course option and marks the chosen ones.</summary>
        private void LoadOptions()
        {
            options = eligibilityService.GetStudentCourseOptions(
                session.StudentId,
                session.SemesterId,
                selectedIds);

            HashSet<int> known = new HashSet<int>();
            foreach (DataRow row in options.Rows)
            {
                known.Add(Convert.ToInt32(row["CourseOfferingID"]));
            }

            int before = selectedIds.Count;
            selectedIds.RemoveAll(delegate (int id) { return !known.Contains(id); });
            if (selectedIds.Count != before)
            {
                ShowMessage(
                    "Some courses in your saved plan are no longer " +
                    "available and were removed from the selection.",
                    true);
            }

            dgvCourses.DataSource = options;
            ShowTicks();

            if (!editable)
            {
                ShowMessage(
                    "Your plan is " + StudentUi.StatusText(planStatus) +
                    " and can no longer be changed here. Open My course plan " +
                    "to see it.",
                    false);
            }
            UpdateSummary();
            if (editPlanId > 0 && adviserRemarks.Trim().Length > 0)
            {
                ShowMessage(
                    "Adviser remarks: " + adviserRemarks.Trim(),
                    false);
            }
        }

        /// <summary>
        /// Re-draws the ticks after the grid is rebuilt.
        /// </summary>
        private void dgvCourses_DataBindingComplete(
            object sender,
            DataGridViewBindingCompleteEventArgs e)
        {
            ShowTicks();
        }

        /// <summary>Draws a tick on every row the student has chosen.</summary>
        private void ShowTicks()
        {
            foreach (DataGridViewRow gridRow in dgvCourses.Rows)
            {
                DataRowView view = gridRow.DataBoundItem as DataRowView;
                if (view == null)
                {
                    continue;
                }
                int offeringId = Convert.ToInt32(view["CourseOfferingID"]);
                gridRow.Cells[colSelect.Index].Value =
                    selectedIds.Contains(offeringId);
            }
        }

        /// <summary>
        /// Ticks or unticks the clicked course. Only a course the student has
        /// already completed or is taking now is refused here; prerequisites
        /// and corequisites are checked when the plan is submitted.
        /// </summary>
        private void dgvCourses_CellClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != colSelect.Index)
            {
                return;
            }

            if (!editable)
            {
                ShowMessage(
                    "Your plan is " + StudentUi.StatusText(planStatus) +
                    " and can no longer be changed.",
                    true);
                return;
            }

            DataRowView view =
                dgvCourses.Rows[e.RowIndex].DataBoundItem as DataRowView;
            if (view == null)
            {
                return;
            }

            int offeringId = Convert.ToInt32(view["CourseOfferingID"]);
            bool select = !selectedIds.Contains(offeringId);
            if (select)
            {
                if (!Convert.ToBoolean(view["CanPick"]))
                {
                    ShowMessage(
                        Convert.ToString(view["CourseCode"]) +
                            " cannot be added to a plan. " +
                            Convert.ToString(view["Eligibility"]) + ".",
                        true);
                    return;
                }
                selectedIds.Add(offeringId);
            }
            else
            {
                selectedIds.Remove(offeringId);
            }

            dgvCourses.Rows[e.RowIndex].Cells[colSelect.Index].Value = select;
            submitIssues = string.Empty;
            ShowMessage(string.Empty, false);
            UpdateSummary();
        }

        /// <summary>Updates the selection panel, the message area and the buttons.</summary>
        private void UpdateSummary()
        {
            lstSelection.Items.Clear();
            int credits = 0;
            foreach (int id in selectedIds)
            {
                foreach (DataRow row in options.Rows)
                {
                    if (Convert.ToInt32(row["CourseOfferingID"]) == id)
                    {
                        lstSelection.Items.Add(
                            Convert.ToString(row["CourseCode"]) + " - " +
                            Convert.ToString(row["CourseTitle"]) + " (" +
                            Convert.ToString(row["Credits"]) + " cr)");
                        credits += Convert.ToInt32(row["Credits"]);
                        break;
                    }
                }
            }

            lblTotal.Text = selectedIds.Count + " course(s) \u00b7 " +
                credits + " credit hours";

            if (submitIssues.Length > 0)
            {
                lblValidation.ForeColor = Color.FromArgb(154, 52, 18);
                lblValidation.Text = "Cannot submit:" + Environment.NewLine +
                    submitIssues;
            }
            else if (pendingPlanId > 0)
            {
                lblValidation.ForeColor = Color.FromArgb(146, 100, 0);
                lblValidation.Text = "Plan " + PlanTag(pendingPlanId) +
                    " is awaiting your adviser's review. You can save this " +
                    "plan as a draft; submitting opens once you receive " +
                    "feedback.";
            }
            else
            {
                lblValidation.ForeColor = Color.FromArgb(80, 99, 121);
                lblValidation.Text = !editable
                    ? "No changes can be made to this plan."
                    : selectedIds.Count == 0
                        ? "Click the Select box next to the courses you want to take."
                        : "Prerequisites and corequisites are checked when " +
                            "you submit the plan.";
            }

            lblPlanStatus.ForeColor = Color.FromArgb(80, 99, 121);
            lblPlanStatus.Text = editPlanId > 0
                ? "Modifying plan " + PlanTag(editPlanId) + " (" +
                    StudentUi.StatusText(planStatus) + ")"
                : copyFromPlanId > 0
                    ? "New plan, started from the courses of plan " +
                        PlanTag(copyFromPlanId) + ". The original plan is unchanged."
                    : "New plan - your saved and submitted plans are listed " +
                        "under My course plan.";

            btnSaveDraft.Enabled = editable && selectedIds.Count > 0;
            btnSubmit.Enabled =
                editable && selectedIds.Count > 0 && pendingPlanId == 0;
        }

        private void btnSaveDraft_Click(object sender, EventArgs e)
        {
            int savedPlanId;
            string error;
            pendingNotice = string.Empty;
            bool saved;
            try
            {
                saved = session.Planner.SaveDraft(
                    session.StudentId,
                    session.SemesterId,
                    editPlanId,
                    selectedIds,
                    out savedPlanId,
                    out error);
            }
            catch (Exception ex)
            {
                ShowMessage(
                    StudentUi.ReportError(ex, "Your draft could not be saved."),
                    true);
                return;
            }

            if (!saved)
            {
                ShowMessage(error, true);
                return;
            }

            submitIssues = string.Empty;
            if (editPlanId > 0)
            {
                // Still modifying the same plan.
                UpdateSummary();
                ShowMessage(
                    "Plan " + PlanTag(savedPlanId) + " was saved. It has not been " +
                    "sent to your adviser yet.",
                    false);
                return;
            }

            // The saved plan is its own record now; start the next one empty.
            copyFromPlanId = 0;
            selectedIds = new List<int>();
            ShowTicks();
            UpdateSummary();
            ShowMessage(
                "Draft saved as plan " + PlanTag(savedPlanId) + ". It has not been " +
                "sent to your adviser. You can choose courses for another " +
                "plan, or open it under My course plan.",
                false);
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            DialogResult confirm = MessageBox.Show(
                "Submit these " + selectedIds.Count +
                    " course(s) to your adviser for review?",
                "Submit plan",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes)
            {
                return;
            }

            int submittedPlanId;
            string error;
            pendingNotice = string.Empty;
            bool submitted;
            try
            {
                // Build the plan the student is working on and hand it to the
                // service (SubmitPlan in the sequence diagram). The service
                // validates it, the plan submits itself, then it is saved and
                // the observers are notified.
                CoursePlan plan = new CoursePlan();
                plan.PlanId = editPlanId;
                plan.Status = planStatus == "NeedsRevision"
                    ? PlanStatus.NeedsRevision
                    : PlanStatus.Draft;
                List<CourseOffering> chosen = new List<CourseOffering>();
                foreach (int offeringId in selectedIds)
                {
                    CourseOffering offering = new CourseOffering();
                    offering.OfferingId = offeringId;
                    offering.IsAvailable = true;
                    chosen.Add(offering);
                }
                plan.Modify(chosen);

                submitted = session.Planner.SubmitPlan(
                    plan,
                    session.StudentId,
                    session.SemesterId,
                    out submittedPlanId,
                    out error);
            }
            catch (Exception ex)
            {
                ShowMessage(
                    StudentUi.ReportError(ex, "Your plan could not be submitted."),
                    true);
                return;
            }

            if (!submitted)
            {
                // Validation runs inside the submit: a failed rule blocks it
                // and nothing is sent to the adviser.
                // Pop-up first so the failure cannot be missed; the reasons
                // are listed in the panel once it is closed.
                MessageBox.Show(
                    "Submission failed.",
                    "Submit plan",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                submitIssues = FormatIssues(error);
                UpdateSummary();
                ShowMessage(string.Empty, false);
                return;
            }

            planId = submittedPlanId;
            planStatus = "Submitted";
            editable = false;
            MessageBox.Show(
                string.IsNullOrEmpty(pendingNotice)
                    ? "Your course plan was submitted."
                    : pendingNotice,
                "Plan submitted",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            Navigate(StudentNavigationTarget.MyCoursePlan);
        }

        private void dgvCourses_CellFormatting(
            object sender,
            DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != colEligibility.Index)
            {
                return;
            }

            DataRowView row =
                dgvCourses.Rows[e.RowIndex].DataBoundItem as DataRowView;
            if (row == null)
            {
                return;
            }

            e.CellStyle.ForeColor = Convert.ToBoolean(row["CanSelect"])
                ? Color.FromArgb(7, 103, 94)
                : Color.FromArgb(154, 52, 18);
        }

        /// <summary>The plan's number as the student sees it, for example "#2".</summary>
        private string PlanTag(int storedPlanId)
        {
            int number = 0;
            try
            {
                number = session.Planner.GetPlanNumber(
                    session.StudentId,
                    storedPlanId);
            }
            catch (Exception ex)
            {
                StudentUi.ReportError(ex, "A plan number could not be read.");
            }
            return "#" + (number > 0 ? number : storedPlanId);
        }

        /// <summary>Turns the service's error text into one bullet per problem.</summary>
        private static string FormatIssues(string error)
        {
            List<string> lines = new List<string>();
            foreach (string line in (error ?? string.Empty).Split(
                new[] { '\r', '\n' },
                StringSplitOptions.RemoveEmptyEntries))
            {
                string text = line.Trim().TrimStart('\u2022', '-', ' ');
                if (text.Length > 0 && !lines.Contains(text))
                {
                    lines.Add(text);
                }
            }
            return "\u2022 " + string.Join(
                Environment.NewLine + "\u2022 ",
                lines.ToArray());
        }

        /// <summary>
        /// Shows a status line under the table, red for errors.
        /// </summary>
        private void ShowMessage(string text, bool isError)
        {
            lblMessage.ForeColor = isError
                ? Color.FromArgb(154, 52, 18)
                : Color.FromArgb(7, 103, 94);
            lblMessage.Text = text;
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
