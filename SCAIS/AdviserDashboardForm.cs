using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace SCAIS
{
    public enum AdviserNavigationTarget
    {
        None,
        Dashboard,
        AssignedAdvisees,
        SignOut
    }

    public partial class AdviserDashboardForm : Form
    {
        private readonly int adviserId;
        private readonly int semesterId;
        private readonly string adviserFullName;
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
            AdviserFormStyling.Apply(this);
            this.adviserId = adviserId;
            this.semesterId = semesterId;
            this.adviserFullName = adviserFullName ?? string.Empty;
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
            btnStatusReport.Click += btnStatusReport_Click;
            btnProgressionReport.Click += btnProgressionReport_Click;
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

        internal static class AdviserFormStyling
        {
                private static readonly Color ContentBackground =
                    Color.FromArgb(241, 245, 248);
                private static readonly Color HeaderBackground =
                    Color.FromArgb(234, 241, 246);
                private static readonly Color HeaderForeground =
                    Color.FromArgb(82, 105, 136);
                private static readonly Color RowForeground =
                    Color.FromArgb(22, 39, 62);
                private static readonly Color SelectionBackground =
                    Color.FromArgb(225, 237, 252);
                private static readonly Color SelectionForeground =
                    Color.FromArgb(24, 76, 147);
                private static readonly Color AlternatingBackground =
                    Color.FromArgb(248, 250, 252);
                private static readonly Color Gridline =
                    Color.FromArgb(234, 241, 246);
                private static readonly Color ButtonBackground =
                    Color.FromArgb(225, 237, 251);
                private static readonly Color ButtonForeground =
                    Color.FromArgb(36, 77, 129);
                private static readonly Font GridFont =
                    new Font("Segoe UI", 9.5F, FontStyle.Regular);
                private static readonly Font HeaderFont =
                    new Font("Segoe UI", 9.5F, FontStyle.Bold);

                internal static void Apply(Form form)
                {
                    form.BackColor = ContentBackground;
                    form.Font = GridFont;
                    Apply(form.Controls);
                }

                private static void Apply(Control.ControlCollection controls)
                {
                    foreach (Control control in controls)
                    {
                        if (control.Name == "pnlContent")
                        {
                            control.BackColor = ContentBackground;
                        }

                        DataGridView grid = control as DataGridView;
                        if (grid != null)
                        {
                            ApplyGrid(grid);
                        }

                        Apply(control.Controls);
                    }
                }

                private static void ApplyGrid(DataGridView grid)
                {
                    grid.BackgroundColor = Color.White;
                    grid.BorderStyle = BorderStyle.None;
                    grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
                    grid.ColumnHeadersBorderStyle =
                        DataGridViewHeaderBorderStyle.None;
                    grid.ColumnHeadersHeight = 42;
                    grid.ColumnHeadersHeightSizeMode =
                        DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
                    grid.EnableHeadersVisualStyles = false;
                    grid.GridColor = Gridline;
                    grid.RowHeadersVisible = false;
                    grid.RowTemplate.Height = 55;
                    grid.DefaultCellStyle.Font = GridFont;
                    grid.DefaultCellStyle.ForeColor = RowForeground;
                    grid.DefaultCellStyle.SelectionBackColor = SelectionBackground;
                    grid.DefaultCellStyle.SelectionForeColor = SelectionForeground;
                    grid.DefaultCellStyle.Padding = new Padding(6, 4, 6, 4);
                    grid.AlternatingRowsDefaultCellStyle.BackColor =
                        AlternatingBackground;
                    grid.ColumnHeadersDefaultCellStyle.BackColor = HeaderBackground;
                    grid.ColumnHeadersDefaultCellStyle.ForeColor = HeaderForeground;
                    grid.ColumnHeadersDefaultCellStyle.Font = HeaderFont;
                    grid.ColumnHeadersDefaultCellStyle.Alignment =
                        DataGridViewContentAlignment.MiddleLeft;

                    foreach (DataGridViewColumn column in grid.Columns)
                    {
                        DataGridViewButtonColumn button =
                            column as DataGridViewButtonColumn;
                        if (button == null)
                        {
                            continue;
                        }

                        button.FlatStyle = FlatStyle.Flat;
                        button.DefaultCellStyle.BackColor = ButtonBackground;
                        button.DefaultCellStyle.ForeColor = ButtonForeground;
                        button.DefaultCellStyle.SelectionBackColor = ButtonBackground;
                        button.DefaultCellStyle.SelectionForeColor = ButtonForeground;
                    }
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

                if (form.NavigationTarget ==
                    AdviserNavigationTarget.SignOut)
                {
                    DialogResult = DialogResult.Cancel;
                    Close();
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

        private void OpenAssignedAdvisees(
            AdviserAdviseeAction action = AdviserAdviseeAction.None)
        {
            using (AssignedAdviseesForm form =
                new AssignedAdviseesForm(
                    coursePlanService,
                    advisingService,
                    action,
                    adviserFullName))
            {
                this.Hide();
                form.ShowDialog(this);
                this.Show();

                if (form.NavigationTarget == AdviserNavigationTarget.SignOut)
                {
                    DialogResult = DialogResult.Cancel;
                    Close();
                }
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
            OpenAssignedAdvisees(AdviserAdviseeAction.Reports);
        }

        private void btnStatusReport_Click(object sender, EventArgs e)
        {
            OpenAssignedAdvisees(AdviserAdviseeAction.Status);
        }

        private void btnProgressionReport_Click(object sender, EventArgs e)
        {
            OpenAssignedAdvisees(AdviserAdviseeAction.Progression);
        }
    }
}
