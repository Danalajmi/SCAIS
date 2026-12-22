using System;
using System.Data;
using System.Drawing;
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
            AuthenticatedUserContext.RequireRole(UserRole.Adviser);
            InitializeComponent();
            Shown += delegate { ReportStyle.Table(dgvSubmittedCourses); };
            AdviserDashboardForm.AdviserFormStyling.Apply(this);

            btnApprovePlan.Enabled = false;
            btnModifyPlan.Enabled = false;
            btnRecommendCourses.Enabled = false;
            StyleCourses();
            CourseDetailsCard.Bind(pnlCourseDetails, dgvSubmittedCourses, Color.FromArgb(23, 124, 98));
            StyleNavigation(btnNavDashboard, false);
            StyleNavigation(btnAdviseeReview, true);
            btnNavDashboard.BackColor = pnlSidebar.BackColor;
            btnNavDashboard.ForeColor = Color.FromArgb(217, 226, 235);
            btnAdviseeReview.BackColor = Color.FromArgb(34, 61, 86);
            btnAdviseeReview.ForeColor = Color.White;
            btnAdviseeReview.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);

            pnlStudentInfo.BackColor = pnlAdviserRemarks.BackColor = Color.White;
            lblStudentName.ForeColor = label1.ForeColor = lblTitle.ForeColor;
            lblStudentDetails.ForeColor = Color.FromArgb(80, 99, 121);
            txtAdviserRemarks.BackColor = Color.FromArgb(245, 249, 252);
            txtAdviserRemarks.ScrollBars = ScrollBars.Vertical;
            RoundCard(pnlStudentInfo);
            RoundCard(pnlAdviserRemarks);
            RoundCard(btnSignOut);
            foreach (Button button in new[] { btnBackToAdvisees, btnViewAcademicRecord,
                btnRecommendCourses, btnModifyPlan, btnReturnForRevision, btnApprovePlan })
            {
                button.FlatStyle = FlatStyle.Flat;
                button.UseVisualStyleBackColor = false;
                button.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
                button.FlatAppearance.BorderColor = Color.FromArgb(213, 225, 239);
                button.ForeColor = lblTitle.ForeColor;
                button.BackColor = Color.White;
                RoundCard(button);
            }
            btnApprovePlan.ForeColor = Color.White;
            btnApprovePlan.FlatAppearance.BorderSize = 0;
            btnApprovePlan.BackColor = Color.FromArgb(225, 233, 240);
        }

        public ReviewCoursePlanForm(int coursePlanId)
            : this(coursePlanId, (CoursePlanService)null)
        {
            AuthenticatedUserContext.RequireAdviser(0);
        }

        public ReviewCoursePlanForm(int coursePlanId, int adviserId)
            : this(coursePlanId, (CoursePlanService)null)
        {
            AuthenticatedUserContext.RequireAdviser(adviserId);
            this.coursePlanId = coursePlanId;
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
            if (coursePlanService != null &&
                !AuthenticatedUserContext.IsDesignTime)
                AuthenticatedUserContext.RequireAdviser(adviserId);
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
                        " + EligibilityService.DetailColumns + @"
                        course.CourseCode, course.Title AS CourseTitle,
                        course.CourseCode + ' - ' + course.Title AS CourseName,
                        course.CreditHours AS Credits,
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

                    INNER JOIN Course course
                        ON co.CourseID = course.CourseID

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
                btnReturnForRevision.Enabled = false;
                btnModifyPlan.Enabled = false;
                btnRecommendCourses.Enabled = false;
                btnApprovePlan.Enabled = false;
                return;
            }

            try
            {
                var dashboard = AdviserDashboard.ForPlanner(coursePlanService);
                dashboard.SelectedPlanId = coursePlanId;
                var submitted = dashboard.ViewSubmittedPlan(studentId, semesterId);
                bool canModify = submitted != null && submitted.PlanId == coursePlanId;
                txtAdviserRemarks.ReadOnly = !canModify;
                dgvSubmittedCourses.ReadOnly = !canModify;
                // Invalid course choices can still be sent back for correction.
                btnReturnForRevision.Enabled = canModify;
                btnModifyPlan.Enabled = canModify;
                btnRecommendCourses.Enabled = canModify;
                btnApprovePlan.Enabled =
                    canModify && submittedCoursesEligible;
            }
            catch (Exception ex)
            {
                btnReturnForRevision.Enabled = false;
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

            RequestEdit(courses, false);
        }

        internal PlanReviewDraft EditRequest { get; private set; }
        internal int ApprovedStudentId { get; private set; }

        /// <summary>Copies the grid data before disposal so editing does not depend on the old view.</summary>
        private void RequestEdit(DataTable courses, bool recommend)
        {
            EditRequest = new PlanReviewDraft {
                PlanId = coursePlanId, StudentId = studentId, Courses = courses.Copy(),
                Details = lblStudentName.Text + " · " + lblStudentDetails.Text,
                Remarks = txtAdviserRemarks.Text, Recommend = recommend
            };
            Close();
        }

        // Return to the advisee list
        private void btnBackToAdvisees_Click(
            object sender, EventArgs e)
        {
            NavigationTarget = AdviserNavigationTarget.AssignedAdvisees;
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

            RequestEdit(courses, true);
        }

        /// <summary>Returns the original submission with actionable feedback, without approving edits.</summary>
        private void btnReturnForRevision_Click(object sender, EventArgs e)
        {
            string remarks = txtAdviserRemarks.Text.Trim();
            if (remarks.Length == 0)
            {
                MessageBox.Show(this, "Enter adviser remarks explaining what the student should revise.",
                    "Return for revision", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAdviserRemarks.Focus();
                return;
            }

            if (MessageBox.Show(this, "Return this plan to " + lblStudentName.Text + " for revision?",
                "Return for revision", MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;

            try
            {
                AdviserDashboard.ForPlanner(coursePlanService).ReturnForRevision(new CoursePlan {
                    PlanId = coursePlanId, AdviserRemarks = remarks
                });
                NavigationTarget = AdviserNavigationTarget.AssignedAdvisees;
                Close();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError(ex.ToString());
                MessageBox.Show(this, ex is PlanValidationException ? ex.Message :
                    "The plan could not be returned. Check the database connection and try again.",
                    "Return for revision", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                RefreshActionAvailability();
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

                try
                {
                    AdviserDashboard.ForPlanner(coursePlanService).ApprovePlan(plan);
                }
                catch (PlanValidationException failure)
                {
                    string error = failure.Message;
                    MessageBox.Show(
                        error,
                        "Plan approval",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    LoadSubmittedCourses();
                    RefreshActionAvailability();
                    return;
                }

                ApprovedStudentId = studentId;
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

            RequestedRecordId = studentId;
            DraftRemarks = txtAdviserRemarks.Text;
            Close();
        }

        internal int RequestedRecordId { get; private set; }
        internal string DraftRemarks { get; private set; }

        internal void RestoreRemarks(string remarks)
        {
            txtAdviserRemarks.Text = remarks;
        }

        private void btnSignOut_Click(object sender, EventArgs e)
        {
            NavigationTarget = AdviserNavigationTarget.SignOut;
            Close();
        }
        private static void StyleNavigation(Button button, bool active)
        {
            button.FlatAppearance.MouseOverBackColor = active ? Color.FromArgb(41, 72, 99) : Color.FromArgb(26, 49, 72);
            button.FlatAppearance.MouseDownBackColor = Color.FromArgb(46, 80, 110);
            EventHandler round = delegate
            {
                if (button.Width < 14 || button.Height < 14) return;
                using (var path = TableOutline(button.ClientRectangle, 7))
                    button.Region = new Region(path);
            };
            button.SizeChanged += round;
            round(button, EventArgs.Empty);
        }

        private void StyleCourses()
        {
            var grid = dgvSubmittedCourses;
            grid.EnableHeadersVisualStyles = false;
            grid.BorderStyle = BorderStyle.None;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.None;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.ColumnHeadersHeight = 40;
            grid.RowTemplate.Height = 52;
            grid.AllowUserToResizeColumns = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            var ink = Color.FromArgb(22, 41, 67);
            var header = Color.FromArgb(233, 240, 245);
            var padding = new Padding(8, 0, 2, 0);
            grid.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle {
                BackColor = header, SelectionBackColor = header, Padding = padding,
                ForeColor = Color.FromArgb(77, 100, 128),
                SelectionForeColor = Color.FromArgb(77, 100, 128),
                Alignment = DataGridViewContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 8.25f, FontStyle.Bold)
            };
            grid.DefaultCellStyle = new DataGridViewCellStyle {
                ForeColor = ink, BackColor = Color.White, Padding = padding,
                SelectionBackColor = Color.FromArgb(221, 236, 249), SelectionForeColor = ink,
                Font = new Font("Segoe UI", 9.25f),
                Alignment = DataGridViewContentAlignment.MiddleLeft
            };
            grid.RowsDefaultCellStyle = new DataGridViewCellStyle();
            grid.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle {
                BackColor = Color.FromArgb(248, 250, 252)
            };
            colCourse.DefaultCellStyle.Font = new Font("Segoe UI", 9.25f, FontStyle.Bold);
            colCourse.FillWeight = 34;
            colCredits.FillWeight = 11;
            colValidation.FillWeight = 30;
            colValidation.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            colCourse.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            colDecision.FillWeight = 25;
            colCredits.MinimumWidth = 65;
            colDecision.MinimumWidth = 145;
            colDecision.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders;
            grid.RowTemplate.MinimumHeight = 52;
            colDecision.DefaultCellStyle.Padding = new Padding(8, 5, 8, 5);
            foreach (DataGridViewColumn column in grid.Columns)
                column.SortMode = DataGridViewColumnSortMode.NotSortable;
            grid.CellPainting += PaintCourseCell;
            grid.SizeChanged += delegate { RoundCourseGrid(); };
            pnlContent.Paint += delegate(object sender, PaintEventArgs e) {
                var bounds = grid.Bounds;
                bounds.Inflate(1, 1);
                bounds.Width--;
                bounds.Height--;
                e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                using (var path = TableOutline(bounds, 8))
                using (var pen = new Pen(Color.FromArgb(213, 225, 239)))
                    e.Graphics.DrawPath(pen, path);
            };
            RoundCourseGrid();
        }

        private static System.Drawing.Drawing2D.GraphicsPath TableOutline(Rectangle r, int radius)
        {
            var path = new System.Drawing.Drawing2D.GraphicsPath();
            int d = radius * 2;
            path.AddArc(r.Left, r.Top, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Top, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.Left, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        private void RoundCourseGrid()
        {
            var grid = dgvSubmittedCourses;
            using (var path = TableOutline(grid.ClientRectangle, 7))
                grid.Region = new Region(path);
            pnlContent.Invalidate();
        }

        private void PaintCourseCell(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.ColumnIndex < 0) return;
            if (e.RowIndex < 0)
            {
                using (var fill = new SolidBrush(Color.FromArgb(233, 240, 245)))
                    e.Graphics.FillRectangle(fill, e.CellBounds);
                var label = e.CellBounds;
                label.X += 8;
                label.Width -= 10;
                TextRenderer.DrawText(e.Graphics, dgvSubmittedCourses.Columns[e.ColumnIndex].HeaderText,
                    dgvSubmittedCourses.ColumnHeadersDefaultCellStyle.Font, label, Color.FromArgb(77, 100, 128),
                    TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
                e.Handled = true;
                return;
            }
        }

        private static void RoundCard(Control card)
        {
            EventHandler update = delegate {
                if (card.Width < 20 || card.Height < 20) return;
                using (var path = TableOutline(card.ClientRectangle, 10))
                    card.Region = new Region(path);
            };
            card.SizeChanged += update;
            update(card, EventArgs.Empty);
        }


        private void btnApprovePlan_EnabledChanged(object sender, EventArgs e)
        {
            btnApprovePlan.BackColor = btnApprovePlan.Enabled
                    ? Color.FromArgb(0, 101, 99) : Color.FromArgb(225, 233, 240);
        }

    }
}
