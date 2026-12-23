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
    public partial class ProgressForm : Form
    {
        public ProgressForm()
        {
            AuthenticatedUserContext.RequireRole(UserRole.Administrator);
            InitializeComponent();
            ReportStyle.Sidebar(pnlSidebar);
            ReportStyle.SignOut(btnSignOut);
            btnSignOut.Click += btnSignOut_Click;
        }

        /// <summary>Returns control to login even when this admin form is hosted by the dashboard.</summary>
        private void btnSignOut_Click(object sender, EventArgs e)
        {
            var dashboard = Owner as AdminDashboardForm ?? TopLevelControl as AdminDashboardForm;
            DialogResult = DialogResult.Abort;
            Close();
            if (dashboard != null && !dashboard.IsDisposed)
                dashboard.BeginInvoke(new Action(dashboard.Close));
        }

        private void pnlSidebar_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lblBreadcrumb_Click(object sender, EventArgs e)
        {

        }

        private void btnNavDashboard_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void enrollmentBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.enrollmentBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.sCAISDBDataSet);

        }

        private void PreogressForm_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'sCAISDBDataSet.Enrollment' table. You can move, or remove it, as needed.
            this.enrollmentTableAdapter.Fill(this.sCAISDBDataSet.Enrollment);

        }
    }
}
