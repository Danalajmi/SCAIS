using System.Drawing;
using System.Windows.Forms;

namespace SCAIS
{
    partial class ProgressReportForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.lblBrand = new System.Windows.Forms.Label();
            this.lblInstitute = new System.Windows.Forms.Label();
            this.lblRole = new System.Windows.Forms.Label();
            this.btnNavDashboard = new System.Windows.Forms.Button();
            this.btnNavPlan = new System.Windows.Forms.Button();
            this.btnNavReport = new System.Windows.Forms.Button();
            this.pnlTopBar = new System.Windows.Forms.Panel();
            this.lblBreadcrumb = new System.Windows.Forms.Label();
            this.lblSemester = new System.Windows.Forms.Label();
            this.btnSignOut = new System.Windows.Forms.Button();
            this.pnlContent = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.pnlProgress = new System.Windows.Forms.Panel();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblCourse0 = new System.Windows.Forms.Label();
            this.lblTerm0 = new System.Windows.Forms.Label();
            this.lblStatus0 = new System.Windows.Forms.Label();
            this.lblCredits0 = new System.Windows.Forms.Label();
            this.pnlCourse1 = new System.Windows.Forms.Panel();
            this.lblCourse1 = new System.Windows.Forms.Label();
            this.lblTerm1 = new System.Windows.Forms.Label();
            this.lblStatus1 = new System.Windows.Forms.Label();
            this.lblCredits1 = new System.Windows.Forms.Label();
            this.pnlCourse2 = new System.Windows.Forms.Panel();
            this.lblCourse2 = new System.Windows.Forms.Label();
            this.lblTerm2 = new System.Windows.Forms.Label();
            this.lblStatus2 = new System.Windows.Forms.Label();
            this.lblCredits2 = new System.Windows.Forms.Label();
            this.pnlCourse3 = new System.Windows.Forms.Panel();
            this.lblCourse3 = new System.Windows.Forms.Label();
            this.lblTerm3 = new System.Windows.Forms.Label();
            this.lblStatus3 = new System.Windows.Forms.Label();
            this.lblCredits3 = new System.Windows.Forms.Label();
            this.pnlCourse4 = new System.Windows.Forms.Panel();
            this.lblCourse4 = new System.Windows.Forms.Label();
            this.lblTerm4 = new System.Windows.Forms.Label();
            this.lblStatus4 = new System.Windows.Forms.Label();
            this.lblCredits4 = new System.Windows.Forms.Label();
            this.pnlCourse5 = new System.Windows.Forms.Panel();
            this.lblCourse5 = new System.Windows.Forms.Label();
            this.lblTerm5 = new System.Windows.Forms.Label();
            this.lblStatus5 = new System.Windows.Forms.Label();
            this.lblCredits5 = new System.Windows.Forms.Label();
            this.pnlSidebar.SuspendLayout();
            this.pnlTopBar.SuspendLayout();
            this.pnlContent.SuspendLayout();
            this.pnlProgress.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.pnlCourse1.SuspendLayout();
            this.pnlCourse2.SuspendLayout();
            this.pnlCourse3.SuspendLayout();
            this.pnlCourse4.SuspendLayout();
            this.pnlCourse5.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(37)))), ((int)(((byte)(57)))));
            this.pnlSidebar.Controls.Add(this.lblBrand);
            this.pnlSidebar.Controls.Add(this.lblInstitute);
            this.pnlSidebar.Controls.Add(this.lblRole);
            this.pnlSidebar.Controls.Add(this.btnNavDashboard);
            this.pnlSidebar.Controls.Add(this.btnNavPlan);
            this.pnlSidebar.Controls.Add(this.btnNavReport);
            this.pnlSidebar.Location = new System.Drawing.Point(0, 0);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(230, 780);
            this.pnlSidebar.TabIndex = 0;
            // 
            // lblBrand
            // 
            this.lblBrand.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblBrand.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.lblBrand.Location = new System.Drawing.Point(17, 16);
            this.lblBrand.Name = "lblBrand";
            this.lblBrand.Size = new System.Drawing.Size(198, 35);
            this.lblBrand.TabIndex = 0;
            this.lblBrand.Text = "SCAIS";
            this.lblBrand.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblInstitute
            // 
            this.lblInstitute.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblInstitute.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(208)))), ((int)(((byte)(226)))));
            this.lblInstitute.Location = new System.Drawing.Point(18, 58);
            this.lblInstitute.Name = "lblInstitute";
            this.lblInstitute.Size = new System.Drawing.Size(210, 21);
            this.lblInstitute.TabIndex = 1;
            this.lblInstitute.Text = "Bahrain Institute of Technology";
            this.lblInstitute.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblRole
            // 
            this.lblRole.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblRole.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(165)))), ((int)(((byte)(187)))), ((int)(((byte)(208)))));
            this.lblRole.Location = new System.Drawing.Point(18, 84);
            this.lblRole.Name = "lblRole";
            this.lblRole.Size = new System.Drawing.Size(180, 21);
            this.lblRole.TabIndex = 2;
            this.lblRole.Text = "STUDENT";
            this.lblRole.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnNavDashboard
            // 
            this.btnNavDashboard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(37)))), ((int)(((byte)(57)))));
            this.btnNavDashboard.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavDashboard.FlatAppearance.BorderSize = 0;
            this.btnNavDashboard.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(82)))), ((int)(((byte)(117)))));
            this.btnNavDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavDashboard.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.btnNavDashboard.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(205)))), ((int)(((byte)(219)))), ((int)(((byte)(234)))));
            this.btnNavDashboard.Location = new System.Drawing.Point(20, 114);
            this.btnNavDashboard.Name = "btnNavDashboard";
            this.btnNavDashboard.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnNavDashboard.Size = new System.Drawing.Size(190, 41);
            this.btnNavDashboard.TabIndex = 3;
            this.btnNavDashboard.Text = "Dashboard";
            this.btnNavDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavDashboard.UseVisualStyleBackColor = false;
            // 
            // btnNavPlan
            // 
            this.btnNavPlan.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(37)))), ((int)(((byte)(57)))));
            this.btnNavPlan.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavPlan.FlatAppearance.BorderSize = 0;
            this.btnNavPlan.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(82)))), ((int)(((byte)(117)))));
            this.btnNavPlan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavPlan.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.btnNavPlan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(205)))), ((int)(((byte)(219)))), ((int)(((byte)(234)))));
            this.btnNavPlan.Location = new System.Drawing.Point(20, 168);
            this.btnNavPlan.Name = "btnNavPlan";
            this.btnNavPlan.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnNavPlan.Size = new System.Drawing.Size(190, 41);
            this.btnNavPlan.TabIndex = 4;
            this.btnNavPlan.Text = "Plan courses";
            this.btnNavPlan.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavPlan.UseVisualStyleBackColor = false;
            // 
            // btnNavReport
            // 
            this.btnNavReport.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(62)))), ((int)(((byte)(85)))));
            this.btnNavReport.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavReport.FlatAppearance.BorderSize = 0;
            this.btnNavReport.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(82)))), ((int)(((byte)(117)))));
            this.btnNavReport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavReport.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.btnNavReport.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnNavReport.Location = new System.Drawing.Point(20, 222);
            this.btnNavReport.Name = "btnNavReport";
            this.btnNavReport.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnNavReport.Size = new System.Drawing.Size(190, 41);
            this.btnNavReport.TabIndex = 5;
            this.btnNavReport.Text = "Reports";
            this.btnNavReport.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavReport.UseVisualStyleBackColor = false;
            this.btnNavReport.Click += new System.EventHandler(this.btnNavReport_Click);
            // 
            // pnlTopBar
            // 
            this.pnlTopBar.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlTopBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlTopBar.Controls.Add(this.lblBreadcrumb);
            this.pnlTopBar.Controls.Add(this.lblSemester);
            this.pnlTopBar.Controls.Add(this.btnSignOut);
            this.pnlTopBar.Location = new System.Drawing.Point(230, 0);
            this.pnlTopBar.Name = "pnlTopBar";
            this.pnlTopBar.Size = new System.Drawing.Size(950, 58);
            this.pnlTopBar.TabIndex = 1;
            // 
            // lblBreadcrumb
            // 
            this.lblBreadcrumb.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblBreadcrumb.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(87)))), ((int)(((byte)(106)))));
            this.lblBreadcrumb.Location = new System.Drawing.Point(29, 14);
            this.lblBreadcrumb.Name = "lblBreadcrumb";
            this.lblBreadcrumb.Size = new System.Drawing.Size(400, 24);
            this.lblBreadcrumb.TabIndex = 0;
            this.lblBreadcrumb.Text = "Academic Advising  /  My progress";
            this.lblBreadcrumb.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblSemester
            // 
            this.lblSemester.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSemester.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(237)))), ((int)(((byte)(250)))));
            this.lblSemester.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblSemester.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(74)))), ((int)(((byte)(112)))));
            this.lblSemester.Location = new System.Drawing.Point(468, 16);
            this.lblSemester.Name = "lblSemester";
            this.lblSemester.Size = new System.Drawing.Size(136, 26);
            this.lblSemester.TabIndex = 1;
            this.lblSemester.Text = "Semester 2 · 2026/27";
            this.lblSemester.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnSignOut
            // 
            this.btnSignOut.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSignOut.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnSignOut.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSignOut.FlatAppearance.BorderSize = 0;
            this.btnSignOut.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSignOut.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.btnSignOut.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(39)))), ((int)(((byte)(62)))));
            this.btnSignOut.Location = new System.Drawing.Point(827, 9);
            this.btnSignOut.Name = "btnSignOut";
            this.btnSignOut.Size = new System.Drawing.Size(95, 40);
            this.btnSignOut.TabIndex = 2;
            this.btnSignOut.Text = "Sign out";
            this.btnSignOut.UseVisualStyleBackColor = false;
            // 
            // pnlContent
            // 
            this.pnlContent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(248)))));
            this.pnlContent.Controls.Add(this.lblTitle);
            this.pnlContent.Controls.Add(this.lblSubtitle);
            this.pnlContent.Controls.Add(this.pnlProgress);
            this.pnlContent.Location = new System.Drawing.Point(262, 84);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Size = new System.Drawing.Size(860, 630);
            this.pnlContent.TabIndex = 2;
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 31F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(39)))), ((int)(((byte)(62)))));
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(840, 47);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "My progress";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(82)))), ((int)(((byte)(105)))), ((int)(((byte)(136)))));
            this.lblSubtitle.Location = new System.Drawing.Point(0, 49);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(840, 24);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "Maya Hassan · Programming specialization · Student BIT-24017";
            this.lblSubtitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlProgress
            // 
            this.pnlProgress.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlProgress.Controls.Add(this.pnlHeader);
            this.pnlProgress.Controls.Add(this.pnlCourse1);
            this.pnlProgress.Controls.Add(this.pnlCourse2);
            this.pnlProgress.Controls.Add(this.pnlCourse3);
            this.pnlProgress.Controls.Add(this.pnlCourse4);
            this.pnlProgress.Controls.Add(this.pnlCourse5);
            this.pnlProgress.Location = new System.Drawing.Point(0, 94);
            this.pnlProgress.Name = "pnlProgress";
            this.pnlProgress.Size = new System.Drawing.Size(860, 316);
            this.pnlProgress.TabIndex = 2;
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(241)))), ((int)(((byte)(246)))));
            this.pnlHeader.Controls.Add(this.lblCourse0);
            this.pnlHeader.Controls.Add(this.lblTerm0);
            this.pnlHeader.Controls.Add(this.lblStatus0);
            this.pnlHeader.Controls.Add(this.lblCredits0);
            this.pnlHeader.Location = new System.Drawing.Point(1, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(858, 40);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblCourse0
            // 
            this.lblCourse0.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblCourse0.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(82)))), ((int)(((byte)(105)))), ((int)(((byte)(136)))));
            this.lblCourse0.Location = new System.Drawing.Point(14, 0);
            this.lblCourse0.Name = "lblCourse0";
            this.lblCourse0.Size = new System.Drawing.Size(325, 40);
            this.lblCourse0.TabIndex = 0;
            this.lblCourse0.Text = "COURSE";
            this.lblCourse0.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblTerm0
            // 
            this.lblTerm0.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblTerm0.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(82)))), ((int)(((byte)(105)))), ((int)(((byte)(136)))));
            this.lblTerm0.Location = new System.Drawing.Point(344, 0);
            this.lblTerm0.Name = "lblTerm0";
            this.lblTerm0.Size = new System.Drawing.Size(190, 40);
            this.lblTerm0.TabIndex = 1;
            this.lblTerm0.Text = "TERM";
            this.lblTerm0.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblStatus0
            // 
            this.lblStatus0.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblStatus0.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(82)))), ((int)(((byte)(105)))), ((int)(((byte)(136)))));
            this.lblStatus0.Location = new System.Drawing.Point(541, 0);
            this.lblStatus0.Name = "lblStatus0";
            this.lblStatus0.Size = new System.Drawing.Size(193, 40);
            this.lblStatus0.TabIndex = 2;
            this.lblStatus0.Text = "STATUS";
            this.lblStatus0.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblCredits0
            // 
            this.lblCredits0.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblCredits0.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(82)))), ((int)(((byte)(105)))), ((int)(((byte)(136)))));
            this.lblCredits0.Location = new System.Drawing.Point(744, 0);
            this.lblCredits0.Name = "lblCredits0";
            this.lblCredits0.Size = new System.Drawing.Size(100, 40);
            this.lblCredits0.TabIndex = 3;
            this.lblCredits0.Text = "CREDITS";
            this.lblCredits0.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlCourse1
            // 
            this.pnlCourse1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlCourse1.Controls.Add(this.lblCourse1);
            this.pnlCourse1.Controls.Add(this.lblTerm1);
            this.pnlCourse1.Controls.Add(this.lblStatus1);
            this.pnlCourse1.Controls.Add(this.lblCredits1);
            this.pnlCourse1.Location = new System.Drawing.Point(1, 41);
            this.pnlCourse1.Name = "pnlCourse1";
            this.pnlCourse1.Size = new System.Drawing.Size(858, 55);
            this.pnlCourse1.TabIndex = 1;
            // 
            // lblCourse1
            // 
            this.lblCourse1.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblCourse1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(39)))), ((int)(((byte)(62)))));
            this.lblCourse1.Location = new System.Drawing.Point(14, 0);
            this.lblCourse1.Name = "lblCourse1";
            this.lblCourse1.Size = new System.Drawing.Size(325, 55);
            this.lblCourse1.TabIndex = 0;
            this.lblCourse1.Text = "IT6002 · Programming II";
            this.lblCourse1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblTerm1
            // 
            this.lblTerm1.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblTerm1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(39)))), ((int)(((byte)(62)))));
            this.lblTerm1.Location = new System.Drawing.Point(344, 0);
            this.lblTerm1.Name = "lblTerm1";
            this.lblTerm1.Size = new System.Drawing.Size(190, 55);
            this.lblTerm1.TabIndex = 1;
            this.lblTerm1.Text = "Semester 1 · 2025/26";
            this.lblTerm1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblStatus1
            // 
            this.lblStatus1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(221)))), ((int)(((byte)(243)))), ((int)(((byte)(236)))));
            this.lblStatus1.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblStatus1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(108)))), ((int)(((byte)(96)))));
            this.lblStatus1.Location = new System.Drawing.Point(541, 14);
            this.lblStatus1.Name = "lblStatus1";
            this.lblStatus1.Size = new System.Drawing.Size(81, 27);
            this.lblStatus1.TabIndex = 2;
            this.lblStatus1.Text = "Completed";
            this.lblStatus1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblCredits1
            // 
            this.lblCredits1.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblCredits1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(39)))), ((int)(((byte)(62)))));
            this.lblCredits1.Location = new System.Drawing.Point(744, 0);
            this.lblCredits1.Name = "lblCredits1";
            this.lblCredits1.Size = new System.Drawing.Size(100, 55);
            this.lblCredits1.TabIndex = 3;
            this.lblCredits1.Text = "3";
            this.lblCredits1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlCourse2
            // 
            this.pnlCourse2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.pnlCourse2.Controls.Add(this.lblCourse2);
            this.pnlCourse2.Controls.Add(this.lblTerm2);
            this.pnlCourse2.Controls.Add(this.lblStatus2);
            this.pnlCourse2.Controls.Add(this.lblCredits2);
            this.pnlCourse2.Location = new System.Drawing.Point(1, 96);
            this.pnlCourse2.Name = "pnlCourse2";
            this.pnlCourse2.Size = new System.Drawing.Size(858, 55);
            this.pnlCourse2.TabIndex = 2;
            // 
            // lblCourse2
            // 
            this.lblCourse2.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblCourse2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(39)))), ((int)(((byte)(62)))));
            this.lblCourse2.Location = new System.Drawing.Point(14, 0);
            this.lblCourse2.Name = "lblCourse2";
            this.lblCourse2.Size = new System.Drawing.Size(325, 55);
            this.lblCourse2.TabIndex = 0;
            this.lblCourse2.Text = "IT6005 · Database 1";
            this.lblCourse2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblTerm2
            // 
            this.lblTerm2.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblTerm2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(39)))), ((int)(((byte)(62)))));
            this.lblTerm2.Location = new System.Drawing.Point(344, 0);
            this.lblTerm2.Name = "lblTerm2";
            this.lblTerm2.Size = new System.Drawing.Size(190, 55);
            this.lblTerm2.TabIndex = 1;
            this.lblTerm2.Text = "Semester 1 · 2026/27";
            this.lblTerm2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblStatus2
            // 
            this.lblStatus2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(237)))), ((int)(((byte)(252)))));
            this.lblStatus2.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblStatus2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(76)))), ((int)(((byte)(147)))));
            this.lblStatus2.Location = new System.Drawing.Point(541, 14);
            this.lblStatus2.Name = "lblStatus2";
            this.lblStatus2.Size = new System.Drawing.Size(84, 27);
            this.lblStatus2.TabIndex = 2;
            this.lblStatus2.Text = "In progress";
            this.lblStatus2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblCredits2
            // 
            this.lblCredits2.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblCredits2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(39)))), ((int)(((byte)(62)))));
            this.lblCredits2.Location = new System.Drawing.Point(744, 0);
            this.lblCredits2.Name = "lblCredits2";
            this.lblCredits2.Size = new System.Drawing.Size(100, 55);
            this.lblCredits2.TabIndex = 3;
            this.lblCredits2.Text = "3";
            this.lblCredits2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlCourse3
            // 
            this.pnlCourse3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlCourse3.Controls.Add(this.lblCourse3);
            this.pnlCourse3.Controls.Add(this.lblTerm3);
            this.pnlCourse3.Controls.Add(this.lblStatus3);
            this.pnlCourse3.Controls.Add(this.lblCredits3);
            this.pnlCourse3.Location = new System.Drawing.Point(1, 151);
            this.pnlCourse3.Name = "pnlCourse3";
            this.pnlCourse3.Size = new System.Drawing.Size(858, 55);
            this.pnlCourse3.TabIndex = 3;
            // 
            // lblCourse3
            // 
            this.lblCourse3.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblCourse3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(39)))), ((int)(((byte)(62)))));
            this.lblCourse3.Location = new System.Drawing.Point(14, 0);
            this.lblCourse3.Name = "lblCourse3";
            this.lblCourse3.Size = new System.Drawing.Size(325, 55);
            this.lblCourse3.TabIndex = 0;
            this.lblCourse3.Text = "IT7006 · Object Oriented Design";
            this.lblCourse3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblTerm3
            // 
            this.lblTerm3.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblTerm3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(39)))), ((int)(((byte)(62)))));
            this.lblTerm3.Location = new System.Drawing.Point(344, 0);
            this.lblTerm3.Name = "lblTerm3";
            this.lblTerm3.Size = new System.Drawing.Size(190, 55);
            this.lblTerm3.TabIndex = 1;
            this.lblTerm3.Text = "Semester 2 · 2026/27";
            this.lblTerm3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblStatus3
            // 
            this.lblStatus3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(241)))), ((int)(((byte)(246)))));
            this.lblStatus3.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblStatus3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(82)))), ((int)(((byte)(105)))), ((int)(((byte)(136)))));
            this.lblStatus3.Location = new System.Drawing.Point(541, 14);
            this.lblStatus3.Name = "lblStatus3";
            this.lblStatus3.Size = new System.Drawing.Size(132, 27);
            this.lblStatus3.TabIndex = 2;
            this.lblStatus3.Text = "Pending · Approved";
            this.lblStatus3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblCredits3
            // 
            this.lblCredits3.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblCredits3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(39)))), ((int)(((byte)(62)))));
            this.lblCredits3.Location = new System.Drawing.Point(744, 0);
            this.lblCredits3.Name = "lblCredits3";
            this.lblCredits3.Size = new System.Drawing.Size(100, 55);
            this.lblCredits3.TabIndex = 3;
            this.lblCredits3.Text = "3";
            this.lblCredits3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlCourse4
            // 
            this.pnlCourse4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.pnlCourse4.Controls.Add(this.lblCourse4);
            this.pnlCourse4.Controls.Add(this.lblTerm4);
            this.pnlCourse4.Controls.Add(this.lblStatus4);
            this.pnlCourse4.Controls.Add(this.lblCredits4);
            this.pnlCourse4.Location = new System.Drawing.Point(1, 206);
            this.pnlCourse4.Name = "pnlCourse4";
            this.pnlCourse4.Size = new System.Drawing.Size(858, 55);
            this.pnlCourse4.TabIndex = 4;
            // 
            // lblCourse4
            // 
            this.lblCourse4.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblCourse4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(39)))), ((int)(((byte)(62)))));
            this.lblCourse4.Location = new System.Drawing.Point(14, 0);
            this.lblCourse4.Name = "lblCourse4";
            this.lblCourse4.Size = new System.Drawing.Size(325, 55);
            this.lblCourse4.TabIndex = 0;
            this.lblCourse4.Text = "IT7008 · Software Testing";
            this.lblCourse4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblTerm4
            // 
            this.lblTerm4.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblTerm4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(39)))), ((int)(((byte)(62)))));
            this.lblTerm4.Location = new System.Drawing.Point(344, 0);
            this.lblTerm4.Name = "lblTerm4";
            this.lblTerm4.Size = new System.Drawing.Size(190, 55);
            this.lblTerm4.TabIndex = 1;
            this.lblTerm4.Text = "Semester 2 · 2026/27";
            this.lblTerm4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblStatus4
            // 
            this.lblStatus4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(241)))), ((int)(((byte)(246)))));
            this.lblStatus4.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblStatus4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(82)))), ((int)(((byte)(105)))), ((int)(((byte)(136)))));
            this.lblStatus4.Location = new System.Drawing.Point(541, 14);
            this.lblStatus4.Name = "lblStatus4";
            this.lblStatus4.Size = new System.Drawing.Size(132, 27);
            this.lblStatus4.TabIndex = 2;
            this.lblStatus4.Text = "Pending · Approved";
            this.lblStatus4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblCredits4
            // 
            this.lblCredits4.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblCredits4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(39)))), ((int)(((byte)(62)))));
            this.lblCredits4.Location = new System.Drawing.Point(744, 0);
            this.lblCredits4.Name = "lblCredits4";
            this.lblCredits4.Size = new System.Drawing.Size(100, 55);
            this.lblCredits4.TabIndex = 3;
            this.lblCredits4.Text = "3";
            this.lblCredits4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlCourse5
            // 
            this.pnlCourse5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlCourse5.Controls.Add(this.lblCourse5);
            this.pnlCourse5.Controls.Add(this.lblTerm5);
            this.pnlCourse5.Controls.Add(this.lblStatus5);
            this.pnlCourse5.Controls.Add(this.lblCredits5);
            this.pnlCourse5.Location = new System.Drawing.Point(1, 261);
            this.pnlCourse5.Name = "pnlCourse5";
            this.pnlCourse5.Size = new System.Drawing.Size(858, 55);
            this.pnlCourse5.TabIndex = 5;
            // 
            // lblCourse5
            // 
            this.lblCourse5.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblCourse5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(39)))), ((int)(((byte)(62)))));
            this.lblCourse5.Location = new System.Drawing.Point(14, 0);
            this.lblCourse5.Name = "lblCourse5";
            this.lblCourse5.Size = new System.Drawing.Size(325, 55);
            this.lblCourse5.TabIndex = 0;
            this.lblCourse5.Text = "IT7010 · Database 2";
            this.lblCourse5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblTerm5
            // 
            this.lblTerm5.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblTerm5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(39)))), ((int)(((byte)(62)))));
            this.lblTerm5.Location = new System.Drawing.Point(344, 0);
            this.lblTerm5.Name = "lblTerm5";
            this.lblTerm5.Size = new System.Drawing.Size(190, 55);
            this.lblTerm5.TabIndex = 1;
            this.lblTerm5.Text = "Future semester";
            this.lblTerm5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblStatus5
            // 
            this.lblStatus5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(241)))), ((int)(((byte)(246)))));
            this.lblStatus5.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblStatus5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(82)))), ((int)(((byte)(105)))), ((int)(((byte)(136)))));
            this.lblStatus5.Location = new System.Drawing.Point(541, 14);
            this.lblStatus5.Name = "lblStatus5";
            this.lblStatus5.Size = new System.Drawing.Size(66, 27);
            this.lblStatus5.TabIndex = 2;
            this.lblStatus5.Text = "Pending";
            this.lblStatus5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblCredits5
            // 
            this.lblCredits5.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblCredits5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(39)))), ((int)(((byte)(62)))));
            this.lblCredits5.Location = new System.Drawing.Point(744, 0);
            this.lblCredits5.Name = "lblCredits5";
            this.lblCredits5.Size = new System.Drawing.Size(100, 55);
            this.lblCredits5.TabIndex = 3;
            this.lblCredits5.Text = "3";
            this.lblCredits5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // ProgressReportForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoScroll = true;
            this.AutoScrollMinSize = new System.Drawing.Size(1140, 730);
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(248)))));
            this.ClientSize = new System.Drawing.Size(1180, 780);
            this.Controls.Add(this.pnlSidebar);
            this.Controls.Add(this.pnlTopBar);
            this.Controls.Add(this.pnlContent);
            this.Name = "ProgressReportForm";
            this.Text = "SCAIS | My progress";
            this.pnlSidebar.ResumeLayout(false);
            this.pnlTopBar.ResumeLayout(false);
            this.pnlContent.ResumeLayout(false);
            this.pnlProgress.ResumeLayout(false);
            this.pnlHeader.ResumeLayout(false);
            this.pnlCourse1.ResumeLayout(false);
            this.pnlCourse2.ResumeLayout(false);
            this.pnlCourse3.ResumeLayout(false);
            this.pnlCourse4.ResumeLayout(false);
            this.pnlCourse5.ResumeLayout(false);
            this.ResumeLayout(false);

        }
        #endregion

        private Panel pnlSidebar;
        private Label lblBrand;
        private Label lblInstitute;
        private Label lblRole;
        private Button btnNavDashboard;
        private Button btnNavPlan;
        private Button btnNavReport;
        private Panel pnlTopBar;
        private Label lblBreadcrumb;
        private Label lblSemester;
        private Button btnSignOut;
        private Panel pnlContent;
        private Label lblTitle;
        private Label lblSubtitle;
        private Panel pnlProgress;
        private Panel pnlHeader;
        private Label lblCourse0;
        private Label lblTerm0;
        private Label lblStatus0;
        private Label lblCredits0;
        private Panel pnlCourse1;
        private Label lblCourse1;
        private Label lblTerm1;
        private Label lblStatus1;
        private Label lblCredits1;
        private Panel pnlCourse2;
        private Label lblCourse2;
        private Label lblTerm2;
        private Label lblStatus2;
        private Label lblCredits2;
        private Panel pnlCourse3;
        private Label lblCourse3;
        private Label lblTerm3;
        private Label lblStatus3;
        private Label lblCredits3;
        private Panel pnlCourse4;
        private Label lblCourse4;
        private Label lblTerm4;
        private Label lblStatus4;
        private Label lblCredits4;
        private Panel pnlCourse5;
        private Label lblCourse5;
        private Label lblTerm5;
        private Label lblStatus5;
        private Label lblCredits5;
    }
}
