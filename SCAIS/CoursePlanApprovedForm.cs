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
    public partial class CoursePlanApprovedForm : Form
    {
        public CoursePlanApprovedForm()
        {
            AuthenticatedUserContext.RequireRole(UserRole.Adviser);
            InitializeComponent();
            AdviserDashboardForm.AdviserFormStyling.Apply(this);
            btnOpenAdvisingReport.Click += btnOpenAdvisingReport_Click;
            btnReports.Click += btnReports_Click;
            btnNavDashboard.Click += btnNavDashboard_Click;
            btnAdviseeReview.Click += btnAdviseeReview_Click;
            btnSignOut.Click += btnSignOut_Click;
        }

        private int studentId;
        private int adviserId;
        private int semesterId;

        public AdviserNavigationTarget NavigationTarget { get; private set; }

        public CoursePlanApprovedForm(
            int studentId,
            int adviserId,
            int semesterId) : this()
        {
            if (studentId <= 0 || adviserId <= 0 || semesterId <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    studentId <= 0 ? "studentId" :
                    adviserId <= 0 ? "adviserId" : "semesterId");
            }

            this.studentId = studentId;
            this.adviserId = adviserId;
            this.semesterId = semesterId;
            AuthenticatedUserContext.RequireAdviser(adviserId);
            ReportsForm.VerifyAssignment(studentId, adviserId);
            lblAdviserDetails.Text = "Student " + studentId;
            lblSemester.Text = "Semester " + semesterId;
        }

        private void btnReturnToAdvisees_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnOpenAdvisingReport_Click(object sender, EventArgs e)
        {
            if (studentId <= 0 || adviserId <= 0 || semesterId <= 0)
            {
                MessageBox.Show(
                    "The advising report requires the approved student's adviser and semester context.",
                    "Advising report",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            using (AdvisingReportForm report = new AdvisingReportForm(
                studentId,
                adviserId,
                semesterId))
            {
                report.Generated += SaveReport;
                report.ShowDialog(this);
                if (report.NavigationTarget != AdviserNavigationTarget.None)
                {
                    NavigationTarget = report.NavigationTarget;
                    Close();
                }
            }
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            if (studentId <= 0 || adviserId <= 0 || semesterId <= 0)
            {
                return;
            }

            using (ReportsForm reports = new ReportsForm(
                studentId,
                adviserId,
                semesterId))
            {
                reports.ShowDialog(this);
                if (reports.NavigationTarget != AdviserNavigationTarget.None)
                {
                    NavigationTarget = reports.NavigationTarget;
                    Close();
                }
            }
        }

        private void btnNavDashboard_Click(object sender, EventArgs e)
        {
            NavigationTarget = AdviserNavigationTarget.Dashboard;
            Close();
        }

        private void btnAdviseeReview_Click(object sender, EventArgs e)
        {
            NavigationTarget = AdviserNavigationTarget.AssignedAdvisees;
            Close();
        }

        private void btnSignOut_Click(object sender, EventArgs e)
        {
            NavigationTarget = AdviserNavigationTarget.SignOut;
            Close();
        }

        private void SaveReport(ReportSnapshot report)
        {
            try
            {
                ReportHistory.SaveForAdviser(
                    studentId,
                    adviserId,
                    report);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError(ex.ToString());
                MessageBox.Show(
                    this,
                    "The advising report was displayed but could not be saved to adviser report history.");
            }
        }

        private void lblSemester_Click(object sender, EventArgs e)
        {

        }
    }
}
