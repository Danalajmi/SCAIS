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
            ReportStyle.Sidebar(pnlSidebar);
            AdviserDashboardForm.AdviserFormStyling.Apply(this);
            ReportStyle.SignOut(btnSignOut);
            btnOpenAdvisingReport.Click += btnOpenAdvisingReport_Click;
            btnNavDashboard.Click += btnNavDashboard_Click;
            btnAdviseeReview.Click += btnAdviseeReview_Click;
            btnSignOut.Click += btnSignOut_Click;
        }

        internal bool OpenAdvising { get; private set; }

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

            AuthenticatedUserContext.RequireAdviser(adviserId);
            ReportsForm.VerifyAssignment(studentId, adviserId);
            lblAdviserDetails.Text = "Student " + studentId;
            lblSemester.Text = "Semester " + semesterId;
        }

        private void btnReturnToAdvisees_Click(object sender, EventArgs e)
        {
            btnAdviseeReview_Click(sender, e);
        }

        /// <summary>Opens the report for the approved student through the session navigator.</summary>
        private void btnOpenAdvisingReport_Click(object sender, EventArgs e)
        {
            OpenAdvising = true;
            Close();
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

        private void lblSemester_Click(object sender, EventArgs e)
        {

        }
    }
}
