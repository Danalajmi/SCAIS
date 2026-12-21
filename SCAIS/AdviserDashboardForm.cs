using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace SCAIS
{
    public enum AdviserNavigationTarget
    {
        None,
        Dashboard,
        AssignedAdvisees,
        SignOut
    }

    public partial class AdviserDashboardForm : Form
    {
        private readonly int adviserId;
        private readonly string adviserFullName;
        private readonly CoursePlanService coursePlanService;
        private readonly AdvisingService advisingService;
        private readonly AdviserDashboard adviserDashboardObserver;
        private DataTable adviseeData;

        private void RefreshDashboard()
        {
            RefreshDashboard(false);
        }

        private void RefreshDashboardAfterApproval()
        {
            RefreshDashboard(true);
        }

        private void RefreshDashboard(bool approvalWasCommitted)
        {
            try
            {
                List<Student> advisees =
                    advisingService.ViewAssignedAdvisees(
                        new Adviser { AdviserId = adviserId });
                DataTable refreshedAdviseeData =
                    CreateAdviseeDataTable(advisees);

                int approvedCount = 0;
                int notSubmittedCount = 0;
                foreach (Student advisee in advisees)
                {
                    if (advisee.m_CoursePlan != null &&
                        advisee.m_CoursePlan.Status == PlanStatus.Approved)
                    {
                        approvedCount++;
                    }
                    if (AdvisingService.IsNotSubmitted(advisee))
                    {
                        notSubmittedCount++;
                    }
                }

                lblAssignedAdviseesCount.Text = advisees.Count.ToString();
                lblApprovedPlansCount.Text = approvedCount.ToString();
                lblNotSubmittedCount.Text = notSubmittedCount.ToString();
                adviseeData = refreshedAdviseeData;
                ApplyAdviseeFilters();
                RefreshActivity();
            }
            catch (Exception ex)
            {
                string message = approvalWasCommitted
                    ? "The approval was committed successfully, but the " +
                      "dashboard could not be refreshed. The displayed " +
                      "data may be stale. Details: " + ex.Message
                    : "Unable to refresh the adviser dashboard. Details: " +
                      ex.Message;

                MessageBox.Show(
                    message,
                    "Dashboard refresh",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private static DataTable CreateAdviseeDataTable(
            IList<Student> advisees)
        {
            DataTable table = new DataTable();
            table.Columns.Add("CoursePlanID", typeof(int));
            table.Columns.Add("StudentName", typeof(string));
            table.Columns.Add("StudentIDSearch", typeof(string));
            table.Columns.Add("PlanStatus", typeof(string));
            table.Columns.Add("ActionText", typeof(string));

            foreach (Student advisee in advisees)
            {
                DataRow row = table.NewRow();
                row["CoursePlanID"] = advisee.m_CoursePlan == null
                    ? (object)DBNull.Value
                    : advisee.m_CoursePlan.PlanId;
                row["StudentName"] = advisee.FullName;
                row["StudentIDSearch"] = advisee.StudentId.ToString();
                row["PlanStatus"] = GetPlanStatusLabel(advisee);
                row["ActionText"] = GetActionLabel(advisee);
                table.Rows.Add(row);
            }

            return table;
        }

        private static string GetPlanStatusLabel(Student advisee)
        {
            if (AdvisingService.IsNotSubmitted(advisee))
            {
                return "Not submitted";
            }
            if (advisee.m_CoursePlan.Status == PlanStatus.Submitted)
            {
                return "Awaiting review";
            }
            if (advisee.m_CoursePlan.Status == PlanStatus.Approved)
            {
                return "Approved";
            }

            return advisee.m_CoursePlan.Status.ToString();
        }

        private static string GetActionLabel(Student advisee)
        {
            if (advisee.m_CoursePlan == null)
            {
                return "-";
            }
            if (advisee.m_CoursePlan.Status == PlanStatus.Submitted)
            {
                return "Review plan";
            }
            if (advisee.m_CoursePlan.Status == PlanStatus.Approved)
            {
                return "View plan";
            }

            return "-";
        }

        public AdviserDashboardForm()
            : this(0, string.Empty, CoursePlanService.DevelopmentSemesterId)
        {
        }

        public AdviserDashboardForm(int adviserId, string adviserFullName)
            : this(
                adviserId,
                adviserFullName,
                CoursePlanService.DevelopmentSemesterId)
        {
        }

        public AdviserDashboardForm(
            int adviserId,
            string adviserFullName,
            int semesterId)
        {
            AuthenticatedUserContext.RequireAdviser(adviserId);
            InitializeComponent();
            AdviserFormStyling.Apply(this);
            StylePendingPlans();
            StyleNavigation(btnNavDashboard, true);
            StyleNavigation(btnAdviseeReview, false);
            this.adviserId = adviserId;
            this.semesterId = semesterId;
            foreach (Control card in new Control[] { pnlRecentActivity, pnlPanelsToReview,
                pnlAssignedAdvisees, pnlApprovedPlans, pnlNotSubmitted, btnViewAdvisees, btnSignOut })
                RoundCard(card);
            this.adviserFullName = adviserFullName ?? string.Empty;
            lblSubtitle.Text = string.IsNullOrWhiteSpace(adviserFullName)
                ? "Adviser"
                : adviserFullName;

            if (adviserId > 0 && semesterId > 0)
            {
                coursePlanService =
                    new CoursePlanService(adviserId, semesterId);
                advisingService = new AdvisingService(semesterId);
                adviserDashboardObserver = new AdviserDashboard();
                adviserDashboardObserver.m_CoursePlanService =
                    coursePlanService;
                adviserDashboardObserver.RefreshDashboardAction =
                    RefreshDashboardAfterApproval;
                coursePlanService.Attach(adviserDashboardObserver);
            }

            dgvPendingPlans.AutoGenerateColumns = false;
            colStudent.DataPropertyName = "StudentName";
            colStatus.DataPropertyName = "PlanStatus";
            colAction.DataPropertyName = "ActionText";
            colCoursePlanID.DataPropertyName = "CoursePlanID";
            cmbPlanStatusFilter.SelectedIndex = 0;
            Disposed += AdviserDashboardForm_Disposed;
            txtSearchAdvisees.TextChanged +=
                txtSearchAdvisees_TextChanged;
            cmbPlanStatusFilter.SelectedIndexChanged +=
                cmbPlanStatusFilter_SelectedIndexChanged;
        }

        private void AdviserDashboardForm_Disposed(
            object sender,
            EventArgs e)
        {
            if (coursePlanService != null &&
                adviserDashboardObserver != null)
            {
                coursePlanService.Detach(adviserDashboardObserver);
            }
        }

        internal static class AdviserFormStyling
        {
                private static readonly Color ContentBackground =
                    Color.FromArgb(241, 245, 248);
                private static readonly Color HeaderBackground =
                    Color.FromArgb(234, 241, 246);
                private static readonly Color HeaderForeground =
                    Color.FromArgb(82, 105, 136);
                private static readonly Color RowForeground =
                    Color.FromArgb(22, 39, 62);
                private static readonly Color SelectionBackground =
                    Color.FromArgb(225, 237, 252);
                private static readonly Color SelectionForeground =
                    Color.FromArgb(24, 76, 147);
                private static readonly Color AlternatingBackground =
                    Color.FromArgb(248, 250, 252);
                private static readonly Color Gridline =
                    Color.FromArgb(234, 241, 246);
                private static readonly Color ButtonBackground =
                    Color.FromArgb(225, 237, 251);
                private static readonly Color ButtonForeground =
                    Color.FromArgb(36, 77, 129);
                private static readonly Font GridFont =
                    new Font("Segoe UI", 9.5F, FontStyle.Regular);
                private static readonly Font HeaderFont =
                    new Font("Segoe UI", 9.5F, FontStyle.Bold);

                internal static void Apply(Form form)
                {
                    form.BackColor = ContentBackground;
                    form.Font = GridFont;
                    Apply(form.Controls);
                }

                private static void Apply(Control.ControlCollection controls)
                {
                    foreach (Control control in controls)
                    {
                        if (control.Name == "pnlContent")
                        {
                            control.BackColor = ContentBackground;
                        }

                        DataGridView grid = control as DataGridView;
                        if (grid != null)
                        {
                            ApplyGrid(grid);
                        }

                        Apply(control.Controls);
                    }
                }

                private static void ApplyGrid(DataGridView grid)
                {
                    grid.BackgroundColor = Color.White;
                    grid.BorderStyle = BorderStyle.None;
                    grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
                    grid.ColumnHeadersBorderStyle =
                        DataGridViewHeaderBorderStyle.None;
                    grid.ColumnHeadersHeight = 42;
                    grid.ColumnHeadersHeightSizeMode =
                        DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
                    grid.EnableHeadersVisualStyles = false;
                    grid.GridColor = Gridline;
                    grid.RowHeadersVisible = false;
                    grid.RowTemplate.Height = 55;
                    grid.DefaultCellStyle.Font = GridFont;
                    grid.DefaultCellStyle.ForeColor = RowForeground;
                    grid.DefaultCellStyle.SelectionBackColor = SelectionBackground;
                    grid.DefaultCellStyle.SelectionForeColor = SelectionForeground;
                    grid.DefaultCellStyle.Padding = new Padding(6, 4, 6, 4);
                    grid.AlternatingRowsDefaultCellStyle.BackColor =
                        AlternatingBackground;
                    grid.ColumnHeadersDefaultCellStyle.BackColor = HeaderBackground;
                    grid.ColumnHeadersDefaultCellStyle.ForeColor = HeaderForeground;
                    grid.ColumnHeadersDefaultCellStyle.Font = HeaderFont;
                    grid.ColumnHeadersDefaultCellStyle.Alignment =
                        DataGridViewContentAlignment.MiddleLeft;

                    foreach (DataGridViewColumn column in grid.Columns)
                    {
                        DataGridViewButtonColumn button =
                            column as DataGridViewButtonColumn;
                        if (button == null)
                        {
                            continue;
                        }

                        button.FlatStyle = FlatStyle.Flat;
                        button.DefaultCellStyle.BackColor = ButtonBackground;
                        button.DefaultCellStyle.ForeColor = ButtonForeground;
                        button.DefaultCellStyle.SelectionBackColor = ButtonBackground;
                        button.DefaultCellStyle.SelectionForeColor = ButtonForeground;
                    }
                }
            }

        private void pnlSidebar_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lblRole_Click(object sender, EventArgs e)
        {

        }

        private void AdviserDashboardForm_Load(object sender, EventArgs e)
        {
            if (coursePlanService == null || adviserId <= 0)
            {
                MessageBox.Show(
                    "No authenticated adviser context is available.",
                    "Adviser dashboard",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                Close();
                return;
            }

            RefreshDashboard();
        }

        private void lblAssignedAdviseesCount_Click(object sender, EventArgs e)
        {

        }

        private void dgvPendingPlans_CellContentClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != colAction.Index)
                return;

            DataRowView advisee =
                dgvPendingPlans.Rows[e.RowIndex].DataBoundItem
                    as DataRowView;
            if (advisee == null)
            {
                return;
            }

            string action = Convert.ToString(advisee["ActionText"]);
            if ((action != "Review plan" && action != "View plan") ||
                advisee["CoursePlanID"] == DBNull.Value)
            {
                return;
            }

            int planId = Convert.ToInt32(advisee["CoursePlanID"]);

            OpenPlan(planId);
        }

        private void OpenPlan(int planId)
        {
            RunAdviserScreens(planId, AdviserAdviseeAction.None);
        }

        // Each modal page returns its next destination before the next page is created.
        private void RunAdviserScreens(int plan, AdviserAdviseeAction action)
        {
            int student = 0, draftPlan = 0;
            string draft = null;
            bool record = false, signOut = false;
            Hide();
            try
            {
                while (true)
                {
                    AdviserNavigationTarget target;
                    if (plan > 0)
                    {
                        using (var page = new ReviewCoursePlanForm(plan, coursePlanService))
                        {
                            if (draftPlan == plan && draft != null)
                                page.Shown += RestorePlanDraft;
                            pendingRemarks = draft;
                            page.ShowDialog(this);
                            pendingRemarks = null;
                            target = page.NavigationTarget;
                            draftPlan = plan;
                            draft = page.DraftRemarks;
                            plan = 0;
                            if (page.RequestedRecordId > 0)
                            {
                                student = page.RequestedRecordId;
                                record = true;
                                continue;
                            }
                            if (target == AdviserNavigationTarget.None && student > 0) continue;
                        }
                    }
                    else if (student > 0)
                    {
                        using (var page = new AdviseeProfileForm(student, adviserId, semesterId, coursePlanService, record))
                        {
                            record = false;
                            page.ShowDialog(this);
                            target = page.NavigationTarget;
                            plan = page.RequestedPlanId;
                            if (plan > 0) continue;
                            if (target == AdviserNavigationTarget.None)
                                target = AdviserNavigationTarget.AssignedAdvisees;
                        }
                    }
                    else
                    {
                        using (var page = new AssignedAdviseesForm(coursePlanService, advisingService, action, adviserFullName))
                        {
                            page.ShowDialog(this);
                            target = page.NavigationTarget;
                            student = page.RequestedStudentId;
                            if (student > 0) continue;
                        }
                    }
                    if (target == AdviserNavigationTarget.AssignedAdvisees)
                    {
                        student = 0;
                        draft = null;
                        action = AdviserAdviseeAction.None;
                        continue;
                    }
                    signOut = target == AdviserNavigationTarget.SignOut;
                    break;
                }
            }
            finally
            {
                pendingRemarks = null;
                if (signOut)
                {
                    DialogResult = DialogResult.Cancel;
                    Close();
                }
                else if (!IsDisposed)
                {
                    Show();
                    RefreshDashboard();
                }
            }
        }

        private string pendingRemarks;
        private void RestorePlanDraft(object sender, EventArgs e)
        {
            ((ReviewCoursePlanForm)sender).RestoreRemarks(pendingRemarks);
        }

        private void txtSearchAdvisees_TextChanged(
            object sender,
            EventArgs e)
        {
            ApplyAdviseeFilters();
        }

        private void cmbPlanStatusFilter_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            ApplyAdviseeFilters();
        }

        private void ApplyAdviseeFilters()
        {
            if (adviseeData == null)
            {
                return;
            }

            string statusFilter =
                Convert.ToString(cmbPlanStatusFilter.SelectedItem);
            string searchText = txtSearchAdvisees.Text.Trim();
            DataTable filteredAdvisees = adviseeData.Clone();

            foreach (DataRow advisee in adviseeData.Rows)
            {
                string planStatus =
                    Convert.ToString(advisee["PlanStatus"]);
                bool matchesStatus =
                    statusFilter == "All advisees" ||
                    (statusFilter == "Pending review" &&
                        planStatus == "Awaiting review") ||
                    (statusFilter == "Approved" &&
                        planStatus == "Approved") ||
                    (statusFilter == "Not submitted" &&
                        planStatus == "Not submitted");

                if (!matchesStatus)
                {
                    continue;
                }

                string studentName =
                    Convert.ToString(advisee["StudentName"]);
                string studentId =
                    Convert.ToString(advisee["StudentIDSearch"]);
                bool matchesSearch =
                    searchText.Length == 0 ||
                    studentName.IndexOf(
                        searchText,
                        StringComparison.OrdinalIgnoreCase) >= 0 ||
                    studentId.IndexOf(
                        searchText,
                        StringComparison.OrdinalIgnoreCase) >= 0;

                if (matchesSearch)
                {
                    filteredAdvisees.ImportRow(advisee);
                }
            }

            dgvPendingPlans.DataSource = filteredAdvisees;
            int space = btnViewAdvisees.Top - dgvPendingPlans.Top - 10;
            int header = dgvPendingPlans.ColumnHeadersHeight;
            int height = dgvPendingPlans.RowTemplate.Height;
            int capacity = Math.Max(1, (space - header) / height);
            dgvPendingPlans.Height = header + height * Math.Max(1, Math.Min(capacity, filteredAdvisees.Rows.Count));
            dgvPendingPlans.ClearSelection();
        }

        private void btnViewAdvisees_Click(object sender, EventArgs e)
        {
            OpenAssignedAdvisees();
        }

        private void OpenAssignedAdvisees(
            AdviserAdviseeAction action = AdviserAdviseeAction.None)
        {
            RunAdviserScreens(0, action);
        }

        private void btnAdviseeReview_Click(object sender, EventArgs e)
        {
            btnViewAdvisees.PerformClick();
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

        private void StylePendingPlans()
        {
            var grid = dgvPendingPlans;
            grid.EnableHeadersVisualStyles = false;
            grid.BorderStyle = BorderStyle.None;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.None;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.ColumnHeadersHeight = 40;
            grid.RowTemplate.Height = 52;
            grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
            grid.AllowUserToResizeColumns = false;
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
            colStudent.DefaultCellStyle.Font = new Font("Segoe UI", 9.25f, FontStyle.Bold);
            colStudent.FillWeight = 157;
            colStatus.FillWeight = 126;
            colAction.FillWeight = 125;
            colAction.DefaultCellStyle.Padding = new Padding(8, 5, 8, 5);
            foreach (DataGridViewColumn column in grid.Columns)
                column.SortMode = DataGridViewColumnSortMode.NotSortable;
            grid.CellPainting += PaintPlanCell;
            grid.SizeChanged += delegate { RoundPlanGrid(); };
            pnlPanelsToReview.Paint += delegate(object sender, PaintEventArgs e) {
                var bounds = grid.Bounds;
                bounds.Inflate(1, 1);
                bounds.Width--;
                bounds.Height--;
                e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                using (var path = TableOutline(bounds, 8))
                using (var pen = new Pen(Color.FromArgb(213, 225, 239)))
                    e.Graphics.DrawPath(pen, path);
            };
            RoundPlanGrid();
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

        private void RoundPlanGrid()
        {
            var grid = dgvPendingPlans;
            using (var path = TableOutline(grid.ClientRectangle, 7))
                grid.Region = new Region(path);
            pnlPanelsToReview.Invalidate();
        }

        private void PaintPlanCell(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.ColumnIndex < 0) return;
            if (e.RowIndex < 0)
            {
                using (var fill = new SolidBrush(Color.FromArgb(233, 240, 245)))
                    e.Graphics.FillRectangle(fill, e.CellBounds);
                var label = e.CellBounds;
                label.X += 8;
                label.Width -= 10;
                TextRenderer.DrawText(e.Graphics, dgvPendingPlans.Columns[e.ColumnIndex].HeaderText,
                    dgvPendingPlans.ColumnHeadersDefaultCellStyle.Font, label, Color.FromArgb(77, 100, 128),
                    TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
                e.Handled = true;
                return;
            }
            if (e.ColumnIndex != colAction.Index) return;
            Color background = (e.State & DataGridViewElementStates.Selected) != 0
                ? dgvPendingPlans.DefaultCellStyle.SelectionBackColor
                : (e.RowIndex % 2 == 0 ? Color.White : Color.FromArgb(248, 250, 252));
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
            var box = new Rectangle(e.CellBounds.Left + 8, e.CellBounds.Top + 5,
                Math.Min(144, e.CellBounds.Width - 16), e.CellBounds.Height - 11);
            var state = e.Graphics.Save();
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using (var path = TableOutline(box, 6))
            using (var pen = new Pen(Color.FromArgb(211, 225, 242)))
            {
                e.Graphics.FillPath(Brushes.White, path);
                e.Graphics.DrawPath(pen, path);
            }
            e.Graphics.Restore(state);
            TextRenderer.DrawText(e.Graphics, actionText, colStudent.DefaultCellStyle.Font,
                box, Color.FromArgb(22, 41, 67), TextFormatFlags.HorizontalCenter |
                TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
            if (dgvPendingPlans.Focused && dgvPendingPlans.CurrentCellAddress == new Point(e.ColumnIndex, e.RowIndex))
                ControlPaint.DrawFocusRectangle(e.Graphics, Rectangle.Inflate(box, -4, -4));
            e.Handled = true;
        }

        // Only dismiss an authenticated modal dashboard. The login window owns it.
        internal static void ReturnToLogin(Form dashboard)
        {
            if (dashboard == null || dashboard.IsDisposed || !dashboard.Modal ||
                dashboard.GetType().Name.IndexOf("Dashboard", StringComparison.OrdinalIgnoreCase) < 0) return;
            dashboard.BeginInvoke(new Action(dashboard.Close));
        }

        private void btnSignOut_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void btnNavDashboard_Click(object sender, EventArgs e)
        {
            Activate();
        }

        private readonly int semesterId;
        private int activityVersion;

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

        private sealed class Submission
        {
            internal int PlanId;
            internal string Name;
            internal DateTime Submitted;
        }

        private List<Submission> ReadActivity()
        {
            const string sql = @"
                SELECT TOP (4) p.CoursePlanID, u.FullName, p.SubmittedDate
                FROM dbo.CoursePlan p
                JOIN dbo.Student s ON s.StudentID = p.StudentID
                JOIN dbo.[User] u ON u.UserID = s.StudentID
                WHERE p.SemesterID = @semester AND p.AdviserID = @adviser
                  AND s.AdviserID = @adviser AND p.SubmittedDate IS NOT NULL
                  AND p.Status <> 'Draft'
                ORDER BY p.SubmittedDate DESC, p.CoursePlanID DESC";
            var items = new List<Submission>();
            using (var connection = new System.Data.SqlClient.SqlConnection(
                Properties.Settings.Default.SCAISConnectionString))
            using (var command = new System.Data.SqlClient.SqlCommand(sql, connection))
            {
                command.Parameters.Add("@semester", SqlDbType.Int).Value = semesterId;
                command.Parameters.Add("@adviser", SqlDbType.Int).Value = adviserId;
                connection.Open();
                using (var rows = command.ExecuteReader())
                while (rows.Read())
                    items.Add(new Submission { PlanId = rows.GetInt32(0),
                        Name = rows.GetString(1), Submitted = rows.GetDateTime(2) });
            }
            return items;
        }

        private async void RefreshActivity()
        {
            int version = ++activityVersion;
            List<Submission> items;
            try { items = await System.Threading.Tasks.Task.Run(() => ReadActivity()); }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError(ex.ToString());
                items = null;
            }
            if (!IsDisposed && !Disposing && version == activityVersion)
                DisplayActivity(items);
        }

        private static string When(DateTime submitted)
        {
            DateTime now = DateTime.Now;
            var age = now - submitted;
            if (submitted.Date == now.Date && age.TotalSeconds >= 0)
            {
                if (age.TotalMinutes < 1) return "Just now";
                if (age.TotalHours < 1) return (int)age.TotalMinutes + " min ago";
                return (int)age.TotalHours + " hr ago";
            }
            if (submitted.Date == now.Date.AddDays(-1)) return "Yesterday";
            return submitted.ToString("d MMM yyyy");
        }

        private void DisplayActivity(List<Submission> items)
        {
            var panel = pnlRecentActivity;
            for (int i = panel.Controls.Count - 1; i >= 0; i--)
                if (panel.Controls[i] != lblActivityTitle) panel.Controls[i].Dispose();
            int top = lblActivityTitle.Bottom + 8;
            int step = (panel.Height - top - 10) / 4;
            if (items == null || items.Count == 0)
            {
                panel.Controls.Add(new Label { Bounds = new Rectangle(16, top, panel.Width - 32, 60),
                    ForeColor = Color.SlateGray, Text = items == null ?
                    "Recent activity is unavailable." : "No plans submitted this semester." });
                return;
            }
            foreach (var item in items)
            {
                var entry = new Button {
                    Bounds = new Rectangle(14, top, panel.Width - 28, step - 6),
                    FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(245,249,252),
                    Cursor = Cursors.Hand, Tag = item,
                    AccessibleName = item.Name + " submitted a plan, " + When(item.Submitted) + ". Open plan"
                };
                entry.FlatAppearance.BorderSize = 0;
                entry.FlatAppearance.MouseOverBackColor = Color.FromArgb(231,241,248);
                entry.Paint += PaintSubmission;
                entry.Click += Submission_Click;
                panel.Controls.Add(entry);
                RoundCard(entry);
                top += step;
            }
        }

        private void PaintSubmission(object sender, PaintEventArgs e)
        {
            var button = (Button)sender;
            var item = (Submission)button.Tag;
            int half = button.Height / 2;
            var flags = TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine |
                TextFormatFlags.NoPrefix | TextFormatFlags.VerticalCenter;
            TextRenderer.DrawText(e.Graphics, item.Name, colStudent.DefaultCellStyle.Font,
                new Rectangle(11, 3, button.Width - 132, half), Color.FromArgb(22,41,67), flags);
            TextRenderer.DrawText(e.Graphics, "Submitted a plan", lblActivityTitle.Parent.Font,
                new Rectangle(11, half - 3, button.Width - 50, half), Color.FromArgb(77,100,128), flags);
            TextRenderer.DrawText(e.Graphics, When(item.Submitted), dgvPendingPlans.ColumnHeadersDefaultCellStyle.Font,
                new Rectangle(button.Width - 120, 3, 106, half), Color.FromArgb(0,101,99), flags | TextFormatFlags.Right);
            using (var pen = new Pen(Color.FromArgb(0,101,99), 1.6f))
            {
                int x = button.Width - 22, y = half + half / 2 - 3;
                e.Graphics.DrawLines(pen, new[] { new Point(x,y-4), new Point(x+4,y), new Point(x,y+4) });
            }
        }

        private void Submission_Click(object sender, EventArgs e)
        {
            OpenPlan(((Submission)((Button)sender).Tag).PlanId);
        }

    }
}
