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

namespace SCAIS
{
    public enum AdviserNavigationTarget
    {
        None,
        Dashboard,
        AssignedAdvisees
    }

    public partial class AdviserDashboardForm : Form
    {
        // Temporary until login is integrated
        private int adviserId = 1;
        private int semesterId = 1;
        private readonly CoursePlanService coursePlanService;
        private readonly AdviserDashboard adviserDashboardObserver;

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


        private void LoadPendingPlans()
        {
            using (SqlConnection connection = new SqlConnection(
                Properties.Settings.Default.SCAISConnectionString))
            {
                connection.Open();

                string sql = @"
            SELECT cp.CoursePlanID,
                   u.FullName AS StudentName,
                   'Awaiting review' AS PlanStatus
            FROM CoursePlan cp
            INNER JOIN Student s
                ON cp.StudentID = s.StudentID
            INNER JOIN [User] u
                ON s.StudentID = u.UserID
            WHERE cp.AdviserID = @AdviserID
            AND s.AdviserID = @AdviserID
            AND cp.SemesterID = @SemesterID
            AND cp.Status = 'Submitted'";

                SqlCommand cmd = new SqlCommand(sql, connection);

                cmd.Parameters.AddWithValue("@AdviserID", adviserId);
                cmd.Parameters.AddWithValue("@SemesterID", semesterId);

                SqlDataReader reader = cmd.ExecuteReader();

                DataTable dt = new DataTable();
                dt.Load(reader);

                dgvPendingPlans.AutoGenerateColumns = false;

                colStudent.DataPropertyName = "StudentName";
                colStatus.DataPropertyName = "PlanStatus";
                colCoursePlanID.DataPropertyName = "CoursePlanID";

                dgvPendingPlans.DataSource = dt;

                reader.Close();
            }
        }

        public AdviserDashboardForm()
        {
            InitializeComponent();
            coursePlanService = new CoursePlanService(adviserId);
            adviserDashboardObserver = new AdviserDashboard();
            adviserDashboardObserver.m_CoursePlanService =
                coursePlanService;
            adviserDashboardObserver.RefreshDashboardAction =
                RefreshDashboard;
            coursePlanService.Attach(adviserDashboardObserver);
            Disposed += AdviserDashboardForm_Disposed;
        }

        private void AdviserDashboardForm_Disposed(
            object sender,
            EventArgs e)
        {
            coursePlanService.Detach(adviserDashboardObserver);
        }

        private void pnlSidebar_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lblRole_Click(object sender, EventArgs e)
        {

        }

        private void AdviserDashboardForm_Load(object sender, EventArgs e)
        {
            RefreshDashboard();
        }

        private void RefreshDashboard()
        {
            LoadAssignedAdviseesCount();
            LoadApprovedPlansCount();
            LoadNotSubmittedCount();
            LoadPendingPlans();
        }

        private void lblAssignedAdviseesCount_Click(object sender, EventArgs e)
        {

        }

        private void dgvPendingPlans_CellContentClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            if (e.ColumnIndex == colAction.Index)
            {
                int planId = Convert.ToInt32(
                    dgvPendingPlans.Rows[e.RowIndex]
                    .Cells["colCoursePlanID"].Value);

                ReviewCoursePlanForm form =
                    new ReviewCoursePlanForm(
                        planId,
                        coursePlanService);

                this.Hide();
                DialogResult result = form.ShowDialog(this);
                this.Show();

                if (form.NavigationTarget ==
                    AdviserNavigationTarget.AssignedAdvisees)
                {
                    OpenAssignedAdvisees();
                    return;
                }

                if (form.NavigationTarget ==
                    AdviserNavigationTarget.Dashboard)
                {
                    RefreshDashboard();
                    return;
                }

                if (result != DialogResult.OK)
                {
                    RefreshDashboard();
                }
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void btnViewAdvisees_Click(object sender, EventArgs e)
        {
            OpenAssignedAdvisees();
        }

        private void OpenAssignedAdvisees()
        {
            AssignedAdviseesForm form =
                new AssignedAdviseesForm(coursePlanService);
            this.Hide();
            form.ShowDialog(this);
            this.Show();
        }

        private void btnAdviseeReview_Click(object sender, EventArgs e)
        {
            btnViewAdvisees.PerformClick();
        }

        private void btnNavDashboard_Click(object sender, EventArgs e)
        {
            this.Activate();
        }
    }
}
