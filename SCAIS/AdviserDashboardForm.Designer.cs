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
            this.pnlContent = new System.Windows.Forms.Panel();
            this.pnlAdvisingReports = new System.Windows.Forms.Panel();
            this.btnProgressionReport = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.btnStatusReport = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.pnlPanelsToReview = new System.Windows.Forms.Panel();
            this.btnViewAdvisees = new System.Windows.Forms.Button();
            this.lblSearchAdvisees = new System.Windows.Forms.Label();
            this.lblPlanStatusFilter = new System.Windows.Forms.Label();
            this.txtSearchAdvisees = new System.Windows.Forms.TextBox();
            this.cmbPlanStatusFilter = new System.Windows.Forms.ComboBox();
            this.dgvPendingPlans = new System.Windows.Forms.DataGridView();
            this.colStudent = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAction = new System.Windows.Forms.DataGridViewButtonColumn();
            this.colCoursePlanID = new System.Windows.Forms.DataGridViewTextBoxColumn();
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
            this.btnSignOut = new System.Windows.Forms.Button();
            this.lblBreadcrumb = new System.Windows.Forms.Label();
            this.lblSemester = new System.Windows.Forms.Label();
            this.pnlTopBar = new System.Windows.Forms.Panel();
            this.pnlSidebar.SuspendLayout();
            this.pnlContent.SuspendLayout();
            this.pnlAdvisingReports.SuspendLayout();
            this.pnlPanelsToReview.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPendingPlans)).BeginInit();
            this.pnlAssignedAdvisees.SuspendLayout();
            this.pnlApprovedPlans.SuspendLayout();
            this.pnlNotSubmitted.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.sCAISDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sCAISDataSetBindingSource)).BeginInit();
            this.pnlTopBar.SuspendLayout();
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
            this.pnlSidebar.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(233, 703);
            this.pnlSidebar.TabIndex = 3;
            this.pnlSidebar.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlSidebar_Paint);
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
            this.btnNavDashboard.Location = new System.Drawing.Point(19, 115);
            this.btnNavDashboard.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnNavDashboard.Name = "btnNavDashboard";
            this.btnNavDashboard.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btnNavDashboard.Size = new System.Drawing.Size(178, 41);
            this.btnNavDashboard.TabIndex = 3;
            this.btnNavDashboard.Text = "Dashboard";
            this.btnNavDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavDashboard.UseVisualStyleBackColor = false;
            this.btnNavDashboard.Click += new System.EventHandler(this.btnNavDashboard_Click);
            // 
            // btnAdviseeReview
            // 
            this.btnAdviseeReview.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(36)))), ((int)(((byte)(57)))));
            this.btnAdviseeReview.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAdviseeReview.FlatAppearance.BorderSize = 0;
            this.btnAdviseeReview.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdviseeReview.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAdviseeReview.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(226)))), ((int)(((byte)(235)))));
            this.btnAdviseeReview.Location = new System.Drawing.Point(19, 171);
            this.btnAdviseeReview.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnAdviseeReview.Name = "btnAdviseeReview";
            this.btnAdviseeReview.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btnAdviseeReview.Size = new System.Drawing.Size(178, 41);
            this.btnAdviseeReview.TabIndex = 4;
            this.btnAdviseeReview.Text = "Advisee Review";
            this.btnAdviseeReview.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAdviseeReview.UseVisualStyleBackColor = false;
            this.btnAdviseeReview.Click += new System.EventHandler(this.btnAdviseeReview_Click);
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
            this.btnReports.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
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
            this.pnlContent.Controls.Add(this.pnlAdvisingReports);
            this.pnlContent.Controls.Add(this.panel1);
            this.pnlContent.Controls.Add(this.pnlPanelsToReview);
            this.pnlContent.Controls.Add(this.lblTitle);
            this.pnlContent.Controls.Add(this.lblSubtitle);
            this.pnlContent.Controls.Add(this.pnlAssignedAdvisees);
            this.pnlContent.Controls.Add(this.pnlApprovedPlans);
            this.pnlContent.Controls.Add(this.pnlNotSubmitted);
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Location = new System.Drawing.Point(233, 60);
            this.pnlContent.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Size = new System.Drawing.Size(947, 643);
            this.pnlContent.TabIndex = 5;
            // 
            // pnlAdvisingReports
            // 
            this.pnlAdvisingReports.BackColor = System.Drawing.Color.White;
            this.pnlAdvisingReports.Controls.Add(this.btnProgressionReport);
            this.pnlAdvisingReports.Controls.Add(this.label4);
            this.pnlAdvisingReports.Controls.Add(this.label5);
            this.pnlAdvisingReports.Controls.Add(this.btnStatusReport);
            this.pnlAdvisingReports.Controls.Add(this.label3);
            this.pnlAdvisingReports.Controls.Add(this.label2);
            this.pnlAdvisingReports.Controls.Add(this.label1);
            this.pnlAdvisingReports.Location = new System.Drawing.Point(506, 210);
            this.pnlAdvisingReports.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.pnlAdvisingReports.Name = "pnlAdvisingReports";
            this.pnlAdvisingReports.Size = new System.Drawing.Size(356, 311);
            this.pnlAdvisingReports.TabIndex = 7;
            // 
            // btnProgressionReport
            // 
            this.btnProgressionReport.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnProgressionReport.Location = new System.Drawing.Point(16, 220);
            this.btnProgressionReport.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnProgressionReport.Name = "btnProgressionReport";
            this.btnProgressionReport.Size = new System.Drawing.Size(154, 41);
            this.btnProgressionReport.TabIndex = 11;
            this.btnProgressionReport.Text = "Open Progression";
            this.btnProgressionReport.UseVisualStyleBackColor = true;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(99)))), ((int)(((byte)(121)))));
            this.label4.Location = new System.Drawing.Point(13, 197);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(212, 15);
            this.label4.TabIndex = 12;
            this.label4.Text = "Review student credits by requirement.";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(39)))), ((int)(((byte)(61)))));
            this.label5.Location = new System.Drawing.Point(13, 174);
            this.label5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(192, 19);
            this.label5.TabIndex = 13;
            this.label5.Text = "Student course progression";
            // 
            // btnStatusReport
            // 
            this.btnStatusReport.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnStatusReport.Location = new System.Drawing.Point(16, 101);
            this.btnStatusReport.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnStatusReport.Name = "btnStatusReport";
            this.btnStatusReport.Size = new System.Drawing.Size(154, 41);
            this.btnStatusReport.TabIndex = 9;
            this.btnStatusReport.Text = "Open Status Report";
            this.btnStatusReport.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(99)))), ((int)(((byte)(121)))));
            this.label3.Location = new System.Drawing.Point(13, 82);
            this.label3.Margin = new System.Windows.Forms.Padding(2);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(334, 15);
            this.label3.TabIndex = 9;
            this.label3.Text = "See approved plans, plans in review, and missing submissions.";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(39)))), ((int)(((byte)(61)))));
            this.label2.Location = new System.Drawing.Point(13, 58);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(173, 19);
            this.label2.TabIndex = 10;
            this.label2.Text = "Semester advising status";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(39)))), ((int)(((byte)(61)))));
            this.label1.Location = new System.Drawing.Point(11, 16);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(174, 28);
            this.label1.TabIndex = 9;
            this.label1.Text = "Advising Reports";
            // 
            // panel1
            // 
            this.panel1.Location = new System.Drawing.Point(-133, -71);
            this.panel1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(150, 81);
            this.panel1.TabIndex = 6;
            // 
            // pnlPanelsToReview
            // 
            this.pnlPanelsToReview.BackColor = System.Drawing.Color.White;
            this.pnlPanelsToReview.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlPanelsToReview.Controls.Add(this.btnViewAdvisees);
            this.pnlPanelsToReview.Controls.Add(this.lblSearchAdvisees);
            this.pnlPanelsToReview.Controls.Add(this.lblPlanStatusFilter);
            this.pnlPanelsToReview.Controls.Add(this.txtSearchAdvisees);
            this.pnlPanelsToReview.Controls.Add(this.cmbPlanStatusFilter);
            this.pnlPanelsToReview.Controls.Add(this.dgvPendingPlans);
            this.pnlPanelsToReview.Controls.Add(this.lblReviewTitle);
            this.pnlPanelsToReview.Location = new System.Drawing.Point(30, 210);
            this.pnlPanelsToReview.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.pnlPanelsToReview.Name = "pnlPanelsToReview";
            this.pnlPanelsToReview.Size = new System.Drawing.Size(463, 312);
            this.pnlPanelsToReview.TabIndex = 5;
            //
            // btnViewAdvisees
            //
            this.btnViewAdvisees.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnViewAdvisees.Location = new System.Drawing.Point(19, 246);
            this.btnViewAdvisees.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnViewAdvisees.Name = "btnViewAdvisees";
            this.btnViewAdvisees.Size = new System.Drawing.Size(154, 41);
            this.btnViewAdvisees.TabIndex = 8;
            this.btnViewAdvisees.Text = "View All Advisees";
            this.btnViewAdvisees.UseVisualStyleBackColor = true;
            this.btnViewAdvisees.Click += new System.EventHandler(this.btnViewAdvisees_Click);
            //
            // lblSearchAdvisees
            //
            this.lblSearchAdvisees.AutoSize = true;
            this.lblSearchAdvisees.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSearchAdvisees.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(99)))), ((int)(((byte)(121)))));
            this.lblSearchAdvisees.Location = new System.Drawing.Point(19, 47);
            this.lblSearchAdvisees.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblSearchAdvisees.Name = "lblSearchAdvisees";
            this.lblSearchAdvisees.Size = new System.Drawing.Size(104, 13);
            this.lblSearchAdvisees.TabIndex = 9;
            this.lblSearchAdvisees.Text = "Search name or ID";
            //
            // lblPlanStatusFilter
            //
            this.lblPlanStatusFilter.AutoSize = true;
            this.lblPlanStatusFilter.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPlanStatusFilter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(99)))), ((int)(((byte)(121)))));
            this.lblPlanStatusFilter.Location = new System.Drawing.Point(248, 47);
            this.lblPlanStatusFilter.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblPlanStatusFilter.Name = "lblPlanStatusFilter";
            this.lblPlanStatusFilter.Size = new System.Drawing.Size(32, 13);
            this.lblPlanStatusFilter.TabIndex = 10;
            this.lblPlanStatusFilter.Text = "Status";
            //
            // txtSearchAdvisees
            //
            this.txtSearchAdvisees.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearchAdvisees.Location = new System.Drawing.Point(19, 64);
            this.txtSearchAdvisees.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtSearchAdvisees.Name = "txtSearchAdvisees";
            this.txtSearchAdvisees.Size = new System.Drawing.Size(216, 23);
            this.txtSearchAdvisees.TabIndex = 11;
            //
            // cmbPlanStatusFilter
            //
            this.cmbPlanStatusFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPlanStatusFilter.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbPlanStatusFilter.FormattingEnabled = true;
            this.cmbPlanStatusFilter.Items.AddRange(new object[] {
            "Pending review",
            "All advisees",
            "Approved",
            "Not submitted"});
            this.cmbPlanStatusFilter.Location = new System.Drawing.Point(248, 64);
            this.cmbPlanStatusFilter.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.cmbPlanStatusFilter.Name = "cmbPlanStatusFilter";
            this.cmbPlanStatusFilter.Size = new System.Drawing.Size(185, 23);
            this.cmbPlanStatusFilter.TabIndex = 12;
            this.cmbPlanStatusFilter.SelectedIndex = 0;
            //
            // dgvPendingPlans
            //
            this.dgvPendingPlans.AllowUserToAddRows = false;
            this.dgvPendingPlans.AllowUserToDeleteRows = false;
            this.dgvPendingPlans.AllowUserToResizeRows = false;
            this.dgvPendingPlans.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPendingPlans.BackgroundColor = System.Drawing.Color.White;
            this.dgvPendingPlans.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPendingPlans.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colStudent,
            this.colStatus,
            this.colAction,
            this.colCoursePlanID});
            this.dgvPendingPlans.Location = new System.Drawing.Point(19, 98);
            this.dgvPendingPlans.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dgvPendingPlans.MultiSelect = false;
            this.dgvPendingPlans.Name = "dgvPendingPlans";
            this.dgvPendingPlans.ReadOnly = true;
            this.dgvPendingPlans.RowHeadersVisible = false;
            this.dgvPendingPlans.RowHeadersWidth = 51;
            this.dgvPendingPlans.RowTemplate.Height = 24;
            this.dgvPendingPlans.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPendingPlans.Size = new System.Drawing.Size(414, 132);
            this.dgvPendingPlans.TabIndex = 7;
            this.dgvPendingPlans.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvPendingPlans_CellContentClick);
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
            this.colAction.UseColumnTextForButtonValue = false;
            // 
            // colCoursePlanID
            // 
            this.colCoursePlanID.HeaderText = "CoursePlanID";
            this.colCoursePlanID.MinimumWidth = 6;
            this.colCoursePlanID.Name = "colCoursePlanID";
            this.colCoursePlanID.ReadOnly = true;
            this.colCoursePlanID.Visible = false;
            // 
            // lblReviewTitle
            // 
            this.lblReviewTitle.AutoSize = true;
            this.lblReviewTitle.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblReviewTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(39)))), ((int)(((byte)(61)))));
            this.lblReviewTitle.Location = new System.Drawing.Point(16, 15);
            this.lblReviewTitle.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblReviewTitle.Name = "lblReviewTitle";
            this.lblReviewTitle.Size = new System.Drawing.Size(78, 28);
            this.lblReviewTitle.TabIndex = 0;
            this.lblReviewTitle.Text = "Advisees";
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(39)))), ((int)(((byte)(61)))));
            this.lblTitle.Location = new System.Drawing.Point(30, 32);
            this.lblTitle.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(171, 41);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Dashboard";
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.BackColor = System.Drawing.Color.Transparent;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(99)))), ((int)(((byte)(121)))));
            this.lblSubtitle.Location = new System.Drawing.Point(30, 80);
            this.lblSubtitle.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(91, 19);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "Dr. Samira Ali";
            // 
            // pnlAssignedAdvisees
            // 
            this.pnlAssignedAdvisees.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlAssignedAdvisees.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlAssignedAdvisees.Controls.Add(this.lblAssignedTitle);
            this.pnlAssignedAdvisees.Controls.Add(this.lblAssignedAdviseesCount);
            this.pnlAssignedAdvisees.Location = new System.Drawing.Point(30, 124);
            this.pnlAssignedAdvisees.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.pnlAssignedAdvisees.Name = "pnlAssignedAdvisees";
            this.pnlAssignedAdvisees.Size = new System.Drawing.Size(264, 74);
            this.pnlAssignedAdvisees.TabIndex = 2;
            // 
            // lblAssignedTitle
            // 
            this.lblAssignedTitle.AutoSize = true;
            this.lblAssignedTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblAssignedTitle.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAssignedTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(99)))), ((int)(((byte)(121)))));
            this.lblAssignedTitle.Location = new System.Drawing.Point(14, 10);
            this.lblAssignedTitle.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblAssignedTitle.Name = "lblAssignedTitle";
            this.lblAssignedTitle.Size = new System.Drawing.Size(130, 19);
            this.lblAssignedTitle.TabIndex = 2;
            this.lblAssignedTitle.Text = "Assigned advisees";
            // 
            // lblAssignedAdviseesCount
            // 
            this.lblAssignedAdviseesCount.AutoSize = true;
            this.lblAssignedAdviseesCount.BackColor = System.Drawing.Color.Transparent;
            this.lblAssignedAdviseesCount.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAssignedAdviseesCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(103)))), ((int)(((byte)(94)))));
            this.lblAssignedAdviseesCount.Location = new System.Drawing.Point(14, 28);
            this.lblAssignedAdviseesCount.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblAssignedAdviseesCount.Name = "lblAssignedAdviseesCount";
            this.lblAssignedAdviseesCount.Size = new System.Drawing.Size(28, 32);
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
            this.pnlApprovedPlans.Location = new System.Drawing.Point(306, 124);
            this.pnlApprovedPlans.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.pnlApprovedPlans.Name = "pnlApprovedPlans";
            this.pnlApprovedPlans.Size = new System.Drawing.Size(271, 74);
            this.pnlApprovedPlans.TabIndex = 3;
            // 
            // lblApprovedTitle
            // 
            this.lblApprovedTitle.AutoSize = true;
            this.lblApprovedTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblApprovedTitle.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblApprovedTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(99)))), ((int)(((byte)(121)))));
            this.lblApprovedTitle.Location = new System.Drawing.Point(14, 10);
            this.lblApprovedTitle.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblApprovedTitle.Name = "lblApprovedTitle";
            this.lblApprovedTitle.Size = new System.Drawing.Size(116, 19);
            this.lblApprovedTitle.TabIndex = 3;
            this.lblApprovedTitle.Text = "Approved plans";
            // 
            // lblApprovedPlansCount
            // 
            this.lblApprovedPlansCount.AutoSize = true;
            this.lblApprovedPlansCount.BackColor = System.Drawing.Color.Transparent;
            this.lblApprovedPlansCount.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblApprovedPlansCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(103)))), ((int)(((byte)(94)))));
            this.lblApprovedPlansCount.Location = new System.Drawing.Point(14, 28);
            this.lblApprovedPlansCount.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblApprovedPlansCount.Name = "lblApprovedPlansCount";
            this.lblApprovedPlansCount.Size = new System.Drawing.Size(28, 32);
            this.lblApprovedPlansCount.TabIndex = 0;
            this.lblApprovedPlansCount.Text = "0";
            // 
            // pnlNotSubmitted
            // 
            this.pnlNotSubmitted.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlNotSubmitted.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlNotSubmitted.Controls.Add(this.lblNotSubmittedTitle);
            this.pnlNotSubmitted.Controls.Add(this.lblNotSubmittedCount);
            this.pnlNotSubmitted.Location = new System.Drawing.Point(590, 124);
            this.pnlNotSubmitted.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.pnlNotSubmitted.Name = "pnlNotSubmitted";
            this.pnlNotSubmitted.Size = new System.Drawing.Size(272, 74);
            this.pnlNotSubmitted.TabIndex = 4;
            // 
            // lblNotSubmittedTitle
            // 
            this.lblNotSubmittedTitle.AutoSize = true;
            this.lblNotSubmittedTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblNotSubmittedTitle.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNotSubmittedTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(99)))), ((int)(((byte)(121)))));
            this.lblNotSubmittedTitle.Location = new System.Drawing.Point(14, 10);
            this.lblNotSubmittedTitle.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblNotSubmittedTitle.Name = "lblNotSubmittedTitle";
            this.lblNotSubmittedTitle.Size = new System.Drawing.Size(105, 19);
            this.lblNotSubmittedTitle.TabIndex = 4;
            this.lblNotSubmittedTitle.Text = "Not submitted";
            // 
            // lblNotSubmittedCount
            // 
            this.lblNotSubmittedCount.AutoSize = true;
            this.lblNotSubmittedCount.BackColor = System.Drawing.Color.Transparent;
            this.lblNotSubmittedCount.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNotSubmittedCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(103)))), ((int)(((byte)(94)))));
            this.lblNotSubmittedCount.Location = new System.Drawing.Point(14, 28);
            this.lblNotSubmittedCount.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblNotSubmittedCount.Name = "lblNotSubmittedCount";
            this.lblNotSubmittedCount.Size = new System.Drawing.Size(28, 32);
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
            // lblBreadcrumb
            // 
            this.lblBreadcrumb.AutoSize = true;
            this.lblBreadcrumb.BackColor = System.Drawing.Color.Transparent;
            this.lblBreadcrumb.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBreadcrumb.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(99)))), ((int)(((byte)(121)))));
            this.lblBreadcrumb.Location = new System.Drawing.Point(30, 20);
            this.lblBreadcrumb.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblBreadcrumb.Name = "lblBreadcrumb";
            this.lblBreadcrumb.Size = new System.Drawing.Size(203, 17);
            this.lblBreadcrumb.TabIndex = 0;
            this.lblBreadcrumb.Text = "Academic Advising  /  Dashboard";
            // 
            // lblSemester
            // 
            this.lblSemester.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(237)))), ((int)(((byte)(251)))));
            this.lblSemester.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSemester.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(77)))), ((int)(((byte)(129)))));
            this.lblSemester.Location = new System.Drawing.Point(379, 17);
            this.lblSemester.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblSemester.Name = "lblSemester";
            this.lblSemester.Size = new System.Drawing.Size(134, 24);
            this.lblSemester.TabIndex = 3;
            this.lblSemester.Text = "Semester 2 · 2026/27";
            this.lblSemester.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlTopBar
            // 
            this.pnlTopBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlTopBar.Controls.Add(this.lblSemester);
            this.pnlTopBar.Controls.Add(this.lblBreadcrumb);
            this.pnlTopBar.Controls.Add(this.btnSignOut);
            this.pnlTopBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopBar.Location = new System.Drawing.Point(233, 0);
            this.pnlTopBar.Margin = new System.Windows.Forms.Padding(2);
            this.pnlTopBar.Name = "pnlTopBar";
            this.pnlTopBar.Size = new System.Drawing.Size(947, 60);
            this.pnlTopBar.TabIndex = 4;
            // 
            // AdviserDashboardForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1180, 703);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlTopBar);
            this.Controls.Add(this.pnlSidebar);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.MaximizeBox = false;
            this.Name = "AdviserDashboardForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SCAIS - Dashboard";
            this.Load += new System.EventHandler(this.AdviserDashboardForm_Load);
            this.pnlSidebar.ResumeLayout(false);
            this.pnlSidebar.PerformLayout();
            this.pnlContent.ResumeLayout(false);
            this.pnlContent.PerformLayout();
            this.pnlAdvisingReports.ResumeLayout(false);
            this.pnlAdvisingReports.PerformLayout();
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
            this.pnlTopBar.ResumeLayout(false);
            this.pnlTopBar.PerformLayout();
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
        private System.Windows.Forms.Label lblSearchAdvisees;
        private System.Windows.Forms.Label lblPlanStatusFilter;
        private System.Windows.Forms.TextBox txtSearchAdvisees;
        private System.Windows.Forms.ComboBox cmbPlanStatusFilter;
        private System.Windows.Forms.DataGridView dgvPendingPlans;
        private System.Windows.Forms.Button btnViewAdvisees;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStudent;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
        private System.Windows.Forms.DataGridViewButtonColumn colAction;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCoursePlanID;
        private SCAISDataSet sCAISDataSet;
        private System.Windows.Forms.BindingSource sCAISDataSetBindingSource;
        private System.Windows.Forms.Panel pnlAdvisingReports;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnStatusReport;
        private System.Windows.Forms.Button btnProgressionReport;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button btnSignOut;
        private System.Windows.Forms.Label lblBreadcrumb;
        private System.Windows.Forms.Label lblSemester;
        private System.Windows.Forms.Panel pnlTopBar;
    }
}