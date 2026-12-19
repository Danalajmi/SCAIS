using System.Drawing;
using System.Windows.Forms;

namespace SCAIS
{
    partial class AdvisingReportForm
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
            this.pnlPrepared = new System.Windows.Forms.Panel();
            this.lblTerm = new System.Windows.Forms.Label();
            this.lblPrepared = new System.Windows.Forms.Label();
            this.pnlOverview = new System.Windows.Forms.Panel();
            this.lblOverview = new System.Windows.Forms.Label();
            this.lblCredits = new System.Windows.Forms.Label();
            this.lblCreditsCaption = new System.Windows.Forms.Label();
            this.lblGpa = new System.Windows.Forms.Label();
            this.lblGpaCaption = new System.Windows.Forms.Label();
            this.lblCompletion = new System.Windows.Forms.Label();
            this.lblCompletionCaption = new System.Windows.Forms.Label();
            this.pnlCourses = new System.Windows.Forms.Panel();
            this.lblCourses = new System.Windows.Forms.Label();
            this.pnlRuleCourses = new System.Windows.Forms.Panel();
            this.lblCode0 = new System.Windows.Forms.Label();
            this.lblCourse0 = new System.Windows.Forms.Label();
            this.lblStatus0 = new System.Windows.Forms.Label();
            this.pnlRuleIT7008 = new System.Windows.Forms.Panel();
            this.lblCode1 = new System.Windows.Forms.Label();
            this.lblCourse1 = new System.Windows.Forms.Label();
            this.lblStatus1 = new System.Windows.Forms.Label();
            this.pnlRuleIT7011 = new System.Windows.Forms.Panel();
            this.lblCode2 = new System.Windows.Forms.Label();
            this.lblCourse2 = new System.Windows.Forms.Label();
            this.lblStatus2 = new System.Windows.Forms.Label();
            this.pnlNotes = new System.Windows.Forms.Panel();
            this.lblNotes = new System.Windows.Forms.Label();
            this.pnlRuleNotes = new System.Windows.Forms.Panel();
            this.lblAdvice = new System.Windows.Forms.Label();
            this.pnlActions = new System.Windows.Forms.Panel();
            this.btnDownload = new System.Windows.Forms.Button();
            this.btnPrint = new System.Windows.Forms.Button();
            this.pnlSidebar.SuspendLayout();
            this.pnlTopBar.SuspendLayout();
            this.pnlContent.SuspendLayout();
            this.pnlPrepared.SuspendLayout();
            this.pnlOverview.SuspendLayout();
            this.pnlCourses.SuspendLayout();
            this.pnlNotes.SuspendLayout();
            this.pnlActions.SuspendLayout();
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
            this.lblBreadcrumb.Text = "Academic Advising  /  Reports";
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
            this.pnlContent.Controls.Add(this.pnlPrepared);
            this.pnlContent.Controls.Add(this.pnlOverview);
            this.pnlContent.Controls.Add(this.pnlCourses);
            this.pnlContent.Controls.Add(this.pnlNotes);
            this.pnlContent.Controls.Add(this.pnlActions);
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
            this.lblTitle.Text = "Course advising report";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(82)))), ((int)(((byte)(105)))), ((int)(((byte)(136)))));
            this.lblSubtitle.Location = new System.Drawing.Point(0, 45);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(840, 24);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "Maya Hassan · BIT-24017 · Programming specialization";
            this.lblSubtitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlPrepared
            // 
            this.pnlPrepared.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlPrepared.Controls.Add(this.lblTerm);
            this.pnlPrepared.Controls.Add(this.lblPrepared);
            this.pnlPrepared.Location = new System.Drawing.Point(0, 92);
            this.pnlPrepared.Name = "pnlPrepared";
            this.pnlPrepared.Size = new System.Drawing.Size(860, 84);
            this.pnlPrepared.TabIndex = 2;
            // 
            // lblTerm
            // 
            this.lblTerm.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblTerm.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(82)))), ((int)(((byte)(105)))), ((int)(((byte)(136)))));
            this.lblTerm.Location = new System.Drawing.Point(16, 10);
            this.lblTerm.Name = "lblTerm";
            this.lblTerm.Size = new System.Drawing.Size(820, 21);
            this.lblTerm.TabIndex = 0;
            this.lblTerm.Text = "ACADEMIC ADVISING  /  SEMESTER 2 · 2026/27";
            this.lblTerm.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblPrepared
            // 
            this.lblPrepared.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblPrepared.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(39)))), ((int)(((byte)(62)))));
            this.lblPrepared.Location = new System.Drawing.Point(16, 34);
            this.lblPrepared.Name = "lblPrepared";
            this.lblPrepared.Size = new System.Drawing.Size(820, 25);
            this.lblPrepared.TabIndex = 1;
            this.lblPrepared.Text = "Prepared for Maya Hassan · Programming · Adviser: Dr. Samira Ali";
            this.lblPrepared.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlOverview
            // 
            this.pnlOverview.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlOverview.Controls.Add(this.lblOverview);
            this.pnlOverview.Controls.Add(this.lblCredits);
            this.pnlOverview.Controls.Add(this.lblCreditsCaption);
            this.pnlOverview.Controls.Add(this.lblGpa);
            this.pnlOverview.Controls.Add(this.lblGpaCaption);
            this.pnlOverview.Controls.Add(this.lblCompletion);
            this.pnlOverview.Controls.Add(this.lblCompletionCaption);
            this.pnlOverview.Location = new System.Drawing.Point(0, 192);
            this.pnlOverview.Name = "pnlOverview";
            this.pnlOverview.Size = new System.Drawing.Size(860, 112);
            this.pnlOverview.TabIndex = 3;
            // 
            // lblOverview
            // 
            this.lblOverview.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblOverview.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(39)))), ((int)(((byte)(62)))));
            this.lblOverview.Location = new System.Drawing.Point(16, 9);
            this.lblOverview.Name = "lblOverview";
            this.lblOverview.Size = new System.Drawing.Size(820, 26);
            this.lblOverview.TabIndex = 0;
            this.lblOverview.Text = "Academic overview";
            this.lblOverview.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblCredits
            // 
            this.lblCredits.Font = new System.Drawing.Font("Segoe UI", 21F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblCredits.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(39)))), ((int)(((byte)(62)))));
            this.lblCredits.Location = new System.Drawing.Point(17, 37);
            this.lblCredits.Name = "lblCredits";
            this.lblCredits.Size = new System.Drawing.Size(250, 33);
            this.lblCredits.TabIndex = 1;
            this.lblCredits.Text = "45 / 90";
            this.lblCredits.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblCreditsCaption
            // 
            this.lblCreditsCaption.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblCreditsCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(82)))), ((int)(((byte)(105)))), ((int)(((byte)(136)))));
            this.lblCreditsCaption.Location = new System.Drawing.Point(17, 74);
            this.lblCreditsCaption.Name = "lblCreditsCaption";
            this.lblCreditsCaption.Size = new System.Drawing.Size(250, 21);
            this.lblCreditsCaption.TabIndex = 2;
            this.lblCreditsCaption.Text = "Credits earned";
            this.lblCreditsCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblGpa
            // 
            this.lblGpa.Font = new System.Drawing.Font("Segoe UI", 21F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblGpa.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(39)))), ((int)(((byte)(62)))));
            this.lblGpa.Location = new System.Drawing.Point(292, 37);
            this.lblGpa.Name = "lblGpa";
            this.lblGpa.Size = new System.Drawing.Size(250, 33);
            this.lblGpa.TabIndex = 3;
            this.lblGpa.Text = "3.42";
            this.lblGpa.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblGpaCaption
            // 
            this.lblGpaCaption.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblGpaCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(82)))), ((int)(((byte)(105)))), ((int)(((byte)(136)))));
            this.lblGpaCaption.Location = new System.Drawing.Point(292, 74);
            this.lblGpaCaption.Name = "lblGpaCaption";
            this.lblGpaCaption.Size = new System.Drawing.Size(250, 21);
            this.lblGpaCaption.TabIndex = 4;
            this.lblGpaCaption.Text = "Current GPA";
            this.lblGpaCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblCompletion
            // 
            this.lblCompletion.Font = new System.Drawing.Font("Segoe UI", 21F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblCompletion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(136)))), ((int)(((byte)(87)))));
            this.lblCompletion.Location = new System.Drawing.Point(567, 37);
            this.lblCompletion.Name = "lblCompletion";
            this.lblCompletion.Size = new System.Drawing.Size(250, 33);
            this.lblCompletion.TabIndex = 5;
            this.lblCompletion.Text = "50%";
            this.lblCompletion.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblCompletionCaption
            // 
            this.lblCompletionCaption.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblCompletionCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(82)))), ((int)(((byte)(105)))), ((int)(((byte)(136)))));
            this.lblCompletionCaption.Location = new System.Drawing.Point(567, 74);
            this.lblCompletionCaption.Name = "lblCompletionCaption";
            this.lblCompletionCaption.Size = new System.Drawing.Size(250, 21);
            this.lblCompletionCaption.TabIndex = 6;
            this.lblCompletionCaption.Text = "Programme complete";
            this.lblCompletionCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlCourses
            // 
            this.pnlCourses.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlCourses.Controls.Add(this.lblCourses);
            this.pnlCourses.Controls.Add(this.pnlRuleCourses);
            this.pnlCourses.Controls.Add(this.lblCode0);
            this.pnlCourses.Controls.Add(this.lblCourse0);
            this.pnlCourses.Controls.Add(this.lblStatus0);
            this.pnlCourses.Controls.Add(this.pnlRuleIT7008);
            this.pnlCourses.Controls.Add(this.lblCode1);
            this.pnlCourses.Controls.Add(this.lblCourse1);
            this.pnlCourses.Controls.Add(this.lblStatus1);
            this.pnlCourses.Controls.Add(this.pnlRuleIT7011);
            this.pnlCourses.Controls.Add(this.lblCode2);
            this.pnlCourses.Controls.Add(this.lblCourse2);
            this.pnlCourses.Controls.Add(this.lblStatus2);
            this.pnlCourses.Location = new System.Drawing.Point(0, 318);
            this.pnlCourses.Name = "pnlCourses";
            this.pnlCourses.Size = new System.Drawing.Size(530, 220);
            this.pnlCourses.TabIndex = 4;
            // 
            // lblCourses
            // 
            this.lblCourses.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblCourses.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(39)))), ((int)(((byte)(62)))));
            this.lblCourses.Location = new System.Drawing.Point(14, 11);
            this.lblCourses.Name = "lblCourses";
            this.lblCourses.Size = new System.Drawing.Size(495, 28);
            this.lblCourses.TabIndex = 0;
            this.lblCourses.Text = "Recommended courses";
            this.lblCourses.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlRuleCourses
            // 
            this.pnlRuleCourses.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(218)))), ((int)(((byte)(229)))), ((int)(((byte)(243)))));
            this.pnlRuleCourses.Location = new System.Drawing.Point(16, 47);
            this.pnlRuleCourses.Name = "pnlRuleCourses";
            this.pnlRuleCourses.Size = new System.Drawing.Size(495, 1);
            this.pnlRuleCourses.TabIndex = 1;
            // 
            // lblCode0
            // 
            this.lblCode0.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblCode0.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(102)))), ((int)(((byte)(202)))));
            this.lblCode0.Location = new System.Drawing.Point(15, 54);
            this.lblCode0.Name = "lblCode0";
            this.lblCode0.Size = new System.Drawing.Size(80, 24);
            this.lblCode0.TabIndex = 2;
            this.lblCode0.Text = "IT7006";
            this.lblCode0.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblCourse0
            // 
            this.lblCourse0.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblCourse0.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(39)))), ((int)(((byte)(62)))));
            this.lblCourse0.Location = new System.Drawing.Point(98, 54);
            this.lblCourse0.Name = "lblCourse0";
            this.lblCourse0.Size = new System.Drawing.Size(300, 24);
            this.lblCourse0.TabIndex = 3;
            this.lblCourse0.Text = "Object Oriented Design";
            this.lblCourse0.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblStatus0
            // 
            this.lblStatus0.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblStatus0.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(136)))), ((int)(((byte)(87)))));
            this.lblStatus0.Location = new System.Drawing.Point(405, 54);
            this.lblStatus0.Name = "lblStatus0";
            this.lblStatus0.Size = new System.Drawing.Size(100, 24);
            this.lblStatus0.TabIndex = 4;
            this.lblStatus0.Text = "Eligible";
            this.lblStatus0.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlRuleIT7008
            // 
            this.pnlRuleIT7008.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(218)))), ((int)(((byte)(229)))), ((int)(((byte)(243)))));
            this.pnlRuleIT7008.Location = new System.Drawing.Point(17, 95);
            this.pnlRuleIT7008.Name = "pnlRuleIT7008";
            this.pnlRuleIT7008.Size = new System.Drawing.Size(495, 1);
            this.pnlRuleIT7008.TabIndex = 5;
            // 
            // lblCode1
            // 
            this.lblCode1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblCode1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(102)))), ((int)(((byte)(202)))));
            this.lblCode1.Location = new System.Drawing.Point(15, 103);
            this.lblCode1.Name = "lblCode1";
            this.lblCode1.Size = new System.Drawing.Size(80, 24);
            this.lblCode1.TabIndex = 6;
            this.lblCode1.Text = "IT7008";
            this.lblCode1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblCourse1
            // 
            this.lblCourse1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblCourse1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(39)))), ((int)(((byte)(62)))));
            this.lblCourse1.Location = new System.Drawing.Point(98, 103);
            this.lblCourse1.Name = "lblCourse1";
            this.lblCourse1.Size = new System.Drawing.Size(300, 24);
            this.lblCourse1.TabIndex = 7;
            this.lblCourse1.Text = "Software Testing";
            this.lblCourse1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblStatus1
            // 
            this.lblStatus1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblStatus1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(136)))), ((int)(((byte)(87)))));
            this.lblStatus1.Location = new System.Drawing.Point(405, 103);
            this.lblStatus1.Name = "lblStatus1";
            this.lblStatus1.Size = new System.Drawing.Size(100, 24);
            this.lblStatus1.TabIndex = 8;
            this.lblStatus1.Text = "Eligible";
            this.lblStatus1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlRuleIT7011
            // 
            this.pnlRuleIT7011.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(218)))), ((int)(((byte)(229)))), ((int)(((byte)(243)))));
            this.pnlRuleIT7011.Location = new System.Drawing.Point(17, 144);
            this.pnlRuleIT7011.Name = "pnlRuleIT7011";
            this.pnlRuleIT7011.Size = new System.Drawing.Size(495, 1);
            this.pnlRuleIT7011.TabIndex = 9;
            // 
            // lblCode2
            // 
            this.lblCode2.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblCode2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(102)))), ((int)(((byte)(202)))));
            this.lblCode2.Location = new System.Drawing.Point(15, 152);
            this.lblCode2.Name = "lblCode2";
            this.lblCode2.Size = new System.Drawing.Size(80, 24);
            this.lblCode2.TabIndex = 10;
            this.lblCode2.Text = "IT7011";
            this.lblCode2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblCourse2
            // 
            this.lblCourse2.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblCourse2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(39)))), ((int)(((byte)(62)))));
            this.lblCourse2.Location = new System.Drawing.Point(98, 152);
            this.lblCourse2.Name = "lblCourse2";
            this.lblCourse2.Size = new System.Drawing.Size(300, 24);
            this.lblCourse2.TabIndex = 11;
            this.lblCourse2.Text = "Web Application Development";
            this.lblCourse2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblStatus2
            // 
            this.lblStatus2.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblStatus2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(136)))), ((int)(((byte)(87)))));
            this.lblStatus2.Location = new System.Drawing.Point(405, 152);
            this.lblStatus2.Name = "lblStatus2";
            this.lblStatus2.Size = new System.Drawing.Size(100, 24);
            this.lblStatus2.TabIndex = 12;
            this.lblStatus2.Text = "Eligible";
            this.lblStatus2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlNotes
            // 
            this.pnlNotes.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlNotes.Controls.Add(this.lblNotes);
            this.pnlNotes.Controls.Add(this.pnlRuleNotes);
            this.pnlNotes.Controls.Add(this.lblAdvice);
            this.pnlNotes.Location = new System.Drawing.Point(544, 318);
            this.pnlNotes.Name = "pnlNotes";
            this.pnlNotes.Size = new System.Drawing.Size(316, 220);
            this.pnlNotes.TabIndex = 5;
            // 
            // lblNotes
            // 
            this.lblNotes.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblNotes.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(39)))), ((int)(((byte)(62)))));
            this.lblNotes.Location = new System.Drawing.Point(14, 11);
            this.lblNotes.Name = "lblNotes";
            this.lblNotes.Size = new System.Drawing.Size(280, 28);
            this.lblNotes.TabIndex = 0;
            this.lblNotes.Text = "Adviser notes";
            this.lblNotes.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlRuleNotes
            // 
            this.pnlRuleNotes.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(218)))), ((int)(((byte)(229)))), ((int)(((byte)(243)))));
            this.pnlRuleNotes.Location = new System.Drawing.Point(16, 47);
            this.pnlRuleNotes.Name = "pnlRuleNotes";
            this.pnlRuleNotes.Size = new System.Drawing.Size(280, 1);
            this.pnlRuleNotes.TabIndex = 1;
            // 
            // lblAdvice
            // 
            this.lblAdvice.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblAdvice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(122)))), ((int)(((byte)(153)))));
            this.lblAdvice.Location = new System.Drawing.Point(14, 62);
            this.lblAdvice.Name = "lblAdvice";
            this.lblAdvice.Size = new System.Drawing.Size(288, 140);
            this.lblAdvice.TabIndex = 2;
            this.lblAdvice.Text = "The selected courses align with your current progress. Prioritize core courses an" +
    "d confirm prerequisite completion before registration.";
            // 
            // pnlActions
            // 
            this.pnlActions.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlActions.Controls.Add(this.btnDownload);
            this.pnlActions.Controls.Add(this.btnPrint);
            this.pnlActions.Location = new System.Drawing.Point(0, 555);
            this.pnlActions.Name = "pnlActions";
            this.pnlActions.Size = new System.Drawing.Size(860, 75);
            this.pnlActions.TabIndex = 6;
            // 
            // btnDownload
            // 
            this.btnDownload.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(102)))), ((int)(((byte)(202)))));
            this.btnDownload.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDownload.FlatAppearance.BorderSize = 0;
            this.btnDownload.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDownload.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.btnDownload.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnDownload.Location = new System.Drawing.Point(17, 18);
            this.btnDownload.Name = "btnDownload";
            this.btnDownload.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btnDownload.Size = new System.Drawing.Size(154, 37);
            this.btnDownload.TabIndex = 0;
            this.btnDownload.Text = "Download PDF";
            this.btnDownload.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDownload.UseVisualStyleBackColor = false;
            // 
            // btnPrint
            // 
            this.btnPrint.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(242)))), ((int)(((byte)(251)))));
            this.btnPrint.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPrint.FlatAppearance.BorderSize = 0;
            this.btnPrint.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrint.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.btnPrint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(102)))), ((int)(((byte)(202)))));
            this.btnPrint.Location = new System.Drawing.Point(185, 18);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btnPrint.Size = new System.Drawing.Size(140, 37);
            this.btnPrint.TabIndex = 1;
            this.btnPrint.Text = "Print report";
            this.btnPrint.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnPrint.UseVisualStyleBackColor = false;
            // 
            // AdvisingReportForm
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
            this.Name = "AdvisingReportForm";
            this.Text = "SCAIS | Course advising report";
            this.pnlSidebar.ResumeLayout(false);
            this.pnlTopBar.ResumeLayout(false);
            this.pnlContent.ResumeLayout(false);
            this.pnlPrepared.ResumeLayout(false);
            this.pnlOverview.ResumeLayout(false);
            this.pnlCourses.ResumeLayout(false);
            this.pnlNotes.ResumeLayout(false);
            this.pnlActions.ResumeLayout(false);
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
        private Panel pnlPrepared;
        private Panel pnlOverview;
        private Panel pnlCourses;
        private Panel pnlNotes;
        private Panel pnlActions;
        private Label lblTerm;
        private Label lblPrepared;
        private Label lblOverview;
        private Label lblCredits;
        private Label lblCreditsCaption;
        private Label lblGpa;
        private Label lblGpaCaption;
        private Label lblCompletion;
        private Label lblCompletionCaption;
        private Label lblCourses;
        private Panel pnlRuleCourses;
        private Label lblNotes;
        private Panel pnlRuleNotes;
        private Label lblCode0;
        private Label lblCourse0;
        private Label lblStatus0;
        private Panel pnlRuleIT7008;
        private Label lblCode1;
        private Label lblCourse1;
        private Label lblStatus1;
        private Panel pnlRuleIT7011;
        private Label lblCode2;
        private Label lblCourse2;
        private Label lblStatus2;
        private Label lblAdvice;
        private Button btnDownload;
        private Button btnPrint;
    }
}
