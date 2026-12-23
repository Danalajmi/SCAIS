namespace SCAIS
{
    partial class ReviewCoursePlanForm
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
            this.pnlContent = new System.Windows.Forms.Panel();
            this.btnModifyPlan = new System.Windows.Forms.Button();
            this.btnReturnForRevision = new System.Windows.Forms.Button();
            this.btnApprovePlan = new System.Windows.Forms.Button();
            this.btnBackToAdvisees = new System.Windows.Forms.Button();
            this.btnRecommendCourses = new System.Windows.Forms.Button();
            this.pnlCourseDetails = new System.Windows.Forms.Panel();
            this.pnlAdviserRemarks = new System.Windows.Forms.Panel();
            this.txtAdviserRemarks = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.pnlStudentInfo = new System.Windows.Forms.Panel();
            this.lblStudentDetails = new System.Windows.Forms.Label();
            this.lblStudentName = new System.Windows.Forms.Label();
            this.dgvSubmittedCourses = new System.Windows.Forms.DataGridView();
            this.colCourse = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCredits = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colValidation = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDecision = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnViewAcademicRecord = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblAdviserDetails = new System.Windows.Forms.Label();
            this.pnlTopBar = new System.Windows.Forms.Panel();
            this.lblBreadcrumb = new System.Windows.Forms.Label();
            this.btnSignOut = new System.Windows.Forms.Button();
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.lblBrand = new System.Windows.Forms.Label();
            this.lblInstitute = new System.Windows.Forms.Label();
            this.lblRole = new System.Windows.Forms.Label();
            this.btnNavDashboard = new System.Windows.Forms.Button();
            this.btnAdviseeReview = new System.Windows.Forms.Button();
            this.pnlContent.SuspendLayout();
            this.pnlAdviserRemarks.SuspendLayout();
            this.pnlStudentInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSubmittedCourses)).BeginInit();
            this.pnlTopBar.SuspendLayout();
            this.pnlSidebar.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlContent
            // 
            this.pnlContent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(245)))), ((int)(((byte)(248)))));
            this.pnlContent.Controls.Add(this.btnModifyPlan);
            this.pnlContent.Controls.Add(this.btnReturnForRevision);
            this.pnlContent.Controls.Add(this.btnApprovePlan);
            this.pnlContent.Controls.Add(this.btnBackToAdvisees);
            this.pnlContent.Controls.Add(this.btnRecommendCourses);
            this.pnlContent.Controls.Add(this.pnlCourseDetails);
            this.pnlContent.Controls.Add(this.pnlAdviserRemarks);
            this.pnlContent.Controls.Add(this.pnlStudentInfo);
            this.pnlContent.Controls.Add(this.dgvSubmittedCourses);
            this.pnlContent.Controls.Add(this.panel1);
            this.pnlContent.Controls.Add(this.lblTitle);
            this.pnlContent.Controls.Add(this.lblAdviserDetails);
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Location = new System.Drawing.Point(239, 60);
            this.pnlContent.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Size = new System.Drawing.Size(941, 720);
            this.pnlContent.TabIndex = 9;
            // 
            // btnModifyPlan
            // 
            this.btnModifyPlan.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnModifyPlan.Location = new System.Drawing.Point(190, 572);
            this.btnModifyPlan.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnModifyPlan.Name = "btnModifyPlan";
            this.btnModifyPlan.Size = new System.Drawing.Size(103, 45);
            this.btnModifyPlan.TabIndex = 17;
            this.btnModifyPlan.Text = "Modify plan";
            this.btnModifyPlan.UseVisualStyleBackColor = true;
            this.btnModifyPlan.Click += new System.EventHandler(this.btnModifyPlan_Click);
            // 
            // btnReturnForRevision
            // 
            this.btnReturnForRevision.Enabled = false;
            this.btnReturnForRevision.Location = new System.Drawing.Point(591, 572);
            this.btnReturnForRevision.Name = "btnReturnForRevision";
            this.btnReturnForRevision.Size = new System.Drawing.Size(143, 45);
            this.btnReturnForRevision.TabIndex = 18;
            this.btnReturnForRevision.Text = "Return for revision";
            this.btnReturnForRevision.Click += new System.EventHandler(this.btnReturnForRevision_Click);
            // 
            // btnApprovePlan
            // 
            this.btnApprovePlan.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(75)))), ((int)(((byte)(61)))));
            this.btnApprovePlan.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btnApprovePlan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnApprovePlan.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnApprovePlan.ForeColor = System.Drawing.Color.White;
            this.btnApprovePlan.Location = new System.Drawing.Point(741, 572);
            this.btnApprovePlan.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnApprovePlan.Name = "btnApprovePlan";
            this.btnApprovePlan.Size = new System.Drawing.Size(117, 45);
            this.btnApprovePlan.TabIndex = 19;
            this.btnApprovePlan.Text = "Approve plan";
            this.btnApprovePlan.UseVisualStyleBackColor = false;
            this.btnApprovePlan.EnabledChanged += new System.EventHandler(this.btnApprovePlan_EnabledChanged);
            this.btnApprovePlan.Click += new System.EventHandler(this.btnApprovePlan_Click);
            // 
            // btnBackToAdvisees
            // 
            this.btnBackToAdvisees.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBackToAdvisees.Location = new System.Drawing.Point(741, 42);
            this.btnBackToAdvisees.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnBackToAdvisees.Name = "btnBackToAdvisees";
            this.btnBackToAdvisees.Size = new System.Drawing.Size(123, 45);
            this.btnBackToAdvisees.TabIndex = 14;
            this.btnBackToAdvisees.Text = "Back to advisees";
            this.btnBackToAdvisees.UseVisualStyleBackColor = true;
            this.btnBackToAdvisees.Click += new System.EventHandler(this.btnBackToAdvisees_Click);
            // 
            // btnRecommendCourses
            // 
            this.btnRecommendCourses.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRecommendCourses.Location = new System.Drawing.Point(37, 572);
            this.btnRecommendCourses.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnRecommendCourses.Name = "btnRecommendCourses";
            this.btnRecommendCourses.Size = new System.Drawing.Size(147, 45);
            this.btnRecommendCourses.TabIndex = 16;
            this.btnRecommendCourses.Text = "Recommend courses";
            this.btnRecommendCourses.UseVisualStyleBackColor = true;
            this.btnRecommendCourses.Click += new System.EventHandler(this.btnRecommendCourses_Click);
            // 
            // pnlCourseDetails
            // 
            this.pnlCourseDetails.BackColor = System.Drawing.Color.White;
            this.pnlCourseDetails.Location = new System.Drawing.Point(580, 236);
            this.pnlCourseDetails.Name = "pnlCourseDetails";
            this.pnlCourseDetails.Size = new System.Drawing.Size(278, 313);
            this.pnlCourseDetails.TabIndex = 20;
            // 
            // pnlAdviserRemarks
            // 
            this.pnlAdviserRemarks.BackColor = System.Drawing.Color.White;
            this.pnlAdviserRemarks.Controls.Add(this.txtAdviserRemarks);
            this.pnlAdviserRemarks.Controls.Add(this.label1);
            this.pnlAdviserRemarks.Location = new System.Drawing.Point(37, 436);
            this.pnlAdviserRemarks.Margin = new System.Windows.Forms.Padding(4);
            this.pnlAdviserRemarks.Name = "pnlAdviserRemarks";
            this.pnlAdviserRemarks.Size = new System.Drawing.Size(528, 113);
            this.pnlAdviserRemarks.TabIndex = 11;
            // 
            // txtAdviserRemarks
            // 
            this.txtAdviserRemarks.BackColor = System.Drawing.Color.WhiteSmoke;
            this.txtAdviserRemarks.Location = new System.Drawing.Point(12, 45);
            this.txtAdviserRemarks.Margin = new System.Windows.Forms.Padding(4);
            this.txtAdviserRemarks.MaxLength = 1500;
            this.txtAdviserRemarks.Multiline = true;
            this.txtAdviserRemarks.Name = "txtAdviserRemarks";
            this.txtAdviserRemarks.Size = new System.Drawing.Size(502, 48);
            this.txtAdviserRemarks.TabIndex = 13;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(39)))), ((int)(((byte)(61)))));
            this.label1.Location = new System.Drawing.Point(7, 11);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(110, 17);
            this.label1.TabIndex = 12;
            this.label1.Text = "Adviser Remarks";
            // 
            // pnlStudentInfo
            // 
            this.pnlStudentInfo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(218)))), ((int)(((byte)(242)))), ((int)(((byte)(235)))));
            this.pnlStudentInfo.Controls.Add(this.lblStudentDetails);
            this.pnlStudentInfo.Controls.Add(this.lblStudentName);
            this.pnlStudentInfo.Controls.Add(this.btnViewAcademicRecord);
            this.pnlStudentInfo.Location = new System.Drawing.Point(37, 136);
            this.pnlStudentInfo.Margin = new System.Windows.Forms.Padding(4);
            this.pnlStudentInfo.Name = "pnlStudentInfo";
            this.pnlStudentInfo.Size = new System.Drawing.Size(821, 74);
            this.pnlStudentInfo.TabIndex = 10;
            // 
            // lblStudentDetails
            // 
            this.lblStudentDetails.AutoSize = true;
            this.lblStudentDetails.BackColor = System.Drawing.Color.Transparent;
            this.lblStudentDetails.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStudentDetails.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(99)))), ((int)(((byte)(121)))));
            this.lblStudentDetails.Location = new System.Drawing.Point(10, 34);
            this.lblStudentDetails.Name = "lblStudentDetails";
            this.lblStudentDetails.Size = new System.Drawing.Size(436, 19);
            this.lblStudentDetails.TabIndex = 11;
            this.lblStudentDetails.Text = "Programming  · 45 credits completed  · Submitted 10 December 2026";
            // 
            // lblStudentName
            // 
            this.lblStudentName.AutoSize = true;
            this.lblStudentName.BackColor = System.Drawing.Color.Transparent;
            this.lblStudentName.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStudentName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(75)))), ((int)(((byte)(61)))));
            this.lblStudentName.Location = new System.Drawing.Point(11, 11);
            this.lblStudentName.Name = "lblStudentName";
            this.lblStudentName.Size = new System.Drawing.Size(153, 17);
            this.lblStudentName.TabIndex = 11;
            this.lblStudentName.Text = "Maya Hassan BIT-24017";
            // 
            // dgvSubmittedCourses
            // 
            this.dgvSubmittedCourses.AllowUserToAddRows = false;
            this.dgvSubmittedCourses.AllowUserToDeleteRows = false;
            this.dgvSubmittedCourses.AllowUserToResizeRows = false;
            this.dgvSubmittedCourses.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSubmittedCourses.BackgroundColor = System.Drawing.Color.White;
            this.dgvSubmittedCourses.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSubmittedCourses.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colCourse,
            this.colCredits,
            this.colValidation,
            this.colDecision});
            this.dgvSubmittedCourses.Location = new System.Drawing.Point(37, 236);
            this.dgvSubmittedCourses.Margin = new System.Windows.Forms.Padding(4);
            this.dgvSubmittedCourses.MultiSelect = false;
            this.dgvSubmittedCourses.Name = "dgvSubmittedCourses";
            this.dgvSubmittedCourses.ReadOnly = true;
            this.dgvSubmittedCourses.RowHeadersVisible = false;
            this.dgvSubmittedCourses.RowHeadersWidth = 51;
            this.dgvSubmittedCourses.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSubmittedCourses.Size = new System.Drawing.Size(528, 185);
            this.dgvSubmittedCourses.TabIndex = 9;
            this.dgvSubmittedCourses.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dvgSubmittedCourses_CellContentClick);
            // 
            // colCourse
            // 
            this.colCourse.FillWeight = 40F;
            this.colCourse.HeaderText = "PROPOSED COURSE";
            this.colCourse.MinimumWidth = 6;
            this.colCourse.Name = "colCourse";
            this.colCourse.ReadOnly = true;
            // 
            // colCredits
            // 
            this.colCredits.FillWeight = 10F;
            this.colCredits.HeaderText = "CREDITS";
            this.colCredits.MinimumWidth = 6;
            this.colCredits.Name = "colCredits";
            this.colCredits.ReadOnly = true;
            // 
            // colValidation
            // 
            this.colValidation.FillWeight = 20F;
            this.colValidation.HeaderText = "VALIDATION";
            this.colValidation.MinimumWidth = 6;
            this.colValidation.Name = "colValidation";
            this.colValidation.ReadOnly = true;
            // 
            // colDecision
            // 
            this.colDecision.FillWeight = 30F;
            this.colDecision.HeaderText = "ADVISER DECISION";
            this.colDecision.MinimumWidth = 6;
            this.colDecision.Name = "colDecision";
            this.colDecision.ReadOnly = true;
            // 
            // btnViewAcademicRecord
            // 
            this.btnViewAcademicRecord.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnViewAcademicRecord.Location = new System.Drawing.Point(635, 15);
            this.btnViewAcademicRecord.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnViewAcademicRecord.Name = "btnViewAcademicRecord";
            this.btnViewAcademicRecord.Size = new System.Drawing.Size(153, 45);
            this.btnViewAcademicRecord.TabIndex = 15;
            this.btnViewAcademicRecord.Text = "View academic record";
            this.btnViewAcademicRecord.UseVisualStyleBackColor = true;
            this.btnViewAcademicRecord.Click += new System.EventHandler(this.btnViewAcademicRecord_Click);
            // 
            // panel1
            // 
            this.panel1.Location = new System.Drawing.Point(-133, -78);
            this.panel1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(150, 90);
            this.panel1.TabIndex = 6;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 31F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(39)))), ((int)(((byte)(61)))));
            this.lblTitle.Location = new System.Drawing.Point(30, 35);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(304, 42);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Review Course Plan";
            // 
            // lblAdviserDetails
            // 
            this.lblAdviserDetails.AutoSize = true;
            this.lblAdviserDetails.BackColor = System.Drawing.Color.Transparent;
            this.lblAdviserDetails.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAdviserDetails.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(99)))), ((int)(((byte)(121)))));
            this.lblAdviserDetails.Location = new System.Drawing.Point(30, 88);
            this.lblAdviserDetails.Name = "lblAdviserDetails";
            this.lblAdviserDetails.Size = new System.Drawing.Size(380, 19);
            this.lblAdviserDetails.TabIndex = 1;
            this.lblAdviserDetails.Text = "Dr Samira Ali  · Assigned advisees  · Semester 2  · 2026/2027";
            // 
            // pnlTopBar
            // 
            this.pnlTopBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlTopBar.Controls.Add(this.lblBreadcrumb);
            this.pnlTopBar.Controls.Add(this.btnSignOut);
            this.pnlTopBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopBar.Location = new System.Drawing.Point(239, 0);
            this.pnlTopBar.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pnlTopBar.Name = "pnlTopBar";
            this.pnlTopBar.Size = new System.Drawing.Size(941, 60);
            this.pnlTopBar.TabIndex = 8;
            // 
            // lblBreadcrumb
            // 
            this.lblBreadcrumb.AutoSize = true;
            this.lblBreadcrumb.BackColor = System.Drawing.Color.Transparent;
            this.lblBreadcrumb.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBreadcrumb.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(99)))), ((int)(((byte)(121)))));
            this.lblBreadcrumb.Location = new System.Drawing.Point(30, 22);
            this.lblBreadcrumb.Name = "lblBreadcrumb";
            this.lblBreadcrumb.Size = new System.Drawing.Size(251, 17);
            this.lblBreadcrumb.TabIndex = 0;
            this.lblBreadcrumb.Text = "Academic Advising  /  Review Course Plan";
            // 
            // btnSignOut
            // 
            this.btnSignOut.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnSignOut.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSignOut.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(226)))), ((int)(((byte)(235)))));
            this.btnSignOut.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSignOut.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSignOut.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(39)))), ((int)(((byte)(61)))));
            this.btnSignOut.Location = new System.Drawing.Point(821, 9);
            this.btnSignOut.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnSignOut.Name = "btnSignOut";
            this.btnSignOut.Size = new System.Drawing.Size(88, 42);
            this.btnSignOut.TabIndex = 2;
            this.btnSignOut.Text = "Sign out";
            this.btnSignOut.UseVisualStyleBackColor = false;
            this.btnSignOut.Click += new System.EventHandler(this.btnSignOut_Click);
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(36)))), ((int)(((byte)(57)))));
            this.pnlSidebar.Controls.Add(this.lblBrand);
            this.pnlSidebar.Controls.Add(this.lblInstitute);
            this.pnlSidebar.Controls.Add(this.lblRole);
            this.pnlSidebar.Controls.Add(this.btnNavDashboard);
            this.pnlSidebar.Controls.Add(this.btnAdviseeReview);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Location = new System.Drawing.Point(0, 0);
            this.pnlSidebar.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(239, 780);
            this.pnlSidebar.TabIndex = 7;
            // 
            // lblBrand
            // 
            this.lblBrand.AutoSize = true;
            this.lblBrand.BackColor = System.Drawing.Color.Transparent;
            this.lblBrand.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBrand.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.lblBrand.Location = new System.Drawing.Point(19, 25);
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
            this.lblInstitute.Location = new System.Drawing.Point(19, 70);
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
            this.lblRole.Location = new System.Drawing.Point(19, 97);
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
            this.btnNavDashboard.Location = new System.Drawing.Point(19, 128);
            this.btnNavDashboard.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnNavDashboard.Name = "btnNavDashboard";
            this.btnNavDashboard.Padding = new System.Windows.Forms.Padding(13, 0, 0, 0);
            this.btnNavDashboard.Size = new System.Drawing.Size(178, 45);
            this.btnNavDashboard.TabIndex = 3;
            this.btnNavDashboard.Text = "Dashboard";
            this.btnNavDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavDashboard.UseVisualStyleBackColor = false;
            this.btnNavDashboard.Click += new System.EventHandler(this.btnNavDashboard_Click);
            // 
            // btnAdviseeReview
            // 
            this.btnAdviseeReview.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(61)))), ((int)(((byte)(86)))));
            this.btnAdviseeReview.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAdviseeReview.FlatAppearance.BorderSize = 0;
            this.btnAdviseeReview.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdviseeReview.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAdviseeReview.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(226)))), ((int)(((byte)(235)))));
            this.btnAdviseeReview.Location = new System.Drawing.Point(19, 189);
            this.btnAdviseeReview.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnAdviseeReview.Name = "btnAdviseeReview";
            this.btnAdviseeReview.Padding = new System.Windows.Forms.Padding(13, 0, 0, 0);
            this.btnAdviseeReview.Size = new System.Drawing.Size(178, 45);
            this.btnAdviseeReview.TabIndex = 4;
            this.btnAdviseeReview.Text = "Advisee Review";
            this.btnAdviseeReview.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAdviseeReview.UseVisualStyleBackColor = false;
            this.btnAdviseeReview.Click += new System.EventHandler(this.btnAdviseeReview_Click);
            // 
            // ReviewCoursePlanForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1180, 780);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlTopBar);
            this.Controls.Add(this.pnlSidebar);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "ReviewCoursePlanForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SCAIS | Review Course Plan";
            this.Load += new System.EventHandler(this.ReviewCoursePlanForm_Load);
            this.pnlContent.ResumeLayout(false);
            this.pnlContent.PerformLayout();
            this.pnlAdviserRemarks.ResumeLayout(false);
            this.pnlAdviserRemarks.PerformLayout();
            this.pnlStudentInfo.ResumeLayout(false);
            this.pnlStudentInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSubmittedCourses)).EndInit();
            this.pnlTopBar.ResumeLayout(false);
            this.pnlTopBar.PerformLayout();
            this.pnlSidebar.ResumeLayout(false);
            this.pnlSidebar.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlContent;
        private System.Windows.Forms.DataGridView dgvSubmittedCourses;
        private System.Windows.Forms.Button btnViewAcademicRecord;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblAdviserDetails;
        private System.Windows.Forms.Panel pnlTopBar;
        private System.Windows.Forms.Label lblBreadcrumb;
        private System.Windows.Forms.Button btnSignOut;
        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Label lblBrand;
        private System.Windows.Forms.Label lblInstitute;
        private System.Windows.Forms.Label lblRole;
        private System.Windows.Forms.Button btnNavDashboard;
        private System.Windows.Forms.Button btnAdviseeReview;
        private System.Windows.Forms.Panel pnlStudentInfo;
        private System.Windows.Forms.Label lblStudentDetails;
        private System.Windows.Forms.Label lblStudentName;
        private System.Windows.Forms.Panel pnlCourseDetails;
        private System.Windows.Forms.Panel pnlAdviserRemarks;
        private System.Windows.Forms.TextBox txtAdviserRemarks;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnRecommendCourses;
        private System.Windows.Forms.Button btnModifyPlan;
        private System.Windows.Forms.Button btnReturnForRevision;
        private System.Windows.Forms.Button btnApprovePlan;
        private System.Windows.Forms.Button btnBackToAdvisees;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCourse;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCredits;
        private System.Windows.Forms.DataGridViewTextBoxColumn colValidation;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDecision;
    }
}