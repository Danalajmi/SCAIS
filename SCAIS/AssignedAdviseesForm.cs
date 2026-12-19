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
    public partial class AssignedAdviseesForm : Form
    {
        // Temporary until login is integrated
        private int adviserId = 1;
        private int semesterId = 1;
        public AssignedAdviseesForm()
        {

            InitializeComponent();
        }

        private void LoadAdvisees()
        {
            SqlConnection conn = new SqlConnection(
                Properties.Settings.Default.SCAISConnectionString);

            try
            {
                conn.Open();

                string query = @"
            SELECT 
                u.FullName AS StudentName,
                sp.Name AS Specialization,
                s.StudentID,
                cp.CoursePlanID,

                CASE
                    WHEN cp.Status IS NULL OR cp.Status = 'Draft'
                        THEN 'Not submitted'
                    WHEN cp.Status = 'Submitted'
                        THEN 'Awaiting review'
                    ELSE cp.Status
                END AS PlanStatus,

                CASE
                    WHEN cp.Status IN ('Submitted', 'Awaiting review')
                        THEN 'Review plan'
                    WHEN cp.Status = 'Approved'
                        THEN 'View plan'
                    ELSE 'View status report'
                END AS ActionText

            FROM Student s
            INNER JOIN [User] u
                ON s.StudentID = u.UserID
            INNER JOIN Specialization sp
                ON s.SpecializationID = sp.SpecializationID
            LEFT JOIN CoursePlan cp
                ON s.StudentID = cp.StudentID
                AND cp.SemesterID = @SemesterID

            WHERE s.AdviserID = @AdviserID
            ORDER BY u.FullName";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@AdviserID", adviserId);
                cmd.Parameters.AddWithValue("@SemesterID", semesterId);

                SqlDataReader reader = cmd.ExecuteReader();

                DataTable dt = new DataTable();
                dt.Load(reader);

                dgvAdvisees.AutoGenerateColumns = false;

                colStudent.DataPropertyName = "StudentName";
                colSpecialization.DataPropertyName = "Specialization";
                colStatus.DataPropertyName = "PlanStatus";
                colStudentID.DataPropertyName = "StudentID";
                colCoursePlanID.DataPropertyName = "CoursePlanID";
                colAction.DataPropertyName = "ActionText";

                dgvAdvisees.DataSource = dt;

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

        private void AssignedAdviseesForm_Load(object sender, EventArgs e)
        {
            LoadAdvisees();
        }
    }
}
