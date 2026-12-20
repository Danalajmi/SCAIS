using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Collections.Generic;

namespace SCAIS
{
    public partial class ReviewCoursePlanForm : Form
    {
        private int coursePlanId;
        private int adviserId;
        private int semesterId;
        private int studentId;
        private bool submittedCoursesEligible;
        private CoursePlanService coursePlanService;

        public AdviserNavigationTarget NavigationTarget { get; private set; }

        public ReviewCoursePlanForm()
        {
            InitializeComponent();
            AdviserDashboardForm.AdviserFormStyling.Apply(this);

            btnApprovePlan.Enabled = false;
            btnModifyPlan.Enabled = false;
            btnRecommendCourses.Enabled = false;
            btnApprovePlan.Click += btnApprovePlan_Click;
            btnNavDashboard.Click += btnNavDashboard_Click;
            btnAdviseeReview.Click += btnAdviseeReview_Click;
            btnViewAcademicRecord.Click += btnViewAcademicRecord_Click;
            btnReports.Click += btnReports_Click;
            btnSignOut.Click += btnSignOut_Click;
        }

        public ReviewCoursePlanForm(int coursePlanId)
            : this(coursePlanId, (CoursePlanService)null)
        {
        }

        public ReviewCoursePlanForm(int coursePlanId, int adviserId)
            : this(coursePlanId, (CoursePlanService)null)
        {
            this.adviserId = adviserId;
            semesterId = CoursePlanService.DevelopmentSemesterId;
        }

        public ReviewCoursePlanForm(
            int coursePlanId,
            CoursePlanService coursePlanService) : this()
        {
            this.coursePlanId = coursePlanId;
            this.coursePlanService = coursePlanService;
            if (coursePlanService != null)
            {
                adviserId = coursePlanService.CurrentAdviserId;
                semesterId = coursePlanService.CurrentSemesterId;
            }
        }

        // Load student information and adviser remarks
        private void LoadStudentDetails()
        {
            SqlConnection conn = new SqlConnection(
                Properties.Settings.Default.SCAISConnectionString);

            try
            {
                conn.Open();

                string query = @"
                    SELECT
                        u.FullName AS StudentName,
                        s.StudentID,
                        sp.Name AS Specialization,
                        cp.SubmittedDate,
                        cp.ReviewedDate,
                        cp.Status,
                        cp.AdviserRemarks,
                        ISNULL((
                            SELECT SUM(c.CreditHours)
                            FROM Course c
                            WHERE EXISTS (
                                SELECT 1
                                FROM Enrollment e
                                INNER JOIN CourseOffering co
                                    ON e.CourseOfferingID =
                                       co.CourseOfferingID
                                WHERE e.StudentID = s.StudentID
                                AND co.CourseID = c.CourseID
                                AND e.Status = 'Completed'
                                AND e.FinalMark >= 60
                            )
                        ), 0) AS CompletedCredits

                    FROM CoursePlan cp

                    INNER JOIN Student s
                        ON cp.StudentID = s.StudentID

                    INNER JOIN [User] u
                        ON s.StudentID = u.UserID

                    INNER JOIN Specialization sp
                        ON s.SpecializationID = sp.SpecializationID

                    WHERE cp.CoursePlanID = @CoursePlanID
                    AND cp.AdviserID = @AdviserID
                    AND s.AdviserID = @AdviserID
                    AND cp.SemesterID = @SemesterID";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue(
                    "@CoursePlanID", coursePlanId);
                cmd.Parameters.AddWithValue("@AdviserID", adviserId);
                cmd.Parameters.AddWithValue("@SemesterID", semesterId);

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    studentId = Convert.ToInt32(reader["StudentID"]);
                    lblStudentName.Text =
                        reader["StudentName"].ToString() + " · " +
                        reader["StudentID"].ToString();

                    string submittedDate =
                        reader["SubmittedDate"] == DBNull.Value
                        ? "Not submitted"
                        : "Submitted " + Convert.ToDateTime(
                            reader["SubmittedDate"])
                            .ToString("dd MMMM yyyy");

                    lblStudentDetails.Text =
                        reader["Specialization"].ToString() + " · " +
                        reader["CompletedCredits"].ToString() +
                        " credits completed · " + submittedDate;

                    if (reader["Status"].ToString() == "Approved" && reader["ReviewedDate"] != DBNull.Value)
                    {
                        lblStudentDetails.Text +=
                            " · Approved " +
                            Convert.ToDateTime(
                                reader["ReviewedDate"])
                                .ToString("dd MMMM yyyy");
                    }

                    txtAdviserRemarks.Text =
                        reader["AdviserRemarks"].ToString();
                }
                else
                {
                    lblStudentName.Text = "No course plan found";
                    lblStudentDetails.Text = "";
                    txtAdviserRemarks.Clear();
                }

