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
    public partial class AdviserDashboardForm : Form
    {


        SqlConnection connection = Database.GetConnection();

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

            try
            {
                connection.Open();
                MessageBox.Show("Database connected successfully!");
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Connection failed: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }
        }
    }
}
