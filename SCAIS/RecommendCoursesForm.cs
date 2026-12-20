using System;
using System.Windows.Forms;

namespace SCAIS
{
    public partial class RecommendCoursesForm : Form
    {
        private int coursePlanId;

        public RecommendCoursesForm()
        {
            InitializeComponent();
        }

        public RecommendCoursesForm(
            int coursePlanId,
            string studentDetails) : this()
        {
            this.coursePlanId = coursePlanId;

            lblStudentDetails.Text = studentDetails;
        }

        // Retrieve available courses for the selected semester
        private void LoadAvailableCourses()
        {
            try
            {
                EligibilityService eligibilityService =
                    new EligibilityService();
                var results =
                    eligibilityService.GetRecommendationResults(coursePlanId);

                // Bind DataGridView columns
                dgvRecommendedCourses.AutoGenerateColumns = false;

                colCourse.DataPropertyName = "CourseName";
                colCredits.DataPropertyName = "Credits";
                colEligibility.DataPropertyName = "Eligibility";
                colAction.DataPropertyName = "ActionText";

                colCourseOfferingID.DataPropertyName =
                    "CourseOfferingID";

                dgvRecommendedCourses.DataSource = results;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load course recommendations: " + ex.Message,
                    "Course recommendations",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }



        private void RecommendCourseForm_Load(object sender, EventArgs e)
        {
            LoadAvailableCourses();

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
    }
}