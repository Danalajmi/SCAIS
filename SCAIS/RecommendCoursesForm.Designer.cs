namespace SCAIS
{
    partial class RecommendCoursesForm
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
            this.pnlTopBar = new System.Windows.Forms.Panel();
            this.lblSemester = new System.Windows.Forms.Label();
            this.lblBreadcrumb = new System.Windows.Forms.Label();
            this.btnSignOut = new System.Windows.Forms.Button();
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.lblBrand = new System.Windows.Forms.Label();
            this.lblInstitute = new System.Windows.Forms.Label();
            this.lblRole = new System.Windows.Forms.Label();
            this.btnNavDashboard = new System.Windows.Forms.Button();
            this.btnAdviseeReview = new System.Windows.Forms.Button();
            this.btnReports = new System.Windows.Forms.Button();
            this.pnlContent = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblStudentDetails = new System.Windows.Forms.Label();
            this.pnlRecommendationInfo = new System.Windows.Forms.Panel();
            this.lblInfoDescription = new System.Windows.Forms.Label();
            this.lblInfoTitle = new System.Windows.Forms.Label();
            this.dgvRecommendedCourses = new System.Windows.Forms.DataGridView();
            this.colCourse = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCredits = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEligibility = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAction = new System.Windows.Forms.DataGridViewButtonColumn();
            this.colCourseOfferingID = new System.Windows.Forms.DataGridViewButtonColumn();
            this.btnBackToReview = new System.Windows.Forms.Button();
            this.lblSelectedCount = new System.Windows.Forms.Label();
            this.lblRecommendedCredits = new System.Windows.Forms.Label();
            this.btnReviewRevisedPlan = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.pnlTopBar.SuspendLayout();
            this.pnlSidebar.SuspendLayout();
            this.pnlContent.SuspendLayout();
            this.pnlRecommendationInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecommendedCourses)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlTopBar
            // 
            this.pnlTopBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlTopBar.Controls.Add(this.lblSemester);
            this.pnlTopBar.Controls.Add(this.lblBreadcrumb);
            this.pnlTopBar.Controls.Add(this.btnSignOut);
            this.pnlTopBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopBar.Location = new System.Drawing.Point(319, 0);
            this.pnlTopBar.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pnlTopBar.Name = "pnlTopBar";
            this.pnlTopBar.Size = new System.Drawing.Size(1254, 74);
            this.pnlTopBar.TabIndex = 10;
            // 
            // lblSemester
            // 
            this.lblSemester.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(237)))), ((int)(((byte)(251)))));
            this.lblSemester.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSemester.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(77)))), ((int)(((byte)(129)))));
            this.lblSemester.Location = new System.Drawing.Point(536, 21);
            this.lblSemester.Name = "lblSemester";
            this.lblSemester.Size = new System.Drawing.Size(179, 30);
            this.lblSemester.TabIndex = 3;
            this.lblSemester.Text = "Semester 2 · 2026/27";
            this.lblSemester.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblBreadcrumb
            // 
            this.lblBreadcrumb.AutoSize = true;
            this.lblBreadcrumb.BackColor = System.Drawing.Color.Transparent;
            this.lblBreadcrumb.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBreadcrumb.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(99)))), ((int)(((byte)(121)))));
            this.lblBreadcrumb.Location = new System.Drawing.Point(40, 25);
            this.lblBreadcrumb.Name = "lblBreadcrumb";
            this.lblBreadcrumb.Size = new System.Drawing.Size(271, 21);
            this.lblBreadcrumb.TabIndex = 0;
            this.lblBreadcrumb.Text = "Academic Advising  /  Advisee Review";
            // 
            // btnSignOut
            // 
            this.btnSignOut.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnSignOut.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSignOut.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(226)))), ((int)(((byte)(235)))));
            this.btnSignOut.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSignOut.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSignOut.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(39)))), ((int)(((byte)(61)))));
            this.btnSignOut.Location = new System.Drawing.Point(1032, 10);
            this.btnSignOut.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnSignOut.Name = "btnSignOut";
            this.btnSignOut.Size = new System.Drawing.Size(117, 52);
            this.btnSignOut.TabIndex = 2;
            this.btnSignOut.Text = "Sign out";
            this.btnSignOut.UseVisualStyleBackColor = false;
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(36)))), ((int)(((byte)(57)))));
            this.pnlSidebar.Controls.Add(this.lblBrand);
            this.pnlSidebar.Controls.Add(this.lblInstitute);
            this.pnlSidebar.Controls.Add(this.lblRole);
            this.pnlSidebar.Controls.Add(this.btnNavDashboard);
            this.pnlSidebar.Controls.Add(this.btnAdviseeReview);
            this.pnlSidebar.Controls.Add(this.btnReports);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Location = new System.Drawing.Point(0, 0);
            this.pnlSidebar.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(319, 865);
            this.pnlSidebar.TabIndex = 9;
            // 
            // lblBrand
            // 
            this.lblBrand.AutoSize = true;
            this.lblBrand.BackColor = System.Drawing.Color.Transparent;
            this.lblBrand.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBrand.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.lblBrand.Location = new System.Drawing.Point(25, 28);
            this.lblBrand.Name = "lblBrand";
            this.lblBrand.Size = new System.Drawing.Size(114, 46);
            this.lblBrand.TabIndex = 0;
            this.lblBrand.Text = "SCAIS";
            // 
            // lblInstitute
            // 
            this.lblInstitute.AutoSize = true;
            this.lblInstitute.BackColor = System.Drawing.Color.Transparent;
            this.lblInstitute.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInstitute.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(226)))), ((int)(((byte)(235)))));
            this.lblInstitute.Location = new System.Drawing.Point(25, 78);
            this.lblInstitute.Name = "lblInstitute";
            this.lblInstitute.Size = new System.Drawing.Size(199, 19);
            this.lblInstitute.TabIndex = 1;
            this.lblInstitute.Text = "Bahrain Institute of Technology";
            // 
            // lblRole
            // 
            this.lblRole.AutoSize = true;
            this.lblRole.BackColor = System.Drawing.Color.Transparent;
            this.lblRole.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRole.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(226)))), ((int)(((byte)(235)))));
            this.lblRole.Location = new System.Drawing.Point(25, 108);
            this.lblRole.Name = "lblRole";
            this.lblRole.Size = new System.Drawing.Size(66, 19);
            this.lblRole.TabIndex = 2;
            this.lblRole.Text = "ADVISER";
            // 
            // btnNavDashboard
            // 
            this.btnNavDashboard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(36)))), ((int)(((byte)(57)))));
            this.btnNavDashboard.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavDashboard.FlatAppearance.BorderSize = 0;
            this.btnNavDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavDashboard.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNavDashboard.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnNavDashboard.Location = new System.Drawing.Point(25, 142);
            this.btnNavDashboard.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnNavDashboard.Name = "btnNavDashboard";
            this.btnNavDashboard.Padding = new System.Windows.Forms.Padding(13, 0, 0, 0);
            this.btnNavDashboard.Size = new System.Drawing.Size(237, 50);
            this.btnNavDashboard.TabIndex = 3;
            this.btnNavDashboard.Text = "Dashboard";
            this.btnNavDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavDashboard.UseVisualStyleBackColor = false;
            // 
            // btnAdviseeReview
            // 
            this.btnAdviseeReview.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(61)))), ((int)(((byte)(86)))));
            this.btnAdviseeReview.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAdviseeReview.FlatAppearance.BorderSize = 0;
            this.btnAdviseeReview.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdviseeReview.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAdviseeReview.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(226)))), ((int)(((byte)(235)))));
            this.btnAdviseeReview.Location = new System.Drawing.Point(25, 210);
            this.btnAdviseeReview.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnAdviseeReview.Name = "btnAdviseeReview";
            this.btnAdviseeReview.Padding = new System.Windows.Forms.Padding(13, 0, 0, 0);
            this.btnAdviseeReview.Size = new System.Drawing.Size(237, 50);
            this.btnAdviseeReview.TabIndex = 4;
            this.btnAdviseeReview.Text = "Advisee Review";
            this.btnAdviseeReview.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAdviseeReview.UseVisualStyleBackColor = false;
            // 
            // btnReports
            // 
            this.btnReports.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(36)))), ((int)(((byte)(57)))));
            this.btnReports.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReports.FlatAppearance.BorderSize = 0;
            this.btnReports.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReports.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReports.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(226)))), ((int)(((byte)(235)))));
            this.btnReports.Location = new System.Drawing.Point(25, 278);
            this.btnReports.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnReports.Name = "btnReports";
            this.btnReports.Padding = new System.Windows.Forms.Padding(13, 0, 0, 0);
            this.btnReports.Size = new System.Drawing.Size(237, 50);
            this.btnReports.TabIndex = 5;
            this.btnReports.Text = "Reports";
            this.btnReports.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnReports.UseVisualStyleBackColor = false;
            // 
            // pnlContent
            // 
            this.pnlContent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(245)))), ((int)(((byte)(248)))));
            this.pnlContent.Controls.Add(this.lblTitle);
            this.pnlContent.Controls.Add(this.lblStudentDetails);
            this.pnlContent.Controls.Add(this.pnlRecommendationInfo);
            this.pnlContent.Controls.Add(this.dgvRecommendedCourses);
            this.pnlContent.Controls.Add(this.btnBackToReview);
            this.pnlContent.Controls.Add(this.lblSelectedCount);
            this.pnlContent.Controls.Add(this.lblRecommendedCredits);
            this.pnlContent.Controls.Add(this.btnReviewRevisedPlan);
            this.pnlContent.Controls.Add(this.panel1);
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Location = new System.Drawing.Point(319, 74);
            this.pnlContent.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Size = new System.Drawing.Size(1254, 791);
            this.pnlContent.TabIndex = 11;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(39)))), ((int)(((byte)(61)))));
            this.lblTitle.Location = new System.Drawing.Point(43, 34);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(524, 50);
            this.lblTitle.TabIndex = 16;
            this.lblTitle.Text = "Recommend Eligible Courses";
            // 
            // lblStudentDetails
            // 
            this.lblStudentDetails.AutoSize = true;
            this.lblStudentDetails.BackColor = System.Drawing.Color.Transparent;
            this.lblStudentDetails.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStudentDetails.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(99)))), ((int)(((byte)(121)))));
            this.lblStudentDetails.Location = new System.Drawing.Point(47, 95);
            this.lblStudentDetails.Name = "lblStudentDetails";
            this.lblStudentDetails.Size = new System.Drawing.Size(515, 23);
            this.lblStudentDetails.TabIndex = 17;
            this.lblStudentDetails.Text = "Maya Hassan  ·BIT-24017 · Programming · Semester 2  · 2026/2027";
            // 
            // pnlRecommendationInfo
            // 
            this.pnlRecommendationInfo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(218)))), ((int)(((byte)(242)))), ((int)(((byte)(235)))));
            this.pnlRecommendationInfo.Controls.Add(this.lblInfoDescription);
            this.pnlRecommendationInfo.Controls.Add(this.lblInfoTitle);
            this.pnlRecommendationInfo.Location = new System.Drawing.Point(49, 151);
            this.pnlRecommendationInfo.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlRecommendationInfo.Name = "pnlRecommendationInfo";
            this.pnlRecommendationInfo.Size = new System.Drawing.Size(1095, 82);
            this.pnlRecommendationInfo.TabIndex = 10;
            // 
            // lblInfoDescription
            // 
            this.lblInfoDescription.AutoSize = true;
            this.lblInfoDescription.BackColor = System.Drawing.Color.Transparent;
            this.lblInfoDescription.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInfoDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(99)))), ((int)(((byte)(121)))));
            this.lblInfoDescription.Location = new System.Drawing.Point(13, 33);
            this.lblInfoDescription.Name = "lblInfoDescription";
            this.lblInfoDescription.Size = new System.Drawing.Size(623, 23);
            this.lblInfoDescription.TabIndex = 11;
            this.lblInfoDescription.Text = "Validate recommended courses against completed courses and the current plan.";
            // 
            // lblInfoTitle
            // 
            this.lblInfoTitle.AutoSize = true;
            this.lblInfoTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblInfoTitle.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInfoTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(75)))), ((int)(((byte)(61)))));
            this.lblInfoTitle.Location = new System.Drawing.Point(15, 12);
            this.lblInfoTitle.Name = "lblInfoTitle";
            this.lblInfoTitle.Size = new System.Drawing.Size(472, 23);
            this.lblInfoTitle.TabIndex = 11;
            this.lblInfoTitle.Text = "Recommendations that use the student\'s academic record";
            // 
            // dgvRecommendedCourses
            // 
            this.dgvRecommendedCourses.AllowUserToAddRows = false;
            this.dgvRecommendedCourses.AllowUserToDeleteRows = false;
            this.dgvRecommendedCourses.AllowUserToResizeRows = false;
            this.dgvRecommendedCourses.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRecommendedCourses.BackgroundColor = System.Drawing.Color.White;
            this.dgvRecommendedCourses.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRecommendedCourses.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colCourse,
            this.colCredits,
            this.colEligibility,
            this.colAction,
            this.colCourseOfferingID});
            this.dgvRecommendedCourses.Location = new System.Drawing.Point(49, 262);
            this.dgvRecommendedCourses.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dgvRecommendedCourses.MultiSelect = false;
            this.dgvRecommendedCourses.Name = "dgvRecommendedCourses";
            this.dgvRecommendedCourses.ReadOnly = true;
            this.dgvRecommendedCourses.RowHeadersVisible = false;
            this.dgvRecommendedCourses.RowHeadersWidth = 51;
            this.dgvRecommendedCourses.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRecommendedCourses.Size = new System.Drawing.Size(1100, 357);
            this.dgvRecommendedCourses.TabIndex = 9;
            // 
            // colCourse
            // 
            this.colCourse.FillWeight = 40F;
            this.colCourse.HeaderText = "Course";
            this.colCourse.MinimumWidth = 6;
            this.colCourse.Name = "colCourse";
            this.colCourse.ReadOnly = true;
            // 
            // colCredits
            // 
            this.colCredits.FillWeight = 10F;
            this.colCredits.HeaderText = "Credits";
            this.colCredits.MinimumWidth = 6;
            this.colCredits.Name = "colCredits";
            this.colCredits.ReadOnly = true;
            // 
            // colEligibility
            // 
            this.colEligibility.FillWeight = 30F;
            this.colEligibility.HeaderText = "Eligibility";
            this.colEligibility.MinimumWidth = 6;
            this.colEligibility.Name = "colEligibility";
            this.colEligibility.ReadOnly = true;
            // 
            // colAction
            // 
            this.colAction.FillWeight = 20F;
            this.colAction.HeaderText = "Action";
            this.colAction.MinimumWidth = 6;
            this.colAction.Name = "colAction";
            this.colAction.ReadOnly = true;
            // 
            // colCourseOfferingID
            // 
            this.colCourseOfferingID.HeaderText = "CourseOfferingID";
            this.colCourseOfferingID.MinimumWidth = 6;
            this.colCourseOfferingID.Name = "colCourseOfferingID";
            this.colCourseOfferingID.ReadOnly = true;
            this.colCourseOfferingID.Visible = false;
            // 
            // btnBackToReview
            // 
            this.btnBackToReview.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBackToReview.Location = new System.Drawing.Point(49, 625);
            this.btnBackToReview.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnBackToReview.Name = "btnBackToReview";
            this.btnBackToReview.Size = new System.Drawing.Size(205, 50);
            this.btnBackToReview.TabIndex = 8;
            this.btnBackToReview.Text = "Back to review";
            this.btnBackToReview.UseVisualStyleBackColor = true;
            this.btnBackToReview.Click += new System.EventHandler(this.btnBackToReview_Click_1);
            //
            // lblSelectedCount
            //
            this.lblSelectedCount.AutoSize = true;
            this.lblSelectedCount.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSelectedCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(75)))), ((int)(((byte)(61)))));
            this.lblSelectedCount.Location = new System.Drawing.Point(280, 640);
            this.lblSelectedCount.Name = "lblSelectedCount";
            this.lblSelectedCount.Size = new System.Drawing.Size(143, 21);
            this.lblSelectedCount.TabIndex = 18;
            this.lblSelectedCount.Text = "Selected courses: 0";
            //
            // lblRecommendedCredits
            //
            this.lblRecommendedCredits.AutoSize = true;
            this.lblRecommendedCredits.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRecommendedCredits.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(75)))), ((int)(((byte)(61)))));
            this.lblRecommendedCredits.Location = new System.Drawing.Point(490, 640);
            this.lblRecommendedCredits.Name = "lblRecommendedCredits";
            this.lblRecommendedCredits.Size = new System.Drawing.Size(182, 21);
            this.lblRecommendedCredits.TabIndex = 19;
            this.lblRecommendedCredits.Text = "Recommended credits: 0";
            //
            // btnReviewRevisedPlan
            //
            this.btnReviewRevisedPlan.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(75)))), ((int)(((byte)(61)))));
            this.btnReviewRevisedPlan.Enabled = false;
            this.btnReviewRevisedPlan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReviewRevisedPlan.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReviewRevisedPlan.ForeColor = System.Drawing.Color.White;
            this.btnReviewRevisedPlan.Location = new System.Drawing.Point(944, 625);
            this.btnReviewRevisedPlan.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnReviewRevisedPlan.Name = "btnReviewRevisedPlan";
            this.btnReviewRevisedPlan.Size = new System.Drawing.Size(205, 50);
            this.btnReviewRevisedPlan.TabIndex = 20;
            this.btnReviewRevisedPlan.Text = "Review revised plan";
            this.btnReviewRevisedPlan.UseVisualStyleBackColor = false;
            this.btnReviewRevisedPlan.Click += new System.EventHandler(this.btnReviewRevisedPlan_Click);
            //
            // panel1
            // 
            this.panel1.Location = new System.Drawing.Point(-177, -87);
            this.panel1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(200, 100);
            this.panel1.TabIndex = 6;
            // 
            // RecommendCoursesForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1573, 865);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlTopBar);
            this.Controls.Add(this.pnlSidebar);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "RecommendCoursesForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SCAIS - Recommend Courses";
            this.Load += new System.EventHandler(this.RecommendCourseForm_Load);
            this.pnlTopBar.ResumeLayout(false);
            this.pnlTopBar.PerformLayout();
            this.pnlSidebar.ResumeLayout(false);
            this.pnlSidebar.PerformLayout();
            this.pnlContent.ResumeLayout(false);
            this.pnlContent.PerformLayout();
            this.pnlRecommendationInfo.ResumeLayout(false);
            this.pnlRecommendationInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecommendedCourses)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlTopBar;
        private System.Windows.Forms.Label lblSemester;
        private System.Windows.Forms.Label lblBreadcrumb;
        private System.Windows.Forms.Button btnSignOut;
        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Label lblBrand;
        private System.Windows.Forms.Label lblInstitute;
        private System.Windows.Forms.Label lblRole;
        private System.Windows.Forms.Button btnNavDashboard;
        private System.Windows.Forms.Button btnAdviseeReview;
        private System.Windows.Forms.Button btnReports;
        private System.Windows.Forms.Panel pnlContent;
        private System.Windows.Forms.Panel pnlRecommendationInfo;
        private System.Windows.Forms.Label lblInfoDescription;
        private System.Windows.Forms.Label lblInfoTitle;
        private System.Windows.Forms.DataGridView dgvRecommendedCourses;
        private System.Windows.Forms.Button btnBackToReview;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblStudentDetails;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCourse;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCredits;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEligibility;
        private System.Windows.Forms.DataGridViewButtonColumn colAction;
        private System.Windows.Forms.DataGridViewButtonColumn colCourseOfferingID;
        private System.Windows.Forms.Label lblSelectedCount;
        private System.Windows.Forms.Label lblRecommendedCredits;
        private System.Windows.Forms.Button btnReviewRevisedPlan;
    }
}