                reader.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }

        // Load courses included in the submitted plan
        private void LoadSubmittedCourses()
        {
            submittedCoursesEligible = false;
            SqlConnection conn = new SqlConnection(
                Properties.Settings.Default.SCAISConnectionString);

            try
            {
                conn.Open();

                string query = @"
                    SELECT
                        co.CourseOfferingID,
                        co.CourseID,
                        c.CourseCode + ' - ' + c.Title AS CourseName,
                        c.CreditHours AS Credits,
                        CAST('Not checked' AS varchar(50)) AS Validation,
                        CAST('Pending' AS varchar(50)) AS Decision

                    FROM CoursePlan cp

                    INNER JOIN Student s
                        ON s.StudentID = cp.StudentID
                        AND s.AdviserID = @AdviserID

                    INNER JOIN CoursePlanCourseOffering pc
                        ON pc.CoursePlanID = cp.CoursePlanID

                    INNER JOIN CourseOffering co
                        ON pc.CourseOfferingID = co.CourseOfferingID

                    INNER JOIN Course c
                        ON co.CourseID = c.CourseID

                    WHERE cp.CoursePlanID = @CoursePlanID
                    AND cp.AdviserID = @AdviserID
                    AND cp.SemesterID = @SemesterID";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue(
                    "@CoursePlanID", coursePlanId);
                cmd.Parameters.AddWithValue("@AdviserID", adviserId);
                cmd.Parameters.AddWithValue("@SemesterID", semesterId);

                SqlDataReader reader = cmd.ExecuteReader();

                DataTable dt = new DataTable();
                dt.Load(reader);

                // Go through each course and check if it meets the requirements/validation through EligibilityService
                EligibilityService eligibilityService = new EligibilityService();

                Dictionary<int, string> results =
                    eligibilityService.GetPlanValidationResults(
                        coursePlanId,
                        adviserId,
                        semesterId);

                dt.Columns["Validation"].ReadOnly = false;
                dt.Columns["Decision"].ReadOnly = false;
                submittedCoursesEligible =
                    dt.Rows.Count > 0 && results.Count == dt.Rows.Count;

                foreach (DataRow row in dt.Rows)
                {
                    int offeringId =
                        Convert.ToInt32(row["CourseOfferingID"]);

                    if (results.ContainsKey(offeringId))
                    {
                        row["Validation"] = results[offeringId];

                        if (results[offeringId] == "Passed")
                        {
                            row["Decision"] = "Keep in plan";
                        }
                        else
                        {
                            row["Decision"] = "Requires modification";
                            submittedCoursesEligible = false;
                        }
                    }
                    else
                    {
                        row["Validation"] = "Validation unavailable";
                        row["Decision"] = "Requires modification";
                        submittedCoursesEligible = false;
                    }
                }

                dgvSubmittedCourses.AutoGenerateColumns = false;

                colCourse.DataPropertyName = "CourseName";
                colCredits.DataPropertyName = "Credits";
                colValidation.DataPropertyName = "Validation";
                colDecision.DataPropertyName = "Decision";

                dgvSubmittedCourses.DataSource = dt;

                reader.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }

