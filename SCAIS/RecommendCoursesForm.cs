using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace SCAIS
{
    public partial class RecommendCoursesForm : Form
    {
        private const string DefaultRecommendationDescription =
            "Validate recommended courses against completed courses and the current plan.";
        private int coursePlanId;
        private int studentId;
        private int adviserId;
        private int semesterId;
        private DataTable submittedCourses;
        private CoursePlanService coursePlanService;
        private string adviserRemarks = string.Empty;
        private readonly List<int> selectedRecommendationIds =
            new List<int>();
        private readonly Dictionary<int, decimal> selectedRecommendationCredits =
            new Dictionary<int, decimal>();
        private bool canModifyPlan;
        private bool selectedPlanCanBeConfirmed;
        private readonly HashSet<int> missingCorequisiteCourseIds =
            new HashSet<int>();
        private bool approvalCompleted;
        private bool closeCancelled;

        public AdviserNavigationTarget NavigationTarget { get; private set; }

        public RecommendCoursesForm()
        {
            InitializeComponent();
            AdviserDashboardForm.AdviserFormStyling.Apply(this);
            lblInfoDescription.MaximumSize = new Size(
                pnlRecommendationInfo.ClientSize.Width - 28,
                0);
            dgvRecommendedCourses.CellContentClick +=
                dgvRecommendedCourses_CellContentClick;
            btnNavDashboard.Click += btnNavDashboard_Click;
            btnAdviseeReview.Click += btnAdviseeReview_Click;
            btnSignOut.Click += btnSignOut_Click;
            btnReports.Click += btnReports_Click;
            FormClosing += RecommendCoursesForm_FormClosing;
        }

        public RecommendCoursesForm(
            int coursePlanId,
            string studentDetails) : this()
        {
            this.coursePlanId = coursePlanId;

            lblStudentDetails.Text = studentDetails;
        }

        public RecommendCoursesForm(
            int coursePlanId,
            string studentDetails,
            DataTable submittedCourses,
            string adviserRemarks)
            : this(
                coursePlanId,
                studentDetails,
                submittedCourses,
                adviserRemarks,
                (CoursePlanService)null)
        {
        }

        public RecommendCoursesForm(
            int coursePlanId,
            string studentDetails,
            DataTable submittedCourses,
            string adviserRemarks,
            int adviserId)
            : this(
                coursePlanId,
                studentDetails,
                submittedCourses,
                adviserRemarks,
                (CoursePlanService)null)
        {
            this.adviserId = adviserId;
            semesterId = CoursePlanService.DevelopmentSemesterId;
        }

        public RecommendCoursesForm(
            int coursePlanId,
            string studentDetails,
            DataTable submittedCourses,
            string adviserRemarks,
            CoursePlanService coursePlanService,
            int studentId = 0)
            : this(coursePlanId, studentDetails)
        {
            this.coursePlanService = coursePlanService;
            this.studentId = studentId;
            if (coursePlanService != null)
            {
                adviserId = coursePlanService.CurrentAdviserId;
                semesterId = coursePlanService.CurrentSemesterId;
            }
            this.submittedCourses = submittedCourses == null
                ? null
                : submittedCourses.Copy();
            this.adviserRemarks = adviserRemarks ?? string.Empty;
        }

        // Retrieve available courses for the selected semester
        private void LoadAvailableCourses()
        {
            try
            {
                if (adviserId <= 0 || semesterId <= 0)
                {
                    throw new InvalidOperationException(
                        "The adviser and semester context is unavailable.");
                }

                canModifyPlan = coursePlanService != null &&
                    coursePlanService.CanModifyPlan(coursePlanId);
                EligibilityService eligibilityService =
                    new EligibilityService();
                var results =
                    eligibilityService.GetRecommendationResults(
                        coursePlanId,
                        selectedRecommendationIds,
                        adviserId,
                        semesterId);

                if (!canModifyPlan)
                {
                    foreach (DataRow row in results.Rows)
                    {
                        row["Eligibility"] = "Plan is read-only";
                        row["ActionText"] = "Unavailable";
                    }
                }

                // Bind DataGridView columns
                dgvRecommendedCourses.AutoGenerateColumns = false;

                colCourse.DataPropertyName = "CourseName";
                colCredits.DataPropertyName = "Credits";
                colEligibility.DataPropertyName = "Eligibility";
                colAction.DataPropertyName = "ActionText";

                colCourseOfferingID.DataPropertyName =
                    "CourseOfferingID";

                dgvRecommendedCourses.DataSource = results;
                ReadSelectionState(results);
                UpdateSelectionSummary();
            }
            catch (Exception ex)
            {
                canModifyPlan = false;
                selectedPlanCanBeConfirmed = false;
                missingCorequisiteCourseIds.Clear();
                lblInfoDescription.Text =
                    "Unable to validate the current recommendations: " +
                    ex.Message;
                HighlightRequiredCorequisites();
                UpdateSelectionSummary();
                MessageBox.Show(
                    "Unable to load course recommendations: " + ex.Message,
                    "Course recommendations",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void ReadSelectionState(DataTable results)
        {
            selectedPlanCanBeConfirmed = false;
            missingCorequisiteCourseIds.Clear();
            string guidance = string.Empty;

            if (results.Rows.Count > 0)
            {
                DataRow summary = results.Rows[0];
                selectedPlanCanBeConfirmed =
                    Convert.ToBoolean(summary["PlanCanBeConfirmed"]);
                guidance =
                    Convert.ToString(summary["CorequisiteGuidance"]);

                string courseIds =
                    Convert.ToString(
                        summary["MissingCorequisiteCourseIDs"]);
                foreach (string value in courseIds.Split(','))
                {
                    int courseId;
                    if (int.TryParse(value, out courseId))
                    {
                        missingCorequisiteCourseIds.Add(courseId);
                    }
                }
            }

            lblInfoDescription.Text = string.IsNullOrEmpty(guidance)
                ? DefaultRecommendationDescription
                : guidance;
            HighlightRequiredCorequisites();
        }

        private void HighlightRequiredCorequisites()
        {
            foreach (DataGridViewRow row in dgvRecommendedCourses.Rows)
            {
                DataRowView course =
                    row.DataBoundItem as DataRowView;
                if (course == null ||
                    course["CourseID"] == DBNull.Value)
                {
                    row.DefaultCellStyle.BackColor = Color.Empty;
                    row.DefaultCellStyle.SelectionBackColor =
                        Color.Empty;
                    continue;
                }

                int courseId = Convert.ToInt32(course["CourseID"]);
                bool isRequiredCorequisite =
                    missingCorequisiteCourseIds.Contains(courseId);
                Color background = isRequiredCorequisite
                    ? Color.FromArgb(255, 242, 204)
                    : Color.Empty;
                row.DefaultCellStyle.BackColor = background;
                row.DefaultCellStyle.SelectionBackColor = background;
            }
        }



        private void RecommendCourseForm_Load(object sender, EventArgs e)
        {
            LoadAvailableCourses();
        }

        private void dgvRecommendedCourses_CellContentClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != colAction.Index)
            {
                return;
            }

            DataRowView displayedRow =
                dgvRecommendedCourses.Rows[e.RowIndex].DataBoundItem as DataRowView;
            if (displayedRow == null)
            {
                return;
            }

            if (!canModifyPlan)
            {
                MessageBox.Show(
                    "This plan is no longer available for modification.",
                    "Plan is read-only",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                LoadAvailableCourses();
                return;
            }

            int offeringId =
                Convert.ToInt32(displayedRow["CourseOfferingID"]);
            if (selectedRecommendationIds.Contains(offeringId))
            {
                selectedRecommendationIds.Remove(offeringId);
                selectedRecommendationCredits.Remove(offeringId);
                LoadAvailableCourses();
                return;
            }

            string action = Convert.ToString(displayedRow["ActionText"]);
            if (action != "Recommend")
            {
                MessageBox.Show(
                    Convert.ToString(displayedRow["Eligibility"]),
                    "Course unavailable",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            try
            {
                if (coursePlanService == null ||
                    !coursePlanService.CanModifyPlan(coursePlanId))
                {
                    canModifyPlan = false;
                    LoadAvailableCourses();
                    MessageBox.Show(
                        "This plan is no longer available for modification.",
                        "Plan is read-only",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return;
                }

                EligibilityService eligibilityService =
                    new EligibilityService();
                List<int> proposedRecommendationIds =
                    new List<int>(selectedRecommendationIds);
                proposedRecommendationIds.Add(offeringId);
                DataTable currentResults =
                    eligibilityService.GetRecommendationResults(
                        coursePlanId,
                        proposedRecommendationIds,
                        adviserId,
                        semesterId);
                DataRow currentCandidate = FindCandidate(
                    currentResults,
                    offeringId);

                if (currentCandidate == null ||
                    Convert.ToString(currentCandidate["ActionText"]) != "Remove" ||
                    !Convert.ToBoolean(
                        currentCandidate["PlanCanBeSelected"]))
                {
                    MessageBox.Show(
                        currentCandidate == null
                            ? "This course is no longer available."
                            : Convert.ToString(currentCandidate["Eligibility"]),
                        "Course unavailable",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    LoadAvailableCourses();
                    return;
                }

                if (submittedCourses != null)
                {
                    EnsureModificationColumns(submittedCourses);
                    int courseId =
                        Convert.ToInt32(currentCandidate["CourseID"]);
                    if (ContainsCourse(submittedCourses, courseId))
                    {
                        MessageBox.Show(
                            "This course is already in the submitted plan.",
                            "Duplicate course",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                        LoadAvailableCourses();
                        return;
                    }
                }

                selectedRecommendationIds.Add(offeringId);
                selectedRecommendationCredits[offeringId] =
                    Convert.ToDecimal(currentCandidate["Credits"]);
                LoadAvailableCourses();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to select this recommendation: " + ex.Message,
                    "Recommendation error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void UpdateSelectionSummary()
        {
            decimal totalCredits = 0;
            foreach (decimal credits in selectedRecommendationCredits.Values)
            {
                totalCredits += credits;
            }

            lblSelectedCount.Text = string.Format(
                "Selected courses: {0}",
                selectedRecommendationIds.Count);
            lblRecommendedCredits.Text = string.Format(
                "Recommended credits: {0:0.##}",
                totalCredits);
            btnReviewRevisedPlan.Enabled =
                canModifyPlan &&
                selectedRecommendationIds.Count > 0 &&
                selectedPlanCanBeConfirmed;
        }

        private void btnReviewRevisedPlan_Click(
            object sender,
            EventArgs e)
        {
            if (selectedRecommendationIds.Count == 0)
            {
                return;
            }

            try
            {
                if (coursePlanService == null ||
                    !coursePlanService.CanModifyPlan(coursePlanId))
                {
                    canModifyPlan = false;
                    LoadAvailableCourses();
                    MessageBox.Show(
                        "This plan is no longer available for modification.",
                        "Plan is read-only",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return;
                }

                if (submittedCourses == null)
                {
                    MessageBox.Show(
                        "The submitted courses are not available for modification.",
                        "Unable to review plan",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return;
                }

                EnsureModificationColumns(submittedCourses);
                EligibilityService eligibilityService =
                    new EligibilityService();
                DataTable currentResults =
                    eligibilityService.GetRecommendationResults(
                        coursePlanId,
                        selectedRecommendationIds,
                        adviserId,
                        semesterId);

                if (!CanConfirmPlan(currentResults))
                {
                    string message = GetPlanGuidance(currentResults);
                    LoadAvailableCourses();
                    MessageBox.Show(
                        message,
                        "Revised plan is not eligible",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                foreach (int offeringId in selectedRecommendationIds)
                {
                    DataRow candidate = FindCandidate(
                        currentResults,
                        offeringId);
                    if (candidate == null ||
                        Convert.ToString(candidate["Validation"]) != "Passed")
                    {
                        MessageBox.Show(
                            candidate == null
                                ? "A selected recommendation is no longer available."
                                : Convert.ToString(candidate["Eligibility"]),
                            "Recommendation unavailable",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                        LoadAvailableCourses();
                        return;
                    }
                }

                DataTable revisedCourses = submittedCourses.Copy();
                revisedCourses.Columns["Decision"].ReadOnly = false;
                foreach (DataRow originalCourse in revisedCourses.Rows)
                {
                    originalCourse["Decision"] = "Keep in plan";
                }

                foreach (int offeringId in selectedRecommendationIds)
                {
                    DataRow candidate = FindCandidate(
                        currentResults,
                        offeringId);
                    int courseId = Convert.ToInt32(candidate["CourseID"]);
                    if (ContainsCourse(revisedCourses, courseId))
                    {
                        MessageBox.Show(
                            "A selected course is already in the submitted plan.",
                            "Duplicate course",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                        return;
                    }

                    DataRow recommendation = revisedCourses.NewRow();
                    recommendation["CourseOfferingID"] =
                        candidate["CourseOfferingID"];
                    recommendation["CourseID"] = candidate["CourseID"];
                    recommendation["CourseName"] = candidate["CourseName"];
                    recommendation["Credits"] = candidate["Credits"];
                    recommendation["Validation"] = "Passed";
                    recommendation["Decision"] = "Add recommendation";
                    revisedCourses.Rows.Add(recommendation);
                }

                using (ModifySubmittedPlanForm form =
                    new ModifySubmittedPlanForm(
                        coursePlanId,
                        lblStudentDetails.Text,
                        adviserRemarks,
                        revisedCourses,
                        coursePlanService,
                        studentId))
                {
                    this.Hide();
                    DialogResult result = form.ShowDialog(this);

                    if (form.NavigationTarget !=
                        AdviserNavigationTarget.None)
                    {
                        RequestNavigation(form.NavigationTarget);
                        return;
                    }

                    if (result == DialogResult.OK)
                    {
                        approvalCompleted = true;
                        this.DialogResult = DialogResult.OK;
                        this.Close();
                        return;
                    }

                    this.Show();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to prepare the revised plan: " + ex.Message,
                    "Recommendation error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private static DataRow FindCandidate(DataTable candidates, int offeringId)
        {
            foreach (DataRow candidate in candidates.Rows)
            {
                if (Convert.ToInt32(candidate["CourseOfferingID"]) == offeringId)
                {
                    return candidate;
                }
            }

            return null;
        }

        private static bool CanConfirmPlan(DataTable candidates)
        {
            return candidates.Rows.Count > 0 &&
                Convert.ToBoolean(
                    candidates.Rows[0]["PlanCanBeConfirmed"]);
        }

        private static string GetPlanGuidance(DataTable candidates)
        {
            if (candidates.Rows.Count == 0)
            {
                return "The selected course offerings could not be validated.";
            }

            string guidance =
                Convert.ToString(
                    candidates.Rows[0]["CorequisiteGuidance"]);
            if (!string.IsNullOrEmpty(guidance))
            {
                return guidance;
            }

            string validation =
                Convert.ToString(candidates.Rows[0]["PlanValidation"]);
            return string.IsNullOrEmpty(validation)
                ? "The proposed plan is not eligible."
                : validation;
        }

        private static void EnsureModificationColumns(DataTable courses)
        {
            string[] requiredColumns =
            {
                "CourseOfferingID",
                "CourseID",
                "CourseName",
                "Credits",
                "Validation",
                "Decision"
            };

            foreach (string column in requiredColumns)
            {
                if (!courses.Columns.Contains(column))
                {
                    throw new InvalidOperationException(
                        "The submitted course data is missing the " +
                        column + " column.");
                }
            }
        }

        private static bool ContainsCourse(DataTable courses, int courseId)
        {
            foreach (DataRow course in courses.Rows)
            {
                if (Convert.ToInt32(course["CourseID"]) == courseId)
                {
                    return true;
                }
            }

            return false;
        }

        private void btnBackToReview_Click(
            object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnBackToReview_Click_1(object sender, EventArgs e)
        {
            this.Close();

        }

        private void btnNavDashboard_Click(object sender, EventArgs e)
        {
            RequestNavigation(AdviserNavigationTarget.Dashboard);
        }

        private void btnAdviseeReview_Click(object sender, EventArgs e)
        {
            RequestNavigation(AdviserNavigationTarget.AssignedAdvisees);
        }

        private void btnSignOut_Click(object sender, EventArgs e)
        {
            RequestNavigation(AdviserNavigationTarget.SignOut);
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            if (studentId <= 0 || adviserId <= 0 || semesterId <= 0)
            {
                MessageBox.Show(
                    "Student report context is unavailable.",
                    "Student reports",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            using (ReportsForm reports = new ReportsForm(
                studentId,
                adviserId,
                semesterId))
            {
                reports.ShowDialog(this);
                if (reports.NavigationTarget != AdviserNavigationTarget.None)
                {
                    RequestNavigation(reports.NavigationTarget);
                }
            }
        }

        private void RequestNavigation(AdviserNavigationTarget target)
        {
            closeCancelled = false;
            NavigationTarget = target;
            this.Close();

            if (closeCancelled)
            {
                this.Show();
            }
        }

        private void RecommendCoursesForm_FormClosing(
            object sender,
            FormClosingEventArgs e)
        {
            if (approvalCompleted || selectedRecommendationIds.Count == 0)
            {
                return;
            }

            DialogResult answer = MessageBox.Show(
                "Leave course recommendations? Your selected courses have " +
                "not been approved and will be discarded.",
                "Discard recommendations",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (answer != DialogResult.Yes)
            {
                e.Cancel = true;
                closeCancelled = true;
                NavigationTarget = AdviserNavigationTarget.None;
                this.DialogResult =
                    System.Windows.Forms.DialogResult.None;
            }
        }
    }
}