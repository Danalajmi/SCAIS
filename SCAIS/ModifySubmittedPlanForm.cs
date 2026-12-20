using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;

namespace SCAIS
{
    public partial class ModifySubmittedPlanForm : Form
    {
        private int coursePlanId;
        private int studentId;
        private CoursePlanService coursePlanService;
        private bool canModifyPlan;
        private bool proposedPlanEligible;
        private readonly Dictionary<int, string> initialDecisions =
            new Dictionary<int, string>();
        private string initialAdviserRemarks = string.Empty;
        private bool approvalCompleted;

        public AdviserNavigationTarget NavigationTarget { get; private set; }

        public ModifySubmittedPlanForm()
        {
            InitializeComponent();
            AdviserDashboardForm.AdviserFormStyling.Apply(this);

            btnApproveRevisedPlan.Enabled = false;
            btnNavDashboard.Click += btnNavDashboard_Click;
            btnAdviseeReview.Click += btnAdviseeReview_Click;
            btnSignOut.Click += btnSignOut_Click;
            btnReports.Click += btnReports_Click;
            FormClosing += ModifySubmittedPlanForm_FormClosing;
            dgvModifiedCourses.CurrentCellDirtyStateChanged +=
                dgvModifiedCourses_CurrentCellDirtyStateChanged;
            dgvModifiedCourses.CellValueChanged +=
                dgvModifiedCourses_CellValueChanged;
        }

        public ModifySubmittedPlanForm(
            int coursePlanId,
            string studentDetails,
            string remarks,
            DataTable courses)
            : this(
                coursePlanId,
                studentDetails,
                remarks,
                courses,
                (CoursePlanService)null)
        {
        }

        public ModifySubmittedPlanForm(
            int coursePlanId,
            string studentDetails,
            string remarks,
            DataTable courses,
            int adviserId)
            : this(
                coursePlanId,
                studentDetails,
                remarks,
                courses,
                (CoursePlanService)null)
        {
        }

        public ModifySubmittedPlanForm(
            int coursePlanId,
            string studentDetails,
            string remarks,
            DataTable courses,
            CoursePlanService coursePlanService,
            int studentId = 0) : this()
        {
            this.coursePlanId = coursePlanId;
            this.studentId = studentId;
            this.coursePlanService = coursePlanService;

            lblStudentDetails.Text = studentDetails;
            txtAdviserRemarks.Text = remarks;
            initialAdviserRemarks = remarks ?? string.Empty;

            // Copy the original courses for temporary editing
            DataTable dt = courses.Copy();

            dt.Columns["Decision"].ReadOnly = false;

            foreach (DataRow row in dt.Rows)
            {
                if (Convert.ToString(row["Decision"]) != "Add recommendation")
                {
                    row["Decision"] = "Keep in plan";
                }

                initialDecisions[
                    Convert.ToInt32(row["CourseOfferingID"])] =
                    Convert.ToString(row["Decision"]);
            }

            // Bind the DataGridView columns
            dgvModifiedCourses.AutoGenerateColumns = false;

            colCourse.DataPropertyName = "CourseName";
            colCredits.DataPropertyName = "Credits";
            colValidation.DataPropertyName = "Validation";
            colDecision.DataPropertyName = "Decision";

            dgvModifiedCourses.DataSource = dt;
            ConfigureDecisionChoices();
        }

