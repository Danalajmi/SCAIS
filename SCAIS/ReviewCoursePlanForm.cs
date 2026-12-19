using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace SCAIS
{
    public partial class ReviewCoursePlanForm : Form
    {
        private int coursePlanId;

        public ReviewCoursePlanForm()
        {
            InitializeComponent();
        }

        // Receives the selected course plan ID
        public ReviewCoursePlanForm(int coursePlanId) : this()
        {
            this.coursePlanId = coursePlanId;
        }

        // Loads student information and adviser remarks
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
                                    ON e.CourseOfferingID = co.CourseOfferingID
                                WHERE e.StudentID = s.StudentID
                                AND co.CourseID = c.CourseID
                                AND e.Status = 'Passed'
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

        // Loads submitted courses and validates requirements
        private void LoadSubmittedCourses()
        {
            SqlConnection conn = new SqlConnection(
                Properties.Settings.Default.SCAISConnectionString);

            try
            {
                conn.Open();

                string query = @"
                    SELECT
                        c.CourseCode + ' - ' + c.Title AS CourseName,
                        c.CreditHours AS Credits,

                        CASE
                            WHEN EXISTS (
                                SELECT 1
                                FROM CourseRequirement cr
                                WHERE cr.CourseID = c.CourseID
                                AND cr.RequirementType = 'Prerequisite'
                                AND NOT EXISTS (
                                    SELECT 1
                                    FROM Enrollment e
                                    INNER JOIN CourseOffering eco
                                        ON e.CourseOfferingID =
                                           eco.CourseOfferingID
                                    WHERE e.StudentID = cp.StudentID
                                    AND eco.CourseID = cr.RelatedCourseID
                                    AND e.Status = 'Passed'
                                )
                            ) THEN 'Prerequisite not met'

                            WHEN EXISTS (
                                SELECT 1
                                FROM CourseRequirement cr
                                WHERE cr.CourseID = c.CourseID
                                AND cr.RequirementType = 'Corequisite'
                                AND NOT EXISTS (
                                    SELECT 1
                                    FROM CoursePlanCourseOffering pco
                                    INNER JOIN CourseOffering cco
                                        ON pco.CourseOfferingID =
                                           cco.CourseOfferingID
                                    WHERE pco.CoursePlanID = cp.CoursePlanID
                                    AND cco.CourseID = cr.RelatedCourseID
                                    AND cco.SemesterID = cp.SemesterID
                                )
                            ) THEN 'Corequisite not met'

                            ELSE 'Passed'
                        END AS Validation,

                        CAST('Pending' AS varchar(50)) AS Decision

                    FROM CoursePlanCourseOffering pc

                    INNER JOIN CoursePlan cp
                        ON pc.CoursePlanID = cp.CoursePlanID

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

                // Set the suggested adviser decision
                dt.Columns["Decision"].ReadOnly = false;

                foreach (DataRow row in dt.Rows)
                {
                    if (row["Validation"].ToString() == "Passed")
                    {
                        row["Decision"] = "Keep in plan";
                    }
                    else
                    {
                        row["Decision"] = "Requires modification";
                    }
                }

                // Connect database results to DataGridView columns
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

        private void dvgSubmittedCourses_CellContentClick(
            object sender, DataGridViewCellEventArgs e)
        {

        }

        // Load form data
        private void ReviewCoursePlanForm_Load(
            object sender, EventArgs e)
        {
            LoadStudentDetails();
            LoadSubmittedCourses();
        }

        // Return to the previous form
        private void btnBackToAdvisees_Click(
            object sender, EventArgs e)
        {
            this.Close();
        }
    }
}