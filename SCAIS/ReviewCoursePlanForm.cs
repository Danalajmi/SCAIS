using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Collections.Generic;

namespace SCAIS
{
    public partial class ReviewCoursePlanForm : Form
    {
        private int coursePlanId;

        public ReviewCoursePlanForm()
        {
            InitializeComponent();

            btnApprovePlan.Enabled = false;
        }

        public ReviewCoursePlanForm(int coursePlanId) : this()
        {
            this.coursePlanId = coursePlanId;
        }

        // Load student information and adviser remarks
        private void LoadStudentDetails()
        {
            SqlConnection conn = new SqlConnection(
                Properties.Settings.Default.SCAISConnectionString);

            try
            {
                conn.Open();

                string query = @"
                    SELECT
                        u.FullName AS StudentName,
                        s.StudentID,
                        sp.Name AS Specialization,
                        cp.SubmittedDate,
                        cp.AdviserRemarks,
                        ISNULL((
                            SELECT SUM(c.CreditHours)
                            FROM Course c
                            WHERE EXISTS (
                                SELECT 1
                                FROM Enrollment e
                                INNER JOIN CourseOffering co
                                    ON e.CourseOfferingID =
                                       co.CourseOfferingID
                                WHERE e.StudentID = s.StudentID
                                AND co.CourseID = c.CourseID
                                AND e.Status = 'Completed'
                                AND e.FinalMark >= 60
                            )
                        ), 0) AS CompletedCredits

                    FROM CoursePlan cp

                    INNER JOIN Student s
                        ON cp.StudentID = s.StudentID

                    INNER JOIN [User] u
                        ON s.StudentID = u.UserID

                    INNER JOIN Specialization sp
                        ON s.SpecializationID = sp.SpecializationID

                    WHERE cp.CoursePlanID = @CoursePlanID";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue(
                    "@CoursePlanID", coursePlanId);

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    lblStudentName.Text =
                        reader["StudentName"].ToString() + " · " +
                        reader["StudentID"].ToString();

                    string submittedDate =
                        reader["SubmittedDate"] == DBNull.Value
                        ? "Not submitted"
                        : "Submitted " + Convert.ToDateTime(
                            reader["SubmittedDate"])
                            .ToString("dd MMMM yyyy");

                    lblStudentDetails.Text =
                        reader["Specialization"].ToString() + " · " +
                        reader["CompletedCredits"].ToString() +
                        " credits completed · " + submittedDate;

                    txtAdviserRemarks.Text =
                        reader["AdviserRemarks"].ToString();
                }
                else
                {
                    lblStudentName.Text = "No course plan found";
                    lblStudentDetails.Text = "";
                    txtAdviserRemarks.Clear();
                }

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

        // Load courses included in the submitted plan
        private void LoadSubmittedCourses()
        {
            SqlConnection conn = new SqlConnection(
                Properties.Settings.Default.SCAISConnectionString);

            try
            {
                conn.Open();

                string query = @"
                    SELECT
                        co.CourseOfferingID,
                        co.CourseID,
                        c.CourseCode + ' - ' + c.Title AS CourseName,
                        c.CreditHours AS Credits,
                        CAST('Not checked' AS varchar(50)) AS Validation,
                        CAST('Pending' AS varchar(50)) AS Decision

                    FROM CoursePlanCourseOffering pc

                    INNER JOIN CourseOffering co
                        ON pc.CourseOfferingID = co.CourseOfferingID

                    INNER JOIN Course c
                        ON co.CourseID = c.CourseID

                    WHERE pc.CoursePlanID = @CoursePlanID";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue(
                    "@CoursePlanID", coursePlanId);

                SqlDataReader reader = cmd.ExecuteReader();

                DataTable dt = new DataTable();
                dt.Load(reader);

                // Go through each course and check if it meets the requirements/validation through EligibilityService
                EligibilityService eligibilityService = new EligibilityService();

                Dictionary<int, string> results = eligibilityService.GetPlanValidationResults(coursePlanId);

                dt.Columns["Validation"].ReadOnly = false;
                dt.Columns["Decision"].ReadOnly = false;

                foreach (DataRow row in dt.Rows)
                {
                    int offeringId =
                        Convert.ToInt32(row["CourseOfferingID"]);

                    if (results.ContainsKey(offeringId))
                    {
                        row["Validation"] = results[offeringId];

                        if (results[offeringId] == "Passed")
                        {
                            row["Decision"] = "Keep in plan";
                        }
                        else
                        {
                            row["Decision"] = "Requires modification";
                        }
                    }
                }

                dgvSubmittedCourses.AutoGenerateColumns = false;

                colCourse.DataPropertyName = "CourseName";
                colCredits.DataPropertyName = "Credits";
                colValidation.DataPropertyName = "Validation";
                colDecision.DataPropertyName = "Decision";

                dgvSubmittedCourses.DataSource = dt;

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

        // Load form information
        private void ReviewCoursePlanForm_Load(
            object sender, EventArgs e)
        {
            LoadStudentDetails();
            LoadSubmittedCourses();
        }

        // Open the Modify Submitted Plan form
        private void btnModifyPlan_Click(
            object sender, EventArgs e)
        {
            DataTable courses =
                dgvSubmittedCourses.DataSource as DataTable;

            if (courses == null || courses.Rows.Count == 0)
            {
                MessageBox.Show("No courses to modify.");
                return;
            }

            ModifySubmittedPlanForm form =
                new ModifySubmittedPlanForm(
                    coursePlanId,
                    lblStudentName.Text + " · " +
                    lblStudentDetails.Text,
                    txtAdviserRemarks.Text,
                    courses);

            this.Hide();
            form.ShowDialog();
            this.Show();
        }

        // Return to the previous form
        private void btnBackToAdvisees_Click(
            object sender, EventArgs e)
        {
            this.Close();
        }

        private void dvgSubmittedCourses_CellContentClick(
            object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnRecommendCourses_Click(object sender, EventArgs e)
        {
            DataTable courses =
                dgvSubmittedCourses.DataSource as DataTable;

            if (courses == null)
            {
                MessageBox.Show("Unable to load the submitted courses.");
                return;
            }

            RecommendCoursesForm form = new RecommendCoursesForm(
                coursePlanId,
                lblStudentName.Text + " · " + lblStudentDetails.Text,
                courses,
                txtAdviserRemarks.Text);
            this.Hide();
            form.ShowDialog();
            this.Show();
        }
    }
}