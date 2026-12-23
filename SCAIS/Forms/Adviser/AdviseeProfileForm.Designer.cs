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
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.lblBrand = new System.Windows.Forms.Label();
            this.lblInstitute = new System.Windows.Forms.Label();
            this.lblRole = new System.Windows.Forms.Label();
            this.btnNavDashboard = new System.Windows.Forms.Button();
            this.btnNavReview = new System.Windows.Forms.Button();
            this.pnlTopBar = new System.Windows.Forms.Panel();
            this.lblBreadcrumb = new System.Windows.Forms.Label();
            this.btnSignOut = new System.Windows.Forms.Button();
            this.pnlContent = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.btnSavePdf = new System.Windows.Forms.Button();
            this.btnAdvising = new System.Windows.Forms.Button();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.btnGenerate = new System.Windows.Forms.Button();
            this.btnReview = new System.Windows.Forms.Button();
            this.btnBack = new System.Windows.Forms.Button();
            this.pnlCompleted = new System.Windows.Forms.Panel();
            this.lblCompletedCaption = new System.Windows.Forms.Label();
            this.lblCompleted = new System.Windows.Forms.Label();
            this.pnlActive = new System.Windows.Forms.Panel();
            this.lblActiveCaption = new System.Windows.Forms.Label();
            this.lblActive = new System.Windows.Forms.Label();
            this.pnlPlanned = new System.Windows.Forms.Panel();
            this.lblPlannedCaption = new System.Windows.Forms.Label();
            this.lblPlanned = new System.Windows.Forms.Label();
            this.pnlPlan = new System.Windows.Forms.Panel();
            this.lblPlan = new System.Windows.Forms.Label();
            this.lblState = new System.Windows.Forms.Label();
            this.lblSummary = new System.Windows.Forms.Label();
            this.lblNotes = new System.Windows.Forms.Label();
            this.lblRecord = new System.Windows.Forms.Label();
            this.pnlTable = new System.Windows.Forms.Panel();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblCourse = new System.Windows.Forms.Label();
            this.lblTerm = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.lblCredits = new System.Windows.Forms.Label();
            this.pnlRows = new System.Windows.Forms.Panel();
            this.pnlSidebar.SuspendLayout();
            this.pnlTopBar.SuspendLayout();
            this.pnlContent.SuspendLayout();
            this.pnlCompleted.SuspendLayout();
            this.pnlActive.SuspendLayout();
            this.pnlPlanned.SuspendLayout();
            this.pnlPlan.SuspendLayout();
            this.pnlTable.SuspendLayout();
            this.pnlHeader.SuspendLayout();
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
            this.pnlSidebar.Controls.Add(this.btnNavReview);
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
            this.lblRole.Text = "ADVISER";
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
            this.btnNavDashboard.Click += new System.EventHandler(this.btnNavDashboard_Click);
            this.btnNavDashboard.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnNavDashboard.Size = new System.Drawing.Size(190, 41);
            this.btnNavDashboard.TabIndex = 3;
            this.btnNavDashboard.Text = "Dashboard";
            this.btnNavDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavDashboard.UseVisualStyleBackColor = false;
            // 
            // btnNavReview
            // 
            this.btnNavReview.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(62)))), ((int)(((byte)(85)))));
            this.btnNavReview.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavReview.FlatAppearance.BorderSize = 0;
            this.btnNavReview.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(82)))), ((int)(((byte)(117)))));
            this.btnNavReview.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavReview.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.btnNavReview.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnNavReview.Location = new System.Drawing.Point(20, 168);
            this.btnNavReview.Name = "btnNavReview";
            this.btnNavReview.Click += new System.EventHandler(this.btnNavReview_Click);
            this.btnNavReview.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnNavReview.Size = new System.Drawing.Size(190, 41);
            this.btnNavReview.TabIndex = 4;
            this.btnNavReview.Text = "Advisee Review";
            this.btnNavReview.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavReview.UseVisualStyleBackColor = false;
            // 
            // pnlTopBar
            // 
            this.pnlTopBar.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlTopBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlTopBar.Controls.Add(this.lblBreadcrumb);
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
            this.lblBreadcrumb.Location = new System.Drawing.Point(29, 16);
            this.lblBreadcrumb.Name = "lblBreadcrumb";
            this.lblBreadcrumb.Size = new System.Drawing.Size(505, 26);
            this.lblBreadcrumb.TabIndex = 0;
            this.lblBreadcrumb.Text = "Academic Advising  /  Advisee Profile";
            this.lblBreadcrumb.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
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
            this.btnSignOut.Click += new System.EventHandler(this.btnSignOut_Click);
            this.btnSignOut.Size = new System.Drawing.Size(95, 40);
            this.btnSignOut.TabIndex = 2;
            this.btnSignOut.Text = "Sign out";
            this.btnSignOut.UseVisualStyleBackColor = false;
            // 
            // pnlContent
            // 
            this.pnlContent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(248)))));
            this.btnAdvising.Name = "btnAdvising";
            this.btnAdvising.Text = "Generate advising report";
            this.btnAdvising.Location = new System.Drawing.Point(435, 95);
            this.btnAdvising.Size = new System.Drawing.Size(220, 40);
            this.btnAdvising.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdvising.FlatAppearance.BorderSize = 0;
            this.btnAdvising.BackColor = System.Drawing.Color.FromArgb(6, 104, 95);
            this.btnAdvising.ForeColor = System.Drawing.Color.White;
            this.btnAdvising.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.btnAdvising.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAdvising.UseVisualStyleBackColor = false;
            this.btnAdvising.Enabled = false;
            this.btnAdvising.Click += new System.EventHandler(this.btnAdvising_Click);
            this.pnlContent.Controls.Add(this.btnAdvising);
            this.btnSavePdf.Name = "btnSavePdf";
            this.btnSavePdf.Text = "Save as PDF";
            this.btnSavePdf.Location = new System.Drawing.Point(230, 95);
            this.btnSavePdf.Size = new System.Drawing.Size(155, 40);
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
            this.pnlContent.Controls.Add(this.btnGenerate);
            this.pnlContent.Controls.Add(this.btnReview);
            this.pnlContent.Controls.Add(this.btnBack);
            this.pnlContent.Controls.Add(this.pnlCompleted);
            this.pnlContent.Controls.Add(this.pnlActive);
            this.pnlContent.Controls.Add(this.pnlPlanned);
            this.pnlContent.Controls.Add(this.pnlPlan);
            this.pnlContent.Controls.Add(this.lblRecord);
            this.pnlContent.Controls.Add(this.pnlTable);
            this.pnlContent.Location = new System.Drawing.Point(262, 84);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Size = new System.Drawing.Size(860, 605);
            this.pnlContent.TabIndex = 2;
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 31F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(39)))), ((int)(((byte)(62)))));
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(641, 47);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Advisee Profile";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(82)))), ((int)(((byte)(105)))), ((int)(((byte)(136)))));
            this.lblSubtitle.Location = new System.Drawing.Point(0, 49);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(859, 40);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "Select an assigned student";
            this.lblSubtitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnGenerate
            // 
            this.btnGenerate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(6)))), ((int)(((byte)(104)))), ((int)(((byte)(95)))));
            this.btnGenerate.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGenerate.FlatAppearance.BorderSize = 0;
            this.btnGenerate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGenerate.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.btnGenerate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnGenerate.Location = new System.Drawing.Point(205, 95);
            this.btnGenerate.Name = "btnGenerate";
            this.btnGenerate.Click += new System.EventHandler(this.btnGenerate_Click);
            this.btnGenerate.Size = new System.Drawing.Size(220, 40);
            this.btnGenerate.TabIndex = 2;
            this.btnGenerate.Text = "View progression report";
            this.btnGenerate.UseVisualStyleBackColor = false;
            // 
            // btnReview
            // 
            this.btnReview.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnReview.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReview.FlatAppearance.BorderSize = 0;
            this.btnReview.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReview.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.btnReview.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(39)))), ((int)(((byte)(62)))));
            this.btnReview.Location = new System.Drawing.Point(0, 95);
            this.btnReview.Name = "btnReview";
            this.btnReview.Click += new System.EventHandler(this.btnReview_Click);
            this.btnReview.Size = new System.Drawing.Size(195, 40);
            this.btnReview.TabIndex = 3;
            this.btnReview.Text = "View course plan";
            this.btnReview.UseVisualStyleBackColor = false;
            // 
            // 
            // 
            // btnBack
            // 
            this.btnBack.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnBack.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBack.FlatAppearance.BorderSize = 0;
            this.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBack.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.btnBack.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(39)))), ((int)(((byte)(62)))));
            this.btnBack.Location = new System.Drawing.Point(655, 3);
            this.btnBack.Name = "btnBack";
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            this.btnBack.Size = new System.Drawing.Size(205, 40);
            this.btnBack.TabIndex = 5;
            this.btnBack.Text = "Back to advisees";
            this.btnBack.UseVisualStyleBackColor = false;
            // 
            // pnlCompleted
            // 
            this.pnlCompleted.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlCompleted.Controls.Add(this.lblCompletedCaption);
            this.pnlCompleted.Controls.Add(this.lblCompleted);
            this.pnlCompleted.Location = new System.Drawing.Point(0, 151);
            this.pnlCompleted.Name = "pnlCompleted";
            this.pnlCompleted.Size = new System.Drawing.Size(278, 86);
            this.pnlCompleted.TabIndex = 5;
            // 
            // lblCompletedCaption
            // 
            this.lblCompletedCaption.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblCompletedCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(82)))), ((int)(((byte)(105)))), ((int)(((byte)(136)))));
            this.lblCompletedCaption.Location = new System.Drawing.Point(12, 10);
            this.lblCompletedCaption.Name = "lblCompletedCaption";
            this.lblCompletedCaption.Size = new System.Drawing.Size(252, 22);
            this.lblCompletedCaption.TabIndex = 0;
            this.lblCompletedCaption.Text = "Completed credits";
            this.lblCompletedCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblCompleted
            // 
            this.lblCompleted.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblCompleted.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(6)))), ((int)(((byte)(104)))), ((int)(((byte)(95)))));
            this.lblCompleted.Location = new System.Drawing.Point(12, 27);
            this.lblCompleted.Name = "lblCompleted";
            this.lblCompleted.Size = new System.Drawing.Size(252, 38);
            this.lblCompleted.TabIndex = 1;
            this.lblCompleted.Text = "—";
            this.lblCompleted.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlActive
            // 
            this.pnlActive.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlActive.Controls.Add(this.lblActiveCaption);
            this.pnlActive.Controls.Add(this.lblActive);
            this.pnlActive.Location = new System.Drawing.Point(291, 151);
            this.pnlActive.Name = "pnlActive";
            this.pnlActive.Size = new System.Drawing.Size(278, 86);
            this.pnlActive.TabIndex = 6;
            // 
            // lblActiveCaption
            // 
            this.lblActiveCaption.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblActiveCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(82)))), ((int)(((byte)(105)))), ((int)(((byte)(136)))));
            this.lblActiveCaption.Location = new System.Drawing.Point(12, 10);
            this.lblActiveCaption.Name = "lblActiveCaption";
            this.lblActiveCaption.Size = new System.Drawing.Size(252, 22);
            this.lblActiveCaption.TabIndex = 0;
            this.lblActiveCaption.Text = "In-progress credits";
            this.lblActiveCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblActive
            // 
            this.lblActive.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblActive.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(6)))), ((int)(((byte)(104)))), ((int)(((byte)(95)))));
            this.lblActive.Location = new System.Drawing.Point(12, 27);
            this.lblActive.Name = "lblActive";
            this.lblActive.Size = new System.Drawing.Size(252, 38);
            this.lblActive.TabIndex = 1;
            this.lblActive.Text = "—";
            this.lblActive.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlPlanned
            // 
            this.pnlPlanned.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlPlanned.Controls.Add(this.lblPlannedCaption);
            this.pnlPlanned.Controls.Add(this.lblPlanned);
            this.pnlPlanned.Location = new System.Drawing.Point(582, 151);
            this.pnlPlanned.Name = "pnlPlanned";
            this.pnlPlanned.Size = new System.Drawing.Size(278, 86);
            this.pnlPlanned.TabIndex = 7;
            // 
            // lblPlannedCaption
            // 
            this.lblPlannedCaption.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblPlannedCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(82)))), ((int)(((byte)(105)))), ((int)(((byte)(136)))));
            this.lblPlannedCaption.Location = new System.Drawing.Point(12, 10);
            this.lblPlannedCaption.Name = "lblPlannedCaption";
            this.lblPlannedCaption.Size = new System.Drawing.Size(252, 22);
            this.lblPlannedCaption.TabIndex = 0;
            this.lblPlannedCaption.Text = "Credits in submitted plan";
            this.lblPlannedCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblPlanned
            // 
            this.lblPlanned.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblPlanned.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(6)))), ((int)(((byte)(104)))), ((int)(((byte)(95)))));
            this.lblPlanned.Location = new System.Drawing.Point(12, 27);
            this.lblPlanned.Name = "lblPlanned";
            this.lblPlanned.Size = new System.Drawing.Size(252, 38);
            this.lblPlanned.TabIndex = 1;
            this.lblPlanned.Text = "—";
            this.lblPlanned.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlPlan
            // 
            this.pnlPlan.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlPlan.Controls.Add(this.lblPlan);
            this.pnlPlan.Controls.Add(this.lblState);
            this.pnlPlan.Controls.Add(this.lblSummary);
            this.pnlPlan.Controls.Add(this.lblNotes);
            this.pnlPlan.Location = new System.Drawing.Point(0, 251);
            this.pnlPlan.Name = "pnlPlan";
            this.pnlPlan.Size = new System.Drawing.Size(860, 103);
            this.pnlPlan.TabIndex = 8;
            // 
            // lblPlan
            // 
            this.lblPlan.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblPlan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(39)))), ((int)(((byte)(62)))));
            this.lblPlan.Location = new System.Drawing.Point(13, 14);
            this.lblPlan.Name = "lblPlan";
            this.lblPlan.Size = new System.Drawing.Size(450, 27);
            this.lblPlan.TabIndex = 0;
            this.lblPlan.Text = "Current advising plan";
            this.lblPlan.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblState
            // 
            this.lblState.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(240)))), ((int)(((byte)(207)))));
            this.lblState.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(81)))), ((int)(((byte)(0)))));
            this.lblState.Location = new System.Drawing.Point(742, 16);
            this.lblState.Name = "lblState";
            this.lblState.Size = new System.Drawing.Size(103, 26);
            this.lblState.TabIndex = 1;
            this.lblState.Text = "—";
            this.lblState.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblSummary
            // 
            this.lblSummary.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblSummary.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(82)))), ((int)(((byte)(105)))), ((int)(((byte)(136)))));
            this.lblSummary.Location = new System.Drawing.Point(13, 44);
            this.lblSummary.Name = "lblSummary";
            this.lblSummary.Size = new System.Drawing.Size(830, 24);
            this.lblSummary.TabIndex = 2;
            this.lblSummary.Text = "—";
            this.lblSummary.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblNotes
            // 
            this.lblNotes.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblNotes.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(82)))), ((int)(((byte)(105)))), ((int)(((byte)(136)))));
            this.lblNotes.Location = new System.Drawing.Point(13, 66);
            this.lblNotes.Name = "lblNotes";
            this.lblNotes.Size = new System.Drawing.Size(830, 24);
            this.lblNotes.TabIndex = 3;
            this.lblNotes.Text = "—";
            this.lblNotes.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblRecord
            // 
            this.lblRecord.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblRecord.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(39)))), ((int)(((byte)(62)))));
            this.lblRecord.Location = new System.Drawing.Point(0, 364);
            this.lblRecord.Name = "lblRecord";
            this.lblRecord.Size = new System.Drawing.Size(650, 30);
            this.lblRecord.TabIndex = 9;
            this.lblRecord.Text = "Current plan courses";
            this.lblRecord.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlTable
            // 
            this.pnlTable.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlTable.Controls.Add(this.pnlHeader);
            this.pnlTable.Controls.Add(this.pnlRows);
            this.pnlTable.Location = new System.Drawing.Point(0, 403);
            this.pnlTable.Name = "pnlTable";
            this.pnlTable.Size = new System.Drawing.Size(860, 201);
            this.pnlTable.TabIndex = 10;
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(241)))), ((int)(((byte)(246)))));
            this.pnlHeader.Controls.Add(this.lblCourse);
            this.pnlHeader.Controls.Add(this.lblTerm);
            this.pnlHeader.Controls.Add(this.lblStatus);
            this.pnlHeader.Controls.Add(this.lblCredits);
            this.pnlHeader.Location = new System.Drawing.Point(1, 1);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(858, 40);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblCourse
            // 
            this.lblCourse.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblCourse.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(82)))), ((int)(((byte)(105)))), ((int)(((byte)(136)))));
            this.lblCourse.Location = new System.Drawing.Point(14, 0);
            this.lblCourse.Name = "lblCourse";
            this.lblCourse.Size = new System.Drawing.Size(320, 40);
            this.lblCourse.TabIndex = 0;
            this.lblCourse.Text = "COURSE";
            this.lblCourse.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblTerm
            // 
            this.lblTerm.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblTerm.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(82)))), ((int)(((byte)(105)))), ((int)(((byte)(136)))));
            this.lblTerm.Location = new System.Drawing.Point(344, 0);
            this.lblTerm.Name = "lblTerm";
            this.lblTerm.Size = new System.Drawing.Size(190, 40);
            this.lblTerm.TabIndex = 1;
            this.lblTerm.Text = "TERM";
            this.lblTerm.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblStatus
            // 
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(82)))), ((int)(((byte)(105)))), ((int)(((byte)(136)))));
            this.lblStatus.Location = new System.Drawing.Point(542, 0);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(175, 40);
            this.lblStatus.TabIndex = 2;
            this.lblStatus.Text = "STATUS";
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblCredits
            // 
            this.lblCredits.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblCredits.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(82)))), ((int)(((byte)(105)))), ((int)(((byte)(136)))));
            this.lblCredits.Location = new System.Drawing.Point(726, 0);
            this.lblCredits.Name = "lblCredits";
            this.lblCredits.Size = new System.Drawing.Size(98, 40);
            this.lblCredits.TabIndex = 3;
            this.lblCredits.Text = "CREDITS";
            this.lblCredits.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlRows
            // 
            this.pnlRows.AutoScroll = true;
            this.pnlRows.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlRows.Location = new System.Drawing.Point(1, 41);
            this.pnlRows.Name = "pnlRows";
            this.pnlRows.Size = new System.Drawing.Size(858, 159);
            this.pnlRows.TabIndex = 1;
            // 
            // 
            // 
            // AdviseeProfileForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoScroll = true;
            this.AutoScrollMinSize = new System.Drawing.Size(1140, 710);
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(248)))));
            this.ClientSize = new System.Drawing.Size(1180, 780);
            this.Controls.Add(this.pnlSidebar);
            this.Controls.Add(this.pnlTopBar);
            this.Controls.Add(this.pnlContent);
            this.Name = "AdviseeProfileForm";
            this.Text = "SCAIS | Advisee Profile";
            this.pnlSidebar.ResumeLayout(false);
            this.pnlTopBar.ResumeLayout(false);
            this.pnlContent.ResumeLayout(false);
            this.pnlCompleted.ResumeLayout(false);
            this.pnlActive.ResumeLayout(false);
            this.pnlPlanned.ResumeLayout(false);
            this.pnlPlan.ResumeLayout(false);
            this.pnlTable.ResumeLayout(false);
            this.pnlHeader.ResumeLayout(false);
            this.ResumeLayout(false);

        }
        #endregion

        private Panel pnlSidebar;
        private Label lblBrand;
        private Label lblInstitute;
        private Label lblRole;
        private Button btnNavDashboard;
        private Button btnNavReview;
        private Panel pnlTopBar;
        private Label lblBreadcrumb;
        private Button btnSignOut;
        private Panel pnlContent;
        private Button btnAdvising;
        private Button btnSavePdf;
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
