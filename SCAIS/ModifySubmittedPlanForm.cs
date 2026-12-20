using System;
using System.Data;
using System.Windows.Forms;

namespace SCAIS
{
    public partial class ModifySubmittedPlanForm : Form
    {
        private int coursePlanId;

        public ModifySubmittedPlanForm()
        {
            InitializeComponent();

            btnApproveRevisedPlan.Enabled = false;
        }

        public ModifySubmittedPlanForm(
            int coursePlanId,
            string studentDetails,
            string remarks,
            DataTable courses) : this()
        {
            this.coursePlanId = coursePlanId;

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

        }
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnApproveRevisedPlan_Click(object sender, EventArgs e)
        {

        }
    }
}