        private void RefreshActionAvailability()
        {
            if (coursePlanService == null)
            {
                txtAdviserRemarks.ReadOnly = true;
                dgvSubmittedCourses.ReadOnly = true;
                btnModifyPlan.Enabled = false;
                btnRecommendCourses.Enabled = false;
                btnApprovePlan.Enabled = false;
                return;
            }

            try
            {
                bool canModify =
                    coursePlanService.CanModifyPlan(coursePlanId);
                txtAdviserRemarks.ReadOnly = !canModify;
                dgvSubmittedCourses.ReadOnly = !canModify;
                btnModifyPlan.Enabled = canModify;
                btnRecommendCourses.Enabled = canModify;
                btnApprovePlan.Enabled =
                    canModify && submittedCoursesEligible;
            }
            catch (Exception ex)
            {
                btnModifyPlan.Enabled = false;
                btnRecommendCourses.Enabled = false;
                btnApprovePlan.Enabled = false;
                txtAdviserRemarks.ReadOnly = true;
                dgvSubmittedCourses.ReadOnly = true;
                MessageBox.Show(
                    "Unable to verify plan approval permissions: " + ex.Message,
                    "Plan approval",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Load form information
        private void ReviewCoursePlanForm_Load(
            object sender, EventArgs e)
        {
            if (adviserId <= 0 || semesterId <= 0)
            {
                lblStudentName.Text = "Adviser context unavailable";
                lblStudentDetails.Text =
                    "This plan cannot be loaded without adviser and semester context.";
                RefreshActionAvailability();
                return;
            }

            LoadStudentDetails();
            LoadSubmittedCourses();
            RefreshActionAvailability();
        }

        // Open the Modify Submitted Plan form
        private void btnModifyPlan_Click(
            object sender, EventArgs e)
        {
            DataTable courses =
                dgvSubmittedCourses.DataSource as DataTable;

            if (courses == null || courses.Rows.Count == 0)
            {
                MessageBox.Show("No courses to modify.");
                return;
            }

            using (ModifySubmittedPlanForm form =
                new ModifySubmittedPlanForm(
                    coursePlanId,
                    lblStudentName.Text + " · " +
                    lblStudentDetails.Text,
                    txtAdviserRemarks.Text,
                    courses,
                    coursePlanService,
                    studentId))
            {
                this.Hide();
                DialogResult result = form.ShowDialog(this);
                if (form.NavigationTarget != AdviserNavigationTarget.None)
                {
                    NavigationTarget = form.NavigationTarget;
                    this.Close();
                    return;
                }

                if (result == DialogResult.OK)
                {
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                    return;
                }

                this.Show();
            }
        }

        // Return to the previous form
        private void btnBackToAdvisees_Click(
            object sender, EventArgs e)
        {
            this.Close();
        }

        private void dvgSubmittedCourses_CellContentClick(
            object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnRecommendCourses_Click(object sender, EventArgs e)
        {
            DataTable courses =
                dgvSubmittedCourses.DataSource as DataTable;

            if (courses == null)
            {
                MessageBox.Show("Unable to load the submitted courses.");
                return;
            }

            using (RecommendCoursesForm form = new RecommendCoursesForm(
                coursePlanId,
                lblStudentName.Text + " · " + lblStudentDetails.Text,
                courses,
                txtAdviserRemarks.Text,
                coursePlanService,
                studentId))
            {
                this.Hide();
                DialogResult result = form.ShowDialog(this);
                if (form.NavigationTarget != AdviserNavigationTarget.None)
                {
                    NavigationTarget = form.NavigationTarget;
                    this.Close();
                    return;
                }

                if (result == DialogResult.OK)
                {
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                    return;
                }

                this.Show();
            }
        }

        private void btnApprovePlan_Click(object sender, EventArgs e)
        {
            CoursePlan plan = new CoursePlan
            {
                PlanId = coursePlanId,
                AdviserRemarks = txtAdviserRemarks.Text
            };

            try
            {
                if (coursePlanService == null)
                {
                    throw new InvalidOperationException(
                        "The adviser course-plan service is unavailable.");
                }

                string error;
                if (!coursePlanService.ApprovePlan(plan, out error))
                {
                    MessageBox.Show(
                        error,
                        "Plan approval",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    LoadSubmittedCourses();
                    RefreshActionAvailability();
                    return;
                }

                using (CoursePlanApprovedForm approvedForm =
                    new CoursePlanApprovedForm(
                        studentId,
                        adviserId,
                        semesterId))
                {
                    approvedForm.ShowDialog(this);
                    if (approvedForm.NavigationTarget != AdviserNavigationTarget.None)
                    {
                        NavigationTarget = approvedForm.NavigationTarget;
                        Close();
                        return;
                    }
                }

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to approve the plan: " + ex.Message,
                    "Plan approval",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnNavDashboard_Click(object sender, EventArgs e)
        {
            NavigationTarget = AdviserNavigationTarget.Dashboard;
            this.Close();
        }

        private void btnAdviseeReview_Click(object sender, EventArgs e)
        {
            NavigationTarget = AdviserNavigationTarget.AssignedAdvisees;
            this.Close();
        }

        private void btnViewAcademicRecord_Click(
            object sender,
            EventArgs e)
        {
            if (studentId <= 0 || adviserId <= 0 || semesterId <= 0)
            {
                MessageBox.Show(
                    "The student record is unavailable without an adviser and semester context.",
                    "Academic record",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            using (AdviseeProfileForm profile = new AdviseeProfileForm(
                studentId,
                adviserId,
                semesterId,
                coursePlanService,
                true))
            {
                profile.ShowDialog(this);
                if (profile.NavigationTarget != AdviserNavigationTarget.None)
                {
                    NavigationTarget = profile.NavigationTarget;
                    Close();
                }
            }
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            if (studentId <= 0 || adviserId <= 0 || semesterId <= 0)
            {
                MessageBox.Show(
                    "The student report is unavailable without an adviser and semester context.",
                    "Student reports",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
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

        private void btnSignOut_Click(object sender, EventArgs e)
        {
            NavigationTarget = AdviserNavigationTarget.SignOut;
            Close();
        }
    }
}