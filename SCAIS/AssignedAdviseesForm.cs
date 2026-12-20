using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SCAIS
{
    public partial class AssignedAdviseesForm : Form
    {
        private int adviserId;
        private int semesterId;
        private readonly CoursePlanService coursePlanService;
        private readonly AdvisingService advisingService;

        public AdviserNavigationTarget NavigationTarget { get; private set; }

        public AssignedAdviseesForm()
            : this(null, null)
        {
        }

        public AssignedAdviseesForm(CoursePlanService coursePlanService)
            : this(coursePlanService, null)
        {
        }

        public AssignedAdviseesForm(
            CoursePlanService coursePlanService,
            AdvisingService advisingService)
        {
            InitializeComponent();
            this.coursePlanService = coursePlanService;
            if (coursePlanService != null &&
                coursePlanService.CurrentAdviserId > 0 &&
                coursePlanService.CurrentSemesterId > 0)
            {
                adviserId = coursePlanService.CurrentAdviserId;
                semesterId = coursePlanService.CurrentSemesterId;
            }
            this.advisingService = advisingService ??
                (semesterId > 0
                    ? new AdvisingService(semesterId)
                    : null);
            btnAdviseeReview.Click += btnAdviseeReview_Click;
        }

        private void LoadAdvisees()
        {
            try
            {
                if (adviserId <= 0 ||
                    semesterId <= 0 ||
                    advisingService == null)
                {
                    throw new InvalidOperationException(
                        "Authenticated adviser context is unavailable.");
                }

                List<Student> advisees =
                    advisingService.ViewAssignedAdvisees(
                        new Adviser { AdviserId = adviserId });
                DataTable dt = CreateAdviseeDataTable(advisees);

                dgvAdvisees.AutoGenerateColumns = false;

                colStudent.DataPropertyName = "StudentName";
                colSpecialization.DataPropertyName = "Specialization";
                colStatus.DataPropertyName = "PlanStatus";
                colStudentID.DataPropertyName = "StudentID";
                colCoursePlanID.DataPropertyName = "CoursePlanID";
                colAction.DataPropertyName = "ActionText";

                dgvAdvisees.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load assigned advisees: " + ex.Message,
                    "Advisee list",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private static DataTable CreateAdviseeDataTable(
            IList<Student> advisees)
        {
            DataTable table = new DataTable();
            table.Columns.Add("StudentName", typeof(string));
            table.Columns.Add("Specialization", typeof(string));
            table.Columns.Add("StudentID", typeof(int));
            table.Columns.Add("CoursePlanID", typeof(int));
            table.Columns.Add("PlanStatus", typeof(string));
            table.Columns.Add("ActionText", typeof(string));

            foreach (Student advisee in advisees)
            {
                DataRow row = table.NewRow();
                row["StudentName"] = advisee.FullName;
                row["Specialization"] =
                    advisee.m_Specialization.Name;
                row["StudentID"] = advisee.StudentId;
                row["CoursePlanID"] = advisee.m_CoursePlan == null
                    ? (object)DBNull.Value
                    : advisee.m_CoursePlan.PlanId;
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

            return advisee.m_CoursePlan.Status.ToString();
        }

        private static string GetActionLabel(Student advisee)
        {
            if (advisee.m_CoursePlan == null)
            {
                return "View status report";
            }
            if (advisee.m_CoursePlan.Status == PlanStatus.Submitted)
            {
                return "Review plan";
            }
            if (advisee.m_CoursePlan.Status == PlanStatus.Approved)
            {
                return "View plan";
            }

            return "View status report";
        }


        private void dgvAdvisees_CellContentClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            if (e.ColumnIndex == colAction.Index)
            {
                DataGridViewRow row = dgvAdvisees.Rows[e.RowIndex];

                string action = row.Cells["colAction"].Value.ToString();

                if (action == "Review plan" || action == "View plan")
                {
                    int planId = Convert.ToInt32(
                        row.Cells["colCoursePlanID"].Value);

                    using (ReviewCoursePlanForm form =
                        new ReviewCoursePlanForm(
                            planId,
                            coursePlanService))
                    {
                        this.Hide();
                        form.ShowDialog(this);

                        if (form.NavigationTarget ==
                            AdviserNavigationTarget.Dashboard)
                        {
                            NavigationTarget =
                                AdviserNavigationTarget.Dashboard;
                            this.Close();
                            return;
                        }

                        this.Show();
                        LoadAdvisees();
                    }
                }
            }
        }

        private void btnNavDashboard_Click(object sender, EventArgs e)
        {
            NavigationTarget = AdviserNavigationTarget.Dashboard;
            this.Close();
        }

        private void btnAdviseeReview_Click(object sender, EventArgs e)
        {
            LoadAdvisees();
            this.Activate();
        }

        private void AssignedAdviseesForm_Load_1(object sender, EventArgs e)
        {
            LoadAdvisees();

        }
    }
}
