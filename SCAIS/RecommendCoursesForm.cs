using System;
using System.Data;
using System.Data.SqlClient;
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
            SqlConnection conn = new SqlConnection(
                Properties.Settings.Default.SCAISConnectionString);

            try
            {
                conn.Open();

                string query = @"
                    SELECT
                        co.CourseOfferingID,
                        c.CourseCode + ' - ' + c.Title AS CourseName,
                        c.CreditHours AS Credits,
                        CAST('Not checked' AS varchar(50)) AS Eligibility,
                        CAST('Pending validation' AS varchar(50)) AS ActionText

                    FROM CourseOffering co

                    INNER JOIN Course c
                        ON co.CourseID = c.CourseID

                    INNER JOIN CoursePlan cp
                        ON co.SemesterID = cp.SemesterID

                    WHERE cp.CoursePlanID = @CoursePlanID
                    AND co.IsAvailable = 1

                    AND NOT EXISTS (
                        SELECT 1
                        FROM CoursePlanCourseOffering pco

                        INNER JOIN CourseOffering existing
                            ON pco.CourseOfferingID =
                               existing.CourseOfferingID

                        WHERE pco.CoursePlanID = cp.CoursePlanID
                        AND existing.CourseID = co.CourseID
                    )

                    ORDER BY c.CourseCode";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue(
                    "@CoursePlanID", coursePlanId);

                SqlDataReader reader = cmd.ExecuteReader();

                DataTable dt = new DataTable();
                dt.Load(reader);

                // Bind DataGridView columns
                dgvRecommendedCourses.AutoGenerateColumns = false;

                colCourse.DataPropertyName = "CourseName";
                colCredits.DataPropertyName = "Credits";
                colEligibility.DataPropertyName = "Eligibility";
                colAction.DataPropertyName = "ActionText";

                colCourseOfferingID.DataPropertyName =
                    "CourseOfferingID";

                dgvRecommendedCourses.DataSource = dt;

                reader.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                conn.Close();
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