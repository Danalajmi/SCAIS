using System;
using System.Collections.Generic;
using System.Data;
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
        private readonly int adviserId;
        private readonly int semesterId;
        private readonly CoursePlanService coursePlanService;
        private readonly AdvisingService advisingService;
        private readonly AdviserDashboard adviserDashboardObserver;
        private DataTable adviseeData;

        private void RefreshDashboard()
        {
            RefreshDashboard(false);
        }

        private void RefreshDashboardAfterApproval()
        {
            RefreshDashboard(true);
        }

        private void RefreshDashboard(bool approvalWasCommitted)
        {
            try
            {
                List<Student> advisees =
                    advisingService.ViewAssignedAdvisees(
                        new Adviser { AdviserId = adviserId });
                DataTable refreshedAdviseeData =
                    CreateAdviseeDataTable(advisees);

                int approvedCount = 0;
                int notSubmittedCount = 0;
                foreach (Student advisee in advisees)
                {
                    if (advisee.m_CoursePlan != null &&
                        advisee.m_CoursePlan.Status == PlanStatus.Approved)
                    {
                        approvedCount++;
                    }
                    if (AdvisingService.IsNotSubmitted(advisee))
                    {
                        notSubmittedCount++;
                    }
                }

                lblAssignedAdviseesCount.Text = advisees.Count.ToString();
                lblApprovedPlansCount.Text = approvedCount.ToString();
                lblNotSubmittedCount.Text = notSubmittedCount.ToString();
                adviseeData = refreshedAdviseeData;
                ApplyAdviseeFilters();
            }
            catch (Exception ex)
            {
                string message = approvalWasCommitted
                    ? "The approval was committed successfully, but the " +
                      "dashboard could not be refreshed. The displayed " +
                      "data may be stale. Details: " + ex.Message
                    : "Unable to refresh the adviser dashboard. Details: " +
                      ex.Message;

                MessageBox.Show(
                    message,
                    "Dashboard refresh",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private static DataTable CreateAdviseeDataTable(
            IList<Student> advisees)
        {
            DataTable table = new DataTable();
            table.Columns.Add("CoursePlanID", typeof(int));
            table.Columns.Add("StudentName", typeof(string));
            table.Columns.Add("StudentIDSearch", typeof(string));
            table.Columns.Add("PlanStatus", typeof(string));
            table.Columns.Add("ActionText", typeof(string));

            foreach (Student advisee in advisees)
            {
                DataRow row = table.NewRow();
                row["CoursePlanID"] = advisee.m_CoursePlan == null
                    ? (object)DBNull.Value
                    : advisee.m_CoursePlan.PlanId;
                row["StudentName"] = advisee.FullName;
                row["StudentIDSearch"] = advisee.StudentId.ToString();
                row["PlanStatus"] = GetPlanStatusLabel(advisee);
                row["ActionText"] = GetActionLabel(advisee);
                table.Rows.Add(row);
            }

            return table;
        }

        private static string GetPlanStatusLabel(Student advisee)
        {
            if (AdvisingService.IsNotSubmitted(advisee))
            {
                return "Not submitted";
            }
            if (advisee.m_CoursePlan.Status == PlanStatus.Submitted)
            {
                return "Awaiting review";
            }
            if (advisee.m_CoursePlan.Status == PlanStatus.Approved)
            {
                return "Approved";
            }

            return advisee.m_CoursePlan.Status.ToString();
        }

        private static string GetActionLabel(Student advisee)
        {
            if (advisee.m_CoursePlan == null)
            {
                return "-";
            }
            if (advisee.m_CoursePlan.Status == PlanStatus.Submitted)
            {
                return "Review plan";
            }
            if (advisee.m_CoursePlan.Status == PlanStatus.Approved)
            {
                return "View plan";
            }

            return "-";
        }

        public AdviserDashboardForm()
            : this(0, string.Empty, CoursePlanService.DevelopmentSemesterId)
        {
        }

        public AdviserDashboardForm(int adviserId, string adviserFullName)
            : this(
                adviserId,
                adviserFullName,
                CoursePlanService.DevelopmentSemesterId)
        {
        }

        public AdviserDashboardForm(
            int adviserId,
            string adviserFullName,
            int semesterId)
        {
            InitializeComponent();
            this.adviserId = adviserId;
            this.semesterId = semesterId;
            lblSubtitle.Text = string.IsNullOrWhiteSpace(adviserFullName)
                ? "Adviser"
                : adviserFullName;

            if (adviserId > 0 && semesterId > 0)
            {
                coursePlanService =
                    new CoursePlanService(adviserId, semesterId);
                advisingService = new AdvisingService(semesterId);
                adviserDashboardObserver = new AdviserDashboard();
                adviserDashboardObserver.m_CoursePlanService =
                    coursePlanService;
                adviserDashboardObserver.RefreshDashboardAction =
                    RefreshDashboardAfterApproval;
                coursePlanService.Attach(adviserDashboardObserver);
            }

            dgvPendingPlans.AutoGenerateColumns = false;
            colStudent.DataPropertyName = "StudentName";
            colStatus.DataPropertyName = "PlanStatus";
            colAction.DataPropertyName = "ActionText";
            colCoursePlanID.DataPropertyName = "CoursePlanID";
            cmbPlanStatusFilter.SelectedIndex = 0;
            Disposed += AdviserDashboardForm_Disposed;
            txtSearchAdvisees.TextChanged +=
                txtSearchAdvisees_TextChanged;
            cmbPlanStatusFilter.SelectedIndexChanged +=
                cmbPlanStatusFilter_SelectedIndexChanged;
            btnSignOut.Click += btnSignOut_Click;
        }

        private void AdviserDashboardForm_Disposed(
            object sender,
            EventArgs e)
        {
            if (coursePlanService != null &&
                adviserDashboardObserver != null)
            {
                coursePlanService.Detach(adviserDashboardObserver);
            }
        }

        private void pnlSidebar_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lblRole_Click(object sender, EventArgs e)
        {

        }

        private void AdviserDashboardForm_Load(object sender, EventArgs e)
        {
            if (coursePlanService == null || adviserId <= 0)
            {
                MessageBox.Show(
                    "No authenticated adviser context is available.",
                    "Adviser dashboard",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                Close();
                return;
            }

            RefreshDashboard();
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

            using (ReviewCoursePlanForm form =
                new ReviewCoursePlanForm(
                    planId,
                    coursePlanService))
            {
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
            using (AssignedAdviseesForm form =
                new AssignedAdviseesForm(
                    coursePlanService,
                    advisingService))
            {
                this.Hide();
                form.ShowDialog(this);
                this.Show();
            }
        }

        private void btnAdviseeReview_Click(object sender, EventArgs e)
        {
            btnViewAdvisees.PerformClick();
        }

        private void btnNavDashboard_Click(object sender, EventArgs e)
        {
            this.Activate();
        }

        private void btnSignOut_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            using (ReportsForm form = new ReportsForm(2417))
            {
                this.Hide();
                form.ShowDialog(this);
                this.Show();
            }
        }
    }
}
