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

        private void LoadAssignedAdviseesCount()
        {
            int adviserId = 1; // Temporary until login is integrated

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

        }

        private void lblAssignedAdviseesCount_Click(object sender, EventArgs e)
        {

        }
    }
}
