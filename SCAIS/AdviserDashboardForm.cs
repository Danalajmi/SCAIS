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
        private DataTable adviseeData;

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


        private void LoadAdvisees()
        {
            using (SqlConnection connection = new SqlConnection(
                Properties.Settings.Default.SCAISConnectionString))
            {
                connection.Open();

                string sql = @"
                    SELECT
                        cp.CoursePlanID,
                        u.FullName AS StudentName,
                        CONVERT(varchar(50), s.StudentID) AS StudentIDSearch,
                        CASE
                            WHEN cp.CoursePlanID IS NULL
                                OR cp.Status IS NULL
                                OR cp.Status = 'Draft'
                                THEN 'Not submitted'
                            WHEN cp.Status = 'Submitted'
                                THEN 'Awaiting review'
                            WHEN cp.Status = 'Approved'
                                THEN 'Approved'
                            ELSE cp.Status
                        END AS PlanStatus,
                        CASE
                            WHEN cp.Status = 'Submitted'
                                THEN 'Review plan'
                            WHEN cp.Status = 'Approved'
                                THEN 'View plan'
                            ELSE '-'
                        END AS ActionText
                    FROM Student s
                    INNER JOIN [User] u
                        ON s.StudentID = u.UserID
                    LEFT JOIN CoursePlan cp
                        ON cp.StudentID = s.StudentID
                        AND cp.AdviserID = @AdviserID
                        AND cp.SemesterID = @SemesterID
                    WHERE s.AdviserID = @AdviserID
                    ORDER BY u.FullName";

                SqlCommand cmd = new SqlCommand(sql, connection);

                cmd.Parameters.AddWithValue("@AdviserID", adviserId);
                cmd.Parameters.AddWithValue("@SemesterID", semesterId);

                SqlDataReader reader = cmd.ExecuteReader();

                adviseeData = new DataTable();
                adviseeData.Load(reader);
                reader.Close();

                dgvPendingPlans.AutoGenerateColumns = false;

                colStudent.DataPropertyName = "StudentName";
                colStatus.DataPropertyName = "PlanStatus";
                colAction.DataPropertyName = "ActionText";
                colCoursePlanID.DataPropertyName = "CoursePlanID";

                ApplyAdviseeFilters();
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
            txtSearchAdvisees.TextChanged +=
                txtSearchAdvisees_TextChanged;
            cmbPlanStatusFilter.SelectedIndexChanged +=
                cmbPlanStatusFilter_SelectedIndexChanged;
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
            LoadAdvisees();
        }

        private void lblAssignedAdviseesCount_Click(object sender, EventArgs e)
        {

        }

        private void dgvPendingPlans_CellContentClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != colAction.Index)
                return;

            DataRowView advisee =
                dgvPendingPlans.Rows[e.RowIndex].DataBoundItem
                    as DataRowView;
            if (advisee == null)
            {
                return;
            }

            string action = Convert.ToString(advisee["ActionText"]);
            if ((action != "Review plan" && action != "View plan") ||
                advisee["CoursePlanID"] == DBNull.Value)
            {
                return;
            }

            int planId = Convert.ToInt32(advisee["CoursePlanID"]);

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

        private void txtSearchAdvisees_TextChanged(
            object sender,
            EventArgs e)
        {
            ApplyAdviseeFilters();
        }

        private void cmbPlanStatusFilter_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            ApplyAdviseeFilters();
        }

        private void ApplyAdviseeFilters()
        {
            if (adviseeData == null)
            {
                return;
            }

            string statusFilter =
                Convert.ToString(cmbPlanStatusFilter.SelectedItem);
            string searchText = txtSearchAdvisees.Text.Trim();
            DataTable filteredAdvisees = adviseeData.Clone();

            foreach (DataRow advisee in adviseeData.Rows)
            {
                string planStatus =
                    Convert.ToString(advisee["PlanStatus"]);
                bool matchesStatus =
                    statusFilter == "All advisees" ||
                    (statusFilter == "Pending review" &&
                        planStatus == "Awaiting review") ||
                    (statusFilter == "Approved" &&
                        planStatus == "Approved") ||
                    (statusFilter == "Not submitted" &&
                        planStatus == "Not submitted");

                if (!matchesStatus)
                {
                    continue;
                }

                string studentName =
                    Convert.ToString(advisee["StudentName"]);
                string studentId =
                    Convert.ToString(advisee["StudentIDSearch"]);
                bool matchesSearch =
                    searchText.Length == 0 ||
                    studentName.IndexOf(
                        searchText,
                        StringComparison.OrdinalIgnoreCase) >= 0 ||
                    studentId.IndexOf(
                        searchText,
                        StringComparison.OrdinalIgnoreCase) >= 0;

                if (matchesSearch)
                {
                    filteredAdvisees.ImportRow(advisee);
                }
            }

            dgvPendingPlans.DataSource = filteredAdvisees;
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
