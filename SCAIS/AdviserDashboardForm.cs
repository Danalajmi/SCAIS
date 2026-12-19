using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Sql;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace SCAIS
{
    public partial class AdviserDashboardForm : Form
    {
        // Temporary until login is integrated
        private int adviserId = 1;
        private int semesterId = 1;

        private void LoadAssignedAdviseesCount()
        {

            using (SqlConnection connection = new SqlConnection(
                Properties.Settings.Default.SCAISConnectionString))
            {
                connection.Open();

                string sql = @"SELECT COUNT(*)
                            FROM Student
                            WHERE AdviserID = @AdviserID";

                SqlCommand cmd = new SqlCommand(sql, connection);

                cmd.Parameters.AddWithValue("@AdviserID", adviserId);

                int count = (int)cmd.ExecuteScalar();

                lblAssignedAdviseesCount.Text = count.ToString();
            }
        }

        private void LoadApprovedPlansCount()
        {
            using (SqlConnection connection = new SqlConnection(
                Properties.Settings.Default.SCAISConnectionString))
            {
                connection.Open();

                string sql = @"SELECT COUNT(DISTINCT StudentID)
                                FROM CoursePlan
                                WHERE AdviserID = @AdviserID
                                AND SemesterID = @SemesterID
                                AND Status = 'Approved'";

                SqlCommand cmd = new SqlCommand(sql, connection);

                cmd.Parameters.AddWithValue("@AdviserID", adviserId);
                cmd.Parameters.AddWithValue("@SemesterID", semesterId);

                int count = (int)cmd.ExecuteScalar();

                lblApprovedPlansCount.Text = count.ToString();
            }
        }

        private void LoadNotSubmittedCount()
        {
            using (SqlConnection connection = new SqlConnection(
                Properties.Settings.Default.SCAISConnectionString))
            {
                connection.Open();

                string sql = @"SELECT COUNT(*)
                       FROM Student s
                       WHERE s.AdviserID = @AdviserID
                       AND NOT EXISTS (
                           SELECT 1
                           FROM CoursePlan cp
                           WHERE cp.StudentID = s.StudentID
                           AND cp.SemesterID = @SemesterID
                           AND cp.SubmittedDate IS NOT NULL
                       )";

                SqlCommand cmd = new SqlCommand(sql, connection);

                cmd.Parameters.AddWithValue("@AdviserID", adviserId);
                cmd.Parameters.AddWithValue("@SemesterID", semesterId);

                int count = (int)cmd.ExecuteScalar();

                lblNotSubmittedCount.Text = count.ToString();
            }
        }


        public AdviserDashboardForm()
        {
            InitializeComponent();
        }

        private void pnlSidebar_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lblRole_Click(object sender, EventArgs e)
        {

        }

        private void AdviserDashboardForm_Load(object sender, EventArgs e)
        {
            LoadAssignedAdviseesCount();
            LoadApprovedPlansCount();
            LoadNotSubmittedCount();

        }

        private void lblAssignedAdviseesCount_Click(object sender, EventArgs e)
        {

        }
    }
}
