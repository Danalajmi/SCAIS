using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace SCAIS
{
    public partial class AcademicRecordForm : Form
    {
        // Used only when the form is opened without a student (Designer, quick tests).
        // 24017 = Maya Hassan in the seed data.
        private const int DefaultStudentId = 24017;

        private readonly int studentId;
        private readonly StudentDashboardService dashboardService =
            new StudentDashboardService();
        private readonly AcademicRecordService recordService =
            new AcademicRecordService();

        // The designer needs a parameterless constructor to open this form.
        public AcademicRecordForm() : this(DefaultStudentId)
        {
        }

        public AcademicRecordForm(int studentId)
        {
            this.studentId = studentId;
            InitializeComponent();

            // The database stores a final mark, not a letter grade.
            colGrade.HeaderText = "Final mark";

            btnNavDashboard.Click += btnNavDashboard_Click;
            btnSignOut.Click += btnSignOut_Click;
            Load += AcademicRecordForm_Load;
        }

        private void AcademicRecordForm_Load(object sender, EventArgs e)
        {
            ShowAcademicRecord();
        }

        private void ShowAcademicRecord()
        {
            StudentDashboardData header;
            List<AcademicRecordRow> rows;

            try
            {
                header = dashboardService.Load(studentId);
                rows = recordService.Load(studentId);
            }
            catch (SqlException)
            {
                MessageBox.Show(
                    "Cannot reach the database. Please try again.",
                    "Academic Record",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (header == null)
            {
                MessageBox.Show(
                    "Student record was not found.",
                    "Academic Record",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            // The numbers on the cards are the same as on the Dashboard.
            lblSubtitle.Text = header.FullName + " \u00B7 " +
                header.SpecializationName + " \u00B7 " + header.StudentId;
            lblSemester.Text = header.SemesterLabel;
            lblCard1Value.Text = header.CompletedCourses.ToString();
            lblCard2Value.Text = header.InProgressCourses.ToString();
            lblCard3Value.Text = header.PendingCourses.ToString();

            dgvCourses.Rows.Clear();
            foreach (AcademicRecordRow row in rows)
            {
                dgvCourses.Rows.Add(
                    row.CourseCode,
                    row.Title,
                    row.Credits,
                    row.Result,
                    row.FinalMark.HasValue ? row.FinalMark.Value.ToString("0.##") : "-");
            }
        }

        // Back to the Student Dashboard.
        private void btnNavDashboard_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
            Close();
        }

        // Abort tells the Student Dashboard to close too (back to the login form).
        private void btnSignOut_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Abort;
            Close();
        }
    }
}
