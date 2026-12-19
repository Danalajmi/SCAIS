namespace SCAIS
{
    partial class AdviserDashboardForm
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
            this.components = new System.ComponentModel.Container();
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.lblBrand = new System.Windows.Forms.Label();
            this.lblInstitute = new System.Windows.Forms.Label();
            this.lblRole = new System.Windows.Forms.Label();
            this.btnNavDashboard = new System.Windows.Forms.Button();
            this.btnAdviseeReview = new System.Windows.Forms.Button();
            this.btnReports = new System.Windows.Forms.Button();
            this.pnlTopBar = new System.Windows.Forms.Panel();
            this.lblBreadcrumb = new System.Windows.Forms.Label();
            this.lblSemester = new System.Windows.Forms.Label();
            this.btnSignOut = new System.Windows.Forms.Button();
            this.pnlContent = new System.Windows.Forms.Panel();
            this.pnlPanelsToReview = new System.Windows.Forms.Panel();
            this.button1 = new System.Windows.Forms.Button();
            this.dgvPendingPlans = new System.Windows.Forms.DataGridView();
            this.lblReviewDescription = new System.Windows.Forms.Label();
            this.lblReviewTitle = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.pnlAssignedAdvisees = new System.Windows.Forms.Panel();
            this.lblAssignedTitle = new System.Windows.Forms.Label();
            this.lblAssignedAdviseesCount = new System.Windows.Forms.Label();
            this.pnlApprovedPlans = new System.Windows.Forms.Panel();
            this.lblApprovedTitle = new System.Windows.Forms.Label();
            this.lblApprovedPlansCount = new System.Windows.Forms.Label();
            this.pnlNotSubmitted = new System.Windows.Forms.Panel();
            this.lblNotSubmittedTitle = new System.Windows.Forms.Label();
            this.lblNotSubmittedCount = new System.Windows.Forms.Label();
            this.sCAISDataSet = new SCAIS.SCAISDataSet();
            this.sCAISDataSetBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.colStudent = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAction = new System.Windows.Forms.DataGridViewButtonColumn();
            this.colCoursePlanID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlSidebar.SuspendLayout();
            this.pnlTopBar.SuspendLayout();
            this.pnlContent.SuspendLayout();
            this.pnlPanelsToReview.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPendingPlans)).BeginInit();
            this.pnlAssignedAdvisees.SuspendLayout();
            this.pnlApprovedPlans.SuspendLayout();
            this.pnlNotSubmitted.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.sCAISDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sCAISDataSetBindingSource)).BeginInit();
            this.SuspendLayout();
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
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(288, 841);
            this.pnlSidebar.TabIndex = 3;
            this.pnlSidebar.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlSidebar_Paint);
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
            this.lblRole.Click += new System.EventHandler(this.lblRole_Click);
            // 
            // btnNavDashboard
            // 
            this.btnNavDashboard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(61)))), ((int)(((byte)(86)))));
            this.btnNavDashboard.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavDashboard.FlatAppearance.BorderSize = 0;
            this.btnNavDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavDashboard.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNavDashboard.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnNavDashboard.Location = new System.Drawing.Point(25, 142);
            this.btnNavDashboard.Name = "btnNavDashboard";
            this.btnNavDashboard.Padding = new System.Windows.Forms.Padding(13, 0, 0, 0);
            this.btnNavDashboard.Size = new System.Drawing.Size(238, 50);
            this.btnNavDashboard.TabIndex = 3;
            this.btnNavDashboard.Text = "Dashboard";
            this.btnNavDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavDashboard.UseVisualStyleBackColor = false;
            // 
            // btnAdviseeReview
            // 
            this.btnAdviseeReview.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(36)))), ((int)(((byte)(57)))));
            this.btnAdviseeReview.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAdviseeReview.FlatAppearance.BorderSize = 0;
            this.btnAdviseeReview.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdviseeReview.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAdviseeReview.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(226)))), ((int)(((byte)(235)))));
            this.btnAdviseeReview.Location = new System.Drawing.Point(25, 210);
            this.btnAdviseeReview.Name = "btnAdviseeReview";
            this.btnAdviseeReview.Padding = new System.Windows.Forms.Padding(13, 0, 0, 0);
            this.btnAdviseeReview.Size = new System.Drawing.Size(238, 50);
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
            this.btnReports.Name = "btnReports";
            this.btnReports.Padding = new System.Windows.Forms.Padding(13, 0, 0, 0);
            this.btnReports.Size = new System.Drawing.Size(238, 50);
            this.btnReports.TabIndex = 5;
            this.btnReports.Text = "Reports";
            this.btnReports.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnReports.UseVisualStyleBackColor = false;
            // 
            // pnlTopBar
            // 
            this.pnlTopBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlTopBar.Controls.Add(this.lblBreadcrumb);
            this.pnlTopBar.Controls.Add(this.lblSemester);
            this.pnlTopBar.Controls.Add(this.btnSignOut);
            this.pnlTopBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopBar.Location = new System.Drawing.Point(288, 0);
            this.pnlTopBar.Name = "pnlTopBar";
            this.pnlTopBar.Size = new System.Drawing.Size(1182, 72);
            this.pnlTopBar.TabIndex = 4;
            // 
            // lblBreadcrumb
            // 
            this.lblBreadcrumb.AutoSize = true;
            this.lblBreadcrumb.BackColor = System.Drawing.Color.Transparent;
            this.lblBreadcrumb.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBreadcrumb.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(99)))), ((int)(((byte)(121)))));
            this.lblBreadcrumb.Location = new System.Drawing.Point(40, 25);
            this.lblBreadcrumb.Name = "lblBreadcrumb";
            this.lblBreadcrumb.Size = new System.Drawing.Size(239, 21);
            this.lblBreadcrumb.TabIndex = 0;
            this.lblBreadcrumb.Text = "Academic Advising  /  Dashboard";
            // 
            // lblSemester
            // 
            this.lblSemester.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(237)))), ((int)(((byte)(251)))));
            this.lblSemester.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSemester.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(77)))), ((int)(((byte)(129)))));
            this.lblSemester.Location = new System.Drawing.Point(585, 22);
            this.lblSemester.Name = "lblSemester";
            this.lblSemester.Size = new System.Drawing.Size(168, 30);
            this.lblSemester.TabIndex = 1;
            this.lblSemester.Text = "Semester 2 · 2026/27";
            this.lblSemester.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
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
            this.btnSignOut.Name = "btnSignOut";
            this.btnSignOut.Size = new System.Drawing.Size(118, 52);
            this.btnSignOut.TabIndex = 2;
            this.btnSignOut.Text = "Sign out";
            this.btnSignOut.UseVisualStyleBackColor = false;
            // 
            // pnlContent
            // 
            this.pnlContent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(245)))), ((int)(((byte)(248)))));
            this.pnlContent.Controls.Add(this.pnlPanelsToReview);
            this.pnlContent.Controls.Add(this.lblTitle);
            this.pnlContent.Controls.Add(this.lblSubtitle);
            this.pnlContent.Controls.Add(this.pnlAssignedAdvisees);
            this.pnlContent.Controls.Add(this.pnlApprovedPlans);
            this.pnlContent.Controls.Add(this.pnlNotSubmitted);
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Location = new System.Drawing.Point(288, 72);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Size = new System.Drawing.Size(1182, 769);
            this.pnlContent.TabIndex = 5;
            // 
            // pnlPanelsToReview
            // 
            this.pnlPanelsToReview.BackColor = System.Drawing.Color.White;
            this.pnlPanelsToReview.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlPanelsToReview.Controls.Add(this.button1);
            this.pnlPanelsToReview.Controls.Add(this.dgvPendingPlans);
            this.pnlPanelsToReview.Controls.Add(this.lblReviewDescription);
            this.pnlPanelsToReview.Controls.Add(this.lblReviewTitle);
            this.pnlPanelsToReview.Location = new System.Drawing.Point(40, 259);
            this.pnlPanelsToReview.Name = "pnlPanelsToReview";
            this.pnlPanelsToReview.Size = new System.Drawing.Size(617, 383);
            this.pnlPanelsToReview.TabIndex = 5;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(25, 303);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 8;
            this.button1.Text = "button1";
            this.button1.UseVisualStyleBackColor = true;
            // 
            // dgvPendingPlans
            // 
            this.dgvPendingPlans.AllowUserToAddRows = false;
            this.dgvPendingPlans.AllowUserToDeleteRows = false;
            this.dgvPendingPlans.AllowUserToResizeRows = false;
            this.dgvPendingPlans.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPendingPlans.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPendingPlans.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colStudent,
            this.colStatus,
            this.colAction,
            this.colCoursePlanID});
            this.dgvPendingPlans.Location = new System.Drawing.Point(25, 100);
            this.dgvPendingPlans.MultiSelect = false;
            this.dgvPendingPlans.Name = "dgvPendingPlans";
            this.dgvPendingPlans.ReadOnly = true;
            this.dgvPendingPlans.RowHeadersVisible = false;
            this.dgvPendingPlans.RowHeadersWidth = 51;
            this.dgvPendingPlans.RowTemplate.Height = 24;
            this.dgvPendingPlans.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPendingPlans.Size = new System.Drawing.Size(552, 181);
            this.dgvPendingPlans.TabIndex = 7;
            this.dgvPendingPlans.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvPendingPlans_CellContentClick);
            // 
            // lblReviewDescription
            // 
            this.lblReviewDescription.AutoSize = true;
            this.lblReviewDescription.BackColor = System.Drawing.Color.Transparent;
            this.lblReviewDescription.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblReviewDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(99)))), ((int)(((byte)(121)))));
            this.lblReviewDescription.Location = new System.Drawing.Point(24, 54);
            this.lblReviewDescription.Name = "lblReviewDescription";
            this.lblReviewDescription.Size = new System.Drawing.Size(433, 20);
            this.lblReviewDescription.TabIndex = 6;
            this.lblReviewDescription.Text = "Open an advisee\'s plan to check eligibility and record a decision";
            // 
            // lblReviewTitle
            // 
            this.lblReviewTitle.AutoSize = true;
            this.lblReviewTitle.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblReviewTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(39)))), ((int)(((byte)(61)))));
            this.lblReviewTitle.Location = new System.Drawing.Point(22, 19);
            this.lblReviewTitle.Name = "lblReviewTitle";
            this.lblReviewTitle.Size = new System.Drawing.Size(199, 35);
            this.lblReviewTitle.TabIndex = 0;
            this.lblReviewTitle.Text = "Plans to Review";
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(39)))), ((int)(((byte)(61)))));
            this.lblTitle.Location = new System.Drawing.Point(40, 40);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(211, 50);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Dashboard";
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.BackColor = System.Drawing.Color.Transparent;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(99)))), ((int)(((byte)(121)))));
            this.lblSubtitle.Location = new System.Drawing.Point(40, 98);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(264, 23);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "Dr Samira Ali  · Assigned advisees";
            // 
            // pnlAssignedAdvisees
            // 
            this.pnlAssignedAdvisees.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlAssignedAdvisees.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlAssignedAdvisees.Controls.Add(this.lblAssignedTitle);
            this.pnlAssignedAdvisees.Controls.Add(this.lblAssignedAdviseesCount);
            this.pnlAssignedAdvisees.Location = new System.Drawing.Point(40, 152);
            this.pnlAssignedAdvisees.Name = "pnlAssignedAdvisees";
            this.pnlAssignedAdvisees.Size = new System.Drawing.Size(347, 90);
            this.pnlAssignedAdvisees.TabIndex = 2;
            // 
            // lblAssignedTitle
            // 
            this.lblAssignedTitle.AutoSize = true;
            this.lblAssignedTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblAssignedTitle.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAssignedTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(99)))), ((int)(((byte)(121)))));
            this.lblAssignedTitle.Location = new System.Drawing.Point(18, 12);
            this.lblAssignedTitle.Name = "lblAssignedTitle";
            this.lblAssignedTitle.Size = new System.Drawing.Size(153, 23);
            this.lblAssignedTitle.TabIndex = 2;
            this.lblAssignedTitle.Text = "Assigned advisees";
            // 
            // lblAssignedAdviseesCount
            // 
            this.lblAssignedAdviseesCount.AutoSize = true;
            this.lblAssignedAdviseesCount.BackColor = System.Drawing.Color.Transparent;
            this.lblAssignedAdviseesCount.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAssignedAdviseesCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(103)))), ((int)(((byte)(94)))));
            this.lblAssignedAdviseesCount.Location = new System.Drawing.Point(18, 35);
            this.lblAssignedAdviseesCount.Name = "lblAssignedAdviseesCount";
            this.lblAssignedAdviseesCount.Size = new System.Drawing.Size(44, 51);
            this.lblAssignedAdviseesCount.TabIndex = 0;
            this.lblAssignedAdviseesCount.Text = "0";
            this.lblAssignedAdviseesCount.Click += new System.EventHandler(this.lblAssignedAdviseesCount_Click);
            // 
            // pnlApprovedPlans
            // 
            this.pnlApprovedPlans.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlApprovedPlans.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlApprovedPlans.Controls.Add(this.lblApprovedTitle);
            this.pnlApprovedPlans.Controls.Add(this.lblApprovedPlansCount);
            this.pnlApprovedPlans.Location = new System.Drawing.Point(402, 152);
            this.pnlApprovedPlans.Name = "pnlApprovedPlans";
            this.pnlApprovedPlans.Size = new System.Drawing.Size(347, 90);
            this.pnlApprovedPlans.TabIndex = 3;
            // 
            // lblApprovedTitle
            // 
            this.lblApprovedTitle.AutoSize = true;
            this.lblApprovedTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblApprovedTitle.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblApprovedTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(99)))), ((int)(((byte)(121)))));
            this.lblApprovedTitle.Location = new System.Drawing.Point(18, 12);
            this.lblApprovedTitle.Name = "lblApprovedTitle";
            this.lblApprovedTitle.Size = new System.Drawing.Size(137, 23);
            this.lblApprovedTitle.TabIndex = 3;
            this.lblApprovedTitle.Text = "Approved plans";
            // 
            // lblApprovedPlansCount
            // 
            this.lblApprovedPlansCount.AutoSize = true;
            this.lblApprovedPlansCount.BackColor = System.Drawing.Color.Transparent;
            this.lblApprovedPlansCount.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblApprovedPlansCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(103)))), ((int)(((byte)(94)))));
            this.lblApprovedPlansCount.Location = new System.Drawing.Point(18, 35);
            this.lblApprovedPlansCount.Name = "lblApprovedPlansCount";
            this.lblApprovedPlansCount.Size = new System.Drawing.Size(44, 51);
            this.lblApprovedPlansCount.TabIndex = 0;
            this.lblApprovedPlansCount.Text = "0";
            // 
            // pnlNotSubmitted
            // 
            this.pnlNotSubmitted.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlNotSubmitted.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlNotSubmitted.Controls.Add(this.lblNotSubmittedTitle);
            this.pnlNotSubmitted.Controls.Add(this.lblNotSubmittedCount);
            this.pnlNotSubmitted.Location = new System.Drawing.Point(765, 152);
            this.pnlNotSubmitted.Name = "pnlNotSubmitted";
            this.pnlNotSubmitted.Size = new System.Drawing.Size(347, 90);
            this.pnlNotSubmitted.TabIndex = 4;
            // 
            // lblNotSubmittedTitle
            // 
            this.lblNotSubmittedTitle.AutoSize = true;
            this.lblNotSubmittedTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblNotSubmittedTitle.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNotSubmittedTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(99)))), ((int)(((byte)(121)))));
            this.lblNotSubmittedTitle.Location = new System.Drawing.Point(18, 12);
            this.lblNotSubmittedTitle.Name = "lblNotSubmittedTitle";
            this.lblNotSubmittedTitle.Size = new System.Drawing.Size(128, 23);
            this.lblNotSubmittedTitle.TabIndex = 4;
            this.lblNotSubmittedTitle.Text = "Not submitted";
            // 
            // lblNotSubmittedCount
            // 
            this.lblNotSubmittedCount.AutoSize = true;
            this.lblNotSubmittedCount.BackColor = System.Drawing.Color.Transparent;
            this.lblNotSubmittedCount.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNotSubmittedCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(103)))), ((int)(((byte)(94)))));
            this.lblNotSubmittedCount.Location = new System.Drawing.Point(18, 35);
            this.lblNotSubmittedCount.Name = "lblNotSubmittedCount";
            this.lblNotSubmittedCount.Size = new System.Drawing.Size(44, 51);
            this.lblNotSubmittedCount.TabIndex = 0;
            this.lblNotSubmittedCount.Text = "0";
            // 
            // sCAISDataSet
            // 
            this.sCAISDataSet.DataSetName = "SCAISDataSet";
            this.sCAISDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // sCAISDataSetBindingSource
            // 
            this.sCAISDataSetBindingSource.DataSource = this.sCAISDataSet;
            this.sCAISDataSetBindingSource.Position = 0;
            // 
            // colStudent
            // 
            this.colStudent.HeaderText = "Student";
            this.colStudent.MinimumWidth = 6;
            this.colStudent.Name = "colStudent";
            this.colStudent.ReadOnly = true;
            // 
            // colStatus
            // 
            this.colStatus.HeaderText = "Status";
            this.colStatus.MinimumWidth = 6;
            this.colStatus.Name = "colStatus";
            this.colStatus.ReadOnly = true;
            // 
            // colAction
            // 
            this.colAction.HeaderText = "Action";
            this.colAction.MinimumWidth = 6;
            this.colAction.Name = "colAction";
            this.colAction.ReadOnly = true;
            this.colAction.Text = "Review Plan";
            this.colAction.UseColumnTextForButtonValue = true;
            // 
            // colCoursePlanID
            // 
            this.colCoursePlanID.HeaderText = "CoursePlanID";
            this.colCoursePlanID.MinimumWidth = 6;
            this.colCoursePlanID.Name = "colCoursePlanID";
            this.colCoursePlanID.ReadOnly = true;
            this.colCoursePlanID.Visible = false;
            // 
            // AdviserDashboardForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1470, 841);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlTopBar);
            this.Controls.Add(this.pnlSidebar);
            this.Name = "AdviserDashboardForm";
            this.Text = "AdviserDashboard";
            this.Load += new System.EventHandler(this.AdviserDashboardForm_Load);
            this.pnlSidebar.ResumeLayout(false);
            this.pnlSidebar.PerformLayout();
            this.pnlTopBar.ResumeLayout(false);
            this.pnlTopBar.PerformLayout();
            this.pnlContent.ResumeLayout(false);
            this.pnlContent.PerformLayout();
            this.pnlPanelsToReview.ResumeLayout(false);
            this.pnlPanelsToReview.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPendingPlans)).EndInit();
            this.pnlAssignedAdvisees.ResumeLayout(false);
            this.pnlAssignedAdvisees.PerformLayout();
            this.pnlApprovedPlans.ResumeLayout(false);
            this.pnlApprovedPlans.PerformLayout();
            this.pnlNotSubmitted.ResumeLayout(false);
            this.pnlNotSubmitted.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.sCAISDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.sCAISDataSetBindingSource)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Label lblBrand;
        private System.Windows.Forms.Label lblInstitute;
        private System.Windows.Forms.Label lblRole;
        private System.Windows.Forms.Button btnNavDashboard;
        private System.Windows.Forms.Button btnAdviseeReview;
        private System.Windows.Forms.Button btnReports;
        private System.Windows.Forms.Panel pnlTopBar;
        private System.Windows.Forms.Label lblBreadcrumb;
        private System.Windows.Forms.Label lblSemester;
        private System.Windows.Forms.Button btnSignOut;
        private System.Windows.Forms.Panel pnlContent;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Panel pnlAssignedAdvisees;
        private System.Windows.Forms.Label lblAssignedTitle;
        private System.Windows.Forms.Label lblAssignedAdviseesCount;
        private System.Windows.Forms.Panel pnlApprovedPlans;
        private System.Windows.Forms.Label lblApprovedPlansCount;
        private System.Windows.Forms.Panel pnlNotSubmitted;
        private System.Windows.Forms.Label lblNotSubmittedCount;
        private System.Windows.Forms.Label lblApprovedTitle;
        private System.Windows.Forms.Label lblNotSubmittedTitle;
        private System.Windows.Forms.Panel pnlPanelsToReview;
        private System.Windows.Forms.Label lblReviewTitle;
        private System.Windows.Forms.Label lblReviewDescription;
        private System.Windows.Forms.DataGridView dgvPendingPlans;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStudent;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
        private System.Windows.Forms.DataGridViewButtonColumn colAction;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCoursePlanID;
        private SCAISDataSet sCAISDataSet;
        private System.Windows.Forms.BindingSource sCAISDataSetBindingSource;
    }
}