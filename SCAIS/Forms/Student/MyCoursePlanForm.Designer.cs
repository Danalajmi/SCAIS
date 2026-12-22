namespace SCAIS
{
    partial class MyCoursePlanForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.lblBrand = new System.Windows.Forms.Label();
            this.lblInstitute = new System.Windows.Forms.Label();
            this.lblRole = new System.Windows.Forms.Label();
            this.btnNavDashboard = new System.Windows.Forms.Button();
            this.btnNavEligible = new System.Windows.Forms.Button();
            this.btnNavSelection = new System.Windows.Forms.Button();
            this.btnNavPlan = new System.Windows.Forms.Button();
            this.btnNavProgress = new System.Windows.Forms.Button();
            this.btnNavReports = new System.Windows.Forms.Button();
            this.pnlTopBar = new System.Windows.Forms.Panel();
            this.lblBreadcrumb = new System.Windows.Forms.Label();
            this.lblSemester = new System.Windows.Forms.Label();
            this.btnSignOut = new System.Windows.Forms.Button();
            this.pnlContent = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.dgvPlans = new System.Windows.Forms.DataGridView();
            this.colPlan = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSemester = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSubmitted = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colReviewed = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPlanID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlCourseDetails = new System.Windows.Forms.Panel();
            this.pnlRemarks = new System.Windows.Forms.Panel();
            this.pnlDetail = new System.Windows.Forms.Panel();
            this.lblPlanTitle = new System.Windows.Forms.Label();
            this.lblStatusBadge = new System.Windows.Forms.Label();
            this.lblAdviser = new System.Windows.Forms.Label();
            this.lblDates = new System.Windows.Forms.Label();
            this.dgvPlanCourses = new System.Windows.Forms.DataGridView();
            this.colCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCourse = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCredits = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCategory = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblTotal = new System.Windows.Forms.Label();
            this.lblRemarksTitle = new System.Windows.Forms.Label();
            this.txtRemarks = new System.Windows.Forms.TextBox();
            this.lblMessage = new System.Windows.Forms.Label();
            this.btnEditPlan = new System.Windows.Forms.Button();
            this.btnDeletePlan = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPlans)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPlanCourses)).BeginInit();
            this.pnlSidebar.SuspendLayout();
            this.pnlTopBar.SuspendLayout();
            this.pnlContent.SuspendLayout();
            this.pnlDetail.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(16, 36, 57);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Size = new System.Drawing.Size(230, 780);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.TabIndex = 0;
            // 
            // lblBrand
            // 
            this.lblBrand.AutoSize = true;
            this.lblBrand.BackColor = System.Drawing.Color.Transparent;
            this.lblBrand.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBrand.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.lblBrand.Location = new System.Drawing.Point(20, 22);
            this.lblBrand.Text = "SCAIS";
            this.lblBrand.Name = "lblBrand";
            this.lblBrand.TabIndex = 0;
            // 
            // lblInstitute
            // 
            this.lblInstitute.AutoSize = true;
            this.lblInstitute.BackColor = System.Drawing.Color.Transparent;
            this.lblInstitute.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInstitute.ForeColor = System.Drawing.Color.FromArgb(217, 226, 235);
            this.lblInstitute.Location = new System.Drawing.Point(20, 62);
            this.lblInstitute.Text = "Bahrain Institute of Technology";
            this.lblInstitute.Name = "lblInstitute";
            this.lblInstitute.TabIndex = 1;
            // 
            // lblRole
            // 
            this.lblRole.AutoSize = true;
            this.lblRole.BackColor = System.Drawing.Color.Transparent;
            this.lblRole.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRole.ForeColor = System.Drawing.Color.FromArgb(217, 226, 235);
            this.lblRole.Location = new System.Drawing.Point(20, 86);
            this.lblRole.Text = "STUDENT";
            this.lblRole.Name = "lblRole";
            this.lblRole.TabIndex = 2;
            // 
            // btnNavDashboard
            // 
            this.btnNavDashboard.BackColor = System.Drawing.Color.FromArgb(16, 36, 57);
            this.btnNavDashboard.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavDashboard.FlatAppearance.BorderSize = 0;
            this.btnNavDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavDashboard.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNavDashboard.ForeColor = System.Drawing.Color.White;
            this.btnNavDashboard.Location = new System.Drawing.Point(20, 114);
            this.btnNavDashboard.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btnNavDashboard.Size = new System.Drawing.Size(190, 40);
            this.btnNavDashboard.Text = "Dashboard";
            this.btnNavDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavDashboard.UseVisualStyleBackColor = false;
            this.btnNavDashboard.Name = "btnNavDashboard";
            this.btnNavDashboard.TabIndex = 3;
            // 
            // btnNavEligible
            // 
            this.btnNavEligible.BackColor = System.Drawing.Color.FromArgb(16, 36, 57);
            this.btnNavEligible.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavEligible.FlatAppearance.BorderSize = 0;
            this.btnNavEligible.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavEligible.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNavEligible.ForeColor = System.Drawing.Color.White;
            this.btnNavEligible.Location = new System.Drawing.Point(32, 214);
            this.btnNavEligible.Padding = new System.Windows.Forms.Padding(14, 0, 0, 0);
            this.btnNavEligible.Size = new System.Drawing.Size(178, 38);
            this.btnNavEligible.Text = "Eligible Courses";
            this.btnNavEligible.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavEligible.UseVisualStyleBackColor = false;
            this.btnNavEligible.Name = "btnNavEligible";
            this.btnNavEligible.TabIndex = 5;
            // 
            // btnNavSelection
            // 
            this.btnNavSelection.BackColor = System.Drawing.Color.FromArgb(16, 36, 57);
            this.btnNavSelection.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavSelection.FlatAppearance.BorderSize = 0;
            this.btnNavSelection.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavSelection.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNavSelection.ForeColor = System.Drawing.Color.White;
            this.btnNavSelection.Location = new System.Drawing.Point(32, 258);
            this.btnNavSelection.Padding = new System.Windows.Forms.Padding(14, 0, 0, 0);
            this.btnNavSelection.Size = new System.Drawing.Size(178, 38);
            this.btnNavSelection.Text = "Course Selection";
            this.btnNavSelection.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavSelection.UseVisualStyleBackColor = false;
            this.btnNavSelection.Name = "btnNavSelection";
            this.btnNavSelection.TabIndex = 6;
            // 
            // btnNavPlan
            // 
            this.btnNavPlan.BackColor = System.Drawing.Color.FromArgb(34, 61, 86);
            this.btnNavPlan.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavPlan.FlatAppearance.BorderSize = 0;
            this.btnNavPlan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavPlan.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNavPlan.ForeColor = System.Drawing.Color.White;
            this.btnNavPlan.Location = new System.Drawing.Point(20, 168);
            this.btnNavPlan.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btnNavPlan.Size = new System.Drawing.Size(190, 40);
            this.btnNavPlan.Text = "Plan Courses";
            this.btnNavPlan.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavPlan.UseVisualStyleBackColor = false;
            this.btnNavPlan.Name = "btnNavPlan";
            this.btnNavPlan.TabIndex = 4;
            //
            // btnNavProgress
            //
            this.btnNavProgress.BackColor = System.Drawing.Color.FromArgb(16, 36, 57);
            this.btnNavProgress.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavProgress.FlatAppearance.BorderSize = 0;
            this.btnNavProgress.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavProgress.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNavProgress.ForeColor = System.Drawing.Color.White;
            this.btnNavProgress.Location = new System.Drawing.Point(20, 312);
            this.btnNavProgress.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btnNavProgress.Size = new System.Drawing.Size(190, 40);
            this.btnNavProgress.Text = "My Progress";
            this.btnNavProgress.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavProgress.UseVisualStyleBackColor = false;
            this.btnNavProgress.Name = "btnNavProgress";
            this.btnNavProgress.TabIndex = 7;
            //
            // btnNavReports
            //
            this.btnNavReports.BackColor = System.Drawing.Color.FromArgb(16, 36, 57);
            this.btnNavReports.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavReports.FlatAppearance.BorderSize = 0;
            this.btnNavReports.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavReports.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNavReports.ForeColor = System.Drawing.Color.White;
            this.btnNavReports.Location = new System.Drawing.Point(20, 366);
            this.btnNavReports.Name = "btnNavReports";
            this.btnNavReports.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btnNavReports.Size = new System.Drawing.Size(190, 40);
            this.btnNavReports.TabIndex = 8;
            this.btnNavReports.Text = "Reports";
            this.btnNavReports.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavReports.UseVisualStyleBackColor = false;
            // 
            // pnlTopBar
            // 
            this.pnlTopBar.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.pnlTopBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopBar.Size = new System.Drawing.Size(950, 60);
            this.pnlTopBar.Name = "pnlTopBar";
            this.pnlTopBar.TabIndex = 1;
            // 
            // lblBreadcrumb
            // 
            this.lblBreadcrumb.AutoSize = true;
            this.lblBreadcrumb.BackColor = System.Drawing.Color.Transparent;
            this.lblBreadcrumb.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBreadcrumb.ForeColor = System.Drawing.Color.FromArgb(80, 99, 121);
            this.lblBreadcrumb.Location = new System.Drawing.Point(30, 20);
            this.lblBreadcrumb.Text = "Student  /  My Course Plan";
            this.lblBreadcrumb.Name = "lblBreadcrumb";
            this.lblBreadcrumb.TabIndex = 0;
            // 
            // lblSemester
            // 
            this.lblSemester.BackColor = System.Drawing.Color.FromArgb(225, 237, 251);
            this.lblSemester.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSemester.ForeColor = System.Drawing.Color.FromArgb(36, 77, 129);
            this.lblSemester.Location = new System.Drawing.Point(379, 17);
            this.lblSemester.Size = new System.Drawing.Size(170, 24);
            this.lblSemester.Text = "Semester";
            this.lblSemester.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblSemester.Name = "lblSemester";
            this.lblSemester.Visible = false;
            this.lblSemester.TabIndex = 1;
            // 
            // btnSignOut
            // 
            this.btnSignOut.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSignOut.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSignOut.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSignOut.Location = new System.Drawing.Point(774, 8);
            this.btnSignOut.Size = new System.Drawing.Size(88, 42);
            this.btnSignOut.Text = "Sign out";
            this.btnSignOut.UseVisualStyleBackColor = false;
            this.btnSignOut.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnSignOut.ForeColor = System.Drawing.Color.FromArgb(22, 39, 61);
            this.btnSignOut.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(217, 226, 235);
            this.btnSignOut.Name = "btnSignOut";
            this.btnSignOut.TabIndex = 2;
            // 
            // pnlContent
            // 
            this.pnlContent.BackColor = System.Drawing.Color.FromArgb(242, 245, 248);
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Size = new System.Drawing.Size(950, 720);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.TabIndex = 2;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(22, 39, 61);
            this.lblTitle.Location = new System.Drawing.Point(30, 18);
            this.lblTitle.Text = "My Course Plan";
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.TabIndex = 0;
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.BackColor = System.Drawing.Color.Transparent;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(80, 99, 121);
            this.lblSubtitle.Location = new System.Drawing.Point(32, 58);
            this.lblSubtitle.Text = "Student name \u00b7 Specialization \u00b7 Student ID";
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.TabIndex = 1;
            // 
            // dgvPlans
            // 
            this.dgvPlans.AllowUserToAddRows = false;
            this.dgvPlans.AllowUserToDeleteRows = false;
            this.dgvPlans.AllowUserToResizeRows = false;
            this.dgvPlans.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPlans.BackgroundColor = System.Drawing.Color.White;
            this.dgvPlans.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPlans.Location = new System.Drawing.Point(32, 96);
            this.dgvPlans.MultiSelect = false;
            this.dgvPlans.ReadOnly = true;
            this.dgvPlans.RowHeadersVisible = false;
            this.dgvPlans.RowHeadersWidth = 51;
            this.dgvPlans.RowTemplate.Height = 26;
            this.dgvPlans.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPlans.Size = new System.Drawing.Size(590, 174);
            this.dgvPlans.Name = "dgvPlans";
            this.dgvPlans.TabIndex = 2;
            this.dgvPlans.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colPlan,
            this.colSemester,
            this.colStatus,
            this.colSubmitted,
            this.colReviewed,
            this.colPlanID});
            // 
            // colPlan
            // 
            this.colPlan.HeaderText = "Plan";
            this.colPlan.MinimumWidth = 6;
            this.colPlan.Name = "colPlan";
            this.colPlan.DataPropertyName = "PlanLabel";
            this.colPlan.ReadOnly = true;
            this.colPlan.FillWeight = 10;
            // 
            // colSemester
            // 
            this.colSemester.HeaderText = "Semester";
            this.colSemester.MinimumWidth = 6;
            this.colSemester.Name = "colSemester";
            this.colSemester.DataPropertyName = "SemesterName";
            this.colSemester.ReadOnly = true;
            this.colSemester.FillWeight = 26;
            // 
            // colStatus
            // 
            this.colStatus.HeaderText = "Status";
            this.colStatus.MinimumWidth = 6;
            this.colStatus.Name = "colStatus";
            this.colStatus.DataPropertyName = "StatusText";
            this.colStatus.ReadOnly = true;
            this.colStatus.FillWeight = 22;
            // 
            // colSubmitted
            // 
            this.colSubmitted.HeaderText = "Submitted";
            this.colSubmitted.MinimumWidth = 6;
            this.colSubmitted.Name = "colSubmitted";
            this.colSubmitted.DataPropertyName = "SubmittedText";
            this.colSubmitted.ReadOnly = true;
            this.colSubmitted.FillWeight = 24;
            // 
            // colReviewed
            // 
            this.colReviewed.HeaderText = "Reviewed";
            this.colReviewed.MinimumWidth = 6;
            this.colReviewed.Name = "colReviewed";
            this.colReviewed.DataPropertyName = "ReviewedText";
            this.colReviewed.ReadOnly = true;
            this.colReviewed.FillWeight = 24;
            // 
            // colPlanID
            // 
            this.colPlanID.HeaderText = "CoursePlanID";
            this.colPlanID.MinimumWidth = 6;
            this.colPlanID.Name = "colPlanID";
            this.colPlanID.DataPropertyName = "CoursePlanID";
            this.colPlanID.ReadOnly = true;
            this.colPlanID.Visible = false;
            this.colPlanID.FillWeight = 10;
            // 
            // pnlDetail
            // 
            this.pnlDetail.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.pnlDetail.Location = new System.Drawing.Point(32, 286);
            this.pnlDetail.Size = new System.Drawing.Size(590, 347);
            this.txtRemarks.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtRemarks.ForeColor = System.Drawing.Color.FromArgb(80, 99, 121);
            this.pnlDetail.Name = "pnlDetail";
            this.pnlDetail.TabIndex = 3;
            // 
            // lblPlanTitle
            // 
            this.lblPlanTitle.AutoEllipsis = true;
            this.lblPlanTitle.Size = new System.Drawing.Size(410, 23);
            this.lblPlanTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblPlanTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPlanTitle.ForeColor = System.Drawing.Color.FromArgb(22, 39, 61);
            this.lblPlanTitle.Location = new System.Drawing.Point(16, 12);
            this.lblPlanTitle.Text = "Plan details";
            this.lblPlanTitle.Name = "lblPlanTitle";
            this.lblPlanTitle.TabIndex = 0;
            // 
            // lblStatusBadge
            // 
            this.lblStatusBadge.BackColor = System.Drawing.Color.FromArgb(225, 237, 251);
            this.lblStatusBadge.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStatusBadge.ForeColor = System.Drawing.Color.FromArgb(36, 77, 129);
            this.lblStatusBadge.Location = new System.Drawing.Point(439, 14);
            this.lblStatusBadge.Size = new System.Drawing.Size(133, 26);
            this.lblStatusBadge.Text = "Draft";
            this.lblStatusBadge.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblStatusBadge.Name = "lblStatusBadge";
            this.lblStatusBadge.TabIndex = 1;
            // 
            // lblAdviser
            // 
            this.lblAdviser.AutoEllipsis = true;
            this.lblAdviser.Size = new System.Drawing.Size(555, 23);
            this.lblAdviser.BackColor = System.Drawing.Color.Transparent;
            this.lblAdviser.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAdviser.ForeColor = System.Drawing.Color.FromArgb(80, 99, 121);
            this.lblAdviser.Location = new System.Drawing.Point(16, 44);
            this.lblAdviser.Text = "Adviser:";
            this.lblAdviser.Name = "lblAdviser";
            this.lblAdviser.TabIndex = 2;
            // 
            // lblDates
            // 
            this.lblDates.AutoEllipsis = true;
            this.lblDates.Size = new System.Drawing.Size(555, 23);
            this.lblDates.BackColor = System.Drawing.Color.Transparent;
            this.lblDates.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDates.ForeColor = System.Drawing.Color.FromArgb(80, 99, 121);
            this.lblDates.Location = new System.Drawing.Point(16, 66);
            this.lblDates.Text = "";
            this.lblDates.Name = "lblDates";
            this.lblDates.TabIndex = 3;
            // 
            // dgvPlanCourses
            // 
            this.dgvPlanCourses.AllowUserToAddRows = false;
            this.dgvPlanCourses.AllowUserToDeleteRows = false;
            this.dgvPlanCourses.AllowUserToResizeRows = false;
            this.dgvPlanCourses.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPlanCourses.BackgroundColor = System.Drawing.Color.White;
            this.dgvPlanCourses.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPlanCourses.Location = new System.Drawing.Point(16, 96);
            this.dgvPlanCourses.MultiSelect = false;
            this.dgvPlanCourses.ReadOnly = true;
            this.dgvPlanCourses.RowHeadersVisible = false;
            this.dgvPlanCourses.RowHeadersWidth = 51;
            this.dgvPlanCourses.RowTemplate.Height = 26;
            this.dgvPlanCourses.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPlanCourses.Size = new System.Drawing.Size(558, 206);
            this.dgvPlanCourses.Name = "dgvPlanCourses";
            this.dgvPlanCourses.TabIndex = 4;
            this.dgvPlanCourses.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colCode,
            this.colCourse,
            this.colCredits,
            this.colCategory});
            // 
            // colCode
            // 
            this.colCode.HeaderText = "Code";
            this.colCode.MinimumWidth = 6;
            this.colCode.Name = "colCode";
            this.colCode.DataPropertyName = "CourseCode";
            this.colCode.ReadOnly = true;
            this.colCode.FillWeight = 16;
            // 
            // colCourse
            // 
            this.colCourse.HeaderText = "Course";
            this.colCourse.MinimumWidth = 6;
            this.colCourse.Name = "colCourse";
            this.colCourse.DataPropertyName = "CourseTitle";
            this.colCourse.ReadOnly = true;
            this.colCourse.FillWeight = 46;
            // 
            // colCredits
            // 
            this.colCredits.HeaderText = "Credits";
            this.colCredits.MinimumWidth = 6;
            this.colCredits.Name = "colCredits";
            this.colCredits.DataPropertyName = "Credits";
            this.colCredits.ReadOnly = true;
            this.colCredits.FillWeight = 12;
            // 
            // colCategory
            // 
            this.colCategory.HeaderText = "Category";
            this.colCategory.MinimumWidth = 6;
            this.colCategory.Name = "colCategory";
            this.colCategory.DataPropertyName = "Category";
            this.colCategory.ReadOnly = true;
            this.colCategory.FillWeight = 20;
            // 
            // lblTotal
            // 
            this.lblTotal.AutoSize = true;
            this.lblTotal.BackColor = System.Drawing.Color.Transparent;
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotal.ForeColor = System.Drawing.Color.FromArgb(7, 103, 94);
            this.lblTotal.Location = new System.Drawing.Point(16, 314);
            this.lblTotal.Text = "Total: 0 credit hours";
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.TabIndex = 5;
            // 
            // lblRemarksTitle
            // 
            this.lblRemarksTitle.AutoSize = true;
            this.lblRemarksTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblRemarksTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRemarksTitle.ForeColor = System.Drawing.Color.FromArgb(22, 39, 61);
            this.lblRemarksTitle.Location = new System.Drawing.Point(17, 13);
            this.lblRemarksTitle.Text = "Adviser remarks";
            this.lblRemarksTitle.Name = "lblRemarksTitle";
            this.lblRemarksTitle.TabIndex = 6;
            // 
            // txtRemarks
            // 
            this.txtRemarks.BackColor = System.Drawing.Color.White;
            this.txtRemarks.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRemarks.Location = new System.Drawing.Point(18, 43);
            this.txtRemarks.Multiline = true;
            this.txtRemarks.ReadOnly = true;
            this.txtRemarks.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtRemarks.Size = new System.Drawing.Size(242, 102);
            this.txtRemarks.Name = "txtRemarks";
            this.txtRemarks.TabIndex = 7;
            // 
            // lblMessage
            // 
            this.lblMessage.BackColor = System.Drawing.Color.Transparent;
            this.lblMessage.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMessage.ForeColor = System.Drawing.Color.FromArgb(80, 99, 121);
            this.lblMessage.Location = new System.Drawing.Point(32, 650);
            this.lblMessage.Size = new System.Drawing.Size(520, 40);
            this.lblMessage.Text = "";
            this.lblMessage.Name = "lblMessage";
            this.lblMessage.TabIndex = 4;
            // 
            // btnDeletePlan
            // 
            this.btnDeletePlan.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDeletePlan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeletePlan.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDeletePlan.Location = new System.Drawing.Point(568, 650);
            this.btnDeletePlan.Size = new System.Drawing.Size(130, 42);
            this.btnDeletePlan.Text = "Delete plan";
            this.btnDeletePlan.UseVisualStyleBackColor = false;
            this.btnDeletePlan.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnDeletePlan.ForeColor = System.Drawing.Color.FromArgb(154, 52, 18);
            this.btnDeletePlan.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(217, 226, 235);
            this.btnDeletePlan.Name = "btnDeletePlan";
            this.btnDeletePlan.TabIndex = 7;
            // 
            // btnEditPlan
            // 
            this.btnEditPlan.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEditPlan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEditPlan.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEditPlan.Location = new System.Drawing.Point(708, 650);
            this.btnEditPlan.Size = new System.Drawing.Size(210, 42);
            this.btnEditPlan.Text = "Edit plan";
            this.btnEditPlan.UseVisualStyleBackColor = false;
            this.btnEditPlan.BackColor = System.Drawing.Color.FromArgb(27, 75, 61);
            this.btnEditPlan.ForeColor = System.Drawing.Color.White;
            this.btnEditPlan.FlatAppearance.BorderSize = 0;
            this.btnEditPlan.Name = "btnEditPlan";
            this.btnEditPlan.TabIndex = 6;
            this.pnlSidebar.Controls.Add(this.lblBrand);
            this.pnlSidebar.Controls.Add(this.lblInstitute);
            this.pnlSidebar.Controls.Add(this.lblRole);
            this.pnlSidebar.Controls.Add(this.btnNavDashboard);
            this.pnlSidebar.Controls.Add(this.btnNavEligible);
            this.pnlSidebar.Controls.Add(this.btnNavSelection);
            this.pnlSidebar.Controls.Add(this.btnNavPlan);
            this.pnlSidebar.Controls.Add(this.btnNavProgress);
            this.pnlSidebar.Controls.Add(this.btnNavReports);
            this.pnlTopBar.Controls.Add(this.lblBreadcrumb);
            this.pnlTopBar.Controls.Add(this.lblSemester);
            this.pnlTopBar.Controls.Add(this.btnSignOut);
            this.pnlContent.Controls.Add(this.lblTitle);
            this.pnlContent.Controls.Add(this.lblSubtitle);
            this.pnlContent.Controls.Add(this.dgvPlans);
            this.pnlCourseDetails.Name = "pnlCourseDetails";
            this.pnlCourseDetails.BackColor = System.Drawing.Color.White;
            this.pnlCourseDetails.Location = new System.Drawing.Point(642, 96);
            this.pnlCourseDetails.Size = new System.Drawing.Size(276, 360);
            this.pnlContent.Controls.Add(this.pnlCourseDetails);
            this.pnlRemarks.Name = "pnlRemarks";
            this.pnlRemarks.BackColor = System.Drawing.Color.White;
            this.pnlRemarks.Location = new System.Drawing.Point(642, 472);
            this.pnlRemarks.Size = new System.Drawing.Size(276, 161);
            this.pnlContent.Controls.Add(this.pnlRemarks);
            this.pnlContent.Controls.Add(this.pnlDetail);
            this.pnlDetail.Controls.Add(this.lblPlanTitle);
            this.pnlDetail.Controls.Add(this.lblStatusBadge);
            this.pnlDetail.Controls.Add(this.lblAdviser);
            this.pnlDetail.Controls.Add(this.lblDates);
            this.pnlDetail.Controls.Add(this.dgvPlanCourses);
            this.pnlDetail.Controls.Add(this.lblTotal);
            this.pnlRemarks.Controls.Add(this.lblRemarksTitle);
            this.pnlRemarks.Controls.Add(this.txtRemarks);
            this.pnlContent.Controls.Add(this.lblMessage);
            this.pnlContent.Controls.Add(this.btnDeletePlan);
            this.pnlContent.Controls.Add(this.btnEditPlan);
            // 
            // MyCoursePlanForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(242, 245, 248);
            this.ClientSize = new System.Drawing.Size(1180, 780);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlTopBar);
            this.Controls.Add(this.pnlSidebar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "MyCoursePlanForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SCAIS | My Course Plan";
            this.pnlSidebar.ResumeLayout(false);
            this.pnlSidebar.PerformLayout();
            this.pnlTopBar.ResumeLayout(false);
            this.pnlTopBar.PerformLayout();
            this.pnlContent.ResumeLayout(false);
            this.pnlContent.PerformLayout();
            this.pnlDetail.ResumeLayout(false);
            this.pnlDetail.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPlans)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPlanCourses)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Label lblBrand;
        private System.Windows.Forms.Label lblInstitute;
        private System.Windows.Forms.Label lblRole;
        private System.Windows.Forms.Button btnNavDashboard;
        private System.Windows.Forms.Button btnNavEligible;
        private System.Windows.Forms.Button btnNavSelection;
        private System.Windows.Forms.Button btnNavPlan;
        private System.Windows.Forms.Button btnNavProgress;
        private System.Windows.Forms.Button btnNavReports;
        private System.Windows.Forms.Panel pnlTopBar;
        private System.Windows.Forms.Label lblBreadcrumb;
        private System.Windows.Forms.Label lblSemester;
        private System.Windows.Forms.Button btnSignOut;
        private System.Windows.Forms.Panel pnlContent;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.DataGridView dgvPlans;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPlan;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSemester;
        private System.Windows.Forms.Button btnDeletePlan;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSubmitted;
        private System.Windows.Forms.DataGridViewTextBoxColumn colReviewed;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPlanID;
        private System.Windows.Forms.Panel pnlCourseDetails;
        private System.Windows.Forms.Panel pnlRemarks;
        private System.Windows.Forms.Panel pnlDetail;
        private System.Windows.Forms.Label lblPlanTitle;
        private System.Windows.Forms.Label lblStatusBadge;
        private System.Windows.Forms.Label lblAdviser;
        private System.Windows.Forms.Label lblDates;
        private System.Windows.Forms.DataGridView dgvPlanCourses;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCourse;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCredits;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCategory;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Label lblRemarksTitle;
        private System.Windows.Forms.TextBox txtRemarks;
        private System.Windows.Forms.Label lblMessage;
        private System.Windows.Forms.Button btnEditPlan;
    }
}
