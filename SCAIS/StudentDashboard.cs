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
    public partial class StudentDashboardForm : Form
    {
        // Temporary until login is integrated (24017 = Maya Hassan in the seed data).
        private const int DefaultStudentId = 24017;

        private readonly int studentId;
        private readonly StudentDashboardService dashboardService =
            new StudentDashboardService();

        // The designer needs a parameterless constructor to open this form.
        public StudentDashboardForm() : this(DefaultStudentId)
        {
        }

        public StudentDashboardForm(int studentId)
        {
            this.studentId = studentId;
            InitializeComponent();
            Load += StudentDashboard_Load;
        }

        private void StudentDashboard_Load(object sender, EventArgs e)
        {
            RefreshDashboard();
        }

        private void RefreshDashboard()
        {
            lblCard1Caption.Text = "Completed courses";
            lblCard2Caption.Text = "In progress";
            lblCard3Caption.Text = "Pending";

            StudentDashboardData data;
            try
            {
                data = dashboardService.Load(studentId);
            }
            catch (SqlException)
            {
                MessageBox.Show(
                    "Cannot reach the database. Please try again.",
                    "Dashboard",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (data == null)
            {
                MessageBox.Show(
                    "Student record was not found.",
                    "Dashboard",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            lblSubtitle.Text = data.FullName + " \u00B7 " +
                data.SpecializationName + " \u00B7 " + data.StudentId;
            lblSemester.Text = data.SemesterLabel;

            lblCard1Value.Text = data.CompletedCourses.ToString();
            lblCard2Value.Text = data.InProgressCourses.ToString();
            lblCard3Value.Text = data.PendingCourses.ToString();

            lblAdviserName.Text = data.AdviserName ?? "Not assigned yet";
            lblAdviserEmail.Text = data.AdviserEmail ?? "-";
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void lblSubtitle_Click(object sender, EventArgs e)
        {

        }

        private void pnlContent_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lblBrand_Click(object sender, EventArgs e)
        {

        }

        private void lblInstitute_Click(object sender, EventArgs e)
        {

        }

        private void lblRole_Click(object sender, EventArgs e)
        {

        }

        private void btnNavDashboard_Click(object sender, EventArgs e)
        {

        }

        private void btnNavPlan_Click(object sender, EventArgs e)
        {

        }

        private void btnNavProgress_Click(object sender, EventArgs e)
        {
            using (AcademicRecordForm form = new AcademicRecordForm(studentId))
            {
                // Abort = the student pressed Sign out on the record screen.
                if (form.ShowDialog(this) == DialogResult.Abort)
                {
                    DialogResult = DialogResult.Cancel;
                    Close();
                }
            }
        }

        private void pnlTopBar_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lblBreadcrumb_Click(object sender, EventArgs e)
        {

        }

        private void lblSemester_Click(object sender, EventArgs e)
        {

        }

        private void btnSignOut_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void pnlSidebar_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }

        private void lblSubtitle_Click_1(object sender, EventArgs e)
        {

        }

        private void pnlCard1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lblCard1Value_Click(object sender, EventArgs e)
        {

        }

        private void lblCard1Caption_Click(object sender, EventArgs e)
        {

        }

        private void pnlCard2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lblCard2Value_Click(object sender, EventArgs e)
        {

        }

        private void lblCard2Caption_Click(object sender, EventArgs e)
        {

        }

        private void pnlCard3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lblCard3Value_Click(object sender, EventArgs e)
        {

        }

        private void lblCard3Caption_Click(object sender, EventArgs e)
        {

        }

        private void pnlAdviser_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lblAdviserTitle_Click(object sender, EventArgs e)
        {

        }

        private void lblAdviserName_Click(object sender, EventArgs e)
        {

        }

        private void lblAdviserEmail_Click(object sender, EventArgs e)
        {

        }
    }
}