using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;

namespace SCAIS
{
    public partial class ModifySubmittedPlanForm : Form
    {
        private int coursePlanId;
        private CoursePlanService coursePlanService;

        public ModifySubmittedPlanForm()
        {
            InitializeComponent();

            btnApproveRevisedPlan.Enabled = false;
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
            CoursePlanService coursePlanService) : this()
        {
            this.coursePlanId = coursePlanId;
            this.coursePlanService = coursePlanService;

            lblStudentDetails.Text = studentDetails;
            txtAdviserRemarks.Text = remarks;

            // Copy the original courses for temporary editing
            DataTable dt = courses.Copy();

            dt.Columns["Decision"].ReadOnly = false;

            foreach (DataRow row in dt.Rows)
            {
                if (Convert.ToString(row["Decision"]) != "Add recommendation")
                {
                    row["Decision"] = "Keep in plan";
                }
            }

            // Bind the DataGridView columns
            dgvModifiedCourses.AutoGenerateColumns = false;

            colCourse.DataPropertyName = "CourseName";
            colCredits.DataPropertyName = "Credits";
            colValidation.DataPropertyName = "Validation";
            colDecision.DataPropertyName = "Decision";

            dgvModifiedCourses.DataSource = dt;
        }

        private void ModifySubmittedPlanForm_Load(object sender, EventArgs e)
        {
            try
            {
                bool canModify = coursePlanService != null &&
                    coursePlanService.CanModifyPlan(coursePlanId);
                btnApproveRevisedPlan.Enabled = canModify;
                txtAdviserRemarks.ReadOnly = !canModify;
                dgvModifiedCourses.ReadOnly = !canModify;
            }
            catch (Exception ex)
            {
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
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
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
                    btnApproveRevisedPlan.Enabled =
                        coursePlanService.CanModifyPlan(coursePlanId);
                    txtAdviserRemarks.ReadOnly =
                        !btnApproveRevisedPlan.Enabled;
                    dgvModifiedCourses.ReadOnly =
                        !btnApproveRevisedPlan.Enabled;
                    return;
                }

                using (CoursePlanApprovedForm approvedForm =
                    new CoursePlanApprovedForm())
                {
                    approvedForm.ShowDialog(this);
                }

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to approve the revised plan: " + ex.Message,
                    "Revised plan approval",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}