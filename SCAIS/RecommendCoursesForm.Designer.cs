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
            this.btnModifyPlan = new System.Windows.Forms.Button();
            this.btnApprovePlan = new System.Windows.Forms.Button();
            this.btnBackToAdvisees = new System.Windows.Forms.Button();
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
            this.pnlTopBar.Location = new System.Drawing.Point(239, 0);
            this.pnlTopBar.Margin = new System.Windows.Forms.Padding(2);
            this.pnlTopBar.Name = "pnlTopBar";
            this.pnlTopBar.Size = new System.Drawing.Size(941, 60);
            this.pnlTopBar.TabIndex = 10;
            // 
            // lblSemester
            // 
            this.lblSemester.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(237)))), ((int)(((byte)(251)))));
            this.lblSemester.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSemester.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(77)))), ((int)(((byte)(129)))));
            this.lblSemester.Location = new System.Drawing.Point(402, 17);
            this.lblSemester.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblSemester.Name = "lblSemester";
            this.lblSemester.Size = new System.Drawing.Size(134, 24);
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
            this.lblBreadcrumb.Location = new System.Drawing.Point(30, 20);
            this.lblBreadcrumb.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblBreadcrumb.Name = "lblBreadcrumb";
            this.lblBreadcrumb.Size = new System.Drawing.Size(227, 17);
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
            this.btnSignOut.Location = new System.Drawing.Point(774, 8);
            this.btnSignOut.Margin = new System.Windows.Forms.Padding(2);
            this.btnSignOut.Name = "btnSignOut";
            this.btnSignOut.Size = new System.Drawing.Size(88, 42);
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
            this.pnlSidebar.Margin = new System.Windows.Forms.Padding(2);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(239, 703);
            this.pnlSidebar.TabIndex = 9;
            // 
            // lblBrand
            // 
            this.lblBrand.AutoSize = true;
            this.lblBrand.BackColor = System.Drawing.Color.Transparent;
            this.lblBrand.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBrand.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.lblBrand.Location = new System.Drawing.Point(19, 23);
            this.lblBrand.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblBrand.Name = "lblBrand";
            this.lblBrand.Size = new System.Drawing.Size(92, 37);
            this.lblBrand.TabIndex = 0;
            this.lblBrand.Text = "SCAIS";
            // 
            // lblInstitute
            // 
            this.lblInstitute.AutoSize = true;
            this.lblInstitute.BackColor = System.Drawing.Color.Transparent;
            this.lblInstitute.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInstitute.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(226)))), ((int)(((byte)(235)))));
            this.lblInstitute.Location = new System.Drawing.Point(19, 63);
            this.lblInstitute.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblInstitute.Name = "lblInstitute";
            this.lblInstitute.Size = new System.Drawing.Size(168, 13);
            this.lblInstitute.TabIndex = 1;
            this.lblInstitute.Text = "Bahrain Institute of Technology";
            // 
            // lblRole
            // 
            this.lblRole.AutoSize = true;
            this.lblRole.BackColor = System.Drawing.Color.Transparent;
            this.lblRole.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRole.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(226)))), ((int)(((byte)(235)))));
            this.lblRole.Location = new System.Drawing.Point(19, 88);
            this.lblRole.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblRole.Name = "lblRole";
            this.lblRole.Size = new System.Drawing.Size(52, 13);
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
            this.btnNavDashboard.Location = new System.Drawing.Point(19, 115);
            this.btnNavDashboard.Margin = new System.Windows.Forms.Padding(2);
            this.btnNavDashboard.Name = "btnNavDashboard";
            this.btnNavDashboard.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btnNavDashboard.Size = new System.Drawing.Size(178, 41);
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
            this.btnAdviseeReview.Location = new System.Drawing.Point(19, 171);
            this.btnAdviseeReview.Margin = new System.Windows.Forms.Padding(2);
            this.btnAdviseeReview.Name = "btnAdviseeReview";
            this.btnAdviseeReview.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btnAdviseeReview.Size = new System.Drawing.Size(178, 41);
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
            this.btnReports.Location = new System.Drawing.Point(19, 226);
            this.btnReports.Margin = new System.Windows.Forms.Padding(2);
            this.btnReports.Name = "btnReports";
            this.btnReports.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btnReports.Size = new System.Drawing.Size(178, 41);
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
            this.pnlContent.Controls.Add(this.btnModifyPlan);
            this.pnlContent.Controls.Add(this.btnApprovePlan);
            this.pnlContent.Controls.Add(this.btnBackToAdvisees);
            this.pnlContent.Controls.Add(this.pnlRecommendationInfo);
            this.pnlContent.Controls.Add(this.dgvRecommendedCourses);
            this.pnlContent.Controls.Add(this.btnBackToReview);
            this.pnlContent.Controls.Add(this.panel1);
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Location = new System.Drawing.Point(239, 60);
            this.pnlContent.Margin = new System.Windows.Forms.Padding(2);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Size = new System.Drawing.Size(941, 643);
            this.pnlContent.TabIndex = 11;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(39)))), ((int)(((byte)(61)))));
            this.lblTitle.Location = new System.Drawing.Point(32, 28);
            this.lblTitle.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(423, 41);
            this.lblTitle.TabIndex = 16;
            this.lblTitle.Text = "Recommend Eligible Courses";
            // 
            // lblStudentDetails
            // 
            this.lblStudentDetails.AutoSize = true;
            this.lblStudentDetails.BackColor = System.Drawing.Color.Transparent;
            this.lblStudentDetails.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStudentDetails.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(99)))), ((int)(((byte)(121)))));
            this.lblStudentDetails.Location = new System.Drawing.Point(35, 77);
            this.lblStudentDetails.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblStudentDetails.Name = "lblStudentDetails";
            this.lblStudentDetails.Size = new System.Drawing.Size(425, 19);
            this.lblStudentDetails.TabIndex = 17;
            this.lblStudentDetails.Text = "Maya Hassan  ·BIT-24017 · Programming · Semester 2  · 2026/2027";
            // 
            // btnModifyPlan
            // 
            this.btnModifyPlan.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnModifyPlan.Location = new System.Drawing.Point(522, 578);
            this.btnModifyPlan.Margin = new System.Windows.Forms.Padding(2);
            this.btnModifyPlan.Name = "btnModifyPlan";
            this.btnModifyPlan.Size = new System.Drawing.Size(154, 41);
            this.btnModifyPlan.TabIndex = 15;
            this.btnModifyPlan.Text = "Modify plan";
            this.btnModifyPlan.UseVisualStyleBackColor = true;
            // 
            // btnApprovePlan
            // 
            this.btnApprovePlan.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(75)))), ((int)(((byte)(61)))));
            this.btnApprovePlan.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btnApprovePlan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnApprovePlan.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnApprovePlan.ForeColor = System.Drawing.Color.White;
            this.btnApprovePlan.Location = new System.Drawing.Point(680, 578);
            this.btnApprovePlan.Margin = new System.Windows.Forms.Padding(2);
            this.btnApprovePlan.Name = "btnApprovePlan";
            this.btnApprovePlan.Size = new System.Drawing.Size(178, 41);
            this.btnApprovePlan.TabIndex = 14;
            this.btnApprovePlan.Text = "Approve plan";
            this.btnApprovePlan.UseVisualStyleBackColor = false;
            // 
            // btnBackToAdvisees
            // 
            this.btnBackToAdvisees.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBackToAdvisees.Location = new System.Drawing.Point(47, 578);
            this.btnBackToAdvisees.Margin = new System.Windows.Forms.Padding(2);
            this.btnBackToAdvisees.Name = "btnBackToAdvisees";
            this.btnBackToAdvisees.Size = new System.Drawing.Size(154, 41);
            this.btnBackToAdvisees.TabIndex = 13;
            this.btnBackToAdvisees.Text = "Back to advisees";
            this.btnBackToAdvisees.UseVisualStyleBackColor = true;
            // 
            // pnlRecommendationInfo
            // 
            this.pnlRecommendationInfo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(218)))), ((int)(((byte)(242)))), ((int)(((byte)(235)))));
            this.pnlRecommendationInfo.Controls.Add(this.lblInfoDescription);
            this.pnlRecommendationInfo.Controls.Add(this.lblInfoTitle);
            this.pnlRecommendationInfo.Location = new System.Drawing.Point(37, 123);
            this.pnlRecommendationInfo.Name = "pnlRecommendationInfo";
            this.pnlRecommendationInfo.Size = new System.Drawing.Size(821, 67);
            this.pnlRecommendationInfo.TabIndex = 10;
            // 
            // lblInfoDescription
            // 
            this.lblInfoDescription.AutoSize = true;
            this.lblInfoDescription.BackColor = System.Drawing.Color.Transparent;
            this.lblInfoDescription.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInfoDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(99)))), ((int)(((byte)(121)))));
            this.lblInfoDescription.Location = new System.Drawing.Point(10, 27);
            this.lblInfoDescription.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblInfoDescription.Name = "lblInfoDescription";
            this.lblInfoDescription.Size = new System.Drawing.Size(497, 19);
            this.lblInfoDescription.TabIndex = 11;
            this.lblInfoDescription.Text = "Validate recommended courses against completed courses and the current plan.";
            // 
            // lblInfoTitle
            // 
            this.lblInfoTitle.AutoSize = true;
            this.lblInfoTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblInfoTitle.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInfoTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(75)))), ((int)(((byte)(61)))));
            this.lblInfoTitle.Location = new System.Drawing.Point(11, 10);
            this.lblInfoTitle.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblInfoTitle.Name = "lblInfoTitle";
            this.lblInfoTitle.Size = new System.Drawing.Size(364, 17);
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
            this.dgvRecommendedCourses.Location = new System.Drawing.Point(37, 213);
            this.dgvRecommendedCourses.MultiSelect = false;
            this.dgvRecommendedCourses.Name = "dgvRecommendedCourses";
            this.dgvRecommendedCourses.ReadOnly = true;
            this.dgvRecommendedCourses.RowHeadersVisible = false;
            this.dgvRecommendedCourses.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRecommendedCourses.Size = new System.Drawing.Size(825, 163);
            this.dgvRecommendedCourses.TabIndex = 9;
            // 
            // colCourse
            // 
            this.colCourse.FillWeight = 40F;
            this.colCourse.HeaderText = "Course";
            this.colCourse.Name = "colCourse";
            this.colCourse.ReadOnly = true;
            // 
            // colCredits
            // 
            this.colCredits.FillWeight = 10F;
            this.colCredits.HeaderText = "Credits";
            this.colCredits.Name = "colCredits";
            this.colCredits.ReadOnly = true;
            // 
            // colEligibility
            // 
            this.colEligibility.FillWeight = 30F;
            this.colEligibility.HeaderText = "Eligibility";
            this.colEligibility.Name = "colEligibility";
            this.colEligibility.ReadOnly = true;
            // 
            // colAction
            // 
            this.colAction.FillWeight = 20F;
            this.colAction.HeaderText = "Action";
            this.colAction.Name = "colAction";
            this.colAction.ReadOnly = true;
            // 
            // colCourseOfferingID
            // 
            this.colCourseOfferingID.HeaderText = "CourseOfferingID";
            this.colCourseOfferingID.Name = "colCourseOfferingID";
            this.colCourseOfferingID.ReadOnly = true;
            this.colCourseOfferingID.Visible = false;
            // 
            // btnBackToReview
            // 
            this.btnBackToReview.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBackToReview.Location = new System.Drawing.Point(37, 394);
            this.btnBackToReview.Margin = new System.Windows.Forms.Padding(2);
            this.btnBackToReview.Name = "btnBackToReview";
            this.btnBackToReview.Size = new System.Drawing.Size(154, 41);
            this.btnBackToReview.TabIndex = 8;
            this.btnBackToReview.Text = "Back to review";
            this.btnBackToReview.UseVisualStyleBackColor = true;
            // 
            // panel1
            // 
            this.panel1.Location = new System.Drawing.Point(-133, -71);
            this.panel1.Margin = new System.Windows.Forms.Padding(2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(150, 81);
            this.panel1.TabIndex = 6;
            // 
            // RecommendCoursesForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1180, 703);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlTopBar);
            this.Controls.Add(this.pnlSidebar);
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
        private System.Windows.Forms.Button btnModifyPlan;
        private System.Windows.Forms.Button btnApprovePlan;
        private System.Windows.Forms.Button btnBackToAdvisees;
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
    }
}