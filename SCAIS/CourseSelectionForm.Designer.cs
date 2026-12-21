namespace SCAIS
{
    partial class CourseSelectionForm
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
            this.lblAvailableTitle = new System.Windows.Forms.Label();
            this.dgvCourses = new System.Windows.Forms.DataGridView();
            this.colSelect = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.colCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCourse = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCredits = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCategory = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEligibility = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colOfferingID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlSelection = new System.Windows.Forms.Panel();
            this.lblSelectionTitle = new System.Windows.Forms.Label();
            this.lstSelection = new System.Windows.Forms.ListBox();
            this.lblTotal = new System.Windows.Forms.Label();
            this.lblValidation = new System.Windows.Forms.Label();
            this.lblPlanStatus = new System.Windows.Forms.Label();
            this.lblMessage = new System.Windows.Forms.Label();
            this.btnSaveDraft = new System.Windows.Forms.Button();
            this.btnSubmit = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCourses)).BeginInit();
            this.pnlSidebar.SuspendLayout();
            this.pnlTopBar.SuspendLayout();
            this.pnlContent.SuspendLayout();
            this.pnlSelection.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(16, 36, 57);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Size = new System.Drawing.Size(230, 703);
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
            this.btnNavEligible.Location = new System.Drawing.Point(20, 350);
            this.btnNavEligible.Padding = new System.Windows.Forms.Padding(24, 0, 0, 0);
            this.btnNavEligible.Size = new System.Drawing.Size(190, 40);
            this.btnNavEligible.Text = "Eligible courses";
            this.btnNavEligible.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavEligible.UseVisualStyleBackColor = false;
            this.btnNavEligible.Name = "btnNavEligible";
            this.btnNavEligible.TabIndex = 7;
            // 
            // btnNavSelection
            // 
            this.btnNavSelection.BackColor = System.Drawing.Color.FromArgb(34, 61, 86);
            this.btnNavSelection.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavSelection.FlatAppearance.BorderSize = 0;
            this.btnNavSelection.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavSelection.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNavSelection.ForeColor = System.Drawing.Color.White;
            this.btnNavSelection.Location = new System.Drawing.Point(20, 396);
            this.btnNavSelection.Padding = new System.Windows.Forms.Padding(24, 0, 0, 0);
            this.btnNavSelection.Size = new System.Drawing.Size(190, 40);
            this.btnNavSelection.Text = "Course selection";
            this.btnNavSelection.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavSelection.UseVisualStyleBackColor = false;
            this.btnNavSelection.Name = "btnNavSelection";
            this.btnNavSelection.TabIndex = 8;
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
            this.btnNavProgress.Location = new System.Drawing.Point(20, 222);
            this.btnNavProgress.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btnNavProgress.Size = new System.Drawing.Size(190, 40);
            this.btnNavProgress.Text = "My Progress";
            this.btnNavProgress.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavProgress.UseVisualStyleBackColor = false;
            this.btnNavProgress.Name = "btnNavProgress";
            this.btnNavProgress.TabIndex = 5;
            //
            // btnNavReports
            //
            this.btnNavReports.BackColor = System.Drawing.Color.FromArgb(16, 36, 57);
            this.btnNavReports.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavReports.FlatAppearance.BorderSize = 0;
            this.btnNavReports.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavReports.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNavReports.ForeColor = System.Drawing.Color.White;
            this.btnNavReports.Location = new System.Drawing.Point(20, 276);
            this.btnNavReports.Name = "btnNavReports";
            this.btnNavReports.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btnNavReports.Size = new System.Drawing.Size(190, 40);
            this.btnNavReports.TabIndex = 6;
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
            this.lblBreadcrumb.Text = "Student  /  Course selection";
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
            this.pnlContent.Size = new System.Drawing.Size(950, 643);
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
            this.lblTitle.Text = "Course selection";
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
            // lblAvailableTitle
            // 
            this.lblAvailableTitle.AutoSize = true;
            this.lblAvailableTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblAvailableTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAvailableTitle.ForeColor = System.Drawing.Color.FromArgb(22, 39, 61);
            this.lblAvailableTitle.Location = new System.Drawing.Point(32, 96);
            this.lblAvailableTitle.Text = "Available courses";
            this.lblAvailableTitle.Name = "lblAvailableTitle";
            this.lblAvailableTitle.TabIndex = 2;
            // 
            // dgvCourses
            // 
            this.dgvCourses.AllowUserToAddRows = false;
            this.dgvCourses.AllowUserToDeleteRows = false;
            this.dgvCourses.AllowUserToResizeRows = false;
            this.dgvCourses.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.None;
            this.dgvCourses.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.dgvCourses.BackgroundColor = System.Drawing.Color.White;
            this.dgvCourses.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCourses.Location = new System.Drawing.Point(32, 124);
            this.dgvCourses.MultiSelect = false;
            this.dgvCourses.ReadOnly = false;
            this.dgvCourses.RowHeadersVisible = false;
            this.dgvCourses.RowHeadersWidth = 51;
            this.dgvCourses.RowTemplate.Height = 26;
            this.dgvCourses.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCourses.Size = new System.Drawing.Size(590, 360);
            this.dgvCourses.Name = "dgvCourses";
            this.dgvCourses.TabIndex = 3;
            this.dgvCourses.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colSelect,
            this.colCode,
            this.colCourse,
            this.colCredits,
            this.colCategory,
            this.colEligibility,
            this.colOfferingID});
            // 
            // colSelect
            // 
            this.colSelect.HeaderText = "Select";
            this.colSelect.MinimumWidth = 6;
            this.colSelect.Name = "colSelect";
            this.colSelect.ReadOnly = true;
            this.colSelect.Width = 45;
            // 
            // colCode
            // 
            this.colCode.HeaderText = "Code";
            this.colCode.MinimumWidth = 6;
            this.colCode.Name = "colCode";
            this.colCode.DataPropertyName = "CourseCode";
            this.colCode.ReadOnly = true;
            this.colCode.Width = 66;
            // 
            // colCourse
            // 
            this.colCourse.HeaderText = "Course";
            this.colCourse.MinimumWidth = 6;
            this.colCourse.Name = "colCourse";
            this.colCourse.DataPropertyName = "CourseTitle";
            this.colCourse.ReadOnly = true;
            this.colCourse.Width = 161;
            // 
            // colCredits
            // 
            this.colCredits.HeaderText = "Credits";
            this.colCredits.MinimumWidth = 6;
            this.colCredits.Name = "colCredits";
            this.colCredits.DataPropertyName = "Credits";
            this.colCredits.ReadOnly = true;
            this.colCredits.Width = 45;
            // 
            // colCategory
            // 
            this.colCategory.HeaderText = "Category";
            this.colCategory.MinimumWidth = 6;
            this.colCategory.Name = "colCategory";
            this.colCategory.DataPropertyName = "Category";
            this.colCategory.ReadOnly = true;
            this.colCategory.Width = 71;
            // 
            // colEligibility
            // 
            this.colEligibility.HeaderText = "Eligibility";
            this.colEligibility.MinimumWidth = 6;
            this.colEligibility.Name = "colEligibility";
            this.colEligibility.DataPropertyName = "Eligibility";
            this.colEligibility.ReadOnly = true;
            this.colEligibility.Width = 290;
            // 
            // colOfferingID
            // 
            this.colOfferingID.HeaderText = "CourseOfferingID";
            this.colOfferingID.MinimumWidth = 6;
            this.colOfferingID.Name = "colOfferingID";
            this.colOfferingID.DataPropertyName = "CourseOfferingID";
            this.colOfferingID.ReadOnly = true;
            this.colOfferingID.Visible = false;
            this.colOfferingID.FillWeight = 10;
            // 
            // pnlSelection
            // 
            this.pnlSelection.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.pnlSelection.Location = new System.Drawing.Point(642, 96);
            this.pnlSelection.Size = new System.Drawing.Size(276, 388);
            this.pnlSelection.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlSelection.Name = "pnlSelection";
            this.pnlSelection.TabIndex = 4;
            // 
            // lblSelectionTitle
            // 
            this.lblSelectionTitle.AutoSize = true;
            this.lblSelectionTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblSelectionTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSelectionTitle.ForeColor = System.Drawing.Color.FromArgb(22, 39, 61);
            this.lblSelectionTitle.Location = new System.Drawing.Point(14, 12);
            this.lblSelectionTitle.Text = "My selection";
            this.lblSelectionTitle.Name = "lblSelectionTitle";
            this.lblSelectionTitle.TabIndex = 0;
            // 
            // lstSelection
            // 
            this.lstSelection.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lstSelection.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lstSelection.FormattingEnabled = true;
            this.lstSelection.ItemHeight = 17;
            this.lstSelection.Location = new System.Drawing.Point(14, 42);
            this.lstSelection.SelectionMode = System.Windows.Forms.SelectionMode.None;
            this.lstSelection.Size = new System.Drawing.Size(246, 150);
            this.lstSelection.Name = "lstSelection";
            this.lstSelection.TabIndex = 1;
            // 
            // lblTotal
            // 
            this.lblTotal.AutoSize = true;
            this.lblTotal.BackColor = System.Drawing.Color.Transparent;
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotal.ForeColor = System.Drawing.Color.FromArgb(7, 103, 94);
            this.lblTotal.Location = new System.Drawing.Point(14, 200);
            this.lblTotal.Text = "0 courses \u00b7 0 credit hours";
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.TabIndex = 2;
            // 
            // lblValidation
            // 
            this.lblValidation.BackColor = System.Drawing.Color.Transparent;
            this.lblValidation.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblValidation.ForeColor = System.Drawing.Color.FromArgb(80, 99, 121);
            this.lblValidation.Location = new System.Drawing.Point(14, 230);
            this.lblValidation.Size = new System.Drawing.Size(246, 148);
            this.lblValidation.Text = "Tick the courses you want to take.";
            this.lblValidation.Name = "lblValidation";
            this.lblValidation.TabIndex = 3;
            // 
            // lblPlanStatus
            // 
            this.lblPlanStatus.BackColor = System.Drawing.Color.Transparent;
            this.lblPlanStatus.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPlanStatus.ForeColor = System.Drawing.Color.FromArgb(80, 99, 121);
            this.lblPlanStatus.Location = new System.Drawing.Point(32, 502);
            this.lblPlanStatus.Size = new System.Drawing.Size(886, 20);
            this.lblPlanStatus.Text = "Plan status: not started";
            this.lblPlanStatus.Name = "lblPlanStatus";
            this.lblPlanStatus.TabIndex = 5;
            // 
            // lblMessage
            // 
            this.lblMessage.BackColor = System.Drawing.Color.Transparent;
            this.lblMessage.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMessage.ForeColor = System.Drawing.Color.FromArgb(80, 99, 121);
            this.lblMessage.Location = new System.Drawing.Point(32, 528);
            this.lblMessage.Size = new System.Drawing.Size(886, 40);
            this.lblMessage.Text = "";
            this.lblMessage.Name = "lblMessage";
            this.lblMessage.TabIndex = 6;
            // 
            // btnSaveDraft
            // 
            this.btnSaveDraft.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSaveDraft.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveDraft.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSaveDraft.Location = new System.Drawing.Point(628, 584);
            this.btnSaveDraft.Size = new System.Drawing.Size(140, 42);
            this.btnSaveDraft.Text = "Save draft";
            this.btnSaveDraft.UseVisualStyleBackColor = false;
            this.btnSaveDraft.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnSaveDraft.ForeColor = System.Drawing.Color.FromArgb(22, 39, 61);
            this.btnSaveDraft.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(217, 226, 235);
            this.btnSaveDraft.Name = "btnSaveDraft";
            this.btnSaveDraft.TabIndex = 7;
            // 
            // btnSubmit
            // 
            this.btnSubmit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSubmit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSubmit.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSubmit.Location = new System.Drawing.Point(778, 584);
            this.btnSubmit.Size = new System.Drawing.Size(140, 42);
            this.btnSubmit.Text = "Submit plan";
            this.btnSubmit.UseVisualStyleBackColor = false;
            this.btnSubmit.BackColor = System.Drawing.Color.FromArgb(27, 75, 61);
            this.btnSubmit.ForeColor = System.Drawing.Color.White;
            this.btnSubmit.FlatAppearance.BorderSize = 0;
            this.btnSubmit.Name = "btnSubmit";
            this.btnSubmit.TabIndex = 8;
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
            this.pnlContent.Controls.Add(this.lblAvailableTitle);
            this.pnlContent.Controls.Add(this.dgvCourses);
            this.pnlContent.Controls.Add(this.pnlSelection);
            this.pnlSelection.Controls.Add(this.lblSelectionTitle);
            this.pnlSelection.Controls.Add(this.lstSelection);
            this.pnlSelection.Controls.Add(this.lblTotal);
            this.pnlSelection.Controls.Add(this.lblValidation);
            this.pnlContent.Controls.Add(this.lblPlanStatus);
            this.pnlContent.Controls.Add(this.lblMessage);
            this.pnlContent.Controls.Add(this.btnSaveDraft);
            this.pnlContent.Controls.Add(this.btnSubmit);
            // 
            // CourseSelectionForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(242, 245, 248);
            this.ClientSize = new System.Drawing.Size(1180, 703);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlTopBar);
            this.Controls.Add(this.pnlSidebar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "CourseSelectionForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SCAIS | Course Selection";
            this.pnlSidebar.ResumeLayout(false);
            this.pnlSidebar.PerformLayout();
            this.pnlTopBar.ResumeLayout(false);
            this.pnlTopBar.PerformLayout();
            this.pnlContent.ResumeLayout(false);
            this.pnlContent.PerformLayout();
            this.pnlSelection.ResumeLayout(false);
            this.pnlSelection.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCourses)).EndInit();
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
        private System.Windows.Forms.Label lblAvailableTitle;
        private System.Windows.Forms.DataGridView dgvCourses;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colSelect;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCourse;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCredits;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCategory;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEligibility;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOfferingID;
        private System.Windows.Forms.Panel pnlSelection;
        private System.Windows.Forms.Label lblSelectionTitle;
        private System.Windows.Forms.ListBox lstSelection;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Label lblValidation;
        private System.Windows.Forms.Label lblPlanStatus;
        private System.Windows.Forms.Label lblMessage;
        private System.Windows.Forms.Button btnSaveDraft;
        private System.Windows.Forms.Button btnSubmit;
    }
}
