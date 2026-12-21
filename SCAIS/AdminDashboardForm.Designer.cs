using System;
using System.Drawing;
using System.Windows.Forms;

namespace SCAIS
{
    partial class AdminDashboardForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.lblBrand = new System.Windows.Forms.Label();
            this.lblInstitute = new System.Windows.Forms.Label();
            this.lblAdminRole = new System.Windows.Forms.Label();
            this.btnDashboard = new System.Windows.Forms.Button();
            this.btnCatalog = new System.Windows.Forms.Button();
            this.btnOfferings = new System.Windows.Forms.Button();
            this.btnSpecializations = new System.Windows.Forms.Button();
            this.btnUsers = new System.Windows.Forms.Button();
            this.pnlWorkspace = new System.Windows.Forms.Panel();
            this.pnlContent = new System.Windows.Forms.Panel();
            this.tlpDashboard = new System.Windows.Forms.TableLayoutPanel();
            this.pnlHeading = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.tlpStatistics = new System.Windows.Forms.TableLayoutPanel();
            this.pnlPublishedCard = new System.Windows.Forms.Panel();
            this.lblPublishedTitle = new System.Windows.Forms.Label();
            this.lblPublishedCount = new System.Windows.Forms.Label();
            this.lblPublishedHint = new System.Windows.Forms.Label();
            this.pnlDraftCard = new System.Windows.Forms.Panel();
            this.lblDraftTitle = new System.Windows.Forms.Label();
            this.lblDraftCount = new System.Windows.Forms.Label();
            this.lblDraftHint = new System.Windows.Forms.Label();
            this.pnlSpecializationCard = new System.Windows.Forms.Panel();
            this.lblSpecializationTitle = new System.Windows.Forms.Label();
            this.lblSpecializationCount = new System.Windows.Forms.Label();
            this.lblSpecializationHint = new System.Windows.Forms.Label();
            this.tlpSections = new System.Windows.Forms.TableLayoutPanel();
            this.pnlSemesterSetup = new System.Windows.Forms.Panel();
            this.lblSemesterSetupTitle = new System.Windows.Forms.Label();
            this.lblSemesterSetupDescription = new System.Windows.Forms.Label();
            this.pnlSetupDivider = new System.Windows.Forms.Panel();
            this.lblDraftCourse = new System.Windows.Forms.Label();
            this.lblDraftCourseDetails = new System.Windows.Forms.Label();
            this.lblDraftStatus = new System.Windows.Forms.Label();
            this.btnReviewDraft = new System.Windows.Forms.Button();
            this.btnViewOfferings = new System.Windows.Forms.Button();
            this.pnlSetupDivider2 = new System.Windows.Forms.Panel();
            this.btnCourseCatalog = new System.Windows.Forms.Button();
            this.btnManageSpecializations = new System.Windows.Forms.Button();
            this.pnlAccounts = new System.Windows.Forms.Panel();
            this.lblAccountsTitle = new System.Windows.Forms.Label();
            this.lblUserAccounts = new System.Windows.Forms.Label();
            this.lblUserAccountsDescription = new System.Windows.Forms.Label();
            this.btnManageUsers = new System.Windows.Forms.Button();
            this.pnlAccountsDivider = new System.Windows.Forms.Panel();
            this.lblAdviserAssignments = new System.Windows.Forms.Label();
            this.lblAdviserDescription = new System.Windows.Forms.Label();
            this.btnAssignAdviser = new System.Windows.Forms.Button();
            this.pnlTopBar = new System.Windows.Forms.Panel();
            this.lblBreadcrumb = new System.Windows.Forms.Label();
            this.lblSemester = new System.Windows.Forms.Label();
            this.btnSignOut = new System.Windows.Forms.Button();
            this.pnlSidebar.SuspendLayout();
            this.pnlWorkspace.SuspendLayout();
            this.pnlContent.SuspendLayout();
            this.tlpDashboard.SuspendLayout();
            this.pnlHeading.SuspendLayout();
            this.tlpStatistics.SuspendLayout();
            this.pnlPublishedCard.SuspendLayout();
            this.pnlDraftCard.SuspendLayout();
            this.pnlSpecializationCard.SuspendLayout();
            this.tlpSections.SuspendLayout();
            this.pnlSemesterSetup.SuspendLayout();
            this.pnlAccounts.SuspendLayout();
            this.pnlTopBar.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(37)))), ((int)(((byte)(57)))));
            this.pnlSidebar.Controls.Add(this.lblBrand);
            this.pnlSidebar.Controls.Add(this.lblInstitute);
            this.pnlSidebar.Controls.Add(this.lblAdminRole);
            this.pnlSidebar.Controls.Add(this.btnDashboard);
            this.pnlSidebar.Controls.Add(this.btnCatalog);
            this.pnlSidebar.Controls.Add(this.btnOfferings);
            this.pnlSidebar.Controls.Add(this.btnSpecializations);
            this.pnlSidebar.Controls.Add(this.btnUsers);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Location = new System.Drawing.Point(0, 0);
            this.pnlSidebar.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(288, 975);
            this.pnlSidebar.TabIndex = 0;
            // 
            // lblBrand
            // 
            this.lblBrand.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblBrand.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblBrand.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.lblBrand.Location = new System.Drawing.Point(25, 21);
            this.lblBrand.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblBrand.Name = "lblBrand";
            this.lblBrand.Size = new System.Drawing.Size(238, 41);
            this.lblBrand.TabIndex = 0;
            this.lblBrand.Text = "SCAIS";
            this.lblBrand.UseMnemonic = false;
            // 
            // lblInstitute
            // 
            this.lblInstitute.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblInstitute.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblInstitute.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(205)))), ((int)(((byte)(219)))), ((int)(((byte)(234)))));
            this.lblInstitute.Location = new System.Drawing.Point(25, 74);
            this.lblInstitute.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblInstitute.Name = "lblInstitute";
            this.lblInstitute.Size = new System.Drawing.Size(248, 22);
            this.lblInstitute.TabIndex = 1;
            this.lblInstitute.Text = "Bahrain Institute of Technology";
            this.lblInstitute.UseMnemonic = false;
            // 
            // lblAdminRole
            // 
            this.lblAdminRole.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblAdminRole.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblAdminRole.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(205)))), ((int)(((byte)(219)))), ((int)(((byte)(234)))));
            this.lblAdminRole.Location = new System.Drawing.Point(25, 108);
            this.lblAdminRole.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblAdminRole.Name = "lblAdminRole";
            this.lblAdminRole.Size = new System.Drawing.Size(238, 24);
            this.lblAdminRole.TabIndex = 2;
            this.lblAdminRole.Text = "ADMINISTRATOR";
            this.lblAdminRole.UseMnemonic = false;
            // 
            // btnDashboard
            // 
            this.btnDashboard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(62)))), ((int)(((byte)(85)))));
            this.btnDashboard.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDashboard.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(62)))), ((int)(((byte)(85)))));
            this.btnDashboard.FlatAppearance.BorderSize = 0;
            this.btnDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDashboard.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.btnDashboard.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnDashboard.Location = new System.Drawing.Point(25, 142);
            this.btnDashboard.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnDashboard.Name = "btnDashboard";
            this.btnDashboard.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnDashboard.Size = new System.Drawing.Size(238, 51);
            this.btnDashboard.TabIndex = 0;
            this.btnDashboard.Text = "Dashboard";
            this.btnDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDashboard.UseMnemonic = false;
            this.btnDashboard.UseVisualStyleBackColor = false;
            // 
            // btnCatalog
            // 
            this.btnCatalog.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(37)))), ((int)(((byte)(57)))));
            this.btnCatalog.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCatalog.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(37)))), ((int)(((byte)(57)))));
            this.btnCatalog.FlatAppearance.BorderSize = 0;
            this.btnCatalog.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCatalog.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.btnCatalog.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(205)))), ((int)(((byte)(219)))), ((int)(((byte)(234)))));
            this.btnCatalog.Location = new System.Drawing.Point(25, 210);
            this.btnCatalog.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnCatalog.Name = "btnCatalog";
            this.btnCatalog.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnCatalog.Size = new System.Drawing.Size(238, 51);
            this.btnCatalog.TabIndex = 1;
            this.btnCatalog.Text = "Course catalog";
            this.btnCatalog.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCatalog.UseMnemonic = false;
            this.btnCatalog.UseVisualStyleBackColor = false;
            this.btnCatalog.Click += new System.EventHandler(this.btnCatalog_Click);
            // 
            // btnOfferings
            // 
            this.btnOfferings.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(37)))), ((int)(((byte)(57)))));
            this.btnOfferings.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnOfferings.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(37)))), ((int)(((byte)(57)))));
            this.btnOfferings.FlatAppearance.BorderSize = 0;
            this.btnOfferings.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOfferings.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.btnOfferings.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(205)))), ((int)(((byte)(219)))), ((int)(((byte)(234)))));
            this.btnOfferings.Location = new System.Drawing.Point(25, 278);
            this.btnOfferings.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnOfferings.Name = "btnOfferings";
            this.btnOfferings.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnOfferings.Size = new System.Drawing.Size(238, 51);
            this.btnOfferings.TabIndex = 2;
            this.btnOfferings.Text = "Semester offerings";
            this.btnOfferings.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnOfferings.UseMnemonic = false;
            this.btnOfferings.UseVisualStyleBackColor = false;
            // 
            // btnSpecializations
            // 
            this.btnSpecializations.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(37)))), ((int)(((byte)(57)))));
            this.btnSpecializations.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSpecializations.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(37)))), ((int)(((byte)(57)))));
            this.btnSpecializations.FlatAppearance.BorderSize = 0;
            this.btnSpecializations.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSpecializations.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.btnSpecializations.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(205)))), ((int)(((byte)(219)))), ((int)(((byte)(234)))));
            this.btnSpecializations.Location = new System.Drawing.Point(25, 345);
            this.btnSpecializations.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnSpecializations.Name = "btnSpecializations";
            this.btnSpecializations.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnSpecializations.Size = new System.Drawing.Size(238, 51);
            this.btnSpecializations.TabIndex = 3;
            this.btnSpecializations.Text = "Specializations";
            this.btnSpecializations.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSpecializations.UseMnemonic = false;
            this.btnSpecializations.UseVisualStyleBackColor = false;
            // 
            // btnUsers
            // 
            this.btnUsers.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(37)))), ((int)(((byte)(57)))));
            this.btnUsers.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUsers.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(37)))), ((int)(((byte)(57)))));
            this.btnUsers.FlatAppearance.BorderSize = 0;
            this.btnUsers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUsers.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.btnUsers.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(205)))), ((int)(((byte)(219)))), ((int)(((byte)(234)))));
            this.btnUsers.Location = new System.Drawing.Point(25, 412);
            this.btnUsers.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnUsers.Name = "btnUsers";
            this.btnUsers.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnUsers.Size = new System.Drawing.Size(238, 51);
            this.btnUsers.TabIndex = 4;
            this.btnUsers.Text = "Users & assignments";
            this.btnUsers.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnUsers.UseMnemonic = false;
            this.btnUsers.UseVisualStyleBackColor = false;
            // 
            // pnlWorkspace
            // 
            this.pnlWorkspace.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(248)))));
            this.pnlWorkspace.Controls.Add(this.pnlContent);
            this.pnlWorkspace.Controls.Add(this.pnlTopBar);
            this.pnlWorkspace.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlWorkspace.Location = new System.Drawing.Point(288, 0);
            this.pnlWorkspace.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlWorkspace.Name = "pnlWorkspace";
            this.pnlWorkspace.Size = new System.Drawing.Size(1187, 975);
            this.pnlWorkspace.TabIndex = 1;
            // 
            // pnlContent
            // 
            this.pnlContent.AutoScroll = true;
            this.pnlContent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(248)))));
            this.pnlContent.Controls.Add(this.tlpDashboard);
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Location = new System.Drawing.Point(0, 72);
            this.pnlContent.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Padding = new System.Windows.Forms.Padding(40, 34, 72, 30);
            this.pnlContent.Size = new System.Drawing.Size(1187, 903);
            this.pnlContent.TabIndex = 1;
            // 
            // tlpDashboard
            // 
            this.tlpDashboard.ColumnCount = 1;
            this.tlpDashboard.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpDashboard.Controls.Add(this.pnlHeading, 0, 0);
            this.tlpDashboard.Controls.Add(this.tlpStatistics, 0, 1);
            this.tlpDashboard.Controls.Add(this.tlpSections, 0, 2);
            this.tlpDashboard.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpDashboard.Location = new System.Drawing.Point(40, 34);
            this.tlpDashboard.Margin = new System.Windows.Forms.Padding(0);
            this.tlpDashboard.Name = "tlpDashboard";
            this.tlpDashboard.RowCount = 3;
            this.tlpDashboard.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 119F));
            this.tlpDashboard.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 158F));
            this.tlpDashboard.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 412F));
            this.tlpDashboard.Size = new System.Drawing.Size(1075, 689);
            this.tlpDashboard.TabIndex = 0;
            // 
            // pnlHeading
            // 
            this.pnlHeading.Controls.Add(this.lblTitle);
            this.pnlHeading.Controls.Add(this.lblSubtitle);
            this.pnlHeading.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlHeading.Location = new System.Drawing.Point(0, 0);
            this.pnlHeading.Margin = new System.Windows.Forms.Padding(0);
            this.pnlHeading.Name = "pnlHeading";
            this.pnlHeading.Size = new System.Drawing.Size(1075, 119);
            this.pnlHeading.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 32F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(37)))), ((int)(((byte)(54)))));
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(1075, 58);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Administrator dashboard";
            this.lblTitle.UseMnemonic = false;
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(88)))), ((int)(((byte)(103)))), ((int)(((byte)(122)))));
            this.lblSubtitle.Location = new System.Drawing.Point(0, 61);
            this.lblSubtitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(1075, 30);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "Semester setup and user administration";
            this.lblSubtitle.UseMnemonic = false;
            // 
            // tlpStatistics
            // 
            this.tlpStatistics.ColumnCount = 3;
            this.tlpStatistics.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.333F));
            this.tlpStatistics.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.334F));
            this.tlpStatistics.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.333F));
            this.tlpStatistics.Controls.Add(this.pnlPublishedCard, 0, 0);
            this.tlpStatistics.Controls.Add(this.pnlDraftCard, 1, 0);
            this.tlpStatistics.Controls.Add(this.pnlSpecializationCard, 2, 0);
            this.tlpStatistics.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpStatistics.Location = new System.Drawing.Point(0, 119);
            this.tlpStatistics.Margin = new System.Windows.Forms.Padding(0);
            this.tlpStatistics.Name = "tlpStatistics";
            this.tlpStatistics.RowCount = 1;
            this.tlpStatistics.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpStatistics.Size = new System.Drawing.Size(1075, 158);
            this.tlpStatistics.TabIndex = 1;
            // 
            // pnlPublishedCard
            // 
            this.pnlPublishedCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlPublishedCard.Controls.Add(this.lblPublishedTitle);
            this.pnlPublishedCard.Controls.Add(this.lblPublishedCount);
            this.pnlPublishedCard.Controls.Add(this.lblPublishedHint);
            this.pnlPublishedCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlPublishedCard.Location = new System.Drawing.Point(0, 0);
            this.pnlPublishedCard.Margin = new System.Windows.Forms.Padding(0, 0, 9, 22);
            this.pnlPublishedCard.Name = "pnlPublishedCard";
            this.pnlPublishedCard.Size = new System.Drawing.Size(349, 136);
            this.pnlPublishedCard.TabIndex = 0;
            // 
            // lblPublishedTitle
            // 
            this.lblPublishedTitle.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblPublishedTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblPublishedTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(88)))), ((int)(((byte)(103)))), ((int)(((byte)(122)))));
            this.lblPublishedTitle.Location = new System.Drawing.Point(20, 18);
            this.lblPublishedTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblPublishedTitle.Name = "lblPublishedTitle";
            this.lblPublishedTitle.Size = new System.Drawing.Size(309, 22);
            this.lblPublishedTitle.TabIndex = 0;
            this.lblPublishedTitle.Text = "Published offerings";
            this.lblPublishedTitle.UseMnemonic = false;
            // 
            // lblPublishedCount
            // 
            this.lblPublishedCount.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblPublishedCount.Font = new System.Drawing.Font("Segoe UI", 28F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblPublishedCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(102)))), ((int)(((byte)(94)))));
            this.lblPublishedCount.Location = new System.Drawing.Point(20, 40);
            this.lblPublishedCount.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblPublishedCount.Name = "lblPublishedCount";
            this.lblPublishedCount.Size = new System.Drawing.Size(309, 44);
            this.lblPublishedCount.TabIndex = 1;
            this.lblPublishedCount.Text = "—";
            this.lblPublishedCount.UseMnemonic = false;
            // 
            // lblPublishedHint
            // 
            this.lblPublishedHint.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblPublishedHint.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblPublishedHint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(88)))), ((int)(((byte)(103)))), ((int)(((byte)(122)))));
            this.lblPublishedHint.Location = new System.Drawing.Point(20, 90);
            this.lblPublishedHint.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblPublishedHint.Name = "lblPublishedHint";
            this.lblPublishedHint.Size = new System.Drawing.Size(309, 28);
            this.lblPublishedHint.TabIndex = 2;
            this.lblPublishedHint.Text = "Semester offerings";
            this.lblPublishedHint.UseMnemonic = false;
            // 
            // pnlDraftCard
            // 
            this.pnlDraftCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlDraftCard.Controls.Add(this.lblDraftTitle);
            this.pnlDraftCard.Controls.Add(this.lblDraftCount);
            this.pnlDraftCard.Controls.Add(this.lblDraftHint);
            this.pnlDraftCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlDraftCard.Location = new System.Drawing.Point(367, 0);
            this.pnlDraftCard.Margin = new System.Windows.Forms.Padding(9, 0, 9, 22);
            this.pnlDraftCard.Name = "pnlDraftCard";
            this.pnlDraftCard.Size = new System.Drawing.Size(340, 136);
            this.pnlDraftCard.TabIndex = 1;
            // 
            // lblDraftTitle
            // 
            this.lblDraftTitle.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblDraftTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblDraftTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(88)))), ((int)(((byte)(103)))), ((int)(((byte)(122)))));
            this.lblDraftTitle.Location = new System.Drawing.Point(20, 18);
            this.lblDraftTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDraftTitle.Name = "lblDraftTitle";
            this.lblDraftTitle.Size = new System.Drawing.Size(300, 22);
            this.lblDraftTitle.TabIndex = 0;
            this.lblDraftTitle.Text = "Draft offerings";
            this.lblDraftTitle.UseMnemonic = false;
            // 
            // lblDraftCount
            // 
            this.lblDraftCount.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblDraftCount.Font = new System.Drawing.Font("Segoe UI", 28F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblDraftCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(102)))), ((int)(((byte)(94)))));
            this.lblDraftCount.Location = new System.Drawing.Point(20, 40);
            this.lblDraftCount.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDraftCount.Name = "lblDraftCount";
            this.lblDraftCount.Size = new System.Drawing.Size(300, 44);
            this.lblDraftCount.TabIndex = 1;
            this.lblDraftCount.Text = "—";
            this.lblDraftCount.UseMnemonic = false;
            // 
            // lblDraftHint
            // 
            this.lblDraftHint.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblDraftHint.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblDraftHint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(88)))), ((int)(((byte)(103)))), ((int)(((byte)(122)))));
            this.lblDraftHint.Location = new System.Drawing.Point(20, 90);
            this.lblDraftHint.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDraftHint.Name = "lblDraftHint";
            this.lblDraftHint.Size = new System.Drawing.Size(300, 28);
            this.lblDraftHint.TabIndex = 2;
            this.lblDraftHint.Text = "Ready for review";
            this.lblDraftHint.UseMnemonic = false;
            // 
            // pnlSpecializationCard
            // 
            this.pnlSpecializationCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlSpecializationCard.Controls.Add(this.lblSpecializationTitle);
            this.pnlSpecializationCard.Controls.Add(this.lblSpecializationCount);
            this.pnlSpecializationCard.Controls.Add(this.lblSpecializationHint);
            this.pnlSpecializationCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSpecializationCard.Location = new System.Drawing.Point(725, 0);
            this.pnlSpecializationCard.Margin = new System.Windows.Forms.Padding(9, 0, 0, 22);
            this.pnlSpecializationCard.Name = "pnlSpecializationCard";
            this.pnlSpecializationCard.Size = new System.Drawing.Size(350, 136);
            this.pnlSpecializationCard.TabIndex = 2;
            // 
            // lblSpecializationTitle
            // 
            this.lblSpecializationTitle.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSpecializationTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblSpecializationTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(88)))), ((int)(((byte)(103)))), ((int)(((byte)(122)))));
            this.lblSpecializationTitle.Location = new System.Drawing.Point(20, 18);
            this.lblSpecializationTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSpecializationTitle.Name = "lblSpecializationTitle";
            this.lblSpecializationTitle.Size = new System.Drawing.Size(310, 22);
            this.lblSpecializationTitle.TabIndex = 0;
            this.lblSpecializationTitle.Text = "Specializations";
            this.lblSpecializationTitle.UseMnemonic = false;
            // 
            // lblSpecializationCount
            // 
            this.lblSpecializationCount.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSpecializationCount.Font = new System.Drawing.Font("Segoe UI", 28F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblSpecializationCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(102)))), ((int)(((byte)(94)))));
            this.lblSpecializationCount.Location = new System.Drawing.Point(20, 40);
            this.lblSpecializationCount.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSpecializationCount.Name = "lblSpecializationCount";
            this.lblSpecializationCount.Size = new System.Drawing.Size(310, 44);
            this.lblSpecializationCount.TabIndex = 1;
            this.lblSpecializationCount.Text = "—";
            this.lblSpecializationCount.UseMnemonic = false;
            // 
            // lblSpecializationHint
            // 
            this.lblSpecializationHint.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSpecializationHint.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblSpecializationHint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(88)))), ((int)(((byte)(103)))), ((int)(((byte)(122)))));
            this.lblSpecializationHint.Location = new System.Drawing.Point(20, 90);
            this.lblSpecializationHint.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSpecializationHint.Name = "lblSpecializationHint";
            this.lblSpecializationHint.Size = new System.Drawing.Size(310, 28);
            this.lblSpecializationHint.TabIndex = 2;
            this.lblSpecializationHint.Text = "Curriculum tracks";
            this.lblSpecializationHint.UseMnemonic = false;
            // 
            // tlpSections
            // 
            this.tlpSections.ColumnCount = 2;
            this.tlpSections.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 61.4F));
            this.tlpSections.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 38.6F));
            this.tlpSections.Controls.Add(this.pnlSemesterSetup, 0, 0);
            this.tlpSections.Controls.Add(this.pnlAccounts, 1, 0);
            this.tlpSections.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpSections.Location = new System.Drawing.Point(0, 277);
            this.tlpSections.Margin = new System.Windows.Forms.Padding(0);
            this.tlpSections.Name = "tlpSections";
            this.tlpSections.RowCount = 1;
            this.tlpSections.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpSections.Size = new System.Drawing.Size(1075, 412);
            this.tlpSections.TabIndex = 2;
            // 
            // pnlSemesterSetup
            // 
            this.pnlSemesterSetup.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlSemesterSetup.Controls.Add(this.lblSemesterSetupTitle);
            this.pnlSemesterSetup.Controls.Add(this.lblSemesterSetupDescription);
            this.pnlSemesterSetup.Controls.Add(this.pnlSetupDivider);
            this.pnlSemesterSetup.Controls.Add(this.lblDraftCourse);
            this.pnlSemesterSetup.Controls.Add(this.lblDraftCourseDetails);
            this.pnlSemesterSetup.Controls.Add(this.lblDraftStatus);
            this.pnlSemesterSetup.Controls.Add(this.btnReviewDraft);
            this.pnlSemesterSetup.Controls.Add(this.btnViewOfferings);
            this.pnlSemesterSetup.Controls.Add(this.pnlSetupDivider2);
            this.pnlSemesterSetup.Controls.Add(this.btnCourseCatalog);
            this.pnlSemesterSetup.Controls.Add(this.btnManageSpecializations);
            this.pnlSemesterSetup.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSemesterSetup.Location = new System.Drawing.Point(0, 0);
            this.pnlSemesterSetup.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.pnlSemesterSetup.Name = "pnlSemesterSetup";
            this.pnlSemesterSetup.Size = new System.Drawing.Size(650, 412);
            this.pnlSemesterSetup.TabIndex = 0;
            // 
            // lblSemesterSetupTitle
            // 
            this.lblSemesterSetupTitle.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSemesterSetupTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblSemesterSetupTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(37)))), ((int)(((byte)(54)))));
            this.lblSemesterSetupTitle.Location = new System.Drawing.Point(22, 21);
            this.lblSemesterSetupTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSemesterSetupTitle.Name = "lblSemesterSetupTitle";
            this.lblSemesterSetupTitle.Size = new System.Drawing.Size(605, 32);
            this.lblSemesterSetupTitle.TabIndex = 0;
            this.lblSemesterSetupTitle.Text = "Semester setup";
            this.lblSemesterSetupTitle.UseMnemonic = false;
            // 
            // lblSemesterSetupDescription
            // 
            this.lblSemesterSetupDescription.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSemesterSetupDescription.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblSemesterSetupDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(88)))), ((int)(((byte)(103)))), ((int)(((byte)(122)))));
            this.lblSemesterSetupDescription.Location = new System.Drawing.Point(22, 66);
            this.lblSemesterSetupDescription.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSemesterSetupDescription.Name = "lblSemesterSetupDescription";
            this.lblSemesterSetupDescription.Size = new System.Drawing.Size(605, 42);
            this.lblSemesterSetupDescription.TabIndex = 1;
            this.lblSemesterSetupDescription.Text = "Review the draft offering before making it available in the student planner.";
            this.lblSemesterSetupDescription.UseMnemonic = false;
            // 
            // pnlSetupDivider
            // 
            this.pnlSetupDivider.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlSetupDivider.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(228)))), ((int)(((byte)(231)))));
            this.pnlSetupDivider.Location = new System.Drawing.Point(22, 105);
            this.pnlSetupDivider.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlSetupDivider.Name = "pnlSetupDivider";
            this.pnlSetupDivider.Size = new System.Drawing.Size(605, 1);
            this.pnlSetupDivider.TabIndex = 2;
            // 
            // lblDraftCourse
            // 
            this.lblDraftCourse.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblDraftCourse.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblDraftCourse.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(37)))), ((int)(((byte)(54)))));
            this.lblDraftCourse.Location = new System.Drawing.Point(22, 125);
            this.lblDraftCourse.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDraftCourse.Name = "lblDraftCourse";
            this.lblDraftCourse.Size = new System.Drawing.Size(450, 26);
            this.lblDraftCourse.TabIndex = 3;
            this.lblDraftCourse.Text = "Draft offering not loaded";
            this.lblDraftCourse.UseMnemonic = false;
            // 
            // lblDraftCourseDetails
            // 
            this.lblDraftCourseDetails.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblDraftCourseDetails.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblDraftCourseDetails.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(88)))), ((int)(((byte)(103)))), ((int)(((byte)(122)))));
            this.lblDraftCourseDetails.Location = new System.Drawing.Point(22, 151);
            this.lblDraftCourseDetails.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDraftCourseDetails.Name = "lblDraftCourseDetails";
            this.lblDraftCourseDetails.Size = new System.Drawing.Size(450, 28);
            this.lblDraftCourseDetails.TabIndex = 4;
            this.lblDraftCourseDetails.Text = "Course details will appear here.";
            this.lblDraftCourseDetails.UseMnemonic = false;
            // 
            // lblDraftStatus
            // 
            this.lblDraftStatus.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblDraftStatus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(241)))), ((int)(((byte)(206)))));
            this.lblDraftStatus.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblDraftStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(91)))), ((int)(((byte)(21)))));
            this.lblDraftStatus.Location = new System.Drawing.Point(530, 135);
            this.lblDraftStatus.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDraftStatus.Name = "lblDraftStatus";
            this.lblDraftStatus.Size = new System.Drawing.Size(98, 32);
            this.lblDraftStatus.TabIndex = 5;
            this.lblDraftStatus.Text = "—";
            this.lblDraftStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblDraftStatus.UseMnemonic = false;
            // 
            // btnReviewDraft
            // 
            this.btnReviewDraft.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(102)))), ((int)(((byte)(94)))));
            this.btnReviewDraft.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReviewDraft.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(102)))), ((int)(((byte)(94)))));
            this.btnReviewDraft.FlatAppearance.BorderSize = 0;
            this.btnReviewDraft.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReviewDraft.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.btnReviewDraft.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnReviewDraft.Location = new System.Drawing.Point(22, 198);
            this.btnReviewDraft.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnReviewDraft.Name = "btnReviewDraft";
            this.btnReviewDraft.Size = new System.Drawing.Size(174, 50);
            this.btnReviewDraft.TabIndex = 0;
            this.btnReviewDraft.Text = "Review draft";
            this.btnReviewDraft.UseMnemonic = false;
            this.btnReviewDraft.UseVisualStyleBackColor = false;
            // 
            // btnViewOfferings
            // 
            this.btnViewOfferings.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnViewOfferings.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnViewOfferings.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(215)))), ((int)(((byte)(222)))), ((int)(((byte)(227)))));
            this.btnViewOfferings.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnViewOfferings.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.btnViewOfferings.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(37)))), ((int)(((byte)(54)))));
            this.btnViewOfferings.Location = new System.Drawing.Point(209, 198);
            this.btnViewOfferings.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnViewOfferings.Name = "btnViewOfferings";
            this.btnViewOfferings.Size = new System.Drawing.Size(179, 50);
            this.btnViewOfferings.TabIndex = 1;
            this.btnViewOfferings.Text = "View offerings";
            this.btnViewOfferings.UseMnemonic = false;
            this.btnViewOfferings.UseVisualStyleBackColor = false;
            // 
            // pnlSetupDivider2
            // 
            this.pnlSetupDivider2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlSetupDivider2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(228)))), ((int)(((byte)(231)))));
            this.pnlSetupDivider2.Location = new System.Drawing.Point(22, 265);
            this.pnlSetupDivider2.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlSetupDivider2.Name = "pnlSetupDivider2";
            this.pnlSetupDivider2.Size = new System.Drawing.Size(605, 1);
            this.pnlSetupDivider2.TabIndex = 6;
            // 
            // btnCourseCatalog
            // 
            this.btnCourseCatalog.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnCourseCatalog.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCourseCatalog.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(215)))), ((int)(((byte)(222)))), ((int)(((byte)(227)))));
            this.btnCourseCatalog.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCourseCatalog.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.btnCourseCatalog.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(37)))), ((int)(((byte)(54)))));
            this.btnCourseCatalog.Location = new System.Drawing.Point(22, 284);
            this.btnCourseCatalog.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnCourseCatalog.Name = "btnCourseCatalog";
            this.btnCourseCatalog.Size = new System.Drawing.Size(174, 50);
            this.btnCourseCatalog.TabIndex = 2;
            this.btnCourseCatalog.Text = "Course catalog";
            this.btnCourseCatalog.UseMnemonic = false;
            this.btnCourseCatalog.UseVisualStyleBackColor = false;
            // 
            // btnManageSpecializations
            // 
            this.btnManageSpecializations.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnManageSpecializations.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnManageSpecializations.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(215)))), ((int)(((byte)(222)))), ((int)(((byte)(227)))));
            this.btnManageSpecializations.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnManageSpecializations.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.btnManageSpecializations.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(37)))), ((int)(((byte)(54)))));
            this.btnManageSpecializations.Location = new System.Drawing.Point(209, 284);
            this.btnManageSpecializations.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnManageSpecializations.Name = "btnManageSpecializations";
            this.btnManageSpecializations.Size = new System.Drawing.Size(179, 50);
            this.btnManageSpecializations.TabIndex = 3;
            this.btnManageSpecializations.Text = "Specializations";
            this.btnManageSpecializations.UseMnemonic = false;
            this.btnManageSpecializations.UseVisualStyleBackColor = false;
            // 
            // pnlAccounts
            // 
            this.pnlAccounts.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlAccounts.Controls.Add(this.lblAccountsTitle);
            this.pnlAccounts.Controls.Add(this.lblUserAccounts);
            this.pnlAccounts.Controls.Add(this.lblUserAccountsDescription);
            this.pnlAccounts.Controls.Add(this.btnManageUsers);
            this.pnlAccounts.Controls.Add(this.pnlAccountsDivider);
            this.pnlAccounts.Controls.Add(this.lblAdviserAssignments);
            this.pnlAccounts.Controls.Add(this.lblAdviserDescription);
            this.pnlAccounts.Controls.Add(this.btnAssignAdviser);
            this.pnlAccounts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlAccounts.Location = new System.Drawing.Point(670, 0);
            this.pnlAccounts.Margin = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.pnlAccounts.Name = "pnlAccounts";
            this.pnlAccounts.Size = new System.Drawing.Size(405, 412);
            this.pnlAccounts.TabIndex = 1;
            // 
            // lblAccountsTitle
            // 
            this.lblAccountsTitle.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblAccountsTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblAccountsTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(37)))), ((int)(((byte)(54)))));
            this.lblAccountsTitle.Location = new System.Drawing.Point(22, 21);
            this.lblAccountsTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblAccountsTitle.Name = "lblAccountsTitle";
            this.lblAccountsTitle.Size = new System.Drawing.Size(360, 40);
            this.lblAccountsTitle.TabIndex = 0;
            this.lblAccountsTitle.Text = "Accounts and assignments";
            this.lblAccountsTitle.UseMnemonic = false;
            // 
            // lblUserAccounts
            // 
            this.lblUserAccounts.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblUserAccounts.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblUserAccounts.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(37)))), ((int)(((byte)(54)))));
            this.lblUserAccounts.Location = new System.Drawing.Point(22, 66);
            this.lblUserAccounts.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblUserAccounts.Name = "lblUserAccounts";
            this.lblUserAccounts.Size = new System.Drawing.Size(360, 25);
            this.lblUserAccounts.TabIndex = 1;
            this.lblUserAccounts.Text = "User accounts";
            this.lblUserAccounts.UseMnemonic = false;
            // 
            // lblUserAccountsDescription
            // 
            this.lblUserAccountsDescription.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblUserAccountsDescription.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblUserAccountsDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(88)))), ((int)(((byte)(103)))), ((int)(((byte)(122)))));
            this.lblUserAccountsDescription.Location = new System.Drawing.Point(22, 94);
            this.lblUserAccountsDescription.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblUserAccountsDescription.Name = "lblUserAccountsDescription";
            this.lblUserAccountsDescription.Size = new System.Drawing.Size(360, 54);
            this.lblUserAccountsDescription.TabIndex = 2;
            this.lblUserAccountsDescription.Text = "Create and update student and adviser accounts.";
            this.lblUserAccountsDescription.UseMnemonic = false;
            // 
            // btnManageUsers
            // 
            this.btnManageUsers.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnManageUsers.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnManageUsers.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(215)))), ((int)(((byte)(222)))), ((int)(((byte)(227)))));
            this.btnManageUsers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnManageUsers.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.btnManageUsers.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(37)))), ((int)(((byte)(54)))));
            this.btnManageUsers.Location = new System.Drawing.Point(22, 150);
            this.btnManageUsers.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnManageUsers.Name = "btnManageUsers";
            this.btnManageUsers.Size = new System.Drawing.Size(198, 50);
            this.btnManageUsers.TabIndex = 0;
            this.btnManageUsers.Text = "Manage users";
            this.btnManageUsers.UseMnemonic = false;
            this.btnManageUsers.UseVisualStyleBackColor = false;
            // 
            // pnlAccountsDivider
            // 
            this.pnlAccountsDivider.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlAccountsDivider.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(228)))), ((int)(((byte)(231)))));
            this.pnlAccountsDivider.Location = new System.Drawing.Point(22, 211);
            this.pnlAccountsDivider.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlAccountsDivider.Name = "pnlAccountsDivider";
            this.pnlAccountsDivider.Size = new System.Drawing.Size(360, 1);
            this.pnlAccountsDivider.TabIndex = 3;
            // 
            // lblAdviserAssignments
            // 
            this.lblAdviserAssignments.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblAdviserAssignments.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblAdviserAssignments.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(37)))), ((int)(((byte)(54)))));
            this.lblAdviserAssignments.Location = new System.Drawing.Point(22, 232);
            this.lblAdviserAssignments.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblAdviserAssignments.Name = "lblAdviserAssignments";
            this.lblAdviserAssignments.Size = new System.Drawing.Size(360, 28);
            this.lblAdviserAssignments.TabIndex = 4;
            this.lblAdviserAssignments.Text = "Adviser assignments";
            this.lblAdviserAssignments.UseMnemonic = false;
            // 
            // lblAdviserDescription
            // 
            this.lblAdviserDescription.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblAdviserDescription.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblAdviserDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(88)))), ((int)(((byte)(103)))), ((int)(((byte)(122)))));
            this.lblAdviserDescription.Location = new System.Drawing.Point(22, 262);
            this.lblAdviserDescription.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblAdviserDescription.Name = "lblAdviserDescription";
            this.lblAdviserDescription.Size = new System.Drawing.Size(360, 55);
            this.lblAdviserDescription.TabIndex = 5;
            this.lblAdviserDescription.Text = "Assign students to faculty advisers in user management.";
            this.lblAdviserDescription.UseMnemonic = false;
            // 
            // btnAssignAdviser
            // 
            this.btnAssignAdviser.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnAssignAdviser.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAssignAdviser.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(215)))), ((int)(((byte)(222)))), ((int)(((byte)(227)))));
            this.btnAssignAdviser.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAssignAdviser.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.btnAssignAdviser.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(37)))), ((int)(((byte)(54)))));
            this.btnAssignAdviser.Location = new System.Drawing.Point(22, 324);
            this.btnAssignAdviser.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnAssignAdviser.Name = "btnAssignAdviser";
            this.btnAssignAdviser.Size = new System.Drawing.Size(198, 50);
            this.btnAssignAdviser.TabIndex = 1;
            this.btnAssignAdviser.Text = "Assign adviser";
            this.btnAssignAdviser.UseMnemonic = false;
            this.btnAssignAdviser.UseVisualStyleBackColor = false;
            // 
            // pnlTopBar
            // 
            this.pnlTopBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlTopBar.Controls.Add(this.lblBreadcrumb);
            this.pnlTopBar.Controls.Add(this.lblSemester);
            this.pnlTopBar.Controls.Add(this.btnSignOut);
            this.pnlTopBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopBar.Location = new System.Drawing.Point(0, 0);
            this.pnlTopBar.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlTopBar.Name = "pnlTopBar";
            this.pnlTopBar.Size = new System.Drawing.Size(1187, 72);
            this.pnlTopBar.TabIndex = 0;
            // 
            // lblBreadcrumb
            // 
            this.lblBreadcrumb.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblBreadcrumb.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(88)))), ((int)(((byte)(103)))), ((int)(((byte)(122)))));
            this.lblBreadcrumb.Location = new System.Drawing.Point(40, 21);
            this.lblBreadcrumb.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblBreadcrumb.Name = "lblBreadcrumb";
            this.lblBreadcrumb.Size = new System.Drawing.Size(438, 30);
            this.lblBreadcrumb.TabIndex = 0;
            this.lblBreadcrumb.Text = "Academic Advising / Dashboard";
            this.lblBreadcrumb.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblBreadcrumb.UseMnemonic = false;
            // 
            // lblSemester
            // 
            this.lblSemester.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.lblSemester.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(237)))), ((int)(((byte)(247)))));
            this.lblSemester.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblSemester.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(84)))), ((int)(((byte)(122)))));
            this.lblSemester.Location = new System.Drawing.Point(580, 20);
            this.lblSemester.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSemester.Name = "lblSemester";
            this.lblSemester.Size = new System.Drawing.Size(200, 32);
            this.lblSemester.TabIndex = 1;
            this.lblSemester.Text = "Semester not loaded";
            this.lblSemester.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblSemester.UseMnemonic = false;
            // 
            // btnSignOut
            // 
            this.btnSignOut.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSignOut.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnSignOut.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSignOut.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(215)))), ((int)(((byte)(222)))), ((int)(((byte)(227)))));
            this.btnSignOut.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSignOut.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.btnSignOut.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(37)))), ((int)(((byte)(54)))));
            this.btnSignOut.Location = new System.Drawing.Point(1033, 11);
            this.btnSignOut.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnSignOut.Name = "btnSignOut";
            this.btnSignOut.Size = new System.Drawing.Size(119, 50);
            this.btnSignOut.TabIndex = 0;
            this.btnSignOut.Text = "Sign out";
            this.btnSignOut.UseMnemonic = false;
            this.btnSignOut.UseVisualStyleBackColor = false;
            // 
            // AdminDashboardForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(120F, 120F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(248)))));
            this.ClientSize = new System.Drawing.Size(1475, 975);
            this.Controls.Add(this.pnlWorkspace);
            this.Controls.Add(this.pnlSidebar);
            this.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.MinimumSize = new System.Drawing.Size(1320, 838);
            this.Name = "AdminDashboardForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "SCAIS - Administrator dashboard";
            this.pnlSidebar.ResumeLayout(false);
            this.pnlWorkspace.ResumeLayout(false);
            this.pnlContent.ResumeLayout(false);
            this.tlpDashboard.ResumeLayout(false);
            this.pnlHeading.ResumeLayout(false);
            this.tlpStatistics.ResumeLayout(false);
            this.pnlPublishedCard.ResumeLayout(false);
            this.pnlDraftCard.ResumeLayout(false);
            this.pnlSpecializationCard.ResumeLayout(false);
            this.tlpSections.ResumeLayout(false);
            this.pnlSemesterSetup.ResumeLayout(false);
            this.pnlAccounts.ResumeLayout(false);
            this.pnlTopBar.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private Panel pnlSidebar;
        private Label lblBrand;
        private Label lblInstitute;
        private Label lblAdminRole;
        private Button btnDashboard;
        private Button btnCatalog;
        private Button btnOfferings;
        private Button btnSpecializations;
        private Button btnUsers;
        private Panel pnlWorkspace;
        private Panel pnlContent;
        private Panel pnlTopBar;
        private Label lblBreadcrumb;
        private Label lblSemester;
        private Button btnSignOut;
        private TableLayoutPanel tlpDashboard;
        private Panel pnlHeading;
        private Label lblTitle;
        private Label lblSubtitle;
        private TableLayoutPanel tlpStatistics;
        private Panel pnlPublishedCard;
        private Label lblPublishedTitle;
        private Label lblPublishedCount;
        private Label lblPublishedHint;
        private Panel pnlDraftCard;
        private Label lblDraftTitle;
        private Label lblDraftCount;
        private Label lblDraftHint;
        private Panel pnlSpecializationCard;
        private Label lblSpecializationTitle;
        private Label lblSpecializationCount;
        private Label lblSpecializationHint;
        private TableLayoutPanel tlpSections;
        private Panel pnlSemesterSetup;
        private Label lblSemesterSetupTitle;
        private Label lblSemesterSetupDescription;
        private Panel pnlSetupDivider;
        private Label lblDraftCourse;
        private Label lblDraftCourseDetails;
        private Label lblDraftStatus;
        private Button btnReviewDraft;
        private Button btnViewOfferings;
        private Panel pnlSetupDivider2;
        private Button btnCourseCatalog;
        private Button btnManageSpecializations;
        private Panel pnlAccounts;
        private Label lblAccountsTitle;
        private Label lblUserAccounts;
        private Label lblUserAccountsDescription;
        private Button btnManageUsers;
        private Panel pnlAccountsDivider;
        private Label lblAdviserAssignments;
        private Label lblAdviserDescription;
        private Button btnAssignAdviser;
    }
}
