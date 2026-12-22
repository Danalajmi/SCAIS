namespace SCAIS
{
    partial class ModifySubmittedPlanForm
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
            this.lblBreadcrumb = new System.Windows.Forms.Label();
            this.btnSignOut = new System.Windows.Forms.Button();
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.lblBrand = new System.Windows.Forms.Label();
            this.lblInstitute = new System.Windows.Forms.Label();
            this.lblRole = new System.Windows.Forms.Label();
            this.btnNavDashboard = new System.Windows.Forms.Button();
            this.btnAdviseeReview = new System.Windows.Forms.Button();
            this.pnlContent = new System.Windows.Forms.Panel();
            this.btnCancel = new System.Windows.Forms.Button();
            this.pnlAdviserFeedback = new System.Windows.Forms.Panel();
            this.txtAdviserRemarks = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.dgvModifiedCourses = new System.Windows.Forms.DataGridView();
            this.colCourse = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCredits = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colValidation = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDecision = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.btnApproveRevisedPlan = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblStudentDetails = new System.Windows.Forms.Label();
            this.pnlTopBar.SuspendLayout();
            this.pnlSidebar.SuspendLayout();
            this.pnlContent.SuspendLayout();
            this.pnlAdviserFeedback.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvModifiedCourses)).BeginInit();
            this.SuspendLayout();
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
            this.pnlTopBar.TabIndex = 10;
            // 
            // 
            // 
            // lblBreadcrumb
            // 
            this.lblBreadcrumb.AutoSize = true;
            this.lblBreadcrumb.BackColor = System.Drawing.Color.Transparent;
            this.lblBreadcrumb.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBreadcrumb.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(99)))), ((int)(((byte)(121)))));
            this.lblBreadcrumb.Location = new System.Drawing.Point(30, 22);
            this.lblBreadcrumb.Name = "lblBreadcrumb";
            this.lblBreadcrumb.Size = new System.Drawing.Size(203, 19);
            this.lblBreadcrumb.TabIndex = 0;
            this.lblBreadcrumb.Text = "Academic Advising  /  Modify Course Plan";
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
            this.btnSignOut.Click += new System.EventHandler(this.btnSignOut_Click);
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
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Location = new System.Drawing.Point(0, 0);
            this.pnlSidebar.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(239, 780);
            this.pnlSidebar.TabIndex = 9;
            // 
            // lblBrand
            // 
            this.lblBrand.AutoSize = true;
            this.lblBrand.BackColor = System.Drawing.Color.Transparent;
            this.lblBrand.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBrand.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.lblBrand.Location = new System.Drawing.Point(19, 25);
            this.lblBrand.Name = "lblBrand";
            this.lblBrand.Size = new System.Drawing.Size(86, 41);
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
            this.lblInstitute.Size = new System.Drawing.Size(149, 17);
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
            this.lblRole.Size = new System.Drawing.Size(50, 17);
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
            this.btnNavDashboard.Click += new System.EventHandler(this.btnNavDashboard_Click);
            this.btnNavDashboard.Padding = new System.Windows.Forms.Padding(13, 0, 0, 0);
            this.btnNavDashboard.Size = new System.Drawing.Size(178, 45);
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
            this.btnAdviseeReview.Location = new System.Drawing.Point(19, 189);
            this.btnAdviseeReview.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnAdviseeReview.Name = "btnAdviseeReview";
            this.btnAdviseeReview.Click += new System.EventHandler(this.btnAdviseeReview_Click);
            this.btnAdviseeReview.Padding = new System.Windows.Forms.Padding(13, 0, 0, 0);
            this.btnAdviseeReview.Size = new System.Drawing.Size(178, 45);
            this.btnAdviseeReview.TabIndex = 4;
            this.btnAdviseeReview.Text = "Advisee Review";
            this.btnAdviseeReview.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAdviseeReview.UseVisualStyleBackColor = false;
            // 
            // 
            // 
            // pnlContent
            // 
            this.pnlContent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(245)))), ((int)(((byte)(248)))));
            this.pnlContent.Controls.Add(this.btnCancel);
            this.pnlContent.Controls.Add(this.pnlAdviserFeedback);
            this.pnlContent.Controls.Add(this.dgvModifiedCourses);
            this.pnlContent.Controls.Add(this.btnApproveRevisedPlan);
            this.pnlContent.Controls.Add(this.panel1);
            this.pnlContent.Controls.Add(this.lblTitle);
            this.pnlContent.Controls.Add(this.lblStudentDetails);
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Location = new System.Drawing.Point(239, 60);
            this.pnlContent.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Size = new System.Drawing.Size(941, 720);
            this.pnlContent.TabIndex = 11;
            // 
            // btnCancel
            // 
            this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancel.Location = new System.Drawing.Point(244, 527);
            this.btnCancel.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(112, 45);
            this.btnCancel.TabIndex = 12;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // pnlAdviserFeedback
            // 
            this.pnlAdviserFeedback.BackColor = System.Drawing.Color.White;
            this.pnlAdviserFeedback.Controls.Add(this.txtAdviserRemarks);
            this.pnlAdviserFeedback.Controls.Add(this.label1);
            this.pnlAdviserFeedback.Location = new System.Drawing.Point(39, 393);
            this.pnlAdviserFeedback.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlAdviserFeedback.Name = "pnlAdviserFeedback";
            this.pnlAdviserFeedback.Size = new System.Drawing.Size(823, 113);
            this.pnlAdviserFeedback.TabIndex = 11;
            // 
            // txtAdviserRemarks
            // 
            this.txtAdviserRemarks.BackColor = System.Drawing.Color.WhiteSmoke;
            this.txtAdviserRemarks.Location = new System.Drawing.Point(12, 45);
            this.txtAdviserRemarks.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtAdviserRemarks.MaxLength = 1500;
            this.txtAdviserRemarks.Multiline = true;
            this.txtAdviserRemarks.Name = "txtAdviserRemarks";
            this.txtAdviserRemarks.Size = new System.Drawing.Size(794, 48);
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
            this.label1.Size = new System.Drawing.Size(59, 21);
            this.label1.TabIndex = 12;
            this.label1.Text = "Remarks";
            // 
            // dgvModifiedCourses
            // 
            this.dgvModifiedCourses.AllowUserToAddRows = false;
            this.dgvModifiedCourses.AllowUserToDeleteRows = false;
            this.dgvModifiedCourses.AllowUserToResizeRows = false;
            this.dgvModifiedCourses.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvModifiedCourses.BackgroundColor = System.Drawing.Color.White;
            this.dgvModifiedCourses.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvModifiedCourses.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colCourse,
            this.colCredits,
            this.colValidation,
            this.colDecision});
            this.dgvModifiedCourses.Location = new System.Drawing.Point(39, 123);
            this.dgvModifiedCourses.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dgvModifiedCourses.MultiSelect = false;
            this.dgvModifiedCourses.Name = "dgvModifiedCourses";
            this.dgvModifiedCourses.RowHeadersVisible = false;
            this.dgvModifiedCourses.RowHeadersWidth = 51;
            this.dgvModifiedCourses.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvModifiedCourses.Size = new System.Drawing.Size(823, 251);
            this.dgvModifiedCourses.TabIndex = 9;
            // 
            // colCourse
            // 
            this.colCourse.FillWeight = 40F;
            this.colCourse.HeaderText = "COURSE";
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
            this.colDecision.HeaderText = "DECISION";
            this.colDecision.Items.AddRange(new object[] {
            "Keep in plan",
            "Remove from plan",
            "Add recommendation"});
            this.colDecision.MinimumWidth = 6;
            this.colDecision.Name = "colDecision";
            this.colDecision.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.colDecision.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // btnApproveRevisedPlan
            // 
            this.btnApproveRevisedPlan.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(75)))), ((int)(((byte)(61)))));
            this.btnApproveRevisedPlan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnApproveRevisedPlan.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnApproveRevisedPlan.ForeColor = System.Drawing.Color.White;
            this.btnApproveRevisedPlan.Location = new System.Drawing.Point(39, 527);
            this.btnApproveRevisedPlan.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnApproveRevisedPlan.Name = "btnApproveRevisedPlan";
            this.btnApproveRevisedPlan.EnabledChanged += new System.EventHandler(this.btnApproveRevisedPlan_EnabledChanged);
            this.btnApproveRevisedPlan.Size = new System.Drawing.Size(201, 45);
            this.btnApproveRevisedPlan.TabIndex = 8;
            this.btnApproveRevisedPlan.Text = "Approve revised plan";
            this.btnApproveRevisedPlan.UseVisualStyleBackColor = false;
            this.btnApproveRevisedPlan.Click += new System.EventHandler(this.btnApproveRevisedPlan_Click);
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
            this.lblTitle.Location = new System.Drawing.Point(26, 31);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(320, 45);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Modify Course Plan";
            // 
            // lblStudentDetails
            // 
            this.lblStudentDetails.AutoSize = true;
            this.lblStudentDetails.BackColor = System.Drawing.Color.Transparent;
            this.lblStudentDetails.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStudentDetails.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(99)))), ((int)(((byte)(121)))));
            this.lblStudentDetails.Location = new System.Drawing.Point(29, 86);
            this.lblStudentDetails.Name = "lblStudentDetails";
            this.lblStudentDetails.Size = new System.Drawing.Size(386, 21);
            this.lblStudentDetails.TabIndex = 1;
            this.lblStudentDetails.Text = "Maya Hassan  ·BIT-24017 · Programming · Semester 2  · 2026/2027";
            // 
            // ModifySubmittedPlanForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1180, 780);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlTopBar);
            this.Controls.Add(this.pnlSidebar);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "ModifySubmittedPlanForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SCAIS | Modify Course Plan";
            this.Load += new System.EventHandler(this.ModifySubmittedPlanForm_Load);
            this.pnlTopBar.ResumeLayout(false);
            this.pnlTopBar.PerformLayout();
            this.pnlSidebar.ResumeLayout(false);
            this.pnlSidebar.PerformLayout();
            this.pnlContent.ResumeLayout(false);
            this.pnlContent.PerformLayout();
            this.pnlAdviserFeedback.ResumeLayout(false);
            this.pnlAdviserFeedback.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvModifiedCourses)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlTopBar;
        private System.Windows.Forms.Label lblBreadcrumb;
        private System.Windows.Forms.Button btnSignOut;
        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Label lblBrand;
        private System.Windows.Forms.Label lblInstitute;
        private System.Windows.Forms.Label lblRole;
        private System.Windows.Forms.Button btnNavDashboard;
        private System.Windows.Forms.Button btnAdviseeReview;
        private System.Windows.Forms.Panel pnlContent;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Panel pnlAdviserFeedback;
        private System.Windows.Forms.TextBox txtAdviserRemarks;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dgvModifiedCourses;
        private System.Windows.Forms.Button btnApproveRevisedPlan;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblStudentDetails;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCourse;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCredits;
        private System.Windows.Forms.DataGridViewTextBoxColumn colValidation;
        private System.Windows.Forms.DataGridViewComboBoxColumn colDecision;
    }
}