        private void ModifySubmittedPlanForm_Load(object sender, EventArgs e)
        {
            try
            {
                canModifyPlan = coursePlanService != null &&
                    coursePlanService.CanModifyPlan(coursePlanId);
                txtAdviserRemarks.ReadOnly = !canModifyPlan;
                dgvModifiedCourses.ReadOnly = !canModifyPlan;
                RevalidateProposedCourseList();
            }
            catch (Exception ex)
            {
                canModifyPlan = false;
                proposedPlanEligible = false;
                btnApproveRevisedPlan.Enabled = false;
                txtAdviserRemarks.ReadOnly = true;
                dgvModifiedCourses.ReadOnly = true;
                MessageBox.Show(
                    "Unable to verify plan approval permissions: " + ex.Message,
                    "Plan approval",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void ConfigureDecisionChoices()
        {
            foreach (DataGridViewRow gridRow in dgvModifiedCourses.Rows)
            {
                DataRowView course =
                    gridRow.DataBoundItem as DataRowView;
                if (course == null)
                {
                    continue;
                }

                int offeringId =
                    Convert.ToInt32(course["CourseOfferingID"]);
                string initialDecision;
                if (!initialDecisions.TryGetValue(
                        offeringId,
                        out initialDecision))
                {
                    continue;
                }

                DataGridViewComboBoxCell decisionCell =
                    gridRow.Cells[colDecision.Index]
                        as DataGridViewComboBoxCell;
                if (decisionCell == null)
                {
                    continue;
                }

                decisionCell.Items.Clear();
                if (initialDecision == "Add recommendation")
                {
                    decisionCell.Items.Add("Add recommendation");
                }
                else
                {
                    decisionCell.Items.Add("Keep in plan");
                }
                decisionCell.Items.Add("Remove from plan");
            }
        }

        private void dgvModifiedCourses_CurrentCellDirtyStateChanged(
            object sender,
            EventArgs e)
        {
            if (dgvModifiedCourses.IsCurrentCellDirty &&
                dgvModifiedCourses.CurrentCell is DataGridViewComboBoxCell)
            {
                dgvModifiedCourses.CommitEdit(
                    DataGridViewDataErrorContexts.Commit);
            }
        }

        private void dgvModifiedCourses_CellValueChanged(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 &&
                e.ColumnIndex == colDecision.Index)
            {
                RevalidateProposedCourseList();
            }
        }

        private bool RevalidateProposedCourseList()
        {
            proposedPlanEligible = false;
            DataTable currentCourses =
                dgvModifiedCourses.DataSource as DataTable;
            if (!canModifyPlan || currentCourses == null)
            {
                UpdateApprovalAvailability();
                return false;
            }

            try
            {
                List<int> proposedOfferingIds = new List<int>();
                bool decisionsAreValid = true;

                foreach (DataRow course in currentCourses.Rows)
                {
                    int offeringId =
                        Convert.ToInt32(course["CourseOfferingID"]);
                    string decision =
                        Convert.ToString(course["Decision"]);
                    string initialDecision;
                    bool isRecommendation =
                        initialDecisions.TryGetValue(
                            offeringId,
                            out initialDecision) &&
                        initialDecision == "Add recommendation";

                    if (decision == "Remove from plan")
                    {
                        course["Validation"] =
                            "Removed from proposed plan";
                        continue;
                    }

                    if ((isRecommendation &&
                            decision == "Add recommendation") ||
                        (!isRecommendation &&
                            initialDecisions.ContainsKey(offeringId) &&
                            decision == "Keep in plan"))
                    {
                        proposedOfferingIds.Add(offeringId);
                        continue;
                    }

                    course["Validation"] = "Invalid decision";
                    decisionsAreValid = false;
                }

                if (proposedOfferingIds.Count == 0)
                {
                    UpdateApprovalAvailability();
                    return false;
                }

                EligibilityService eligibilityService =
                    new EligibilityService();
                DataTable validations =
                    eligibilityService.GetPlanValidationResults(
                        coursePlanId,
                        proposedOfferingIds,
                        coursePlanService.CurrentAdviserId,
                        coursePlanService.CurrentSemesterId);
                Dictionary<int, string> validationByOffering =
                    new Dictionary<int, string>();

                foreach (DataRow validation in validations.Rows)
                {
                    validationByOffering.Add(
                        Convert.ToInt32(validation["CourseOfferingID"]),
                        Convert.ToString(validation["Validation"]));
                }

                bool allOfferingsValidated =
                    validations.Rows.Count == proposedOfferingIds.Count;
                foreach (DataRow course in currentCourses.Rows)
                {
                    if (Convert.ToString(course["Decision"]) ==
                        "Remove from plan")
                    {
                        continue;
                    }
                    if (Convert.ToString(course["Validation"]) ==
                        "Invalid decision")
                    {
                        allOfferingsValidated = false;
                        continue;
                    }

                    int offeringId =
                        Convert.ToInt32(course["CourseOfferingID"]);
                    string validation;
                    if (!validationByOffering.TryGetValue(
                            offeringId,
                            out validation))
                    {
                        course["Validation"] = "Offering unavailable";
                        allOfferingsValidated = false;
                        continue;
                    }

                    course["Validation"] = validation;
                    if (validation != "Passed")
                    {
                        allOfferingsValidated = false;
                    }
                }

                proposedPlanEligible =
                    decisionsAreValid && allOfferingsValidated;
                UpdateApprovalAvailability();
                return proposedPlanEligible;
            }
            catch (Exception ex)
            {
                proposedPlanEligible = false;
                UpdateApprovalAvailability();
                MessageBox.Show(
                    "Unable to validate the revised course list: " +
                    ex.Message,
                    "Plan validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return false;
            }
        }

        private void UpdateApprovalAvailability()
        {
            btnApproveRevisedPlan.Enabled =
                canModifyPlan && proposedPlanEligible;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnNavDashboard_Click(object sender, EventArgs e)
        {
            NavigationTarget = AdviserNavigationTarget.Dashboard;
            this.Close();
        }

        private void btnAdviseeReview_Click(object sender, EventArgs e)
        {
            NavigationTarget = AdviserNavigationTarget.AssignedAdvisees;
            this.Close();
        }

        private void btnSignOut_Click(object sender, EventArgs e)
        {
            NavigationTarget = AdviserNavigationTarget.SignOut;
            this.Close();
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            if (studentId <= 0 || coursePlanService == null)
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
                coursePlanService.CurrentAdviserId,
                coursePlanService.CurrentSemesterId))
            {
                reports.ShowDialog(this);
                if (reports.NavigationTarget != AdviserNavigationTarget.None)
                {
                    NavigationTarget = reports.NavigationTarget;
                    Close();
                }
            }
        }

        private void ModifySubmittedPlanForm_FormClosing(
            object sender,
            FormClosingEventArgs e)
        {
            if (approvalCompleted || !HasUnsavedChanges())
            {
                return;
            }

            DialogResult answer = MessageBox.Show(
                "Leave this revised plan? Your recommendations and changes " +
                "have not been approved and will be discarded.",
                "Discard revised plan",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (answer != DialogResult.Yes)
            {
                e.Cancel = true;
                NavigationTarget = AdviserNavigationTarget.None;
                this.DialogResult =
                    System.Windows.Forms.DialogResult.None;
            }
        }

        private bool HasUnsavedChanges()
        {
            dgvModifiedCourses.EndEdit();

            DataTable currentCourses =
                dgvModifiedCourses.DataSource as DataTable;
            if (currentCourses == null)
            {
                return false;
            }

            if (!string.Equals(
                txtAdviserRemarks.Text,
                initialAdviserRemarks,
                StringComparison.Ordinal))
            {
                return true;
            }

            if (currentCourses.Rows.Count != initialDecisions.Count)
            {
                return true;
            }

            foreach (DataRow row in currentCourses.Rows)
            {
                int offeringId =
                    Convert.ToInt32(row["CourseOfferingID"]);
                string decision = Convert.ToString(row["Decision"]);
                string initialDecision;

                if (!initialDecisions.TryGetValue(
                        offeringId,
                        out initialDecision) ||
                    !string.Equals(
                        decision,
                        initialDecision,
                        StringComparison.Ordinal))
                {
                    return true;
                }
            }

            return false;
        }

        private void btnApproveRevisedPlan_Click(object sender, EventArgs e)
        {
            if (coursePlanService == null)
            {
                MessageBox.Show(
                    "The adviser course-plan service is unavailable.",
                    "Plan approval",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            DataTable revisedCourses =
                dgvModifiedCourses.DataSource as DataTable;
            if (revisedCourses == null)
            {
                MessageBox.Show(
                    "The revised course list is unavailable.",
                    "Plan approval",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            dgvModifiedCourses.EndEdit();
            if (!RevalidateProposedCourseList())
            {
                return;
            }

            List<KeyValuePair<int, string>> decisions =
                new List<KeyValuePair<int, string>>();

            foreach (DataRow row in revisedCourses.Rows)
            {
                decisions.Add(new KeyValuePair<int, string>(
                    Convert.ToInt32(row["CourseOfferingID"]),
                    Convert.ToString(row["Decision"])));
            }

            CoursePlan plan = new CoursePlan
            {
                PlanId = coursePlanId,
                AdviserRemarks = txtAdviserRemarks.Text
            };

            try
            {
                string error;
                if (!coursePlanService.ApproveRevisedPlan(
                    plan,
                    decisions,
                    out error))
                {
                    MessageBox.Show(
                        error,
                        "Revised plan approval",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                        canModifyPlan =
                            coursePlanService.CanModifyPlan(coursePlanId);
                        txtAdviserRemarks.ReadOnly = !canModifyPlan;
                        dgvModifiedCourses.ReadOnly = !canModifyPlan;
                        RevalidateProposedCourseList();
                    return;
                }

                approvalCompleted = true;
                using (CoursePlanApprovedForm approvedForm =
                    studentId > 0
                        ? new CoursePlanApprovedForm(
                            studentId,
                            coursePlanService.CurrentAdviserId,
                            coursePlanService.CurrentSemesterId)
                        : new CoursePlanApprovedForm())
                {
                    approvedForm.ShowDialog(this);
                    if (approvedForm.NavigationTarget != AdviserNavigationTarget.None)
                    {
                        NavigationTarget = approvedForm.NavigationTarget;
                        Close();
                        return;
                    }
                }

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                canModifyPlan = false;
                proposedPlanEligible = false;
                UpdateApprovalAvailability();
                txtAdviserRemarks.ReadOnly = true;
                dgvModifiedCourses.ReadOnly = true;
                MessageBox.Show(
                    "Unable to approve the revised plan: " + ex.Message,
                    "Revised plan approval",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}