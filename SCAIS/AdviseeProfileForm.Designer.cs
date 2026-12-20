using System.Drawing;
using System.Windows.Forms;

namespace SCAIS
{
    partial class AdviseeProfileForm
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
            this.btnNavReview = new Button();
            this.btnNavReport = new Button();
            this.pnlTopBar = new Panel();
            this.lblBreadcrumb = new Label();
            this.lblSemester = new Label();
            this.btnSignOut = new Button();
            this.pnlContent = new Panel();
            this.lblTitle = new Label();
            this.lblSubtitle = new Label();
            this.btnGenerate = new Button();
            this.btnReview = new Button();
            this.btnBack = new Button();
            this.pnlCompleted = new Panel();
            this.lblCompletedCaption = new Label();
            this.lblCompleted = new Label();
            this.pnlActive = new Panel();
            this.lblActiveCaption = new Label();
            this.lblActive = new Label();
            this.pnlPlanned = new Panel();
            this.lblPlannedCaption = new Label();
            this.lblPlanned = new Label();
            this.pnlPlan = new Panel();
            this.lblPlan = new Label();
            this.lblState = new Label();
            this.lblSummary = new Label();
            this.lblNotes = new Label();
            this.lblRecord = new Label();
            this.pnlTable = new Panel();
            this.pnlHeader = new Panel();
            this.lblCourse = new Label();
            this.lblTerm = new Label();
            this.lblStatus = new Label();
            this.lblCredits = new Label();
            this.pnlRows = new Panel();
            this.SuspendLayout();
            this.pnlSidebar.SuspendLayout();
            this.pnlTopBar.SuspendLayout();
            this.pnlContent.SuspendLayout();
            this.pnlCompleted.SuspendLayout();
            this.pnlActive.SuspendLayout();
            this.pnlPlanned.SuspendLayout();
            this.pnlPlan.SuspendLayout();
            this.pnlTable.SuspendLayout();
            this.pnlHeader.SuspendLayout();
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
            this.lblRole.Text = "ADVISER";
            this.lblRole.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.lblRole.ForeColor = Color.FromArgb(165, 187, 208);
            this.lblRole.TextAlign = ContentAlignment.MiddleLeft;
            // btnNavDashboard
            this.btnNavDashboard.Name = "btnNavDashboard";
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
            // btnNavReview
            this.btnNavReview.Name = "btnNavReview";
            this.btnNavReview.Location = new Point(20, 168);
            this.btnNavReview.Size = new Size(190, 41);
            this.btnNavReview.TabIndex = 4;
            this.btnNavReview.BackColor = Color.FromArgb(33, 62, 85);
            this.btnNavReview.Text = "Advisee review";
            this.btnNavReview.Font = new Font("Segoe UI", 13F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.btnNavReview.ForeColor = Color.FromArgb(255, 255, 255);
            this.btnNavReview.TextAlign = ContentAlignment.MiddleLeft;
            this.btnNavReview.UseVisualStyleBackColor = false;
            this.btnNavReview.FlatStyle = FlatStyle.Flat;
            this.btnNavReview.FlatAppearance.BorderSize = 0;
            this.btnNavReview.Cursor = Cursors.Hand;
            this.btnNavReview.Padding = new Padding(8, 0, 0, 0);
            this.btnNavReview.FlatAppearance.MouseOverBackColor = Color.FromArgb(41, 82, 117);
            // btnNavReport
            this.btnNavReport.Name = "btnNavReport";
            this.btnNavReport.Location = new Point(20, 222);
            this.btnNavReport.Size = new Size(190, 41);
            this.btnNavReport.TabIndex = 5;
            this.btnNavReport.BackColor = Color.FromArgb(16, 37, 57);
            this.btnNavReport.Text = "Reports";
            this.btnNavReport.Font = new Font("Segoe UI", 13F, FontStyle.Regular, GraphicsUnit.Pixel);
            this.btnNavReport.ForeColor = Color.FromArgb(205, 219, 234);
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
            this.lblBreadcrumb.Location = new Point(29, 16);
            this.lblBreadcrumb.Size = new Size(505, 26);
            this.lblBreadcrumb.TabIndex = 0;
            this.lblBreadcrumb.Text = "Academic Advising  /  Assigned advisees  /  Advisee profile";
            this.lblBreadcrumb.Font = new Font("Segoe UI", 13F, FontStyle.Regular, GraphicsUnit.Pixel);
            this.lblBreadcrumb.ForeColor = Color.FromArgb(68, 87, 106);
            this.lblBreadcrumb.TextAlign = ContentAlignment.MiddleLeft;
            // lblSemester
            this.lblSemester.Name = "lblSemester";
            this.lblSemester.Location = new Point(543, 16);
            this.lblSemester.Size = new Size(133, 26);
            this.lblSemester.TabIndex = 1;
            this.lblSemester.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.lblSemester.BackColor = Color.FromArgb(225, 237, 250);
            this.lblSemester.Text = "Current plan";
            this.lblSemester.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.lblSemester.ForeColor = Color.FromArgb(36, 74, 112);
            this.lblSemester.TextAlign = ContentAlignment.MiddleCenter;
            // btnSignOut
            this.btnSignOut.Name = "btnSignOut";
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
            this.pnlContent.Size = new Size(860, 605);
            this.pnlContent.TabIndex = 2;
            this.pnlContent.BackColor = Color.FromArgb(241, 245, 248);
            // lblTitle
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Location = new Point(0, 0);
            this.lblTitle.Size = new Size(859, 47);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Advisee profile";
            this.lblTitle.Font = new Font("Segoe UI", 31F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.lblTitle.ForeColor = Color.FromArgb(22, 39, 62);
            this.lblTitle.TextAlign = ContentAlignment.MiddleLeft;
            // lblSubtitle
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Location = new Point(0, 49);
            this.lblSubtitle.Size = new Size(859, 24);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "Select an assigned student";
            this.lblSubtitle.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            this.lblSubtitle.ForeColor = Color.FromArgb(82, 105, 136);
            this.lblSubtitle.TextAlign = ContentAlignment.MiddleLeft;
            // btnGenerate
            this.btnGenerate.Name = "btnGenerate";
            this.btnGenerate.Location = new Point(0, 95);
            this.btnGenerate.Size = new Size(228, 40);
            this.btnGenerate.TabIndex = 2;
            this.btnGenerate.BackColor = Color.FromArgb(6, 104, 95);
            this.btnGenerate.Text = "Generate progression report";
            this.btnGenerate.Font = new Font("Segoe UI", 13F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.btnGenerate.ForeColor = Color.FromArgb(255, 255, 255);
            this.btnGenerate.TextAlign = ContentAlignment.MiddleCenter;
            this.btnGenerate.UseVisualStyleBackColor = false;
            this.btnGenerate.FlatStyle = FlatStyle.Flat;
            this.btnGenerate.FlatAppearance.BorderSize = 0;
            this.btnGenerate.Cursor = Cursors.Hand;
            // btnReview
            this.btnReview.Name = "btnReview";
            this.btnReview.Location = new Point(238, 95);
            this.btnReview.Size = new Size(160, 40);
            this.btnReview.TabIndex = 3;
            this.btnReview.BackColor = Color.FromArgb(255, 255, 255);
            this.btnReview.Text = "Review course plan";
            this.btnReview.Font = new Font("Segoe UI", 13F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.btnReview.ForeColor = Color.FromArgb(22, 39, 62);
            this.btnReview.TextAlign = ContentAlignment.MiddleCenter;
            this.btnReview.UseVisualStyleBackColor = false;
            this.btnReview.FlatStyle = FlatStyle.Flat;
            this.btnReview.FlatAppearance.BorderSize = 0;
            this.btnReview.Cursor = Cursors.Hand;
            // btnBack
            this.btnBack.Name = "btnBack";
            this.btnBack.Location = new Point(408, 95);
            this.btnBack.Size = new Size(149, 40);
            this.btnBack.TabIndex = 4;
            this.btnBack.BackColor = Color.FromArgb(255, 255, 255);
            this.btnBack.Text = "Back to advisees";
            this.btnBack.Font = new Font("Segoe UI", 13F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.btnBack.ForeColor = Color.FromArgb(22, 39, 62);
            this.btnBack.TextAlign = ContentAlignment.MiddleCenter;
            this.btnBack.UseVisualStyleBackColor = false;
            this.btnBack.FlatStyle = FlatStyle.Flat;
            this.btnBack.FlatAppearance.BorderSize = 0;
            this.btnBack.Cursor = Cursors.Hand;
            // pnlCompleted
            this.pnlCompleted.Name = "pnlCompleted";
            this.pnlCompleted.Location = new Point(0, 151);
            this.pnlCompleted.Size = new Size(278, 86);
            this.pnlCompleted.TabIndex = 5;
            this.pnlCompleted.BackColor = Color.FromArgb(255, 255, 255);
            // lblCompletedCaption
            this.lblCompletedCaption.Name = "lblCompletedCaption";
            this.lblCompletedCaption.Location = new Point(12, 10);
            this.lblCompletedCaption.Size = new Size(252, 22);
            this.lblCompletedCaption.TabIndex = 0;
            this.lblCompletedCaption.Text = "Completed credits";
            this.lblCompletedCaption.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Pixel);
            this.lblCompletedCaption.ForeColor = Color.FromArgb(82, 105, 136);
            this.lblCompletedCaption.TextAlign = ContentAlignment.MiddleLeft;
            // lblCompleted
            this.lblCompleted.Name = "lblCompleted";
            this.lblCompleted.Location = new Point(12, 27);
            this.lblCompleted.Size = new Size(252, 38);
            this.lblCompleted.TabIndex = 1;
            this.lblCompleted.Text = "—";
            this.lblCompleted.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.lblCompleted.ForeColor = Color.FromArgb(6, 104, 95);
            this.lblCompleted.TextAlign = ContentAlignment.MiddleLeft;
            // pnlActive
            this.pnlActive.Name = "pnlActive";
            this.pnlActive.Location = new Point(291, 151);
            this.pnlActive.Size = new Size(278, 86);
            this.pnlActive.TabIndex = 6;
            this.pnlActive.BackColor = Color.FromArgb(255, 255, 255);
            // lblActiveCaption
            this.lblActiveCaption.Name = "lblActiveCaption";
            this.lblActiveCaption.Location = new Point(12, 10);
            this.lblActiveCaption.Size = new Size(252, 22);
            this.lblActiveCaption.TabIndex = 0;
            this.lblActiveCaption.Text = "In-progress credits";
            this.lblActiveCaption.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Pixel);
            this.lblActiveCaption.ForeColor = Color.FromArgb(82, 105, 136);
            this.lblActiveCaption.TextAlign = ContentAlignment.MiddleLeft;
            // lblActive
            this.lblActive.Name = "lblActive";
            this.lblActive.Location = new Point(12, 27);
            this.lblActive.Size = new Size(252, 38);
            this.lblActive.TabIndex = 1;
            this.lblActive.Text = "—";
            this.lblActive.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.lblActive.ForeColor = Color.FromArgb(6, 104, 95);
            this.lblActive.TextAlign = ContentAlignment.MiddleLeft;
            // pnlPlanned
            this.pnlPlanned.Name = "pnlPlanned";
            this.pnlPlanned.Location = new Point(582, 151);
            this.pnlPlanned.Size = new Size(278, 86);
            this.pnlPlanned.TabIndex = 7;
            this.pnlPlanned.BackColor = Color.FromArgb(255, 255, 255);
            // lblPlannedCaption
            this.lblPlannedCaption.Name = "lblPlannedCaption";
            this.lblPlannedCaption.Location = new Point(12, 10);
            this.lblPlannedCaption.Size = new Size(252, 22);
            this.lblPlannedCaption.TabIndex = 0;
            this.lblPlannedCaption.Text = "Credits in submitted plan";
            this.lblPlannedCaption.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Pixel);
            this.lblPlannedCaption.ForeColor = Color.FromArgb(82, 105, 136);
            this.lblPlannedCaption.TextAlign = ContentAlignment.MiddleLeft;
            // lblPlanned
            this.lblPlanned.Name = "lblPlanned";
            this.lblPlanned.Location = new Point(12, 27);
            this.lblPlanned.Size = new Size(252, 38);
            this.lblPlanned.TabIndex = 1;
            this.lblPlanned.Text = "—";
            this.lblPlanned.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.lblPlanned.ForeColor = Color.FromArgb(6, 104, 95);
            this.lblPlanned.TextAlign = ContentAlignment.MiddleLeft;
            // pnlPlan
            this.pnlPlan.Name = "pnlPlan";
            this.pnlPlan.Location = new Point(0, 251);
            this.pnlPlan.Size = new Size(860, 103);
            this.pnlPlan.TabIndex = 8;
            this.pnlPlan.BackColor = Color.FromArgb(255, 255, 255);
            // lblPlan
            this.lblPlan.Name = "lblPlan";
            this.lblPlan.Location = new Point(13, 14);
            this.lblPlan.Size = new Size(450, 27);
            this.lblPlan.TabIndex = 0;
            this.lblPlan.Text = "Current advising plan";
            this.lblPlan.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.lblPlan.ForeColor = Color.FromArgb(22, 39, 62);
            this.lblPlan.TextAlign = ContentAlignment.MiddleLeft;
            // lblState
            this.lblState.Name = "lblState";
            this.lblState.Location = new Point(742, 16);
            this.lblState.Size = new Size(103, 26);
            this.lblState.TabIndex = 1;
            this.lblState.BackColor = Color.FromArgb(255, 240, 207);
            this.lblState.Text = "—";
            this.lblState.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Pixel);
            this.lblState.ForeColor = Color.FromArgb(128, 81, 0);
            this.lblState.TextAlign = ContentAlignment.MiddleCenter;
            // lblSummary
            this.lblSummary.Name = "lblSummary";
            this.lblSummary.Location = new Point(13, 44);
            this.lblSummary.Size = new Size(830, 24);
            this.lblSummary.TabIndex = 2;
            this.lblSummary.Text = "—";
            this.lblSummary.Font = new Font("Segoe UI", 13F, FontStyle.Regular, GraphicsUnit.Pixel);
            this.lblSummary.ForeColor = Color.FromArgb(82, 105, 136);
            this.lblSummary.TextAlign = ContentAlignment.MiddleLeft;
            // lblNotes
            this.lblNotes.Name = "lblNotes";
            this.lblNotes.Location = new Point(13, 66);
            this.lblNotes.Size = new Size(830, 24);
            this.lblNotes.TabIndex = 3;
            this.lblNotes.Text = "—";
            this.lblNotes.Font = new Font("Segoe UI", 13F, FontStyle.Regular, GraphicsUnit.Pixel);
            this.lblNotes.ForeColor = Color.FromArgb(82, 105, 136);
            this.lblNotes.TextAlign = ContentAlignment.MiddleLeft;
            // lblRecord
            this.lblRecord.Name = "lblRecord";
            this.lblRecord.Location = new Point(0, 364);
            this.lblRecord.Size = new Size(650, 30);
            this.lblRecord.TabIndex = 9;
            this.lblRecord.Text = "Academic record snapshot";
            this.lblRecord.Font = new Font("Segoe UI", 17F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.lblRecord.ForeColor = Color.FromArgb(22, 39, 62);
            this.lblRecord.TextAlign = ContentAlignment.MiddleLeft;
            // pnlTable
            this.pnlTable.Name = "pnlTable";
            this.pnlTable.Location = new Point(0, 403);
            this.pnlTable.Size = new Size(860, 201);
            this.pnlTable.TabIndex = 10;
            this.pnlTable.BackColor = Color.FromArgb(255, 255, 255);
            // pnlHeader
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Location = new Point(1, 1);
            this.pnlHeader.Size = new Size(858, 40);
            this.pnlHeader.TabIndex = 0;
            this.pnlHeader.BackColor = Color.FromArgb(234, 241, 246);
            // lblCourse
            this.lblCourse.Name = "lblCourse";
            this.lblCourse.Location = new Point(14, 0);
            this.lblCourse.Size = new Size(320, 40);
            this.lblCourse.TabIndex = 0;
            this.lblCourse.Text = "COURSE";
            this.lblCourse.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Pixel);
            this.lblCourse.ForeColor = Color.FromArgb(82, 105, 136);
            this.lblCourse.TextAlign = ContentAlignment.MiddleLeft;
            // lblTerm
            this.lblTerm.Name = "lblTerm";
            this.lblTerm.Location = new Point(344, 0);
            this.lblTerm.Size = new Size(190, 40);
            this.lblTerm.TabIndex = 1;
            this.lblTerm.Text = "TERM";
            this.lblTerm.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Pixel);
            this.lblTerm.ForeColor = Color.FromArgb(82, 105, 136);
            this.lblTerm.TextAlign = ContentAlignment.MiddleLeft;
            // lblStatus
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Location = new Point(542, 0);
            this.lblStatus.Size = new Size(175, 40);
            this.lblStatus.TabIndex = 2;
            this.lblStatus.Text = "STATUS";
            this.lblStatus.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Pixel);
            this.lblStatus.ForeColor = Color.FromArgb(82, 105, 136);
            this.lblStatus.TextAlign = ContentAlignment.MiddleLeft;
            // lblCredits
            this.lblCredits.Name = "lblCredits";
            this.lblCredits.Location = new Point(726, 0);
            this.lblCredits.Size = new Size(98, 40);
            this.lblCredits.TabIndex = 3;
            this.lblCredits.Text = "CREDITS";
            this.lblCredits.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Pixel);
            this.lblCredits.ForeColor = Color.FromArgb(82, 105, 136);
            this.lblCredits.TextAlign = ContentAlignment.MiddleLeft;
            // pnlRows
            this.pnlRows.Name = "pnlRows";
            this.pnlRows.Location = new Point(1, 41);
            this.pnlRows.Size = new Size(858, 159);
            this.pnlRows.TabIndex = 1;
            this.pnlRows.BackColor = Color.FromArgb(255, 255, 255);
            this.pnlRows.AutoScroll = true;
            this.Controls.Add(this.pnlSidebar);
            this.Controls.Add(this.pnlTopBar);
            this.Controls.Add(this.pnlContent);
            this.pnlSidebar.Controls.Add(this.lblBrand);
            this.pnlSidebar.Controls.Add(this.lblInstitute);
            this.pnlSidebar.Controls.Add(this.lblRole);
            this.pnlSidebar.Controls.Add(this.btnNavDashboard);
            this.pnlSidebar.Controls.Add(this.btnNavReview);
            this.pnlSidebar.Controls.Add(this.btnNavReport);
            this.pnlTopBar.Controls.Add(this.lblBreadcrumb);
            this.pnlTopBar.Controls.Add(this.lblSemester);
            this.pnlTopBar.Controls.Add(this.btnSignOut);
            this.pnlContent.Controls.Add(this.lblTitle);
            this.pnlContent.Controls.Add(this.lblSubtitle);
            this.pnlContent.Controls.Add(this.btnGenerate);
            this.pnlContent.Controls.Add(this.btnReview);
            this.pnlContent.Controls.Add(this.btnBack);
            this.pnlContent.Controls.Add(this.pnlCompleted);
            this.pnlContent.Controls.Add(this.pnlActive);
            this.pnlContent.Controls.Add(this.pnlPlanned);
            this.pnlContent.Controls.Add(this.pnlPlan);
            this.pnlContent.Controls.Add(this.lblRecord);
            this.pnlContent.Controls.Add(this.pnlTable);
            this.pnlCompleted.Controls.Add(this.lblCompletedCaption);
            this.pnlCompleted.Controls.Add(this.lblCompleted);
            this.pnlActive.Controls.Add(this.lblActiveCaption);
            this.pnlActive.Controls.Add(this.lblActive);
            this.pnlPlanned.Controls.Add(this.lblPlannedCaption);
            this.pnlPlanned.Controls.Add(this.lblPlanned);
            this.pnlPlan.Controls.Add(this.lblPlan);
            this.pnlPlan.Controls.Add(this.lblState);
            this.pnlPlan.Controls.Add(this.lblSummary);
            this.pnlPlan.Controls.Add(this.lblNotes);
            this.pnlTable.Controls.Add(this.pnlHeader);
            this.pnlTable.Controls.Add(this.pnlRows);
            this.pnlHeader.Controls.Add(this.lblCourse);
            this.pnlHeader.Controls.Add(this.lblTerm);
            this.pnlHeader.Controls.Add(this.lblStatus);
            this.pnlHeader.Controls.Add(this.lblCredits);
            this.AutoScaleDimensions = new SizeF(96F, 96F);
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.AutoScroll = true;
            this.AutoScrollMinSize = new Size(1140, 710);
            this.BackColor = Color.FromArgb(241, 245, 248);
            this.ClientSize = new Size(1180, 780);
            this.Name = "AdviseeProfileForm";
            this.Text = "SCAIS | Advisee profile";
            this.pnlHeader.ResumeLayout(false);
            this.pnlTable.ResumeLayout(false);
            this.pnlPlan.ResumeLayout(false);
            this.pnlPlanned.ResumeLayout(false);
            this.pnlActive.ResumeLayout(false);
            this.pnlCompleted.ResumeLayout(false);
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
        private Button btnNavReview;
        private Button btnNavReport;
        private Panel pnlTopBar;
        private Label lblBreadcrumb;
        private Label lblSemester;
        private Button btnSignOut;
        private Panel pnlContent;
        private Label lblTitle;
        private Label lblSubtitle;
        private Button btnGenerate;
        private Button btnReview;
        private Button btnBack;
        private Panel pnlCompleted;
        private Label lblCompletedCaption;
        private Label lblCompleted;
        private Panel pnlActive;
        private Label lblActiveCaption;
        private Label lblActive;
        private Panel pnlPlanned;
        private Label lblPlannedCaption;
        private Label lblPlanned;
        private Panel pnlPlan;
        private Label lblPlan;
        private Label lblState;
        private Label lblSummary;
        private Label lblNotes;
        private Label lblRecord;
        private Panel pnlTable;
        private Panel pnlHeader;
        private Label lblCourse;
        private Label lblTerm;
        private Label lblStatus;
        private Label lblCredits;
        private Panel pnlRows;
    }
}
