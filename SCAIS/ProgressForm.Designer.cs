namespace SCAIS
{
    partial class ProgressForm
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
            this.btnNavPlan = new System.Windows.Forms.Button();
            this.btnNavProgress = new System.Windows.Forms.Button();
            this.pnlTopBar = new System.Windows.Forms.Panel();
            this.lblBreadcrumb = new System.Windows.Forms.Label();
            this.lblSemester = new System.Windows.Forms.Label();
            this.btnSignOut = new System.Windows.Forms.Button();
            
            this.enrollmentBindingSource = new System.Windows.Forms.BindingSource(this.components);
           
            this.pnlContent = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.pnlAdviser = new System.Windows.Forms.Panel();
            this.lblAdviserTitle = new System.Windows.Forms.Label();
            this.lblAdviserName = new System.Windows.Forms.Label();
            this.lblAdviserEmail = new System.Windows.Forms.Label();
            this.pnlSidebar.SuspendLayout();
            this.pnlTopBar.SuspendLayout();
            this.pnlContent.SuspendLayout();
            this.pnlAdviser.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(36)))), ((int)(((byte)(57)))));
            this.pnlSidebar.Controls.Add(this.lblBrand);
            this.pnlSidebar.Controls.Add(this.lblInstitute);
            this.pnlSidebar.Controls.Add(this.lblRole);
            this.pnlSidebar.Controls.Add(this.btnNavDashboard);
            this.pnlSidebar.Controls.Add(this.btnNavPlan);
            this.pnlSidebar.Controls.Add(this.btnNavProgress);
            this.pnlSidebar.Location = new System.Drawing.Point(0, 0);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(230, 780);
            this.pnlSidebar.TabIndex = 3;
            this.pnlSidebar.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlSidebar_Paint);
            // 
            // lblBrand
            // 
            this.lblBrand.AutoSize = true;
            this.lblBrand.BackColor = System.Drawing.Color.Transparent;
            this.lblBrand.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBrand.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.lblBrand.Location = new System.Drawing.Point(20, 22);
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
            this.lblInstitute.Location = new System.Drawing.Point(20, 62);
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
            this.lblRole.Location = new System.Drawing.Point(20, 86);
            this.lblRole.Name = "lblRole";
            this.lblRole.Size = new System.Drawing.Size(56, 13);
            this.lblRole.TabIndex = 2;
            this.lblRole.Text = "STUDENT";
            // 
            // btnNavDashboard
            // 
            this.btnNavDashboard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(36)))), ((int)(((byte)(57)))));
            this.btnNavDashboard.FlatAppearance.BorderSize = 0;
            this.btnNavDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavDashboard.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNavDashboard.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnNavDashboard.Location = new System.Drawing.Point(20, 114);
            this.btnNavDashboard.Name = "btnNavDashboard";
            this.btnNavDashboard.Padding = new System.Windows.Forms.Padding(11, 0, 0, 0);
            this.btnNavDashboard.Size = new System.Drawing.Size(190, 40);
            this.btnNavDashboard.TabIndex = 3;
            this.btnNavDashboard.Text = "Dashboard";
            this.btnNavDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavDashboard.UseVisualStyleBackColor = false;
            this.btnNavDashboard.Click += new System.EventHandler(this.btnNavDashboard_Click);
            // 
            // btnNavPlan
            // 
            this.btnNavPlan.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(36)))), ((int)(((byte)(57)))));
            this.btnNavPlan.FlatAppearance.BorderSize = 0;
            this.btnNavPlan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavPlan.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNavPlan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(226)))), ((int)(((byte)(235)))));
            this.btnNavPlan.Location = new System.Drawing.Point(20, 168);
            this.btnNavPlan.Name = "btnNavPlan";
            this.btnNavPlan.Padding = new System.Windows.Forms.Padding(11, 0, 0, 0);
            this.btnNavPlan.Size = new System.Drawing.Size(190, 40);
            this.btnNavPlan.TabIndex = 4;
            this.btnNavPlan.Text = "Plan courses";
            this.btnNavPlan.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavPlan.UseVisualStyleBackColor = false;
            // 
            // btnNavProgress
            // 
            this.btnNavProgress.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(61)))), ((int)(((byte)(86)))));
            this.btnNavProgress.FlatAppearance.BorderSize = 0;
            this.btnNavProgress.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavProgress.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNavProgress.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(226)))), ((int)(((byte)(235)))));
            this.btnNavProgress.Location = new System.Drawing.Point(20, 222);
            this.btnNavProgress.Name = "btnNavProgress";
            this.btnNavProgress.Padding = new System.Windows.Forms.Padding(11, 0, 0, 0);
            this.btnNavProgress.Size = new System.Drawing.Size(190, 40);
            this.btnNavProgress.TabIndex = 5;
            this.btnNavProgress.Text = "Reports";
            this.btnNavProgress.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavProgress.UseVisualStyleBackColor = false;
            // 
            // pnlTopBar
            // 
            this.pnlTopBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlTopBar.Controls.Add(this.lblBreadcrumb);
            this.pnlTopBar.Controls.Add(this.lblSemester);
            this.pnlTopBar.Controls.Add(this.btnSignOut);
            this.pnlTopBar.Location = new System.Drawing.Point(230, 0);
            this.pnlTopBar.Name = "pnlTopBar";
            this.pnlTopBar.Size = new System.Drawing.Size(950, 58);
            this.pnlTopBar.TabIndex = 4;
            // 
            // lblBreadcrumb
            // 
            this.lblBreadcrumb.AutoSize = true;
            this.lblBreadcrumb.BackColor = System.Drawing.Color.Transparent;
            this.lblBreadcrumb.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBreadcrumb.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(99)))), ((int)(((byte)(121)))));
            this.lblBreadcrumb.Location = new System.Drawing.Point(32, 20);
            this.lblBreadcrumb.Name = "lblBreadcrumb";
            this.lblBreadcrumb.Size = new System.Drawing.Size(184, 17);
            this.lblBreadcrumb.TabIndex = 0;
            this.lblBreadcrumb.Text = "Student  /  Course Progression";
            this.lblBreadcrumb.Click += new System.EventHandler(this.lblBreadcrumb_Click);
            // 
            // lblSemester
            // 
            this.lblSemester.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(237)))), ((int)(((byte)(251)))));
            this.lblSemester.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSemester.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(77)))), ((int)(((byte)(129)))));
            this.lblSemester.Location = new System.Drawing.Point(468, 17);
            this.lblSemester.Name = "lblSemester";
            this.lblSemester.Visible = false;
            this.lblSemester.Size = new System.Drawing.Size(135, 24);
            this.lblSemester.TabIndex = 1;
            this.lblSemester.Text = "Semester 2 · 2026/27";
            this.lblSemester.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnSignOut
            // 
            this.btnSignOut.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnSignOut.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(226)))), ((int)(((byte)(235)))));
            this.btnSignOut.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSignOut.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSignOut.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(39)))), ((int)(((byte)(61)))));
            this.btnSignOut.Location = new System.Drawing.Point(825, 8);
            this.btnSignOut.Name = "btnSignOut";
            this.btnSignOut.Size = new System.Drawing.Size(95, 42);
            this.btnSignOut.TabIndex = 2;
            this.btnSignOut.Text = "Sign out";
            this.btnSignOut.UseVisualStyleBackColor = false;

            // 
            // tableAdapterManager
            // 
            this.tableAdapterManager.AdministratorTableAdapter = null;
            this.tableAdapterManager.AdviserTableAdapter = null;
            this.tableAdapterManager.AdvisingReportCourseTableAdapter = null;
            this.tableAdapterManager.BackupDataSetBeforeUpdate = false;
            this.tableAdapterManager.CourseAdvisingReportTableAdapter = null;
            this.tableAdapterManager.CourseOfferingTableAdapter = null;
            this.tableAdapterManager.CoursePlanCourseOfferingTableAdapter = null;
            this.tableAdapterManager.CoursePlanTableAdapter = null;
            this.tableAdapterManager.CourseRequirementTableAdapter = null;
            this.tableAdapterManager.CourseTableAdapter = null;
            this.tableAdapterManager.CurriculumCourseTableAdapter = null;
            this.tableAdapterManager.CurriculumTableAdapter = null;
            this.tableAdapterManager.EnrollmentTableAdapter = this.enrollmentTableAdapter;
            this.tableAdapterManager.ProgressReportCourseTableAdapter = null;
            this.tableAdapterManager.ProgressReportTableAdapter = null;
            this.tableAdapterManager.ReportTableAdapter = null;
            this.tableAdapterManager.SemesterTableAdapter = null;
            this.tableAdapterManager.SpecializationCourseTableAdapter = null;
            this.tableAdapterManager.SpecializationTableAdapter = null;
            this.tableAdapterManager.StudentTableAdapter = null;
            this.tableAdapterManager.UpdateOrder = SCAIS.SCAISDataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
            this.tableAdapterManager.UserTableAdapter = null;
            // 
            // pnlContent
            // 
            this.pnlContent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(245)))), ((int)(((byte)(248)))));
            this.pnlContent.Controls.Add(this.label2);
            this.pnlContent.Controls.Add(this.pnlAdviser);
            this.pnlContent.Location = new System.Drawing.Point(230, 58);
            this.pnlContent.Margin = new System.Windows.Forms.Padding(2);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Size = new System.Drawing.Size(950, 722);
            this.pnlContent.TabIndex = 7;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(39)))), ((int)(((byte)(61)))));
            this.label2.Location = new System.Drawing.Point(32, 32);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(288, 41);
            this.label2.TabIndex = 0;
            this.label2.Text = "Course Progression";
            // 
            // pnlAdviser
            // 
            this.pnlAdviser.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlAdviser.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlAdviser.Controls.Add(this.lblAdviserTitle);
            this.pnlAdviser.Controls.Add(this.lblAdviserName);
            this.pnlAdviser.Controls.Add(this.lblAdviserEmail);
            this.pnlAdviser.Location = new System.Drawing.Point(32, 210);
            this.pnlAdviser.Margin = new System.Windows.Forms.Padding(2);
            this.pnlAdviser.Name = "pnlAdviser";
            this.pnlAdviser.Size = new System.Drawing.Size(858, 130);
            this.pnlAdviser.TabIndex = 5;
            // 
            // lblAdviserTitle
            // 
            this.lblAdviserTitle.AutoSize = true;
            this.lblAdviserTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblAdviserTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAdviserTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(39)))), ((int)(((byte)(61)))));
            this.lblAdviserTitle.Location = new System.Drawing.Point(16, 14);
            this.lblAdviserTitle.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblAdviserTitle.Name = "lblAdviserTitle";
            this.lblAdviserTitle.Size = new System.Drawing.Size(127, 20);
            this.lblAdviserTitle.TabIndex = 0;
            this.lblAdviserTitle.Text = "Assigned adviser";
            // 
            // lblAdviserName
            // 
            this.lblAdviserName.AutoSize = true;
            this.lblAdviserName.BackColor = System.Drawing.Color.Transparent;
            this.lblAdviserName.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAdviserName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(99)))), ((int)(((byte)(121)))));
            this.lblAdviserName.Location = new System.Drawing.Point(16, 46);
            this.lblAdviserName.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblAdviserName.Name = "lblAdviserName";
            this.lblAdviserName.Size = new System.Drawing.Size(92, 19);
            this.lblAdviserName.TabIndex = 1;
            this.lblAdviserName.Text = "Adviser name";
            // 
            // lblAdviserEmail
            // 
            this.lblAdviserEmail.AutoSize = true;
            this.lblAdviserEmail.BackColor = System.Drawing.Color.Transparent;
            this.lblAdviserEmail.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAdviserEmail.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(99)))), ((int)(((byte)(121)))));
            this.lblAdviserEmail.Location = new System.Drawing.Point(16, 72);
            this.lblAdviserEmail.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblAdviserEmail.Name = "lblAdviserEmail";
            this.lblAdviserEmail.Size = new System.Drawing.Size(90, 19);
            this.lblAdviserEmail.TabIndex = 2;
            this.lblAdviserEmail.Text = "Adviser email";
            // 
            // ProgressForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1178, 740);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlTopBar);
            this.Controls.Add(this.pnlSidebar);
            this.Name = "ProgressForm";
            this.Text = "SCAIS | Course Progression";
            this.Load += new System.EventHandler(this.PreogressForm_Load);
            this.pnlSidebar.ResumeLayout(false);
            this.pnlSidebar.PerformLayout();
            this.pnlTopBar.ResumeLayout(false);
            this.pnlTopBar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.sCAISDBDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.enrollmentBindingSource)).EndInit();
            this.pnlContent.ResumeLayout(false);
            this.pnlContent.PerformLayout();
            this.pnlAdviser.ResumeLayout(false);
            this.pnlAdviser.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Label lblBrand;
        private System.Windows.Forms.Label lblInstitute;
        private System.Windows.Forms.Label lblRole;
        private System.Windows.Forms.Button btnNavDashboard;
        private System.Windows.Forms.Button btnNavPlan;
        private System.Windows.Forms.Button btnNavProgress;
        private System.Windows.Forms.Panel pnlTopBar;
        private System.Windows.Forms.Label lblBreadcrumb;
        private System.Windows.Forms.Label lblSemester;
        private System.Windows.Forms.Button btnSignOut;
        private SCAISDataSet sCAISDBDataSet;
        private System.Windows.Forms.BindingSource enrollmentBindingSource;
        private SCAISDataSetTableAdapters.EnrollmentTableAdapter enrollmentTableAdapter;
        private SCAISDataSetTableAdapters.TableAdapterManager tableAdapterManager;
        private System.Windows.Forms.Panel pnlContent;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel pnlAdviser;
        private System.Windows.Forms.Label lblAdviserTitle;
        private System.Windows.Forms.Label lblAdviserName;
        private System.Windows.Forms.Label lblAdviserEmail;
    }
}