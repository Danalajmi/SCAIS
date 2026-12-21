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
            this.pnlSidebar = new Panel();
            this.lblBrand = new Label();
            this.lblInstitute = new Label();
            this.lblRole = new Label();
            this.btnNavDashboard = new Button();
            this.btnNavPlan = new Button();
            this.btnNavProgress = new Button();
            this.btnNavReport = new Button();
            this.pnlTopBar = new Panel();
            this.lblBreadcrumb = new Label();
            this.lblSemester = new Label();
            this.btnSignOut = new Button();
            this.pnlContent = new Panel();
            this.lblTitle = new Label();
            this.lblSubtitle = new Label();
            this.pnlPrepared = new Panel();
            this.pnlOverview = new Panel();
            this.pnlCourses = new Panel();
            this.pnlNotes = new Panel();
            this.pnlActions = new Panel();
            this.lblTerm = new Label();
            this.lblPrepared = new Label();
            this.lblOverview = new Label();
            this.lblCredits = new Label();
            this.lblCreditsCaption = new Label();
            this.lblGpa = new Label();
            this.lblGpaCaption = new Label();
            this.lblCompletion = new Label();
            this.lblCompletionCaption = new Label();
            this.lblCourses = new Label();
            this.pnlRuleCourses = new Panel();
            this.lblNotes = new Label();
            this.pnlRuleNotes = new Panel();
            this.lblCode0 = new Label();
            this.lblCourse0 = new Label();
            this.lblStatus0 = new Label();
            this.pnlRuleIT7008 = new Panel();
            this.lblCode1 = new Label();
            this.lblCourse1 = new Label();
            this.lblStatus1 = new Label();
            this.pnlRuleIT7011 = new Panel();
            this.lblCode2 = new Label();
            this.lblCourse2 = new Label();
            this.lblStatus2 = new Label();
            this.lblAdvice = new Label();
            this.btnBackToProfile = new Button();
            this.btnProfilePdf = new Button();
            this.btnDownload = new Button();
            this.SuspendLayout();
            this.pnlSidebar.SuspendLayout();
            this.pnlTopBar.SuspendLayout();
            this.pnlContent.SuspendLayout();
            this.pnlPrepared.SuspendLayout();
            this.pnlOverview.SuspendLayout();
            this.pnlCourses.SuspendLayout();
            this.pnlNotes.SuspendLayout();
            this.pnlActions.SuspendLayout();
            // pnlSidebar
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Location = new Point(0, 0);
            this.pnlSidebar.Size = new Size(230, 780);
            this.pnlSidebar.TabIndex = 0;
            this.pnlSidebar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Bottom;
            this.pnlSidebar.BackColor = Color.FromArgb(16, 37, 57);
            // lblBrand
            this.lblBrand.Name = "lblBrand";
            this.lblBrand.Location = new Point(17, 16);
            this.lblBrand.Size = new Size(198, 35);
            this.lblBrand.TabIndex = 0;
            this.lblBrand.Text = "SCAIS";
            this.lblBrand.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.lblBrand.ForeColor = Color.FromArgb(255, 255, 255);
            this.lblBrand.TextAlign = ContentAlignment.MiddleLeft;
            // lblInstitute
            this.lblInstitute.Name = "lblInstitute";
            this.lblInstitute.Location = new Point(18, 58);
            this.lblInstitute.Size = new Size(210, 21);
            this.lblInstitute.TabIndex = 1;
            this.lblInstitute.Text = "Bahrain Institute of Technology";
            this.lblInstitute.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Pixel);
            this.lblInstitute.ForeColor = Color.FromArgb(190, 208, 226);
            this.lblInstitute.TextAlign = ContentAlignment.MiddleLeft;
            // lblRole
            this.lblRole.Name = "lblRole";
            this.lblRole.Location = new Point(18, 84);
            this.lblRole.Size = new Size(180, 21);
            this.lblRole.TabIndex = 2;
            this.lblRole.Text = "STUDENT";
            this.lblRole.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.lblRole.ForeColor = Color.FromArgb(165, 187, 208);
            this.lblRole.TextAlign = ContentAlignment.MiddleLeft;
            // btnNavDashboard
            this.btnNavDashboard.Name = "btnNavDashboard";
            this.btnNavDashboard.Click += new System.EventHandler(this.btnNavDashboard_Click);
            this.btnNavDashboard.Location = new Point(20, 114);
            this.btnNavDashboard.Size = new Size(190, 41);
            this.btnNavDashboard.TabIndex = 3;
            this.btnNavDashboard.BackColor = Color.FromArgb(16, 37, 57);
            this.btnNavDashboard.Text = "Dashboard";
            this.btnNavDashboard.Font = new Font("Segoe UI", 13F, FontStyle.Regular, GraphicsUnit.Pixel);
            this.btnNavDashboard.ForeColor = Color.FromArgb(205, 219, 234);
            this.btnNavDashboard.TextAlign = ContentAlignment.MiddleLeft;
            this.btnNavDashboard.UseVisualStyleBackColor = false;
            this.btnNavDashboard.FlatStyle = FlatStyle.Flat;
            this.btnNavDashboard.FlatAppearance.BorderSize = 0;
            this.btnNavDashboard.Cursor = Cursors.Hand;
            this.btnNavDashboard.Padding = new Padding(8, 0, 0, 0);
            this.btnNavDashboard.FlatAppearance.MouseOverBackColor = Color.FromArgb(41, 82, 117);
            // btnNavPlan
            this.btnNavPlan.Name = "btnNavPlan";
            this.btnNavPlan.Click += new System.EventHandler(this.btnNavPlan_Click);
            this.btnNavPlan.Location = new Point(20, 168);
            this.btnNavPlan.Size = new Size(190, 41);
            this.btnNavPlan.TabIndex = 4;
            this.btnNavPlan.BackColor = Color.FromArgb(16, 37, 57);
            this.btnNavPlan.Text = "Plan Courses";
            this.btnNavPlan.Font = new Font("Segoe UI", 13F, FontStyle.Regular, GraphicsUnit.Pixel);
            this.btnNavPlan.ForeColor = Color.FromArgb(205, 219, 234);
            this.btnNavPlan.TextAlign = ContentAlignment.MiddleLeft;
            this.btnNavPlan.UseVisualStyleBackColor = false;
            this.btnNavPlan.FlatStyle = FlatStyle.Flat;
            this.btnNavPlan.FlatAppearance.BorderSize = 0;
            this.btnNavPlan.Cursor = Cursors.Hand;
            this.btnNavPlan.Padding = new Padding(8, 0, 0, 0);
            this.btnNavPlan.FlatAppearance.MouseOverBackColor = Color.FromArgb(41, 82, 117);
            //
            // btnNavProgress
            //
            this.btnNavProgress.Name = "btnNavProgress";
            this.btnNavProgress.Click += new System.EventHandler(this.btnNavProgress_Click);
            this.btnNavProgress.Location = new Point(20, 222);
            this.btnNavProgress.Size = new Size(190, 41);
            this.btnNavProgress.TabIndex = 5;
            this.btnNavProgress.BackColor = Color.FromArgb(16, 37, 57);
            this.btnNavProgress.Text = "My Progress";
            this.btnNavProgress.Font = new Font("Segoe UI", 13F, FontStyle.Regular, GraphicsUnit.Pixel);
            this.btnNavProgress.ForeColor = Color.FromArgb(205, 219, 234);
            this.btnNavProgress.TextAlign = ContentAlignment.MiddleLeft;
            this.btnNavProgress.UseVisualStyleBackColor = false;
            this.btnNavProgress.FlatStyle = FlatStyle.Flat;
            this.btnNavProgress.FlatAppearance.BorderSize = 0;
            this.btnNavProgress.Cursor = Cursors.Hand;
            this.btnNavProgress.Padding = new Padding(8, 0, 0, 0);
            this.btnNavProgress.FlatAppearance.MouseOverBackColor = Color.FromArgb(41, 82, 117);
            // btnNavReport
            this.btnNavReport.Name = "btnNavReport";
            this.btnNavReport.Click += new System.EventHandler(this.btnNavReport_Click);
            this.btnNavReport.Location = new Point(20, 276);
            this.btnNavReport.Size = new Size(190, 41);
            this.btnNavReport.TabIndex = 6;
            this.btnNavReport.BackColor = Color.FromArgb(33, 62, 85);
            this.btnNavReport.Text = "Reports";
            this.btnNavReport.Font = new Font("Segoe UI", 13F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.btnNavReport.ForeColor = Color.FromArgb(255, 255, 255);
            this.btnNavReport.TextAlign = ContentAlignment.MiddleLeft;
            this.btnNavReport.UseVisualStyleBackColor = false;
            this.btnNavReport.FlatStyle = FlatStyle.Flat;
            this.btnNavReport.FlatAppearance.BorderSize = 0;
            this.btnNavReport.Cursor = Cursors.Hand;
            this.btnNavReport.Padding = new Padding(8, 0, 0, 0);
            this.btnNavReport.FlatAppearance.MouseOverBackColor = Color.FromArgb(41, 82, 117);
            // pnlTopBar
            this.pnlTopBar.Name = "pnlTopBar";
            this.pnlTopBar.Location = new Point(230, 0);
            this.pnlTopBar.Size = new Size(950, 58);
            this.pnlTopBar.TabIndex = 1;
            this.pnlTopBar.Anchor = AnchorStyles.Top | AnchorStyles.Right | AnchorStyles.Left;
            this.pnlTopBar.BackColor = Color.FromArgb(255, 255, 255);
            // lblBreadcrumb
            this.lblBreadcrumb.Name = "lblBreadcrumb";
            this.lblBreadcrumb.Location = new Point(29, 14);
            this.lblBreadcrumb.Size = new Size(400, 24);
            this.lblBreadcrumb.TabIndex = 0;
            this.lblBreadcrumb.Text = "Student  /  Reports  /  Course Advising Report";
            this.lblBreadcrumb.Font = new Font("Segoe UI", 13F, FontStyle.Regular, GraphicsUnit.Pixel);
            this.lblBreadcrumb.ForeColor = Color.FromArgb(68, 87, 106);
            this.lblBreadcrumb.TextAlign = ContentAlignment.MiddleLeft;
            // lblSemester
            this.lblSemester.Name = "lblSemester";
            this.lblSemester.Visible = false;
            this.lblSemester.Location = new Point(543, 16);
            this.lblSemester.Size = new Size(133, 26);
            this.lblSemester.TabIndex = 1;
            this.lblSemester.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.lblSemester.BackColor = Color.FromArgb(225, 237, 250);
            this.lblSemester.Text = "Semester 2 · 2026/27";
            this.lblSemester.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.lblSemester.ForeColor = Color.FromArgb(36, 74, 112);
            this.lblSemester.TextAlign = ContentAlignment.MiddleCenter;
            // btnSignOut
            this.btnSignOut.Name = "btnSignOut";
            this.btnSignOut.Click += new System.EventHandler(this.btnSignOut_Click);
            this.btnSignOut.Location = new Point(827, 9);
            this.btnSignOut.Size = new Size(95, 40);
            this.btnSignOut.TabIndex = 2;
            this.btnSignOut.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnSignOut.BackColor = Color.FromArgb(255, 255, 255);
            this.btnSignOut.Text = "Sign out";
            this.btnSignOut.Font = new Font("Segoe UI", 13F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.btnSignOut.ForeColor = Color.FromArgb(22, 39, 62);
            this.btnSignOut.TextAlign = ContentAlignment.MiddleCenter;
            this.btnSignOut.UseVisualStyleBackColor = false;
            this.btnSignOut.FlatStyle = FlatStyle.Flat;
            this.btnSignOut.FlatAppearance.BorderSize = 0;
            this.btnSignOut.Cursor = Cursors.Hand;
            // pnlContent
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Location = new Point(262, 84);
            this.pnlContent.Size = new Size(860, 630);
            this.pnlContent.TabIndex = 2;
            this.pnlContent.BackColor = Color.FromArgb(241, 245, 248);
            // lblTitle
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Location = new Point(0, 0);
            this.lblTitle.Size = new Size(840, 47);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Course Advising Report";
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 31F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblTitle.ForeColor = Color.FromArgb(22, 39, 62);
            this.lblTitle.TextAlign = ContentAlignment.MiddleLeft;
            // lblSubtitle
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Location = new Point(0, 45);
            this.lblSubtitle.Size = new Size(840, 24);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "Maya Hassan · BIT-24017 · Programming specialization";
            this.lblSubtitle.Font = new Font("Segoe UI", 13F, FontStyle.Regular, GraphicsUnit.Pixel);
            this.lblSubtitle.ForeColor = Color.FromArgb(82, 105, 136);
            this.lblSubtitle.TextAlign = ContentAlignment.MiddleLeft;
            // pnlPrepared
            this.pnlPrepared.Name = "pnlPrepared";
            this.pnlPrepared.Location = new Point(0, 92);
            this.pnlPrepared.Size = new Size(860, 84);
            this.pnlPrepared.TabIndex = 2;
            this.pnlPrepared.BackColor = Color.FromArgb(255, 255, 255);
            // pnlOverview
            this.pnlOverview.Name = "pnlOverview";
            this.pnlOverview.Location = new Point(0, 192);
            this.pnlOverview.Size = new Size(860, 112);
            this.pnlOverview.TabIndex = 3;
            this.pnlOverview.BackColor = Color.FromArgb(255, 255, 255);
            // pnlCourses
            this.pnlCourses.Name = "pnlCourses";
            this.pnlCourses.Location = new Point(0, 318);
            this.pnlCourses.Size = new Size(530, 220);
            this.pnlCourses.TabIndex = 4;
            this.pnlCourses.BackColor = Color.FromArgb(255, 255, 255);
            // pnlNotes
            this.pnlNotes.Name = "pnlNotes";
            this.pnlNotes.Location = new Point(544, 318);
            this.pnlNotes.Size = new Size(316, 220);
            this.pnlNotes.TabIndex = 5;
            this.pnlNotes.BackColor = Color.FromArgb(255, 255, 255);
            // pnlActions
            this.pnlActions.Name = "pnlActions";
            this.pnlActions.Location = new Point(0, 555);
            this.pnlActions.Size = new Size(860, 75);
            this.pnlActions.TabIndex = 6;
            this.pnlActions.BackColor = Color.FromArgb(255, 255, 255);
            // lblTerm
            this.lblTerm.Name = "lblTerm";
            this.lblTerm.Location = new Point(16, 10);
            this.lblTerm.Size = new Size(820, 21);
            this.lblTerm.TabIndex = 0;
            this.lblTerm.Text = "ACADEMIC ADVISING  /  SEMESTER 2 · 2026/27";
            this.lblTerm.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.lblTerm.ForeColor = Color.FromArgb(82, 105, 136);
            this.lblTerm.TextAlign = ContentAlignment.MiddleLeft;
            // lblPrepared
            this.lblPrepared.Name = "lblPrepared";
            this.lblPrepared.Location = new Point(16, 34);
            this.lblPrepared.Size = new Size(820, 25);
            this.lblPrepared.TabIndex = 1;
            this.lblPrepared.Text = "Prepared for Maya Hassan · Programming · Adviser: Dr. Samira Ali";
            this.lblPrepared.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            this.lblPrepared.ForeColor = Color.FromArgb(22, 39, 62);
            this.lblPrepared.TextAlign = ContentAlignment.MiddleLeft;
            // lblOverview
            this.lblOverview.Name = "lblOverview";
            this.lblOverview.Location = new Point(16, 9);
            this.lblOverview.Size = new Size(820, 26);
            this.lblOverview.TabIndex = 0;
            this.lblOverview.Text = "Academic overview";
            this.lblOverview.Font = new Font("Segoe UI", 17F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.lblOverview.ForeColor = Color.FromArgb(22, 39, 62);
            this.lblOverview.TextAlign = ContentAlignment.MiddleLeft;
            // lblCredits
            this.lblCredits.Name = "lblCredits";
            this.lblCredits.Location = new Point(17, 37);
            this.lblCredits.Size = new Size(250, 33);
            this.lblCredits.TabIndex = 1;
            this.lblCredits.Text = "45 / 90";
            this.lblCredits.Font = new Font("Segoe UI", 21F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.lblCredits.ForeColor = Color.FromArgb(22, 39, 62);
            this.lblCredits.TextAlign = ContentAlignment.MiddleLeft;
            // lblCreditsCaption
            this.lblCreditsCaption.Name = "lblCreditsCaption";
            this.lblCreditsCaption.Location = new Point(17, 74);
            this.lblCreditsCaption.Size = new Size(250, 21);
            this.lblCreditsCaption.TabIndex = 2;
            this.lblCreditsCaption.Text = "Credits earned";
            this.lblCreditsCaption.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Pixel);
            this.lblCreditsCaption.ForeColor = Color.FromArgb(82, 105, 136);
            this.lblCreditsCaption.TextAlign = ContentAlignment.MiddleLeft;
            // lblGpa
            this.lblGpa.Name = "lblGpa";
            this.lblGpa.Location = new Point(292, 37);
            this.lblGpa.Size = new Size(250, 33);
            this.lblGpa.TabIndex = 3;
            this.lblGpa.Text = "3.42";
            this.lblGpa.Font = new Font("Segoe UI", 21F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.lblGpa.ForeColor = Color.FromArgb(22, 39, 62);
            this.lblGpa.TextAlign = ContentAlignment.MiddleLeft;
            // lblGpaCaption
            this.lblGpaCaption.Name = "lblGpaCaption";
            this.lblGpaCaption.Location = new Point(292, 74);
            this.lblGpaCaption.Size = new Size(250, 21);
            this.lblGpaCaption.TabIndex = 4;
            this.lblGpaCaption.Text = "Current GPA";
            this.lblGpaCaption.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Pixel);
            this.lblGpaCaption.ForeColor = Color.FromArgb(82, 105, 136);
            this.lblGpaCaption.TextAlign = ContentAlignment.MiddleLeft;
            // lblCompletion
            this.lblCompletion.Name = "lblCompletion";
            this.lblCompletion.Location = new Point(567, 37);
            this.lblCompletion.Size = new Size(250, 33);
            this.lblCompletion.TabIndex = 5;
            this.lblCompletion.Text = "50%";
            this.lblCompletion.Font = new Font("Segoe UI", 21F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.lblCompletion.ForeColor = Color.FromArgb(7, 136, 87);
            this.lblCompletion.TextAlign = ContentAlignment.MiddleLeft;
            // lblCompletionCaption
            this.lblCompletionCaption.Name = "lblCompletionCaption";
            this.lblCompletionCaption.Location = new Point(567, 74);
            this.lblCompletionCaption.Size = new Size(250, 21);
            this.lblCompletionCaption.TabIndex = 6;
            this.lblCompletionCaption.Text = "Programme complete";
            this.lblCompletionCaption.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Pixel);
            this.lblCompletionCaption.ForeColor = Color.FromArgb(82, 105, 136);
            this.lblCompletionCaption.TextAlign = ContentAlignment.MiddleLeft;
            // lblCourses
            this.lblCourses.Name = "lblCourses";
            this.lblCourses.Location = new Point(14, 11);
            this.lblCourses.Size = new Size(495, 28);
            this.lblCourses.TabIndex = 0;
            this.lblCourses.Text = "Recommended courses";
            this.lblCourses.Font = new Font("Segoe UI", 17F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.lblCourses.ForeColor = Color.FromArgb(22, 39, 62);
            this.lblCourses.TextAlign = ContentAlignment.MiddleLeft;
            // pnlRuleCourses
            this.pnlRuleCourses.Name = "pnlRuleCourses";
            this.pnlRuleCourses.Location = new Point(16, 47);
            this.pnlRuleCourses.Size = new Size(495, 1);
            this.pnlRuleCourses.TabIndex = 1;
            this.pnlRuleCourses.BackColor = Color.FromArgb(218, 229, 243);
            // lblNotes
            this.lblNotes.Name = "lblNotes";
            this.lblNotes.Location = new Point(14, 11);
            this.lblNotes.Size = new Size(280, 28);
            this.lblNotes.TabIndex = 0;
            this.lblNotes.Text = "Adviser notes";
            this.lblNotes.Font = new Font("Segoe UI", 17F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.lblNotes.ForeColor = Color.FromArgb(22, 39, 62);
            this.lblNotes.TextAlign = ContentAlignment.MiddleLeft;
            // pnlRuleNotes
            this.pnlRuleNotes.Name = "pnlRuleNotes";
            this.pnlRuleNotes.Location = new Point(16, 47);
            this.pnlRuleNotes.Size = new Size(280, 1);
            this.pnlRuleNotes.TabIndex = 1;
            this.pnlRuleNotes.BackColor = Color.FromArgb(218, 229, 243);
            // lblCode0
            this.lblCode0.Name = "lblCode0";
            this.lblCode0.Location = new Point(15, 54);
            this.lblCode0.Size = new Size(80, 24);
            this.lblCode0.TabIndex = 2;
            this.lblCode0.Text = "IT7006";
            this.lblCode0.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Pixel);
            this.lblCode0.ForeColor = Color.FromArgb(37, 102, 202);
            this.lblCode0.TextAlign = ContentAlignment.MiddleLeft;
            // lblCourse0
            this.lblCourse0.Name = "lblCourse0";
            this.lblCourse0.Location = new Point(98, 54);
            this.lblCourse0.Size = new Size(300, 24);
            this.lblCourse0.TabIndex = 3;
            this.lblCourse0.Text = "Object Oriented Design";
            this.lblCourse0.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Pixel);
            this.lblCourse0.ForeColor = Color.FromArgb(22, 39, 62);
            this.lblCourse0.TextAlign = ContentAlignment.MiddleLeft;
            // lblStatus0
            this.lblStatus0.Name = "lblStatus0";
            this.lblStatus0.Location = new Point(405, 54);
            this.lblStatus0.Size = new Size(100, 24);
            this.lblStatus0.TabIndex = 4;
            this.lblStatus0.Text = "Eligible";
            this.lblStatus0.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Pixel);
            this.lblStatus0.ForeColor = Color.FromArgb(7, 136, 87);
            this.lblStatus0.TextAlign = ContentAlignment.MiddleLeft;
            // pnlRuleIT7008
            this.pnlRuleIT7008.Name = "pnlRuleIT7008";
            this.pnlRuleIT7008.Location = new Point(17, 95);
            this.pnlRuleIT7008.Size = new Size(495, 1);
            this.pnlRuleIT7008.TabIndex = 5;
            this.pnlRuleIT7008.BackColor = Color.FromArgb(218, 229, 243);
            // lblCode1
            this.lblCode1.Name = "lblCode1";
            this.lblCode1.Location = new Point(15, 103);
            this.lblCode1.Size = new Size(80, 24);
            this.lblCode1.TabIndex = 6;
            this.lblCode1.Text = "IT7008";
            this.lblCode1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Pixel);
            this.lblCode1.ForeColor = Color.FromArgb(37, 102, 202);
            this.lblCode1.TextAlign = ContentAlignment.MiddleLeft;
            // lblCourse1
            this.lblCourse1.Name = "lblCourse1";
            this.lblCourse1.Location = new Point(98, 103);
            this.lblCourse1.Size = new Size(300, 24);
            this.lblCourse1.TabIndex = 7;
            this.lblCourse1.Text = "Software Testing";
            this.lblCourse1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Pixel);
            this.lblCourse1.ForeColor = Color.FromArgb(22, 39, 62);
            this.lblCourse1.TextAlign = ContentAlignment.MiddleLeft;
            // lblStatus1
            this.lblStatus1.Name = "lblStatus1";
            this.lblStatus1.Location = new Point(405, 103);
            this.lblStatus1.Size = new Size(100, 24);
            this.lblStatus1.TabIndex = 8;
            this.lblStatus1.Text = "Eligible";
            this.lblStatus1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Pixel);
            this.lblStatus1.ForeColor = Color.FromArgb(7, 136, 87);
            this.lblStatus1.TextAlign = ContentAlignment.MiddleLeft;
            // pnlRuleIT7011
            this.pnlRuleIT7011.Name = "pnlRuleIT7011";
            this.pnlRuleIT7011.Location = new Point(17, 144);
            this.pnlRuleIT7011.Size = new Size(495, 1);
            this.pnlRuleIT7011.TabIndex = 9;
            this.pnlRuleIT7011.BackColor = Color.FromArgb(218, 229, 243);
            // lblCode2
            this.lblCode2.Name = "lblCode2";
            this.lblCode2.Location = new Point(15, 152);
            this.lblCode2.Size = new Size(80, 24);
            this.lblCode2.TabIndex = 10;
            this.lblCode2.Text = "IT7011";
            this.lblCode2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Pixel);
            this.lblCode2.ForeColor = Color.FromArgb(37, 102, 202);
            this.lblCode2.TextAlign = ContentAlignment.MiddleLeft;
            // lblCourse2
            this.lblCourse2.Name = "lblCourse2";
            this.lblCourse2.Location = new Point(98, 152);
            this.lblCourse2.Size = new Size(300, 24);
            this.lblCourse2.TabIndex = 11;
            this.lblCourse2.Text = "Web Application Development";
            this.lblCourse2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Pixel);
            this.lblCourse2.ForeColor = Color.FromArgb(22, 39, 62);
            this.lblCourse2.TextAlign = ContentAlignment.MiddleLeft;
            // lblStatus2
            this.lblStatus2.Name = "lblStatus2";
            this.lblStatus2.Location = new Point(405, 152);
            this.lblStatus2.Size = new Size(100, 24);
            this.lblStatus2.TabIndex = 12;
            this.lblStatus2.Text = "Eligible";
            this.lblStatus2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Pixel);
            this.lblStatus2.ForeColor = Color.FromArgb(7, 136, 87);
            this.lblStatus2.TextAlign = ContentAlignment.MiddleLeft;
            // lblAdvice
            this.lblAdvice.Name = "lblAdvice";
            this.lblAdvice.Location = new Point(14, 62);
            this.lblAdvice.Size = new Size(288, 140);
            this.lblAdvice.TabIndex = 2;
            this.lblAdvice.Text = "The selected courses align with your current progress. Prioritize core courses and confirm prerequisite completion before registration.";
            this.lblAdvice.Font = new Font("Segoe UI", 13F, FontStyle.Regular, GraphicsUnit.Pixel);
            this.lblAdvice.ForeColor = Color.FromArgb(100, 122, 153);
            this.lblAdvice.TextAlign = ContentAlignment.TopLeft;
            // btnBackToProfile
            this.btnBackToProfile.Name = "btnBackToProfile";
            this.btnBackToProfile.Text = "Back to profile";
            this.btnBackToProfile.Location = new Point(0, 95);
            this.btnBackToProfile.Size = new Size(220, 40);
            this.btnBackToProfile.BackColor = Color.FromArgb(6, 104, 95);
            this.btnBackToProfile.ForeColor = Color.White;
            this.btnBackToProfile.Font = new Font("Segoe UI", 13F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.btnBackToProfile.FlatStyle = FlatStyle.Flat;
            this.btnBackToProfile.FlatAppearance.BorderSize = 0;
            this.btnBackToProfile.Cursor = Cursors.Hand;
            this.btnBackToProfile.UseVisualStyleBackColor = false;
            this.btnBackToProfile.Visible = false;
            this.btnBackToProfile.Click += new System.EventHandler(this.btnBackToProfile_Click);
            // btnProfilePdf
            this.btnProfilePdf.Name = "btnProfilePdf";
            this.btnProfilePdf.Text = "Save as PDF";
            this.btnProfilePdf.Location = new Point(230, 95);
            this.btnProfilePdf.Size = new Size(155, 40);
            this.btnProfilePdf.BackColor = Color.FromArgb(6, 104, 95);
            this.btnProfilePdf.ForeColor = Color.White;
            this.btnProfilePdf.Font = new Font("Segoe UI", 13F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.btnProfilePdf.FlatStyle = FlatStyle.Flat;
            this.btnProfilePdf.FlatAppearance.BorderSize = 0;
            this.btnProfilePdf.Cursor = Cursors.Hand;
            this.btnProfilePdf.UseVisualStyleBackColor = false;
            this.btnProfilePdf.Visible = false;
            this.btnProfilePdf.Click += new System.EventHandler(this.btnDownload_Click);
            // btnDownload
            this.btnDownload.Name = "btnDownload";
            this.btnDownload.Click += new System.EventHandler(this.btnDownload_Click);
            this.btnDownload.Location = new Point(17, 18);
            this.btnDownload.Size = new Size(154, 37);
            this.btnDownload.TabIndex = 0;
            this.btnDownload.BackColor = Color.FromArgb(6, 104, 95);
            this.btnDownload.Text = "Save as PDF";
            this.btnDownload.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.btnDownload.ForeColor = Color.FromArgb(255, 255, 255);
            this.btnDownload.TextAlign = ContentAlignment.MiddleLeft;
            this.btnDownload.UseVisualStyleBackColor = false;
            this.btnDownload.FlatStyle = FlatStyle.Flat;
            this.btnDownload.FlatAppearance.BorderSize = 0;
            this.btnDownload.Cursor = Cursors.Hand;
            this.btnDownload.Padding = new Padding(10, 0, 0, 0);
            this.Controls.Add(this.pnlSidebar);
            this.Controls.Add(this.pnlTopBar);
            this.Controls.Add(this.pnlContent);
            this.pnlSidebar.Controls.Add(this.lblBrand);
            this.pnlSidebar.Controls.Add(this.lblInstitute);
            this.pnlSidebar.Controls.Add(this.lblRole);
            this.pnlSidebar.Controls.Add(this.btnNavDashboard);
            this.pnlSidebar.Controls.Add(this.btnNavPlan);
            this.pnlSidebar.Controls.Add(this.btnNavProgress);
            this.pnlSidebar.Controls.Add(this.btnNavReport);
            this.pnlTopBar.Controls.Add(this.lblBreadcrumb);
            this.pnlTopBar.Controls.Add(this.lblSemester);
            this.pnlTopBar.Controls.Add(this.btnSignOut);
            this.pnlContent.Controls.Add(this.lblTitle);
            this.pnlContent.Controls.Add(this.lblSubtitle);
            this.pnlContent.Controls.Add(this.pnlPrepared);
            this.pnlContent.Controls.Add(this.pnlOverview);
            this.pnlContent.Controls.Add(this.pnlCourses);
            this.pnlContent.Controls.Add(this.pnlNotes);
            this.pnlContent.Controls.Add(this.btnBackToProfile);
            this.pnlContent.Controls.Add(this.btnProfilePdf);
            this.pnlContent.Controls.Add(this.pnlActions);
            this.pnlPrepared.Controls.Add(this.lblTerm);
            this.pnlPrepared.Controls.Add(this.lblPrepared);
            this.pnlOverview.Controls.Add(this.lblOverview);
            this.pnlOverview.Controls.Add(this.lblCredits);
            this.pnlOverview.Controls.Add(this.lblCreditsCaption);
            this.pnlOverview.Controls.Add(this.lblGpa);
            this.pnlOverview.Controls.Add(this.lblGpaCaption);
            this.pnlOverview.Controls.Add(this.lblCompletion);
            this.pnlOverview.Controls.Add(this.lblCompletionCaption);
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
            this.pnlNotes.Controls.Add(this.lblNotes);
            this.pnlNotes.Controls.Add(this.pnlRuleNotes);
            this.pnlNotes.Controls.Add(this.lblAdvice);
            this.pnlActions.Controls.Add(this.btnDownload);
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoScroll = true;
            this.AutoScrollMinSize = new Size(1140, 730);
            this.BackColor = Color.FromArgb(241, 245, 248);
            this.ClientSize = new Size(1180, 780);
            this.Name = "AdvisingReportForm";
            this.Text = "SCAIS | Course Advising Report";
            this.pnlActions.ResumeLayout(false);
            this.pnlNotes.ResumeLayout(false);
            this.pnlCourses.ResumeLayout(false);
            this.pnlOverview.ResumeLayout(false);
            this.pnlPrepared.ResumeLayout(false);
            this.pnlContent.ResumeLayout(false);
            this.pnlTopBar.ResumeLayout(false);
            this.pnlSidebar.ResumeLayout(false);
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
        private Button btnBackToProfile;
        private Button btnProfilePdf;
        private Button btnDownload;
    }
}
