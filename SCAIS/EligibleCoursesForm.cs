using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace SCAIS
{
    /// <summary>
    /// Student screen 4: lists the courses offered this semester for the
    /// student's specialization and shows, for each one, whether the student
    /// is eligible (prerequisites passed, corequisite available).
    /// The rules live in EligibilityService; this form only displays them.
    /// </summary>
    public partial class EligibleCoursesForm : Form, IStudentPage
    {
        private readonly StudentSession session;
        private readonly EligibilityService eligibilityService =
            new EligibilityService();
        private DataTable options;

        /// <summary>Where the student asked to go when this form closed.</summary>
        public StudentNavigationTarget NavigationTarget { get; private set; }

        /// <summary>
        /// Designer-only constructor; the app uses the StudentSession overload.
        /// </summary>
        public EligibleCoursesForm()
            : this(null)
        {
        }

        /// <summary>
        /// Opens the eligible-courses list for the signed-in student.
        /// </summary>
        public EligibleCoursesForm(StudentSession session)
        {
            if (!AuthenticatedUserContext.IsDesignTime)
            {
                if (session == null)
                    throw new UnauthorizedAccessException(
                        "An authenticated student session is required.");
                AuthenticatedUserContext.RequireStudent(session.StudentId);
            }
            InitializeComponent();
            this.session = session;

            dgvCourses.AutoGenerateColumns = false;
            cmbShow.SelectedIndex = 0;
            cmbCategory.SelectedIndex = 0;

            FormClosing += delegate
            {
                NavigationTarget = StudentUi.TargetOnClose(NavigationTarget);
            };
            Load += EligibleCoursesForm_Load;
            txtSearch.TextChanged += FilterChanged;
            cmbShow.SelectedIndexChanged += FilterChanged;
            cmbCategory.SelectedIndexChanged += FilterChanged;
            dgvCourses.CellFormatting += dgvCourses_CellFormatting;
            btnGoSelection.Click += delegate { Navigate(StudentNavigationTarget.CourseSelection); };
            btnNavDashboard.Click += delegate { Navigate(StudentNavigationTarget.Dashboard); };
            btnNavSelection.Click += delegate { Navigate(StudentNavigationTarget.CourseSelection); };
            btnNavPlan.Click += delegate { Navigate(StudentNavigationTarget.MyCoursePlan); };
            btnNavProgress.Click += delegate
            {
                StudentNavigationTarget target = StudentUi.OpenProgress(this, session);
                if (target != StudentNavigationTarget.None)
                    Navigate(target);
            };
            btnNavReports.Click += delegate
            {
                StudentNavigationTarget target = StudentUi.OpenReports(this, session);
                if (target != StudentNavigationTarget.None)
                {
                    Navigate(target);
                }
            };
            btnSignOut.Click += delegate { Navigate(StudentNavigationTarget.SignOut); };
        }

        private void EligibleCoursesForm_Load(object sender, EventArgs e)
        {
            if (session == null)
            {
                MessageBox.Show(
                    "No authenticated student context is available.",
                    "Eligible courses",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                Close();
                return;
            }

            lblSubtitle.Text = session.FullName + " \u00b7 " +
                session.Profile.SpecializationName + " \u00b7 Student ID " +
                session.StudentId;
            lblSemester.Text = session.SemesterLabel;
            LoadCourses();
        }

        /// <summary>Reads the student's course options from the database.</summary>
        private void LoadCourses()
        {
            try
            {
                options = eligibilityService.GetStudentCourseOptions(
                    session.StudentId,
                    session.SemesterId,
                    null);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    StudentUi.ReportError(
                        ex,
                        "The eligible courses could not be loaded."),
                    "Eligible courses",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            int eligible = 0;
            int credits = 0;
            foreach (DataRow row in options.Rows)
            {
                if (Convert.ToBoolean(row["CanSelect"]))
                {
                    eligible++;
                    credits += Convert.ToInt32(row["Credits"]);
                }
            }

            ApplyFilters();
        }

        /// <summary>
        /// Re-applies the search text and category filter to the list.
        /// </summary>
        private void FilterChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        /// <summary>Applies the search, eligibility and category filters.</summary>
        private void ApplyFilters()
        {
            if (options == null)
            {
                return;
            }

            List<string> conditions = new List<string>();
            string show = Convert.ToString(cmbShow.SelectedItem);
            if (show == "Eligible courses")
            {
                conditions.Add("CanSelect = true");
            }
            else if (show == "Not eligible")
            {
                conditions.Add("CanSelect = false");
            }

            if (cmbCategory.SelectedIndex > 0)
            {
                conditions.Add("Category = '" +
                    StudentUi.EscapeLike(
                        Convert.ToString(cmbCategory.SelectedItem)) + "'");
            }

            string search = txtSearch.Text.Trim();
            if (search.Length > 0)
            {
                string pattern = StudentUi.EscapeLike(search);
                conditions.Add("(CourseCode LIKE '%" + pattern +
                    "%' OR CourseTitle LIKE '%" + pattern + "%')");
            }

            DataView view = new DataView(options);
            view.RowFilter = string.Join(" AND ", conditions.ToArray());
            dgvCourses.DataSource = view;

            lblMessage.ForeColor = Color.FromArgb(80, 99, 121);
            lblMessage.Text = view.Count == 0
                ? "No courses match your filters."
                : view.Count + " course(s) shown. Courses marked eligible meet " +
                    "every prerequisite; a corequisite must be taken in the " +
                    "same plan.";
        }

        // Green text for eligible rows, red for the rest.
        private void dgvCourses_CellFormatting(
            object sender,
            DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != colEligibility.Index)
            {
                return;
            }

            DataRowView row =
                dgvCourses.Rows[e.RowIndex].DataBoundItem as DataRowView;
            if (row == null)
            {
                return;
            }

            e.CellStyle.ForeColor = Convert.ToBoolean(row["CanSelect"])
                ? Color.FromArgb(7, 103, 94)
                : Color.FromArgb(154, 52, 18);
        }

        /// <summary>
        /// Asks the navigator to open another student page and closes this one.
        /// </summary>
        private void Navigate(StudentNavigationTarget target)
        {
            NavigationTarget = target;
            Close();
        }
    }
}
