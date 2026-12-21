using System.Drawing;
using System.Windows.Forms;

namespace SCAIS
{
    partial class ReportsForm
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
            this.btnNavProgress = new System.Windows.Forms.Button();
            this.btnNavReport = new System.Windows.Forms.Button();
            this.pnlTopBar = new System.Windows.Forms.Panel();
            this.lblBreadcrumb = new System.Windows.Forms.Label();
            this.lblSemester = new System.Windows.Forms.Label();
            this.btnSignOut = new System.Windows.Forms.Button();
            this.pnlContent = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.pnlCard1 = new System.Windows.Forms.Panel();
            this.lblCard1Value = new System.Windows.Forms.Label();
            this.lblCard1Caption = new System.Windows.Forms.Label();
            this.pnlAdvising = new System.Windows.Forms.Panel();
            this.lblAdvising = new System.Windows.Forms.Label();
            this.lblAdvisingSummary = new System.Windows.Forms.Label();
            this.lblAdvisingDetail = new System.Windows.Forms.Label();
            this.btnGenerateAdvising = new System.Windows.Forms.Button();
            this.pnlProgression = new System.Windows.Forms.Panel();
            this.lblProgression = new System.Windows.Forms.Label();
            this.lblProgressionSummary = new System.Windows.Forms.Label();
            this.lblProgressionDetail = new System.Windows.Forms.Label();
            this.btnGenerateProgression = new System.Windows.Forms.Button();
            this.pnlRecent = new System.Windows.Forms.Panel();
            this.lblRecent = new System.Windows.Forms.Label();
            this.pnlRuleAdvising = new System.Windows.Forms.Panel();
            this.lblRecentAdvising = new System.Windows.Forms.Label();
            this.lblDateAdvising = new System.Windows.Forms.Label();
            this.btnViewAdvising = new System.Windows.Forms.Button();
            this.pnlRuleProgression = new System.Windows.Forms.Panel();
            this.lblRecentProgression = new System.Windows.Forms.Label();
            this.lblDateProgression = new System.Windows.Forms.Label();
            this.btnViewProgression = new System.Windows.Forms.Button();
            this.pnlSidebar.SuspendLayout();
            this.pnlTopBar.SuspendLayout();
            this.pnlContent.SuspendLayout();
            this.pnlCard1.SuspendLayout();
            this.pnlAdvising.SuspendLayout();
            this.pnlProgression.SuspendLayout();
            this.pnlRecent.SuspendLayout();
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
            this.pnlSidebar.Controls.Add(this.btnNavProgress);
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
            this.btnNavDashboard.Click += new System.EventHandler(this.btnNavDashboard_Click);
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
            this.btnNavPlan.Text = "Plan Courses";
            this.btnNavPlan.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavPlan.UseVisualStyleBackColor = false;
            this.btnNavPlan.Click += new System.EventHandler(this.btnNavPlan_Click);
            //
            // btnNavProgress
            //
            this.btnNavProgress.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(37)))), ((int)(((byte)(57)))));
            this.btnNavProgress.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavProgress.FlatAppearance.BorderSize = 0;
            this.btnNavProgress.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(82)))), ((int)(((byte)(117)))));
            this.btnNavProgress.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavProgress.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.btnNavProgress.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(205)))), ((int)(((byte)(219)))), ((int)(((byte)(234)))));
            this.btnNavProgress.Location = new System.Drawing.Point(20, 222);
            this.btnNavProgress.Name = "btnNavProgress";
            this.btnNavProgress.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnNavProgress.Size = new System.Drawing.Size(190, 41);
            this.btnNavProgress.TabIndex = 5;
            this.btnNavProgress.Text = "My Progress";
            this.btnNavProgress.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavProgress.UseVisualStyleBackColor = false;
            this.btnNavProgress.Click += new System.EventHandler(this.btnNavProgress_Click);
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
            this.btnNavReport.Location = new System.Drawing.Point(20, 276);
            this.btnNavReport.Name = "btnNavReport";
            this.btnNavReport.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnNavReport.Size = new System.Drawing.Size(190, 41);
            this.btnNavReport.TabIndex = 6;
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
            this.lblBreadcrumb.Text = "Student  /  Reports";
            this.lblBreadcrumb.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblSemester
            // 
            this.lblSemester.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSemester.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(237)))), ((int)(((byte)(250)))));
            this.lblSemester.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblSemester.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(74)))), ((int)(((byte)(112)))));
            this.lblSemester.Location = new System.Drawing.Point(543, 16);
            this.lblSemester.Name = "lblSemester";
            this.lblSemester.Visible = false;
            this.lblSemester.Size = new System.Drawing.Size(133, 26);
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
            this.btnSignOut.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(39)))), ((int)(((byte)(55)))));
            this.btnSignOut.Location = new System.Drawing.Point(827, 9);
            this.btnSignOut.Name = "btnSignOut";
            this.btnSignOut.Size = new System.Drawing.Size(95, 40);
            this.btnSignOut.TabIndex = 2;
            this.btnSignOut.Text = "Sign out";
            this.btnSignOut.UseVisualStyleBackColor = false;
            this.btnSignOut.Click += new System.EventHandler(this.btnSignOut_Click);
            // 
            // pnlContent
            // 
            this.pnlContent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(248)))));
            this.pnlContent.Controls.Add(this.lblTitle);
            this.pnlContent.Controls.Add(this.lblSubtitle);
            this.pnlContent.Controls.Add(this.pnlCard1);
            this.pnlContent.Controls.Add(this.pnlAdvising);
            this.pnlContent.Controls.Add(this.pnlProgression);
            this.pnlContent.Controls.Add(this.pnlRecent);
            this.pnlContent.Location = new System.Drawing.Point(262, 84);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Size = new System.Drawing.Size(860, 522);
            this.pnlContent.TabIndex = 2;
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 31F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(39)))), ((int)(((byte)(55)))));
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(500, 47);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Student Reports";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(98)))), ((int)(((byte)(116)))), ((int)(((byte)(133)))));
            this.lblSubtitle.Location = new System.Drawing.Point(0, 45);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(850, 24);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "Maya Hassan · BIT-24017 · Programming · Semester 2 · 2026/27";
            this.lblSubtitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlCard1
            // 
            this.pnlCard1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlCard1.Controls.Add(this.lblCard1Value);
            this.pnlCard1.Controls.Add(this.lblCard1Caption);
            this.pnlCard1.Location = new System.Drawing.Point(0, 94);
            this.pnlCard1.Name = "pnlCard1";
            this.pnlCard1.Size = new System.Drawing.Size(860, 93);
            this.pnlCard1.TabIndex = 2;
            // 
            // lblCard1Value
            // 
            this.lblCard1Value.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblCard1Value.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(39)))), ((int)(((byte)(55)))));
            this.lblCard1Value.Location = new System.Drawing.Point(17, 12);
            this.lblCard1Value.Name = "lblCard1Value";
            this.lblCard1Value.Size = new System.Drawing.Size(820, 27);
            this.lblCard1Value.TabIndex = 0;
            this.lblCard1Value.Text = "Generate academic reports";
            this.lblCard1Value.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblCard1Value.Click += new System.EventHandler(this.lblCard1Value_Click);
            // 
            // lblCard1Caption
            // 
            this.lblCard1Caption.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblCard1Caption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(98)))), ((int)(((byte)(116)))), ((int)(((byte)(133)))));
            this.lblCard1Caption.Location = new System.Drawing.Point(18, 41);
            this.lblCard1Caption.Name = "lblCard1Caption";
            this.lblCard1Caption.Size = new System.Drawing.Size(820, 23);
            this.lblCard1Caption.TabIndex = 1;
            this.lblCard1Caption.Text = "View your academic standing, planned courses and adviser recommendations.";
            this.lblCard1Caption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlAdvising
            // 
            this.pnlAdvising.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlAdvising.Controls.Add(this.lblAdvising);
            this.pnlAdvising.Controls.Add(this.lblAdvisingSummary);
            this.pnlAdvising.Controls.Add(this.lblAdvisingDetail);
            this.pnlAdvising.Controls.Add(this.btnGenerateAdvising);
            this.pnlAdvising.Location = new System.Drawing.Point(0, 205);
            this.pnlAdvising.Name = "pnlAdvising";
            this.pnlAdvising.Size = new System.Drawing.Size(416, 115);
            this.pnlAdvising.TabIndex = 3;
            // 
            // lblAdvising
            // 
            this.lblAdvising.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblAdvising.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(39)))), ((int)(((byte)(55)))));
            this.lblAdvising.Location = new System.Drawing.Point(17, 13);
            this.lblAdvising.Name = "lblAdvising";
            this.lblAdvising.Size = new System.Drawing.Size(390, 27);
            this.lblAdvising.TabIndex = 0;
            this.lblAdvising.Text = "Course advising report";
            this.lblAdvising.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblAdvisingSummary
            // 
            this.lblAdvisingSummary.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblAdvisingSummary.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(98)))), ((int)(((byte)(116)))), ((int)(((byte)(133)))));
            this.lblAdvisingSummary.Location = new System.Drawing.Point(18, 48);
            this.lblAdvisingSummary.Name = "lblAdvisingSummary";
            this.lblAdvisingSummary.Size = new System.Drawing.Size(393, 18);
            this.lblAdvisingSummary.TabIndex = 1;
            this.lblAdvisingSummary.Text = "Review course recommendations, selected courses and adviser";
            this.lblAdvisingSummary.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblAdvisingDetail
            // 
            this.lblAdvisingDetail.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblAdvisingDetail.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(98)))), ((int)(((byte)(116)))), ((int)(((byte)(133)))));
            this.lblAdvisingDetail.Location = new System.Drawing.Point(18, 63);
            this.lblAdvisingDetail.Name = "lblAdvisingDetail";
            this.lblAdvisingDetail.Size = new System.Drawing.Size(225, 18);
            this.lblAdvisingDetail.TabIndex = 2;
            this.lblAdvisingDetail.Text = "remarks.";
            this.lblAdvisingDetail.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnGenerateAdvising
            // 
            this.btnGenerateAdvising.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(242)))), ((int)(((byte)(251)))));
            this.btnGenerateAdvising.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGenerateAdvising.FlatAppearance.BorderSize = 0;
            this.btnGenerateAdvising.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGenerateAdvising.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.btnGenerateAdvising.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(102)))), ((int)(((byte)(202)))));
            this.btnGenerateAdvising.Location = new System.Drawing.Point(261, 73);
            this.btnGenerateAdvising.Name = "btnGenerateAdvising";
            this.btnGenerateAdvising.Size = new System.Drawing.Size(136, 37);
            this.btnGenerateAdvising.TabIndex = 3;
            this.btnGenerateAdvising.Text = "Generate report";
            this.btnGenerateAdvising.UseVisualStyleBackColor = false;
            this.btnGenerateAdvising.Click += new System.EventHandler(this.btnGenerateAdvising_Click_1);
            // 
            // pnlProgression
            // 
            this.pnlProgression.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlProgression.Controls.Add(this.lblProgression);
            this.pnlProgression.Controls.Add(this.lblProgressionSummary);
            this.pnlProgression.Controls.Add(this.lblProgressionDetail);
            this.pnlProgression.Controls.Add(this.btnGenerateProgression);
            this.pnlProgression.Location = new System.Drawing.Point(444, 205);
            this.pnlProgression.Name = "pnlProgression";
            this.pnlProgression.Size = new System.Drawing.Size(416, 115);
            this.pnlProgression.TabIndex = 4;
            // 
            // lblProgression
            // 
            this.lblProgression.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblProgression.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(39)))), ((int)(((byte)(55)))));
            this.lblProgression.Location = new System.Drawing.Point(17, 13);
            this.lblProgression.Name = "lblProgression";
            this.lblProgression.Size = new System.Drawing.Size(390, 27);
            this.lblProgression.TabIndex = 0;
            this.lblProgression.Text = "Student progression report";
            this.lblProgression.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblProgressionSummary
            // 
            this.lblProgressionSummary.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblProgressionSummary.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(98)))), ((int)(((byte)(116)))), ((int)(((byte)(133)))));
            this.lblProgressionSummary.Location = new System.Drawing.Point(18, 48);
            this.lblProgressionSummary.Name = "lblProgressionSummary";
            this.lblProgressionSummary.Size = new System.Drawing.Size(393, 18);
            this.lblProgressionSummary.TabIndex = 1;
            this.lblProgressionSummary.Text = "Track completed credits, GPA and remaining programme";
            this.lblProgressionSummary.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblProgressionDetail
            // 
            this.lblProgressionDetail.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblProgressionDetail.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(98)))), ((int)(((byte)(116)))), ((int)(((byte)(133)))));
            this.lblProgressionDetail.Location = new System.Drawing.Point(18, 63);
            this.lblProgressionDetail.Name = "lblProgressionDetail";
            this.lblProgressionDetail.Size = new System.Drawing.Size(225, 18);
            this.lblProgressionDetail.TabIndex = 2;
            this.lblProgressionDetail.Text = "requirements.";
            this.lblProgressionDetail.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnGenerateProgression
            // 
            this.btnGenerateProgression.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(242)))), ((int)(((byte)(251)))));
            this.btnGenerateProgression.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGenerateProgression.FlatAppearance.BorderSize = 0;
            this.btnGenerateProgression.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGenerateProgression.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.btnGenerateProgression.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(102)))), ((int)(((byte)(202)))));
            this.btnGenerateProgression.Location = new System.Drawing.Point(261, 73);
            this.btnGenerateProgression.Name = "btnGenerateProgression";
            this.btnGenerateProgression.Size = new System.Drawing.Size(136, 37);
            this.btnGenerateProgression.TabIndex = 3;
            this.btnGenerateProgression.Text = "Generate report";
            this.btnGenerateProgression.UseVisualStyleBackColor = false;
            this.btnGenerateProgression.Click += new System.EventHandler(this.btnGenerateProgression_Click);
            // 
            // pnlRecent
            // 
            this.pnlRecent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlRecent.Controls.Add(this.lblRecent);
            this.pnlRecent.Controls.Add(this.pnlRuleAdvising);
            this.pnlRecent.Controls.Add(this.lblRecentAdvising);
            this.pnlRecent.Controls.Add(this.lblDateAdvising);
            this.pnlRecent.Controls.Add(this.btnViewAdvising);
            this.pnlRecent.Controls.Add(this.pnlRuleProgression);
            this.pnlRecent.Controls.Add(this.lblRecentProgression);
            this.pnlRecent.Controls.Add(this.lblDateProgression);
            this.pnlRecent.Controls.Add(this.btnViewProgression);
            this.pnlRecent.Location = new System.Drawing.Point(0, 342);
            this.pnlRecent.Name = "pnlRecent";
            this.pnlRecent.Size = new System.Drawing.Size(860, 180);
            this.pnlRecent.TabIndex = 5;
            this.pnlRecent.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlRecent_Paint);
            // 
            // lblRecent
            // 
            this.lblRecent.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblRecent.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(39)))), ((int)(((byte)(55)))));
            this.lblRecent.Location = new System.Drawing.Point(15, 12);
            this.lblRecent.Name = "lblRecent";
            this.lblRecent.Size = new System.Drawing.Size(800, 28);
            this.lblRecent.TabIndex = 0;
            this.lblRecent.Text = "Recent reports";
            this.lblRecent.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlRuleAdvising
            // 
            this.pnlRuleAdvising.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(229)))), ((int)(((byte)(234)))));
            this.pnlRuleAdvising.Location = new System.Drawing.Point(18, 48);
            this.pnlRuleAdvising.Name = "pnlRuleAdvising";
            this.pnlRuleAdvising.Size = new System.Drawing.Size(824, 1);
            this.pnlRuleAdvising.TabIndex = 1;
            // 
            // lblRecentAdvising
            // 
            this.lblRecentAdvising.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblRecentAdvising.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(39)))), ((int)(((byte)(55)))));
            this.lblRecentAdvising.Location = new System.Drawing.Point(17, 59);
            this.lblRecentAdvising.Name = "lblRecentAdvising";
            this.lblRecentAdvising.Size = new System.Drawing.Size(445, 25);
            this.lblRecentAdvising.TabIndex = 2;
            this.lblRecentAdvising.Text = "Course advising report";
            this.lblRecentAdvising.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblDateAdvising
            // 
            this.lblDateAdvising.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblDateAdvising.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(98)))), ((int)(((byte)(116)))), ((int)(((byte)(133)))));
            this.lblDateAdvising.Location = new System.Drawing.Point(480, 60);
            this.lblDateAdvising.Name = "lblDateAdvising";
            this.lblDateAdvising.Size = new System.Drawing.Size(175, 24);
            this.lblDateAdvising.TabIndex = 3;
            this.lblDateAdvising.Text = "12 Dec 2026";
            this.lblDateAdvising.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnViewAdvising
            // 
            this.btnViewAdvising.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(242)))), ((int)(((byte)(251)))));
            this.btnViewAdvising.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnViewAdvising.FlatAppearance.BorderSize = 0;
            this.btnViewAdvising.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnViewAdvising.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.btnViewAdvising.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(102)))), ((int)(((byte)(202)))));
            this.btnViewAdvising.Location = new System.Drawing.Point(700, 58);
            this.btnViewAdvising.Name = "btnViewAdvising";
            this.btnViewAdvising.Size = new System.Drawing.Size(132, 37);
            this.btnViewAdvising.TabIndex = 4;
            this.btnViewAdvising.Text = "View report";
            this.btnViewAdvising.UseVisualStyleBackColor = false;
            this.btnViewAdvising.Click += new System.EventHandler(this.ViewSaved);
            // 
            // pnlRuleProgression
            // 
            this.pnlRuleProgression.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(229)))), ((int)(((byte)(234)))));
            this.pnlRuleProgression.Location = new System.Drawing.Point(18, 110);
            this.pnlRuleProgression.Name = "pnlRuleProgression";
            this.pnlRuleProgression.Size = new System.Drawing.Size(824, 1);
            this.pnlRuleProgression.TabIndex = 5;
            // 
            // lblRecentProgression
            // 
            this.lblRecentProgression.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblRecentProgression.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(39)))), ((int)(((byte)(55)))));
            this.lblRecentProgression.Location = new System.Drawing.Point(17, 121);
            this.lblRecentProgression.Name = "lblRecentProgression";
            this.lblRecentProgression.Size = new System.Drawing.Size(445, 25);
            this.lblRecentProgression.TabIndex = 6;
            this.lblRecentProgression.Text = "Student progression report";
            this.lblRecentProgression.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblDateProgression
            // 
            this.lblDateProgression.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblDateProgression.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(98)))), ((int)(((byte)(116)))), ((int)(((byte)(133)))));
            this.lblDateProgression.Location = new System.Drawing.Point(480, 122);
            this.lblDateProgression.Name = "lblDateProgression";
            this.lblDateProgression.Size = new System.Drawing.Size(175, 24);
            this.lblDateProgression.TabIndex = 7;
            this.lblDateProgression.Text = "10 Dec 2026";
            this.lblDateProgression.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnViewProgression
            // 
            this.btnViewProgression.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(242)))), ((int)(((byte)(251)))));
            this.btnViewProgression.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnViewProgression.FlatAppearance.BorderSize = 0;
            this.btnViewProgression.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnViewProgression.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.btnViewProgression.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(102)))), ((int)(((byte)(202)))));
            this.btnViewProgression.Location = new System.Drawing.Point(700, 120);
            this.btnViewProgression.Name = "btnViewProgression";
            this.btnViewProgression.Size = new System.Drawing.Size(132, 37);
            this.btnViewProgression.TabIndex = 8;
            this.btnViewProgression.Text = "View report";
            this.btnViewProgression.UseVisualStyleBackColor = false;
            this.btnViewProgression.Click += new System.EventHandler(this.ViewSaved);
            // 
            // ReportsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoScroll = true;
            this.AutoScrollMinSize = new System.Drawing.Size(1140, 630);
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(248)))));
            this.ClientSize = new System.Drawing.Size(1180, 780);
            this.Controls.Add(this.pnlSidebar);
            this.Controls.Add(this.pnlTopBar);
            this.Controls.Add(this.pnlContent);
            this.Name = "ReportsForm";
            this.Text = "SCAIS | Student Reports";
            this.pnlSidebar.ResumeLayout(false);
            this.pnlTopBar.ResumeLayout(false);
            this.pnlContent.ResumeLayout(false);
            this.pnlCard1.ResumeLayout(false);
            this.pnlAdvising.ResumeLayout(false);
            this.pnlProgression.ResumeLayout(false);
            this.pnlRecent.ResumeLayout(false);
            this.ResumeLayout(false);

        }
        #endregion

        private Panel pnlSidebar;
        private Label lblBrand;
        private Label lblInstitute;
        private Label lblRole;
        private Button btnNavDashboard;
        private Button btnNavPlan;
        private Button btnNavProgress;
        private Button btnNavReport;
        private Panel pnlTopBar;
        private Label lblBreadcrumb;
        private Label lblSemester;
        private Button btnSignOut;
        private Panel pnlContent;
        private Label lblTitle;
        private Label lblSubtitle;
        private Panel pnlCard1;
        private Label lblCard1Value;
        private Label lblCard1Caption;
        private Panel pnlAdvising;
        private Label lblAdvising;
        private Label lblAdvisingSummary;
        private Label lblAdvisingDetail;
        private Button btnGenerateAdvising;
        private Panel pnlProgression;
        private Label lblProgression;
        private Label lblProgressionSummary;
        private Label lblProgressionDetail;
        private Button btnGenerateProgression;
        private Panel pnlRecent;
        private Label lblRecent;
        private Panel pnlRuleAdvising;
        private Label lblRecentAdvising;
        private Label lblDateAdvising;
        private Button btnViewAdvising;
        private Panel pnlRuleProgression;
        private Label lblRecentProgression;
        private Label lblDateProgression;
        private Button btnViewProgression;
    }
}
