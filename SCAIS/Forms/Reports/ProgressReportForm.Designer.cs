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
            this.btnSavePdf = new System.Windows.Forms.Button();
            this.lblSubtitle = new Label();
            this.pnlProgress = new Panel();
            this.flowCourses = new FlowLayoutPanel();
            this.pnlHeader = new Panel();
            this.lblCourse0 = new Label();
            this.lblTerm0 = new Label();
            this.lblStatus0 = new Label();
            this.lblCredits0 = new Label();
            this.SuspendLayout();
            this.pnlSidebar.SuspendLayout();
            this.pnlTopBar.SuspendLayout();
            this.pnlContent.SuspendLayout();
            this.pnlProgress.SuspendLayout();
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
            this.lblBreadcrumb.Text = "Student  /  Reports  /  Progression Report";
            this.lblBreadcrumb.Font = new Font("Segoe UI", 13F, FontStyle.Regular, GraphicsUnit.Pixel);
            this.lblBreadcrumb.ForeColor = Color.FromArgb(68, 87, 106);
            this.lblBreadcrumb.TextAlign = ContentAlignment.MiddleLeft;
            // lblSemester
            this.lblSemester.Name = "lblSemester";
            this.lblSemester.Visible = false;
            this.lblSemester.Location = new Point(468, 16);
            this.lblSemester.Size = new Size(136, 26);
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
            this.lblTitle.Size = new Size(680, 47);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Progression Report";
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 31F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblTitle.ForeColor = Color.FromArgb(22, 39, 62);
            this.lblTitle.TextAlign = ContentAlignment.MiddleLeft;
            // lblSubtitle
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Location = new Point(0, 49);
            this.lblSubtitle.Size = new Size(840, 24);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "Curriculum progress";
            this.lblSubtitle.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            this.lblSubtitle.ForeColor = Color.FromArgb(82, 105, 136);
            this.lblSubtitle.TextAlign = ContentAlignment.MiddleLeft;
            // pnlProgress
            this.pnlProgress.Name = "pnlProgress";
            this.pnlProgress.Location = new Point(0, 94);
            this.pnlProgress.Size = new Size(860, 483);
            this.pnlProgress.TabIndex = 2;
            this.pnlProgress.BackColor = Color.FromArgb(255, 255, 255);
            // pnlHeader
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Location = new Point(1, 1);
            this.pnlHeader.Size = new Size(858, 40);
            this.pnlHeader.TabIndex = 0;
            this.pnlHeader.BackColor = Color.FromArgb(234, 241, 246);
            // lblCourse0
            this.lblCourse0.Name = "lblCourse0";
            this.lblCourse0.Location = new Point(14, 0);
            this.lblCourse0.Size = new Size(325, 40);
            this.lblCourse0.TabIndex = 0;
            this.lblCourse0.Text = "COURSE";
            this.lblCourse0.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.lblCourse0.ForeColor = Color.FromArgb(82, 105, 136);
            this.lblCourse0.TextAlign = ContentAlignment.MiddleLeft;
            // lblTerm0
            this.lblTerm0.Name = "lblTerm0";
            this.lblTerm0.Location = new Point(344, 0);
            this.lblTerm0.Size = new Size(190, 40);
            this.lblTerm0.TabIndex = 1;
            this.lblTerm0.Text = "TERM";
            this.lblTerm0.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.lblTerm0.ForeColor = Color.FromArgb(82, 105, 136);
            this.lblTerm0.TextAlign = ContentAlignment.MiddleLeft;
            // lblStatus0
            this.lblStatus0.Name = "lblStatus0";
            this.lblStatus0.Location = new Point(541, 0);
            this.lblStatus0.Size = new Size(193, 40);
            this.lblStatus0.TabIndex = 2;
            this.lblStatus0.Text = "STATUS";
            this.lblStatus0.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.lblStatus0.ForeColor = Color.FromArgb(82, 105, 136);
            this.lblStatus0.TextAlign = ContentAlignment.MiddleLeft;
            // lblCredits0
            this.lblCredits0.Name = "lblCredits0";
            this.lblCredits0.Location = new Point(744, 0);
            this.lblCredits0.Size = new Size(100, 40);
            this.lblCredits0.TabIndex = 3;
            this.lblCredits0.Text = "CREDITS";
            this.lblCredits0.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.lblCredits0.ForeColor = Color.FromArgb(82, 105, 136);
            this.lblCredits0.TextAlign = ContentAlignment.MiddleLeft;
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
            this.btnSavePdf.Name = "btnSavePdf";
            this.btnSavePdf.Text = "Save as PDF";
            this.btnSavePdf.Location = new System.Drawing.Point(700, 3);
            this.btnSavePdf.Size = new System.Drawing.Size(150, 40);
            this.btnSavePdf.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSavePdf.FlatAppearance.BorderSize = 0;
            this.btnSavePdf.BackColor = System.Drawing.Color.FromArgb(6, 104, 95);
            this.btnSavePdf.ForeColor = System.Drawing.Color.White;
            this.btnSavePdf.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.btnSavePdf.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSavePdf.UseVisualStyleBackColor = false;
            this.btnSavePdf.Enabled = false;
            this.btnSavePdf.Click += new System.EventHandler(this.btnSavePdf_Click);
            this.pnlContent.Controls.Add(this.btnSavePdf);
            this.pnlContent.Controls.Add(this.lblTitle);
            this.pnlContent.Controls.Add(this.lblSubtitle);
            this.pnlContent.Controls.Add(this.pnlProgress);
            this.flowCourses.Name = "flowCourses";
            this.flowCourses.Location = new Point(1, 41);
            this.flowCourses.Size = new Size(858, 441);
            this.flowCourses.AutoScroll = true;
            this.flowCourses.WrapContents = false;
            this.flowCourses.FlowDirection = FlowDirection.TopDown;
            this.flowCourses.TabStop = true;
            this.pnlProgress.Controls.Add(this.pnlHeader);
            this.pnlProgress.Controls.Add(this.flowCourses);
            this.pnlHeader.Controls.Add(this.lblCourse0);
            this.pnlHeader.Controls.Add(this.lblTerm0);
            this.pnlHeader.Controls.Add(this.lblStatus0);
            this.pnlHeader.Controls.Add(this.lblCredits0);
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoScroll = true;
            this.AutoScrollMinSize = new Size(1140, 730);
            this.BackColor = Color.FromArgb(241, 245, 248);
            this.ClientSize = new Size(1180, 780);
            this.Name = "ProgressReportForm";
            this.Text = "SCAIS | Progression Report";
            this.pnlHeader.ResumeLayout(false);
            this.pnlProgress.ResumeLayout(false);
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
        private Button btnSavePdf;
        private Label lblTitle;
        private Label lblSubtitle;
        private FlowLayoutPanel flowCourses;
        private Panel pnlProgress;
        private Panel pnlHeader;
        private Label lblCourse0;
        private Label lblTerm0;
        private Label lblStatus0;
        private Label lblCredits0;
    }
}