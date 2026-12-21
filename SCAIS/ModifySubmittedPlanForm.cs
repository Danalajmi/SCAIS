using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace SCAIS
{
    public partial class ModifySubmittedPlanForm : Form
    {
        private int coursePlanId;
        private int studentId;
        private int adviserId;
        private int semesterId;
        private CoursePlanService coursePlanService;
        private bool canModifyPlan;
        private bool proposedPlanEligible;
        private readonly Dictionary<int, string> initialDecisions =
            new Dictionary<int, string>();
        private string initialAdviserRemarks = string.Empty;
        /// <summary>Indicates whether the revised plan was committed before navigation.</summary>
        internal bool ApprovalCompleted { get; private set; }

        public AdviserNavigationTarget NavigationTarget { get; private set; }

        public ModifySubmittedPlanForm()
        {
            AuthenticatedUserContext.RequireRole(UserRole.Adviser);
            InitializeComponent();
            AdviserDashboardForm.AdviserFormStyling.Apply(this);

            btnApproveRevisedPlan.Enabled = false;
            StyleCourses();
            Shown += delegate { dgvModifiedCourses.ClearSelection(); };
            StyleNavigation(btnNavDashboard, false);
            StyleNavigation(btnAdviseeReview, true);
            btnNavDashboard.BackColor = pnlSidebar.BackColor;
            btnNavDashboard.ForeColor = Color.FromArgb(217, 226, 235);
            btnAdviseeReview.BackColor = Color.FromArgb(34, 61, 86);
            btnAdviseeReview.ForeColor = Color.White;
            btnAdviseeReview.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            btnApproveRevisedPlan.Font = btnCancel.Font = btnAdviseeReview.Font;
            btnApproveRevisedPlan.ForeColor = Color.White;
            btnApproveRevisedPlan.FlatAppearance.BorderSize = 0;
            btnApproveRevisedPlan.BackColor = Color.FromArgb(225, 233, 240);
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.BackColor = Color.White;
            btnCancel.ForeColor = label1.ForeColor = lblTitle.ForeColor;
            btnCancel.FlatAppearance.BorderColor = Color.FromArgb(213, 225, 239);
            txtAdviserRemarks.BackColor = Color.FromArgb(245, 249, 252);
            txtAdviserRemarks.ForeColor = lblTitle.ForeColor;
            txtAdviserRemarks.ScrollBars = ScrollBars.Vertical;
            foreach (Control card in new Control[] { pnlAdviserFeedback, btnSignOut,
                btnApproveRevisedPlan, btnCancel }) RoundCard(card);
            FormClosing += ModifySubmittedPlanForm_FormClosing;
            dgvModifiedCourses.CurrentCellDirtyStateChanged +=
                dgvModifiedCourses_CurrentCellDirtyStateChanged;
            dgvModifiedCourses.CellValueChanged +=
                dgvModifiedCourses_CellValueChanged;
        }

        public ModifySubmittedPlanForm(
            int coursePlanId,
            string studentDetails,
            string remarks,
            DataTable courses)
            : this(
                coursePlanId,
                studentDetails,
                remarks,
                courses,
                (CoursePlanService)null)
        {
        }

        public ModifySubmittedPlanForm(
            int coursePlanId,
            string studentDetails,
            string remarks,
            DataTable courses,
            int adviserId)
            : this(
                coursePlanId,
                studentDetails,
                remarks,
                courses,
                (CoursePlanService)null)
        {
            AuthenticatedUserContext.RequireAdviser(adviserId);
            this.adviserId = adviserId;
            semesterId = CoursePlanService.DevelopmentSemesterId;
        }

        public ModifySubmittedPlanForm(
            int coursePlanId,
            string studentDetails,
            string remarks,
            DataTable courses,
            CoursePlanService coursePlanService,
            int studentId = 0) : this()
        {
            this.coursePlanId = coursePlanId;
            this.studentId = studentId;
            this.coursePlanService = coursePlanService;
            if (coursePlanService != null)
            {
                adviserId = coursePlanService.CurrentAdviserId;
                semesterId = coursePlanService.CurrentSemesterId;
            }
            if (coursePlanService != null &&
                !AuthenticatedUserContext.IsDesignTime)
                AuthenticatedUserContext.RequireAdviser(adviserId);

            lblStudentDetails.Text = studentDetails;
            txtAdviserRemarks.Text = remarks;
            initialAdviserRemarks = remarks ?? string.Empty;

            // Copy the original courses for temporary editing
            DataTable dt = courses.Copy();

            dt.Columns["Decision"].ReadOnly = false;

            foreach (DataRow row in dt.Rows)
            {
                if (Convert.ToString(row["Decision"]) != "Add recommendation")
                {
                    row["Decision"] = "Keep in plan";
                }

                initialDecisions[
                    Convert.ToInt32(row["CourseOfferingID"])] =
                    Convert.ToString(row["Decision"]);
            }

            // Bind the DataGridView columns
            dgvModifiedCourses.AutoGenerateColumns = false;

            colCourse.DataPropertyName = "CourseName";
            colCredits.DataPropertyName = "Credits";
            colValidation.DataPropertyName = "Validation";
            colDecision.DataPropertyName = "Decision";

            colDecision.ValueType = typeof(string);
            dgvModifiedCourses.DataSource = dt;
            ConfigureDecisionChoices();
        }

        private void ModifySubmittedPlanForm_Load(object sender, EventArgs e)
        {
            try
            {
                ConfigureDecisionChoices();
                canModifyPlan = coursePlanService != null &&
                    coursePlanService.CanModifyPlan(coursePlanId);
                txtAdviserRemarks.ReadOnly = !canModifyPlan;
                dgvModifiedCourses.ReadOnly = !canModifyPlan;
                RevalidateProposedCourseList();
            }
            catch (Exception ex)
            {
                canModifyPlan = false;
                proposedPlanEligible = false;
                btnApproveRevisedPlan.Enabled = false;
                txtAdviserRemarks.ReadOnly = true;
                dgvModifiedCourses.ReadOnly = true;
                MessageBox.Show(
                    "Unable to verify plan approval permissions: " + ex.Message,
                    "Plan approval",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void ConfigureDecisionChoices()
        {
            foreach (DataGridViewRow gridRow in dgvModifiedCourses.Rows)
            {
                DataRowView course =
                    gridRow.DataBoundItem as DataRowView;
                if (course == null)
                {
                    continue;
                }

                int offeringId =
                    Convert.ToInt32(course["CourseOfferingID"]);
                string initialDecision;
                if (!initialDecisions.TryGetValue(
                        offeringId,
                        out initialDecision))
                {
                    continue;
                }

                DataGridViewComboBoxCell decisionCell =
                    gridRow.Cells[colDecision.Index]
                        as DataGridViewComboBoxCell;
                if (decisionCell == null)
                {
                    continue;
                }

                // Autosizing can format a bound cell after each item change.
                // Keep the active decision and the removal option valid throughout.
                string unusedChoice = initialDecision == "Add recommendation"
                    ? "Keep in plan" : "Add recommendation";
                if (decisionCell.Items.Contains(unusedChoice))
                    decisionCell.Items.Remove(unusedChoice);
            }
        }

        private void dgvModifiedCourses_CurrentCellDirtyStateChanged(
            object sender,
            EventArgs e)
        {
            if (dgvModifiedCourses.IsCurrentCellDirty &&
                dgvModifiedCourses.CurrentCell is DataGridViewComboBoxCell)
            {
                dgvModifiedCourses.CommitEdit(
                    DataGridViewDataErrorContexts.Commit);
            }
        }

        private void dgvModifiedCourses_CellValueChanged(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 &&
                e.ColumnIndex == colDecision.Index)
            {
                RevalidateProposedCourseList();
            }
        }

        private bool RevalidateProposedCourseList()
        {
            proposedPlanEligible = false;
            DataTable currentCourses =
                dgvModifiedCourses.DataSource as DataTable;
            if (!canModifyPlan || currentCourses == null)
            {
                UpdateApprovalAvailability();
                return false;
            }

            try
            {
                List<int> proposedOfferingIds = new List<int>();
                bool decisionsAreValid = true;

                foreach (DataRow course in currentCourses.Rows)
                {
                    int offeringId =
                        Convert.ToInt32(course["CourseOfferingID"]);
                    string decision =
                        Convert.ToString(course["Decision"]);
                    string initialDecision;
                    bool isRecommendation =
                        initialDecisions.TryGetValue(
                            offeringId,
                            out initialDecision) &&
                        initialDecision == "Add recommendation";

                    if (decision == "Remove from plan")
                    {
                        course["Validation"] =
                            "Removed from proposed plan";
                        continue;
                    }

                    if ((isRecommendation &&
                            decision == "Add recommendation") ||
                        (!isRecommendation &&
                            initialDecisions.ContainsKey(offeringId) &&
                            decision == "Keep in plan"))
                    {
                        proposedOfferingIds.Add(offeringId);
                        continue;
                    }

                    course["Validation"] = "Invalid decision";
                    decisionsAreValid = false;
                }

                if (proposedOfferingIds.Count == 0)
                {
                    UpdateApprovalAvailability();
                    return false;
                }

                EligibilityService eligibilityService =
                    new EligibilityService();
                DataTable validations =
                    eligibilityService.GetPlanValidationResults(
                        coursePlanId,
                        proposedOfferingIds,
                        coursePlanService.CurrentAdviserId,
                        coursePlanService.CurrentSemesterId);
                Dictionary<int, string> validationByOffering =
                    new Dictionary<int, string>();

                foreach (DataRow validation in validations.Rows)
                {
                    validationByOffering.Add(
                        Convert.ToInt32(validation["CourseOfferingID"]),
                        Convert.ToString(validation["Validation"]));
                }

                bool allOfferingsValidated =
                    validations.Rows.Count == proposedOfferingIds.Count;
                foreach (DataRow course in currentCourses.Rows)
                {
                    if (Convert.ToString(course["Decision"]) ==
                        "Remove from plan")
                    {
                        continue;
                    }
                    if (Convert.ToString(course["Validation"]) ==
                        "Invalid decision")
                    {
                        allOfferingsValidated = false;
                        continue;
                    }

                    int offeringId =
                        Convert.ToInt32(course["CourseOfferingID"]);
                    string validation;
                    if (!validationByOffering.TryGetValue(
                            offeringId,
                            out validation))
                    {
                        course["Validation"] = "Offering unavailable";
                        allOfferingsValidated = false;
                        continue;
                    }

                    course["Validation"] = validation;
                    if (validation != "Passed")
                    {
                        allOfferingsValidated = false;
                    }
                }

                proposedPlanEligible =
                    decisionsAreValid && allOfferingsValidated;
                UpdateApprovalAvailability();
                return proposedPlanEligible;
            }
            catch (Exception ex)
            {
                proposedPlanEligible = false;
                UpdateApprovalAvailability();
                MessageBox.Show(
                    "Unable to validate the revised course list: " +
                    ex.Message,
                    "Plan validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return false;
            }
        }

        private void UpdateApprovalAvailability()
        {
            btnApproveRevisedPlan.Enabled =
                canModifyPlan && proposedPlanEligible;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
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

        private void btnSignOut_Click(object sender, EventArgs e)
        {
            NavigationTarget = AdviserNavigationTarget.SignOut;
            this.Close();
        }

        private void ModifySubmittedPlanForm_FormClosing(
            object sender,
            FormClosingEventArgs e)
        {
            if (ApprovalCompleted || !HasUnsavedChanges())
            {
                return;
            }

            DialogResult answer = MessageBox.Show(
                "Leave this revised plan? Your recommendations and changes " +
                "have not been approved and will be discarded.",
                "Discard revised plan",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (answer != DialogResult.Yes)
            {
                e.Cancel = true;
                NavigationTarget = AdviserNavigationTarget.None;
                this.DialogResult =
                    System.Windows.Forms.DialogResult.None;
            }
        }

        private bool HasUnsavedChanges()
        {
            dgvModifiedCourses.EndEdit();

            DataTable currentCourses =
                dgvModifiedCourses.DataSource as DataTable;
            if (currentCourses == null)
            {
                return false;
            }

            if (!string.Equals(
                txtAdviserRemarks.Text,
                initialAdviserRemarks,
                StringComparison.Ordinal))
            {
                return true;
            }

            if (currentCourses.Rows.Count != initialDecisions.Count)
            {
                return true;
            }

            foreach (DataRow row in currentCourses.Rows)
            {
                int offeringId =
                    Convert.ToInt32(row["CourseOfferingID"]);
                string decision = Convert.ToString(row["Decision"]);
                string initialDecision;

                if (!initialDecisions.TryGetValue(
                        offeringId,
                        out initialDecision) ||
                    !string.Equals(
                        decision,
                        initialDecision,
                        StringComparison.Ordinal))
                {
                    return true;
                }
            }

            return false;
        }

        private void btnApproveRevisedPlan_Click(object sender, EventArgs e)
        {
            if (coursePlanService == null)
            {
                MessageBox.Show(
                    "The adviser course-plan service is unavailable.",
                    "Plan approval",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            DataTable revisedCourses =
                dgvModifiedCourses.DataSource as DataTable;
            if (revisedCourses == null)
            {
                MessageBox.Show(
                    "The revised course list is unavailable.",
                    "Plan approval",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            dgvModifiedCourses.EndEdit();
            if (!RevalidateProposedCourseList())
            {
                return;
            }

            List<KeyValuePair<int, string>> decisions =
                new List<KeyValuePair<int, string>>();

            foreach (DataRow row in revisedCourses.Rows)
            {
                decisions.Add(new KeyValuePair<int, string>(
                    Convert.ToInt32(row["CourseOfferingID"]),
                    Convert.ToString(row["Decision"])));
            }

            CoursePlan plan = new CoursePlan
            {
                PlanId = coursePlanId,
                AdviserRemarks = txtAdviserRemarks.Text
            };

            try
            {
                string error;
                if (!coursePlanService.ApproveRevisedPlan(
                    plan,
                    decisions,
                    out error))
                {
                    MessageBox.Show(
                        error,
                        "Revised plan approval",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                        canModifyPlan =
                            coursePlanService.CanModifyPlan(coursePlanId);
                        txtAdviserRemarks.ReadOnly = !canModifyPlan;
                        dgvModifiedCourses.ReadOnly = !canModifyPlan;
                        RevalidateProposedCourseList();
                    return;
                }

                ApprovalCompleted = true;
                using (CoursePlanApprovedForm approvedForm =
                    studentId > 0
                        ? new CoursePlanApprovedForm(
                            studentId,
                            coursePlanService.CurrentAdviserId,
                            coursePlanService.CurrentSemesterId)
                        : new CoursePlanApprovedForm())
                {
                    Hide();
                    try { approvedForm.ShowDialog(this); }
                    catch { Show(); throw; }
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
                canModifyPlan = false;
                proposedPlanEligible = false;
                UpdateApprovalAvailability();
                txtAdviserRemarks.ReadOnly = true;
                dgvModifiedCourses.ReadOnly = true;
                MessageBox.Show(
                    "Unable to approve the revised plan: " + ex.Message,
                    "Revised plan approval",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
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
            var grid = dgvModifiedCourses;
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
            colDecision.MinimumWidth = 180;
            colDecision.FlatStyle = FlatStyle.Flat;
            colDecision.DisplayStyle = DataGridViewComboBoxDisplayStyle.DropDownButton;
            colDecision.DropDownWidth = 220;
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
            var grid = dgvModifiedCourses;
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
                TextRenderer.DrawText(e.Graphics, dgvModifiedCourses.Columns[e.ColumnIndex].HeaderText,
                    dgvModifiedCourses.ColumnHeadersDefaultCellStyle.Font, label, Color.FromArgb(77, 100, 128),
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


        private void btnApproveRevisedPlan_EnabledChanged(object sender, EventArgs e)
        {
            btnApproveRevisedPlan.BackColor = btnApproveRevisedPlan.Enabled
                    ? Color.FromArgb(0, 101, 99) : Color.FromArgb(225, 233, 240);
        }

    }
}
