using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace SCAIS
{
    public partial class RecommendCoursesForm : Form
    {
        private const string DefaultRecommendationDescription =
            "Validate recommended courses against completed courses and the current plan.";
        private int coursePlanId;
        private int studentId;
        private int adviserId;
        private int semesterId;
        private DataTable submittedCourses;
        private CoursePlanService coursePlanService;
        private string adviserRemarks = string.Empty;
        private readonly List<int> selectedRecommendationIds =
            new List<int>();
        private readonly Dictionary<int, decimal> selectedRecommendationCredits =
            new Dictionary<int, decimal>();
        private bool canModifyPlan;
        private bool selectedPlanCanBeConfirmed;
        private readonly HashSet<int> missingCorequisiteCourseIds =
            new HashSet<int>();
        private bool approvalCompleted;
        private bool closeCancelled;

        public AdviserNavigationTarget NavigationTarget { get; private set; }

        public RecommendCoursesForm()
        {
            AuthenticatedUserContext.RequireRole(UserRole.Adviser);
            InitializeComponent();
            AdviserDashboardForm.AdviserFormStyling.Apply(this);
            lblInfoDescription.MaximumSize = new Size(
                pnlRecommendationInfo.ClientSize.Width - 28,
                0);
            dgvRecommendedCourses.CellContentClick +=
                dgvRecommendedCourses_CellContentClick;
            StyleCourses();
            StyleNavigation(btnNavDashboard, false);
            StyleNavigation(btnAdviseeReview, true);
            btnNavDashboard.ForeColor = Color.FromArgb(217, 226, 235);
            btnAdviseeReview.ForeColor = Color.White;
            btnAdviseeReview.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            pnlRecommendationInfo.BackColor = Color.White;
            lblInfoTitle.ForeColor = lblTitle.ForeColor;
            lblSelectedCount.ForeColor = lblRecommendedCredits.ForeColor = Color.FromArgb(0, 101, 99);
            btnReviewRevisedPlan.BackColor = Color.FromArgb(0, 101, 99);
            btnReviewRevisedPlan.FlatAppearance.BorderSize = 0;
            if (!btnReviewRevisedPlan.Enabled) btnReviewRevisedPlan.BackColor = Color.FromArgb(225, 233, 240);
            btnBackToReview.FlatStyle = FlatStyle.Flat;
            btnBackToReview.UseVisualStyleBackColor = false;
            btnBackToReview.BackColor = Color.White;
            btnBackToReview.ForeColor = lblTitle.ForeColor;
            btnBackToReview.FlatAppearance.BorderColor = Color.FromArgb(213, 225, 239);
            foreach (Control card in new Control[] { pnlRecommendationInfo, btnBackToReview,
                btnSignOut, btnReviewRevisedPlan }) RoundCard(card);
            lblInfoDescription.SizeChanged += delegate {
                pnlRecommendationInfo.Height = Math.Max(lblInfoDescription.Bottom + 12, lblInfoTitle.Bottom + 30);
                FitCourses();
            };
            pnlContent.Resize += delegate { FitCourses(); };
            FitCourses();
            FormClosing += RecommendCoursesForm_FormClosing;
        }

        public RecommendCoursesForm(
            int coursePlanId,
            string studentDetails) : this()
        {
            this.coursePlanId = coursePlanId;

            lblStudentDetails.Text = studentDetails;
        }

        public RecommendCoursesForm(
            int coursePlanId,
            string studentDetails,
            DataTable submittedCourses,
            string adviserRemarks)
            : this(
                coursePlanId,
                studentDetails,
                submittedCourses,
                adviserRemarks,
                (CoursePlanService)null)
        {
        }

        public RecommendCoursesForm(
            int coursePlanId,
            string studentDetails,
            DataTable submittedCourses,
            string adviserRemarks,
            int adviserId)
            : this(
                coursePlanId,
                studentDetails,
                submittedCourses,
                adviserRemarks,
                (CoursePlanService)null)
        {
            AuthenticatedUserContext.RequireAdviser(adviserId);
            this.adviserId = adviserId;
            semesterId = CoursePlanService.DevelopmentSemesterId;
        }

        public RecommendCoursesForm(
            int coursePlanId,
            string studentDetails,
            DataTable submittedCourses,
            string adviserRemarks,
            CoursePlanService coursePlanService,
            int studentId = 0)
            : this(coursePlanId, studentDetails)
        {
            this.coursePlanService = coursePlanService;
            this.studentId = studentId;
            if (coursePlanService != null)
            {
                adviserId = coursePlanService.CurrentAdviserId;
                semesterId = coursePlanService.CurrentSemesterId;
            }
            if (!AuthenticatedUserContext.IsDesignTime)
                AuthenticatedUserContext.RequireAdviser(adviserId);
            this.submittedCourses = submittedCourses == null
                ? null
                : submittedCourses.Copy();
            this.adviserRemarks = adviserRemarks ?? string.Empty;
        }

        // Retrieve available courses for the selected semester
        private void LoadAvailableCourses()
        {
            try
            {
                if (adviserId <= 0 || semesterId <= 0)
                {
                    throw new InvalidOperationException(
                        "The adviser and semester context is unavailable.");
                }

                canModifyPlan = coursePlanService != null &&
                    coursePlanService.CanModifyPlan(coursePlanId);
                EligibilityService eligibilityService =
                    new EligibilityService();
                var results =
                    eligibilityService.GetRecommendationResults(
                        coursePlanId,
                        selectedRecommendationIds,
                        adviserId,
                        semesterId);

                if (!canModifyPlan)
                {
                    foreach (DataRow row in results.Rows)
                    {
                        row["Eligibility"] = "Plan is read-only";
                        row["ActionText"] = "Unavailable";
                    }
                }

                // Bind DataGridView columns
                dgvRecommendedCourses.AutoGenerateColumns = false;

                colCourse.DataPropertyName = "CourseName";
                colCredits.DataPropertyName = "Credits";
                colEligibility.DataPropertyName = "Eligibility";
                colAction.DataPropertyName = "ActionText";

                colCourseOfferingID.DataPropertyName =
                    "CourseOfferingID";

                dgvRecommendedCourses.DataSource = results;
                dgvRecommendedCourses.ClearSelection();
                ReadSelectionState(results);
                UpdateSelectionSummary();
            }
            catch (Exception ex)
            {
                canModifyPlan = false;
                selectedPlanCanBeConfirmed = false;
                missingCorequisiteCourseIds.Clear();
                lblInfoDescription.Text =
                    "Unable to validate the current recommendations: " +
                    ex.Message;
                HighlightRequiredCorequisites();
                UpdateSelectionSummary();
                MessageBox.Show(
                    "Unable to load course recommendations: " + ex.Message,
                    "Course recommendations",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void ReadSelectionState(DataTable results)
        {
            selectedPlanCanBeConfirmed = false;
            missingCorequisiteCourseIds.Clear();
            string guidance = string.Empty;

            if (results.Rows.Count > 0)
            {
                DataRow summary = results.Rows[0];
                selectedPlanCanBeConfirmed =
                    Convert.ToBoolean(summary["PlanCanBeConfirmed"]);
                guidance =
                    Convert.ToString(summary["CorequisiteGuidance"]);

                string courseIds =
                    Convert.ToString(
                        summary["MissingCorequisiteCourseIDs"]);
                foreach (string value in courseIds.Split(','))
                {
                    int courseId;
                    if (int.TryParse(value, out courseId))
                    {
                        missingCorequisiteCourseIds.Add(courseId);
                    }
                }
            }

            lblInfoDescription.Text = string.IsNullOrEmpty(guidance)
                ? DefaultRecommendationDescription
                : guidance;
            HighlightRequiredCorequisites();
        }

        private void HighlightRequiredCorequisites()
        {
            foreach (DataGridViewRow row in dgvRecommendedCourses.Rows)
            {
                DataRowView course =
                    row.DataBoundItem as DataRowView;
                if (course == null ||
                    course["CourseID"] == DBNull.Value)
                {
                    row.DefaultCellStyle.BackColor = Color.Empty;
                    row.DefaultCellStyle.SelectionBackColor =
                        Color.Empty;
                    continue;
                }

                int courseId = Convert.ToInt32(course["CourseID"]);
                bool isRequiredCorequisite =
                    missingCorequisiteCourseIds.Contains(courseId);
                Color background = isRequiredCorequisite
                    ? Color.FromArgb(255, 242, 204)
                    : Color.Empty;
                row.DefaultCellStyle.BackColor = background;
                row.DefaultCellStyle.SelectionBackColor = background;
            }
        }



        private void RecommendCourseForm_Load(object sender, EventArgs e)
        {
            LoadAvailableCourses();
        }

        private void dgvRecommendedCourses_CellContentClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != colAction.Index)
            {
                return;
            }

            DataRowView displayedRow =
                dgvRecommendedCourses.Rows[e.RowIndex].DataBoundItem as DataRowView;
            if (displayedRow == null)
            {
                return;
            }

            if (!canModifyPlan)
            {
                MessageBox.Show(
                    "This plan is no longer available for modification.",
                    "Plan is read-only",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                LoadAvailableCourses();
                return;
            }

            int offeringId =
                Convert.ToInt32(displayedRow["CourseOfferingID"]);
            if (selectedRecommendationIds.Contains(offeringId))
            {
                selectedRecommendationIds.Remove(offeringId);
                selectedRecommendationCredits.Remove(offeringId);
                LoadAvailableCourses();
                return;
            }

            string action = Convert.ToString(displayedRow["ActionText"]);
            if (action != "Recommend")
            {
                MessageBox.Show(
                    Convert.ToString(displayedRow["Eligibility"]),
                    "Course unavailable",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            try
            {
                if (coursePlanService == null ||
                    !coursePlanService.CanModifyPlan(coursePlanId))
                {
                    canModifyPlan = false;
                    LoadAvailableCourses();
                    MessageBox.Show(
                        "This plan is no longer available for modification.",
                        "Plan is read-only",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return;
                }

                EligibilityService eligibilityService =
                    new EligibilityService();
                List<int> proposedRecommendationIds =
                    new List<int>(selectedRecommendationIds);
                proposedRecommendationIds.Add(offeringId);
                DataTable currentResults =
                    eligibilityService.GetRecommendationResults(
                        coursePlanId,
                        proposedRecommendationIds,
                        adviserId,
                        semesterId);
                DataRow currentCandidate = FindCandidate(
                    currentResults,
                    offeringId);

                if (currentCandidate == null ||
                    Convert.ToString(currentCandidate["ActionText"]) != "Remove" ||
                    !Convert.ToBoolean(
                        currentCandidate["PlanCanBeSelected"]))
                {
                    MessageBox.Show(
                        currentCandidate == null
                            ? "This course is no longer available."
                            : Convert.ToString(currentCandidate["Eligibility"]),
                        "Course unavailable",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    LoadAvailableCourses();
                    return;
                }

                if (submittedCourses != null)
                {
                    EnsureModificationColumns(submittedCourses);
                    int courseId =
                        Convert.ToInt32(currentCandidate["CourseID"]);
                    if (ContainsCourse(submittedCourses, courseId))
                    {
                        MessageBox.Show(
                            "This course is already in the submitted plan.",
                            "Duplicate course",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                        LoadAvailableCourses();
                        return;
                    }
                }

                selectedRecommendationIds.Add(offeringId);
                selectedRecommendationCredits[offeringId] =
                    Convert.ToDecimal(currentCandidate["Credits"]);
                LoadAvailableCourses();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to select this recommendation: " + ex.Message,
                    "Recommendation error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void UpdateSelectionSummary()
        {
            decimal totalCredits = 0;
            foreach (decimal credits in selectedRecommendationCredits.Values)
            {
                totalCredits += credits;
            }

            lblSelectedCount.Text = string.Format(
                "Selected courses: {0}",
                selectedRecommendationIds.Count);
            lblRecommendedCredits.Text = string.Format(
                "Recommended credits: {0:0.##}",
                totalCredits);
            btnReviewRevisedPlan.Enabled =
                canModifyPlan &&
                selectedRecommendationIds.Count > 0 &&
                selectedPlanCanBeConfirmed;
        }

        private void btnReviewRevisedPlan_Click(
            object sender,
            EventArgs e)
        {
            if (selectedRecommendationIds.Count == 0)
            {
                return;
            }

            try
            {
                if (coursePlanService == null ||
                    !coursePlanService.CanModifyPlan(coursePlanId))
                {
                    canModifyPlan = false;
                    LoadAvailableCourses();
                    MessageBox.Show(
                        "This plan is no longer available for modification.",
                        "Plan is read-only",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return;
                }

                if (submittedCourses == null)
                {
                    MessageBox.Show(
                        "The submitted courses are not available for modification.",
                        "Unable to review plan",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return;
                }

                EnsureModificationColumns(submittedCourses);
                EligibilityService eligibilityService =
                    new EligibilityService();
                DataTable currentResults =
                    eligibilityService.GetRecommendationResults(
                        coursePlanId,
                        selectedRecommendationIds,
                        adviserId,
                        semesterId);

                if (!CanConfirmPlan(currentResults))
                {
                    string message = GetPlanGuidance(currentResults);
                    LoadAvailableCourses();
                    MessageBox.Show(
                        message,
                        "Revised plan is not eligible",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                foreach (int offeringId in selectedRecommendationIds)
                {
                    DataRow candidate = FindCandidate(
                        currentResults,
                        offeringId);
                    if (candidate == null ||
                        Convert.ToString(candidate["Validation"]) != "Passed")
                    {
                        MessageBox.Show(
                            candidate == null
                                ? "A selected recommendation is no longer available."
                                : Convert.ToString(candidate["Eligibility"]),
                            "Recommendation unavailable",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                        LoadAvailableCourses();
                        return;
                    }
                }

                DataTable revisedCourses = submittedCourses.Copy();
                revisedCourses.Columns["Decision"].ReadOnly = false;
                foreach (DataRow originalCourse in revisedCourses.Rows)
                {
                    originalCourse["Decision"] = "Keep in plan";
                }

                foreach (int offeringId in selectedRecommendationIds)
                {
                    DataRow candidate = FindCandidate(
                        currentResults,
                        offeringId);
                    int courseId = Convert.ToInt32(candidate["CourseID"]);
                    if (ContainsCourse(revisedCourses, courseId))
                    {
                        MessageBox.Show(
                            "A selected course is already in the submitted plan.",
                            "Duplicate course",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                        return;
                    }

                    DataRow recommendation = revisedCourses.NewRow();
                    recommendation["CourseOfferingID"] =
                        candidate["CourseOfferingID"];
                    recommendation["CourseID"] = candidate["CourseID"];
                    recommendation["CourseName"] = candidate["CourseName"];
                    recommendation["Credits"] = candidate["Credits"];
                    recommendation["Validation"] = "Passed";
                    recommendation["Decision"] = "Add recommendation";
                    revisedCourses.Rows.Add(recommendation);
                }

                using (ModifySubmittedPlanForm form =
                    new ModifySubmittedPlanForm(
                        coursePlanId,
                        lblStudentDetails.Text,
                        adviserRemarks,
                        revisedCourses,
                        coursePlanService,
                        studentId))
                {
                    this.Hide();
                    DialogResult result = form.ShowDialog(this);
                    // Sign-out from the approval screen returns a navigation target instead of OK.
                    approvalCompleted = form.ApprovalCompleted;

                    if (form.NavigationTarget !=
                        AdviserNavigationTarget.None)
                    {
                        RequestNavigation(form.NavigationTarget);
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
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to prepare the revised plan: " + ex.Message,
                    "Recommendation error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private static DataRow FindCandidate(DataTable candidates, int offeringId)
        {
            foreach (DataRow candidate in candidates.Rows)
            {
                if (Convert.ToInt32(candidate["CourseOfferingID"]) == offeringId)
                {
                    return candidate;
                }
            }

            return null;
        }

        private static bool CanConfirmPlan(DataTable candidates)
        {
            return candidates.Rows.Count > 0 &&
                Convert.ToBoolean(
                    candidates.Rows[0]["PlanCanBeConfirmed"]);
        }

        private static string GetPlanGuidance(DataTable candidates)
        {
            if (candidates.Rows.Count == 0)
            {
                return "The selected course offerings could not be validated.";
            }

            string guidance =
                Convert.ToString(
                    candidates.Rows[0]["CorequisiteGuidance"]);
            if (!string.IsNullOrEmpty(guidance))
            {
                return guidance;
            }

            string validation =
                Convert.ToString(candidates.Rows[0]["PlanValidation"]);
            return string.IsNullOrEmpty(validation)
                ? "The proposed plan is not eligible."
                : validation;
        }

        private static void EnsureModificationColumns(DataTable courses)
        {
            string[] requiredColumns =
            {
                "CourseOfferingID",
                "CourseID",
                "CourseName",
                "Credits",
                "Validation",
                "Decision"
            };

            foreach (string column in requiredColumns)
            {
                if (!courses.Columns.Contains(column))
                {
                    throw new InvalidOperationException(
                        "The submitted course data is missing the " +
                        column + " column.");
                }
            }
        }

        private static bool ContainsCourse(DataTable courses, int courseId)
        {
            foreach (DataRow course in courses.Rows)
            {
                if (Convert.ToInt32(course["CourseID"]) == courseId)
                {
                    return true;
                }
            }

            return false;
        }

        private void btnBackToReview_Click(
            object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnBackToReview_Click_1(object sender, EventArgs e)
        {
            this.Close();

        }

        private void btnNavDashboard_Click(object sender, EventArgs e)
        {
            RequestNavigation(AdviserNavigationTarget.Dashboard);
        }

        private void btnAdviseeReview_Click(object sender, EventArgs e)
        {
            RequestNavigation(AdviserNavigationTarget.AssignedAdvisees);
        }

        private void btnSignOut_Click(object sender, EventArgs e)
        {
            RequestNavigation(AdviserNavigationTarget.SignOut);
        }

        private void RequestNavigation(AdviserNavigationTarget target)
        {
            closeCancelled = false;
            NavigationTarget = target;
            this.Close();

            if (closeCancelled)
            {
                this.Show();
            }
        }

        private void RecommendCoursesForm_FormClosing(
            object sender,
            FormClosingEventArgs e)
        {
            if (approvalCompleted || selectedRecommendationIds.Count == 0)
            {
                return;
            }

            DialogResult answer = MessageBox.Show(
                "Leave course recommendations? Your selected courses have " +
                "not been approved and will be discarded.",
                "Discard recommendations",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (answer != DialogResult.Yes)
            {
                e.Cancel = true;
                closeCancelled = true;
                NavigationTarget = AdviserNavigationTarget.None;
                this.DialogResult =
                    System.Windows.Forms.DialogResult.None;
            }
        }

        private void FitCourses()
        {
            var grid = dgvRecommendedCourses;
            int top = pnlRecommendationInfo.Bottom + 18;
            int height = Math.Max(110, pnlContent.Height - top - btnBackToReview.Height - 54);
            grid.SetBounds(pnlRecommendationInfo.Left, top, pnlRecommendationInfo.Width, height);
            btnBackToReview.Top = btnReviewRevisedPlan.Top = grid.Bottom + 18;
            btnReviewRevisedPlan.Left = grid.Right - btnReviewRevisedPlan.Width;
            lblSelectedCount.Top = lblRecommendedCredits.Top =
                btnBackToReview.Top + (btnBackToReview.Height - lblSelectedCount.Height) / 2;
            lblSelectedCount.Left = btnBackToReview.Right + 22;
            lblRecommendedCredits.Left = lblSelectedCount.Right + 22;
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
            var grid = dgvRecommendedCourses;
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
            colEligibility.FillWeight = 36;
            colEligibility.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            colCourse.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            colAction.FillWeight = 19;
            colAction.MinimumWidth = 130;
            grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders;
            grid.RowTemplate.MinimumHeight = 52;
            colAction.DefaultCellStyle.Padding = new Padding(8, 5, 8, 5);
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
            var grid = dgvRecommendedCourses;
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
                TextRenderer.DrawText(e.Graphics, dgvRecommendedCourses.Columns[e.ColumnIndex].HeaderText,
                    dgvRecommendedCourses.ColumnHeadersDefaultCellStyle.Font, label, Color.FromArgb(77, 100, 128),
                    TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
                e.Handled = true;
                return;
            }
            if (e.ColumnIndex != colAction.Index) return;
            var row = dgvRecommendedCourses.Rows[e.RowIndex];
            Color background = !row.DefaultCellStyle.BackColor.IsEmpty
                ? row.DefaultCellStyle.BackColor
                : row.Selected ? dgvRecommendedCourses.DefaultCellStyle.SelectionBackColor
                : e.RowIndex % 2 == 0 ? Color.White : Color.FromArgb(248, 250, 252);
            using (var fill = new SolidBrush(background))
                e.Graphics.FillRectangle(fill, e.CellBounds);
            string actionText = Convert.ToString(e.FormattedValue);
            if (actionText == "-" || string.IsNullOrWhiteSpace(actionText))
            {
                TextRenderer.DrawText(e.Graphics, "—", e.CellStyle.Font, e.CellBounds,
                    Color.SlateGray, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                e.Handled = true;
                return;
            }
            var box = new Rectangle(e.CellBounds.Left + 8, e.CellBounds.Top + (e.CellBounds.Height - 40) / 2,
                e.CellBounds.Width - 16, 40);
            var state = e.Graphics.Save();
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using (var path = TableOutline(box, 6))
            using (var pen = new Pen(Color.FromArgb(211, 225, 242)))
            {
                e.Graphics.FillPath(Brushes.White, path);
                e.Graphics.DrawPath(pen, path);
            }
            e.Graphics.Restore(state);
            TextRenderer.DrawText(e.Graphics, actionText, colCourse.DefaultCellStyle.Font,
                box, actionText == "Unavailable" ? Color.FromArgb(80, 99, 121) : Color.FromArgb(22, 41, 67), TextFormatFlags.HorizontalCenter |
                TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
            if (dgvRecommendedCourses.Focused && dgvRecommendedCourses.CurrentCellAddress == new Point(e.ColumnIndex, e.RowIndex))
                ControlPaint.DrawFocusRectangle(e.Graphics, Rectangle.Inflate(box, -4, -4));
            e.Handled = true;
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


        private void btnReviewRevisedPlan_EnabledChanged(object sender, EventArgs e)
        {
            btnReviewRevisedPlan.BackColor = btnReviewRevisedPlan.Enabled
                    ? Color.FromArgb(0, 101, 99) : Color.FromArgb(225, 233, 240);
        }

    }
}
