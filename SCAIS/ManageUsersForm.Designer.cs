using System.Drawing;
using System.Windows.Forms;

namespace SCAIS
{
    partial class ManageUsersForm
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
            this.lblAdminRole = new System.Windows.Forms.Label();
            this.btnDashboard = new System.Windows.Forms.Button();
            this.btnCatalog = new System.Windows.Forms.Button();
            this.btnOfferings = new System.Windows.Forms.Button();
            this.btnSpecializations = new System.Windows.Forms.Button();
            this.btnUsers = new System.Windows.Forms.Button();
            this.pnlTopBar = new System.Windows.Forms.Panel();
            this.lblBreadcrumb = new System.Windows.Forms.Label();
            this.btnSignOut = new System.Windows.Forms.Button();
            this.pnlContent = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.lblSearch = new System.Windows.Forms.Label();
            this.pnlSearch = new System.Windows.Forms.Panel();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.pnlList = new System.Windows.Forms.Panel();
            this.pnlTable = new System.Windows.Forms.Panel();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblHeadName = new System.Windows.Forms.Label();
            this.lblHeadRole = new System.Windows.Forms.Label();
            this.lblHeadStatus = new System.Windows.Forms.Label();
            this.lblHeadAction = new System.Windows.Forms.Label();
            this.pnlRows = new System.Windows.Forms.Panel();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnAssign = new System.Windows.Forms.Button();
            this.btnPrevious = new System.Windows.Forms.Button();
            this.btnNext = new System.Windows.Forms.Button();
            this.lblPage = new System.Windows.Forms.Label();
            this.pnlEditor = new System.Windows.Forms.Panel();
            this.pnlDetails = new System.Windows.Forms.Panel();
            this.lblDetails = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.pnlName = new System.Windows.Forms.Panel();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.pnlEmail = new System.Windows.Forms.Panel();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblRole = new System.Windows.Forms.Label();
            this.pnlRole = new System.Windows.Forms.Panel();
            this.cmbRole = new System.Windows.Forms.ComboBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.pnlStatus = new System.Windows.Forms.Panel();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.lblId = new System.Windows.Forms.Label();
            this.pnlId = new System.Windows.Forms.Panel();
            this.txtId = new System.Windows.Forms.TextBox();
            this.lblMajor = new System.Windows.Forms.Label();
            this.pnlMajor = new System.Windows.Forms.Panel();
            this.cmbMajor = new System.Windows.Forms.ComboBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.pnlPassword = new System.Windows.Forms.Panel();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.lblConfirm = new System.Windows.Forms.Label();
            this.pnlConfirm = new System.Windows.Forms.Panel();
            this.txtConfirm = new System.Windows.Forms.TextBox();
            this.btnRemove = new System.Windows.Forms.Button();
            this.btnSaveDetails = new System.Windows.Forms.Button();
            this.btnCancelDetails = new System.Windows.Forms.Button();
            this.pnlAssignment = new System.Windows.Forms.Panel();
            this.pnlChoice = new System.Windows.Forms.Panel();
            this.lblChoice = new System.Windows.Forms.Label();
            this.lblStudent = new System.Windows.Forms.Label();
            this.pnlStudent = new System.Windows.Forms.Panel();
            this.cmbStudent = new System.Windows.Forms.ComboBox();
            this.lblAdviser = new System.Windows.Forms.Label();
            this.pnlAdviser = new System.Windows.Forms.Panel();
            this.cmbAdviser = new System.Windows.Forms.ComboBox();
            this.lblCurrent = new System.Windows.Forms.Label();
            this.btnSaveChoice = new System.Windows.Forms.Button();
            this.btnCancelChoice = new System.Windows.Forms.Button();
            this.pnlSidebar.SuspendLayout();
            this.pnlTopBar.SuspendLayout();
            this.pnlContent.SuspendLayout();
            this.pnlSearch.SuspendLayout();
            this.pnlList.SuspendLayout();
            this.pnlTable.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.pnlEditor.SuspendLayout();
            this.pnlDetails.SuspendLayout();
            this.pnlName.SuspendLayout();
            this.pnlEmail.SuspendLayout();
            this.pnlRole.SuspendLayout();
            this.pnlStatus.SuspendLayout();
            this.pnlId.SuspendLayout();
            this.pnlMajor.SuspendLayout();
            this.pnlPassword.SuspendLayout();
            this.pnlConfirm.SuspendLayout();
            this.pnlAssignment.SuspendLayout();
            this.pnlChoice.SuspendLayout();
            this.pnlStudent.SuspendLayout();
            this.pnlAdviser.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(37)))), ((int)(((byte)(57)))));
            this.pnlSidebar.Controls.Add(this.lblBrand);
            this.pnlSidebar.Controls.Add(this.lblInstitute);
            this.pnlSidebar.Controls.Add(this.lblAdminRole);
            this.pnlSidebar.Controls.Add(this.btnDashboard);
            this.pnlSidebar.Controls.Add(this.btnCatalog);
            this.pnlSidebar.Controls.Add(this.btnOfferings);
            this.pnlSidebar.Controls.Add(this.btnSpecializations);
            this.pnlSidebar.Controls.Add(this.btnUsers);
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
            // lblAdminRole
            // 
            this.lblAdminRole.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblAdminRole.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(165)))), ((int)(((byte)(187)))), ((int)(((byte)(208)))));
            this.lblAdminRole.Location = new System.Drawing.Point(18, 84);
            this.lblAdminRole.Name = "lblAdminRole";
            this.lblAdminRole.Size = new System.Drawing.Size(198, 21);
            this.lblAdminRole.TabIndex = 2;
            this.lblAdminRole.Text = "ADMINISTRATOR";
            this.lblAdminRole.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnDashboard
            // 
            this.btnDashboard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(37)))), ((int)(((byte)(57)))));
            this.btnDashboard.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDashboard.FlatAppearance.BorderSize = 0;
            this.btnDashboard.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(82)))), ((int)(((byte)(117)))));
            this.btnDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDashboard.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.btnDashboard.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(205)))), ((int)(((byte)(219)))), ((int)(((byte)(234)))));
            this.btnDashboard.Location = new System.Drawing.Point(20, 114);
            this.btnDashboard.Name = "btnDashboard";
            this.btnDashboard.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnDashboard.Size = new System.Drawing.Size(190, 41);
            this.btnDashboard.TabIndex = 3;
            this.btnDashboard.Text = "Dashboard";
            this.btnDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDashboard.UseVisualStyleBackColor = false;
            // 
            // btnCatalog
            // 
            this.btnCatalog.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(37)))), ((int)(((byte)(57)))));
            this.btnCatalog.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCatalog.FlatAppearance.BorderSize = 0;
            this.btnCatalog.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(82)))), ((int)(((byte)(117)))));
            this.btnCatalog.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCatalog.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.btnCatalog.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(205)))), ((int)(((byte)(219)))), ((int)(((byte)(234)))));
            this.btnCatalog.Location = new System.Drawing.Point(20, 168);
            this.btnCatalog.Name = "btnCatalog";
            this.btnCatalog.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnCatalog.Size = new System.Drawing.Size(190, 41);
            this.btnCatalog.TabIndex = 4;
            this.btnCatalog.Text = "Course Catalog";
            this.btnCatalog.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCatalog.UseVisualStyleBackColor = false;
            // 
            // btnOfferings
            // 
            this.btnOfferings.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(37)))), ((int)(((byte)(57)))));
            this.btnOfferings.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnOfferings.FlatAppearance.BorderSize = 0;
            this.btnOfferings.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(82)))), ((int)(((byte)(117)))));
            this.btnOfferings.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOfferings.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.btnOfferings.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(205)))), ((int)(((byte)(219)))), ((int)(((byte)(234)))));
            this.btnOfferings.Location = new System.Drawing.Point(20, 222);
            this.btnOfferings.Name = "btnOfferings";
            this.btnOfferings.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnOfferings.Size = new System.Drawing.Size(190, 41);
            this.btnOfferings.TabIndex = 5;
            this.btnOfferings.Text = "Semester Offerings";
            this.btnOfferings.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnOfferings.UseVisualStyleBackColor = false;
            // 
            // btnSpecializations
            // 
            this.btnSpecializations.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(37)))), ((int)(((byte)(57)))));
            this.btnSpecializations.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSpecializations.FlatAppearance.BorderSize = 0;
            this.btnSpecializations.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(82)))), ((int)(((byte)(117)))));
            this.btnSpecializations.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSpecializations.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.btnSpecializations.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(205)))), ((int)(((byte)(219)))), ((int)(((byte)(234)))));
            this.btnSpecializations.Location = new System.Drawing.Point(20, 276);
            this.btnSpecializations.Name = "btnSpecializations";
            this.btnSpecializations.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnSpecializations.Size = new System.Drawing.Size(190, 41);
            this.btnSpecializations.TabIndex = 6;
            this.btnSpecializations.Text = "Specializations";
            this.btnSpecializations.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSpecializations.UseVisualStyleBackColor = false;
            // 
            // btnUsers
            // 
            this.btnUsers.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(62)))), ((int)(((byte)(85)))));
            this.btnUsers.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUsers.FlatAppearance.BorderSize = 0;
            this.btnUsers.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(82)))), ((int)(((byte)(117)))));
            this.btnUsers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUsers.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.btnUsers.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnUsers.Location = new System.Drawing.Point(20, 330);
            this.btnUsers.Name = "btnUsers";
            this.btnUsers.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnUsers.Size = new System.Drawing.Size(190, 41);
            this.btnUsers.TabIndex = 7;
            this.btnUsers.Text = "Users & Assignments";
            this.btnUsers.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnUsers.UseVisualStyleBackColor = false;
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
            this.lblBreadcrumb.Size = new System.Drawing.Size(550, 26);
            this.lblBreadcrumb.TabIndex = 0;
            this.lblBreadcrumb.Text = "Admistrator  /  Users & assignments";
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
            this.btnSignOut.Location = new System.Drawing.Point(824, 8);
            this.btnSignOut.Name = "btnSignOut";
            this.btnSignOut.Size = new System.Drawing.Size(98, 42);
            this.btnSignOut.TabIndex = 1;
            this.btnSignOut.Text = "Sign out";
            this.btnSignOut.UseVisualStyleBackColor = false;
            // 
            // pnlContent
            // 
            this.pnlContent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(248)))));
            this.pnlContent.Controls.Add(this.lblTitle);
            this.pnlContent.Controls.Add(this.lblSubtitle);
            this.pnlContent.Controls.Add(this.lblSearch);
            this.pnlContent.Controls.Add(this.pnlSearch);
            this.pnlContent.Controls.Add(this.pnlList);
            this.pnlContent.Controls.Add(this.pnlEditor);
            this.pnlContent.Controls.Add(this.pnlAssignment);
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
            this.lblTitle.Size = new System.Drawing.Size(508, 47);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Manage Users";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(82)))), ((int)(((byte)(105)))), ((int)(((byte)(136)))));
            this.lblSubtitle.Location = new System.Drawing.Point(0, 49);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(855, 24);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "Create and update student and adviser accounts and manage adviser assignments.";
            this.lblSubtitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblSearch
            // 
            this.lblSearch.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblSearch.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(82)))), ((int)(((byte)(105)))), ((int)(((byte)(136)))));
            this.lblSearch.Location = new System.Drawing.Point(518, 5);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(67, 40);
            this.lblSearch.TabIndex = 2;
            this.lblSearch.Text = "Search";
            this.lblSearch.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlSearch
            // 
            this.pnlSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlSearch.Controls.Add(this.txtSearch);
            this.pnlSearch.Location = new System.Drawing.Point(581, 5);
            this.pnlSearch.Name = "pnlSearch";
            this.pnlSearch.Size = new System.Drawing.Size(278, 40);
            this.pnlSearch.TabIndex = 3;
            // 
            // txtSearch
            // 
            this.txtSearch.AccessibleName = "Search name, email or ID";
            this.txtSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.txtSearch.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtSearch.Location = new System.Drawing.Point(10, 11);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(258, 18);
            this.txtSearch.TabIndex = 0;
            // 
            // pnlList
            // 
            this.pnlList.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(248)))));
            this.pnlList.Controls.Add(this.pnlTable);
            this.pnlList.Controls.Add(this.btnAdd);
            this.pnlList.Controls.Add(this.btnAssign);
            this.pnlList.Controls.Add(this.btnPrevious);
            this.pnlList.Controls.Add(this.btnNext);
            this.pnlList.Controls.Add(this.lblPage);
            this.pnlList.Location = new System.Drawing.Point(0, 95);
            this.pnlList.Name = "pnlList";
            this.pnlList.Size = new System.Drawing.Size(860, 534);
            this.pnlList.TabIndex = 4;
            // 
            // pnlTable
            // 
            this.pnlTable.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlTable.Controls.Add(this.pnlHeader);
            this.pnlTable.Controls.Add(this.pnlRows);
            this.pnlTable.Location = new System.Drawing.Point(0, 0);
            this.pnlTable.Name = "pnlTable";
            this.pnlTable.Size = new System.Drawing.Size(860, 197);
            this.pnlTable.TabIndex = 0;
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(241)))), ((int)(((byte)(246)))));
            this.pnlHeader.Controls.Add(this.lblHeadName);
            this.pnlHeader.Controls.Add(this.lblHeadRole);
            this.pnlHeader.Controls.Add(this.lblHeadStatus);
            this.pnlHeader.Controls.Add(this.lblHeadAction);
            this.pnlHeader.Location = new System.Drawing.Point(1, 1);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(858, 40);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblHeadName
            // 
            this.lblHeadName.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblHeadName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(82)))), ((int)(((byte)(105)))), ((int)(((byte)(136)))));
            this.lblHeadName.Location = new System.Drawing.Point(13, 0);
            this.lblHeadName.Name = "lblHeadName";
            this.lblHeadName.Size = new System.Drawing.Size(280, 40);
            this.lblHeadName.TabIndex = 0;
            this.lblHeadName.Text = "NAME";
            this.lblHeadName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblHeadRole
            // 
            this.lblHeadRole.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblHeadRole.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(82)))), ((int)(((byte)(105)))), ((int)(((byte)(136)))));
            this.lblHeadRole.Location = new System.Drawing.Point(303, 0);
            this.lblHeadRole.Name = "lblHeadRole";
            this.lblHeadRole.Size = new System.Drawing.Size(158, 40);
            this.lblHeadRole.TabIndex = 1;
            this.lblHeadRole.Text = "ROLE";
            this.lblHeadRole.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblHeadStatus
            // 
            this.lblHeadStatus.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblHeadStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(82)))), ((int)(((byte)(105)))), ((int)(((byte)(136)))));
            this.lblHeadStatus.Location = new System.Drawing.Point(470, 0);
            this.lblHeadStatus.Name = "lblHeadStatus";
            this.lblHeadStatus.Size = new System.Drawing.Size(155, 40);
            this.lblHeadStatus.TabIndex = 2;
            this.lblHeadStatus.Text = "STATUS";
            this.lblHeadStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblHeadAction
            // 
            this.lblHeadAction.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblHeadAction.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(82)))), ((int)(((byte)(105)))), ((int)(((byte)(136)))));
            this.lblHeadAction.Location = new System.Drawing.Point(636, 0);
            this.lblHeadAction.Name = "lblHeadAction";
            this.lblHeadAction.Size = new System.Drawing.Size(185, 40);
            this.lblHeadAction.TabIndex = 3;
            this.lblHeadAction.Text = "ACTION";
            this.lblHeadAction.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlRows
            // 
            this.pnlRows.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlRows.Location = new System.Drawing.Point(1, 41);
            this.pnlRows.Name = "pnlRows";
            this.pnlRows.Size = new System.Drawing.Size(858, 155);
            this.pnlRows.TabIndex = 1;
            // 
            // btnAdd
            // 
            this.btnAdd.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(6)))), ((int)(((byte)(104)))), ((int)(((byte)(95)))));
            this.btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAdd.FlatAppearance.BorderSize = 0;
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.btnAdd.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnAdd.Location = new System.Drawing.Point(0, 211);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(155, 42);
            this.btnAdd.TabIndex = 1;
            this.btnAdd.Text = "Add account";
            this.btnAdd.UseVisualStyleBackColor = false;
            // 
            // btnAssign
            // 
            this.btnAssign.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnAssign.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAssign.FlatAppearance.BorderSize = 0;
            this.btnAssign.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAssign.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.btnAssign.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(39)))), ((int)(((byte)(62)))));
            this.btnAssign.Location = new System.Drawing.Point(165, 211);
            this.btnAssign.Name = "btnAssign";
            this.btnAssign.Size = new System.Drawing.Size(164, 42);
            this.btnAssign.TabIndex = 2;
            this.btnAssign.Text = "Assign advisers";
            this.btnAssign.UseVisualStyleBackColor = false;
            // 
            // btnPrevious
            // 
            this.btnPrevious.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnPrevious.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPrevious.FlatAppearance.BorderSize = 0;
            this.btnPrevious.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrevious.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.btnPrevious.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(39)))), ((int)(((byte)(62)))));
            this.btnPrevious.Location = new System.Drawing.Point(551, 211);
            this.btnPrevious.Name = "btnPrevious";
            this.btnPrevious.Size = new System.Drawing.Size(93, 42);
            this.btnPrevious.TabIndex = 3;
            this.btnPrevious.Text = "Previous";
            this.btnPrevious.UseVisualStyleBackColor = false;
            // 
            // btnNext
            // 
            this.btnNext.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnNext.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNext.FlatAppearance.BorderSize = 0;
            this.btnNext.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNext.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.btnNext.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(39)))), ((int)(((byte)(62)))));
            this.btnNext.Location = new System.Drawing.Point(776, 211);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new System.Drawing.Size(84, 42);
            this.btnNext.TabIndex = 4;
            this.btnNext.Text = "Next";
            this.btnNext.UseVisualStyleBackColor = false;
            // 
            // lblPage
            // 
            this.lblPage.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblPage.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(82)))), ((int)(((byte)(105)))), ((int)(((byte)(136)))));
            this.lblPage.Location = new System.Drawing.Point(644, 211);
            this.lblPage.Name = "lblPage";
            this.lblPage.Size = new System.Drawing.Size(132, 42);
            this.lblPage.TabIndex = 5;
            this.lblPage.Text = "1 / 1";
            this.lblPage.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlEditor
            // 
            this.pnlEditor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(248)))));
            this.pnlEditor.Controls.Add(this.pnlDetails);
            this.pnlEditor.Controls.Add(this.btnRemove);
            this.pnlEditor.Controls.Add(this.btnSaveDetails);
            this.pnlEditor.Controls.Add(this.btnCancelDetails);
            this.pnlEditor.Location = new System.Drawing.Point(0, 95);
            this.pnlEditor.Name = "pnlEditor";
            this.pnlEditor.Size = new System.Drawing.Size(860, 534);
            this.pnlEditor.TabIndex = 5;
            this.pnlEditor.Visible = false;
            // 
            // pnlDetails
            // 
            this.pnlDetails.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlDetails.Controls.Add(this.lblDetails);
            this.pnlDetails.Controls.Add(this.lblName);
            this.pnlDetails.Controls.Add(this.pnlName);
            this.pnlDetails.Controls.Add(this.lblEmail);
            this.pnlDetails.Controls.Add(this.pnlEmail);
            this.pnlDetails.Controls.Add(this.lblRole);
            this.pnlDetails.Controls.Add(this.pnlRole);
            this.pnlDetails.Controls.Add(this.lblStatus);
            this.pnlDetails.Controls.Add(this.pnlStatus);
            this.pnlDetails.Controls.Add(this.lblId);
            this.pnlDetails.Controls.Add(this.pnlId);
            this.pnlDetails.Controls.Add(this.lblMajor);
            this.pnlDetails.Controls.Add(this.pnlMajor);
            this.pnlDetails.Controls.Add(this.lblPassword);
            this.pnlDetails.Controls.Add(this.pnlPassword);
            this.pnlDetails.Controls.Add(this.lblConfirm);
            this.pnlDetails.Controls.Add(this.pnlConfirm);
            this.pnlDetails.Location = new System.Drawing.Point(0, 0);
            this.pnlDetails.Name = "pnlDetails";
            this.pnlDetails.Size = new System.Drawing.Size(860, 364);
            this.pnlDetails.TabIndex = 0;
            // 
            // lblDetails
            // 
            this.lblDetails.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblDetails.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(39)))), ((int)(((byte)(62)))));
            this.lblDetails.Location = new System.Drawing.Point(15, 13);
            this.lblDetails.Name = "lblDetails";
            this.lblDetails.Size = new System.Drawing.Size(820, 28);
            this.lblDetails.TabIndex = 0;
            this.lblDetails.Text = "Account details";
            this.lblDetails.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblName
            // 
            this.lblName.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(39)))), ((int)(((byte)(62)))));
            this.lblName.Location = new System.Drawing.Point(15, 44);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(408, 22);
            this.lblName.TabIndex = 1;
            this.lblName.Text = "Display name";
            this.lblName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlName
            // 
            this.pnlName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(248)))));
            this.pnlName.Controls.Add(this.txtName);
            this.pnlName.Location = new System.Drawing.Point(17, 68);
            this.pnlName.Name = "pnlName";
            this.pnlName.Size = new System.Drawing.Size(408, 40);
            this.pnlName.TabIndex = 2;
            // 
            // txtName
            // 
            this.txtName.AccessibleName = "Display name";
            this.txtName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(248)))));
            this.txtName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtName.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtName.Location = new System.Drawing.Point(10, 11);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(388, 18);
            this.txtName.TabIndex = 0;
            // 
            // lblEmail
            // 
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblEmail.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(39)))), ((int)(((byte)(62)))));
            this.lblEmail.Location = new System.Drawing.Point(435, 44);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(408, 22);
            this.lblEmail.TabIndex = 3;
            this.lblEmail.Text = "BIT email";
            this.lblEmail.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlEmail
            // 
            this.pnlEmail.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(248)))));
            this.pnlEmail.Controls.Add(this.txtEmail);
            this.pnlEmail.Location = new System.Drawing.Point(437, 68);
            this.pnlEmail.Name = "pnlEmail";
            this.pnlEmail.Size = new System.Drawing.Size(408, 40);
            this.pnlEmail.TabIndex = 4;
            // 
            // txtEmail
            // 
            this.txtEmail.AccessibleName = "BIT email";
            this.txtEmail.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(248)))));
            this.txtEmail.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtEmail.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtEmail.Location = new System.Drawing.Point(10, 11);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(388, 18);
            this.txtEmail.TabIndex = 0;
            // 
            // lblRole
            // 
            this.lblRole.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblRole.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(39)))), ((int)(((byte)(62)))));
            this.lblRole.Location = new System.Drawing.Point(15, 120);
            this.lblRole.Name = "lblRole";
            this.lblRole.Size = new System.Drawing.Size(408, 22);
            this.lblRole.TabIndex = 5;
            this.lblRole.Text = "Role";
            this.lblRole.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlRole
            // 
            this.pnlRole.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(248)))));
            this.pnlRole.Controls.Add(this.cmbRole);
            this.pnlRole.Location = new System.Drawing.Point(17, 144);
            this.pnlRole.Name = "pnlRole";
            this.pnlRole.Size = new System.Drawing.Size(408, 40);
            this.pnlRole.TabIndex = 6;
            // 
            // cmbRole
            // 
            this.cmbRole.AccessibleName = "Role";
            this.cmbRole.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(248)))));
            this.cmbRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRole.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbRole.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.cmbRole.Location = new System.Drawing.Point(10, 9);
            this.cmbRole.Name = "cmbRole";
            this.cmbRole.Size = new System.Drawing.Size(388, 25);
            this.cmbRole.TabIndex = 0;
            // 
            // lblStatus
            // 
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(39)))), ((int)(((byte)(62)))));
            this.lblStatus.Location = new System.Drawing.Point(435, 120);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(408, 22);
            this.lblStatus.TabIndex = 7;
            this.lblStatus.Text = "Account status";
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlStatus
            // 
            this.pnlStatus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(248)))));
            this.pnlStatus.Controls.Add(this.cmbStatus);
            this.pnlStatus.Location = new System.Drawing.Point(437, 144);
            this.pnlStatus.Name = "pnlStatus";
            this.pnlStatus.Size = new System.Drawing.Size(408, 40);
            this.pnlStatus.TabIndex = 8;
            // 
            // cmbStatus
            // 
            this.cmbStatus.AccessibleName = "Account status";
            this.cmbStatus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(248)))));
            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbStatus.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.cmbStatus.Location = new System.Drawing.Point(10, 9);
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.Size = new System.Drawing.Size(388, 25);
            this.cmbStatus.TabIndex = 0;
            // 
            // lblId
            // 
            this.lblId.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblId.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(39)))), ((int)(((byte)(62)))));
            this.lblId.Location = new System.Drawing.Point(15, 196);
            this.lblId.Name = "lblId";
            this.lblId.Size = new System.Drawing.Size(408, 22);
            this.lblId.TabIndex = 9;
            this.lblId.Text = "Student ID";
            this.lblId.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlId
            // 
            this.pnlId.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(248)))));
            this.pnlId.Controls.Add(this.txtId);
            this.pnlId.Location = new System.Drawing.Point(17, 220);
            this.pnlId.Name = "pnlId";
            this.pnlId.Size = new System.Drawing.Size(408, 40);
            this.pnlId.TabIndex = 10;
            // 
            // txtId
            // 
            this.txtId.AccessibleName = "Student ID";
            this.txtId.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(248)))));
            this.txtId.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtId.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtId.Location = new System.Drawing.Point(10, 11);
            this.txtId.Name = "txtId";
            this.txtId.Size = new System.Drawing.Size(388, 18);
            this.txtId.TabIndex = 0;
            // 
            // lblMajor
            // 
            this.lblMajor.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblMajor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(39)))), ((int)(((byte)(62)))));
            this.lblMajor.Location = new System.Drawing.Point(435, 196);
            this.lblMajor.Name = "lblMajor";
            this.lblMajor.Size = new System.Drawing.Size(408, 22);
            this.lblMajor.TabIndex = 11;
            this.lblMajor.Text = "Specialization";
            this.lblMajor.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlMajor
            // 
            this.pnlMajor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(248)))));
            this.pnlMajor.Controls.Add(this.cmbMajor);
            this.pnlMajor.Location = new System.Drawing.Point(437, 220);
            this.pnlMajor.Name = "pnlMajor";
            this.pnlMajor.Size = new System.Drawing.Size(408, 40);
            this.pnlMajor.TabIndex = 12;
            // 
            // cmbMajor
            // 
            this.cmbMajor.AccessibleName = "Specialization";
            this.cmbMajor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(248)))));
            this.cmbMajor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMajor.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbMajor.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.cmbMajor.Location = new System.Drawing.Point(10, 9);
            this.cmbMajor.Name = "cmbMajor";
            this.cmbMajor.Size = new System.Drawing.Size(388, 25);
            this.cmbMajor.TabIndex = 0;
            // 
            // lblPassword
            // 
            this.lblPassword.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(39)))), ((int)(((byte)(62)))));
            this.lblPassword.Location = new System.Drawing.Point(15, 272);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(408, 22);
            this.lblPassword.TabIndex = 13;
            this.lblPassword.Text = "Password";
            this.lblPassword.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlPassword
            // 
            this.pnlPassword.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(248)))));
            this.pnlPassword.Controls.Add(this.txtPassword);
            this.pnlPassword.Location = new System.Drawing.Point(17, 296);
            this.pnlPassword.Name = "pnlPassword";
            this.pnlPassword.Size = new System.Drawing.Size(408, 40);
            this.pnlPassword.TabIndex = 14;
            // 
            // txtPassword
            // 
            this.txtPassword.AccessibleName = "Password";
            this.txtPassword.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(248)))));
            this.txtPassword.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtPassword.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtPassword.Location = new System.Drawing.Point(10, 11);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(388, 18);
            this.txtPassword.TabIndex = 0;
            // 
            // lblConfirm
            // 
            this.lblConfirm.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblConfirm.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(39)))), ((int)(((byte)(62)))));
            this.lblConfirm.Location = new System.Drawing.Point(435, 272);
            this.lblConfirm.Name = "lblConfirm";
            this.lblConfirm.Size = new System.Drawing.Size(408, 22);
            this.lblConfirm.TabIndex = 15;
            this.lblConfirm.Text = "Confirm password";
            this.lblConfirm.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlConfirm
            // 
            this.pnlConfirm.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(248)))));
            this.pnlConfirm.Controls.Add(this.txtConfirm);
            this.pnlConfirm.Location = new System.Drawing.Point(437, 296);
            this.pnlConfirm.Name = "pnlConfirm";
            this.pnlConfirm.Size = new System.Drawing.Size(408, 40);
            this.pnlConfirm.TabIndex = 16;
            // 
            // txtConfirm
            // 
            this.txtConfirm.AccessibleName = "Confirm password";
            this.txtConfirm.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(248)))));
            this.txtConfirm.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtConfirm.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtConfirm.Location = new System.Drawing.Point(10, 11);
            this.txtConfirm.Name = "txtConfirm";
            this.txtConfirm.Size = new System.Drawing.Size(388, 18);
            this.txtConfirm.TabIndex = 0;
            // 
            // btnRemove
            // 
            this.btnRemove.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnRemove.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRemove.FlatAppearance.BorderSize = 0;
            this.btnRemove.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRemove.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.btnRemove.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(171)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.btnRemove.Location = new System.Drawing.Point(693, 379);
            this.btnRemove.Name = "btnRemove";
            this.btnRemove.Size = new System.Drawing.Size(167, 42);
            this.btnRemove.TabIndex = 1;
            this.btnRemove.Text = "Remove account";
            this.btnRemove.UseVisualStyleBackColor = false;
            // 
            // btnSaveDetails
            // 
            this.btnSaveDetails.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(6)))), ((int)(((byte)(104)))), ((int)(((byte)(95)))));
            this.btnSaveDetails.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSaveDetails.FlatAppearance.BorderSize = 0;
            this.btnSaveDetails.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveDetails.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.btnSaveDetails.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnSaveDetails.Location = new System.Drawing.Point(0, 379);
            this.btnSaveDetails.Name = "btnSaveDetails";
            this.btnSaveDetails.Size = new System.Drawing.Size(166, 42);
            this.btnSaveDetails.TabIndex = 2;
            this.btnSaveDetails.Text = "Save account";
            this.btnSaveDetails.UseVisualStyleBackColor = false;
            // 
            // btnCancelDetails
            // 
            this.btnCancelDetails.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnCancelDetails.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancelDetails.FlatAppearance.BorderSize = 0;
            this.btnCancelDetails.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancelDetails.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.btnCancelDetails.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(39)))), ((int)(((byte)(62)))));
            this.btnCancelDetails.Location = new System.Drawing.Point(176, 379);
            this.btnCancelDetails.Name = "btnCancelDetails";
            this.btnCancelDetails.Size = new System.Drawing.Size(110, 42);
            this.btnCancelDetails.TabIndex = 3;
            this.btnCancelDetails.Text = "Cancel";
            this.btnCancelDetails.UseVisualStyleBackColor = false;
            // 
            // pnlAssignment
            // 
            this.pnlAssignment.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(248)))));
            this.pnlAssignment.Controls.Add(this.pnlChoice);
            this.pnlAssignment.Controls.Add(this.btnSaveChoice);
            this.pnlAssignment.Controls.Add(this.btnCancelChoice);
            this.pnlAssignment.Location = new System.Drawing.Point(0, 95);
            this.pnlAssignment.Name = "pnlAssignment";
            this.pnlAssignment.Size = new System.Drawing.Size(860, 534);
            this.pnlAssignment.TabIndex = 6;
            this.pnlAssignment.Visible = false;
            // 
            // pnlChoice
            // 
            this.pnlChoice.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlChoice.Controls.Add(this.lblChoice);
            this.pnlChoice.Controls.Add(this.lblStudent);
            this.pnlChoice.Controls.Add(this.pnlStudent);
            this.pnlChoice.Controls.Add(this.lblAdviser);
            this.pnlChoice.Controls.Add(this.pnlAdviser);
            this.pnlChoice.Controls.Add(this.lblCurrent);
            this.pnlChoice.Location = new System.Drawing.Point(0, 0);
            this.pnlChoice.Name = "pnlChoice";
            this.pnlChoice.Size = new System.Drawing.Size(860, 157);
            this.pnlChoice.TabIndex = 0;
            // 
            // lblChoice
            // 
            this.lblChoice.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblChoice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(39)))), ((int)(((byte)(62)))));
            this.lblChoice.Location = new System.Drawing.Point(15, 13);
            this.lblChoice.Name = "lblChoice";
            this.lblChoice.Size = new System.Drawing.Size(820, 28);
            this.lblChoice.TabIndex = 0;
            this.lblChoice.Text = "Adviser assignment";
            this.lblChoice.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblStudent
            // 
            this.lblStudent.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblStudent.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(39)))), ((int)(((byte)(62)))));
            this.lblStudent.Location = new System.Drawing.Point(15, 44);
            this.lblStudent.Name = "lblStudent";
            this.lblStudent.Size = new System.Drawing.Size(408, 22);
            this.lblStudent.TabIndex = 1;
            this.lblStudent.Text = "Student";
            this.lblStudent.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlStudent
            // 
            this.pnlStudent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(248)))));
            this.pnlStudent.Controls.Add(this.cmbStudent);
            this.pnlStudent.Location = new System.Drawing.Point(17, 68);
            this.pnlStudent.Name = "pnlStudent";
            this.pnlStudent.Size = new System.Drawing.Size(408, 40);
            this.pnlStudent.TabIndex = 2;
            // 
            // cmbStudent
            // 
            this.cmbStudent.AccessibleName = "Student";
            this.cmbStudent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(248)))));
            this.cmbStudent.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStudent.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbStudent.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.cmbStudent.Location = new System.Drawing.Point(10, 9);
            this.cmbStudent.Name = "cmbStudent";
            this.cmbStudent.Size = new System.Drawing.Size(388, 25);
            this.cmbStudent.TabIndex = 0;
            // 
            // lblAdviser
            // 
            this.lblAdviser.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblAdviser.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(39)))), ((int)(((byte)(62)))));
            this.lblAdviser.Location = new System.Drawing.Point(435, 44);
            this.lblAdviser.Name = "lblAdviser";
            this.lblAdviser.Size = new System.Drawing.Size(408, 22);
            this.lblAdviser.TabIndex = 3;
            this.lblAdviser.Text = "Adviser";
            this.lblAdviser.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlAdviser
            // 
            this.pnlAdviser.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(248)))));
            this.pnlAdviser.Controls.Add(this.cmbAdviser);
            this.pnlAdviser.Location = new System.Drawing.Point(437, 68);
            this.pnlAdviser.Name = "pnlAdviser";
            this.pnlAdviser.Size = new System.Drawing.Size(408, 40);
            this.pnlAdviser.TabIndex = 4;
            // 
            // cmbAdviser
            // 
            this.cmbAdviser.AccessibleName = "Adviser";
            this.cmbAdviser.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(248)))));
            this.cmbAdviser.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAdviser.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbAdviser.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.cmbAdviser.Location = new System.Drawing.Point(10, 9);
            this.cmbAdviser.Name = "cmbAdviser";
            this.cmbAdviser.Size = new System.Drawing.Size(388, 25);
            this.cmbAdviser.TabIndex = 0;
            // 
            // lblCurrent
            // 
            this.lblCurrent.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblCurrent.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(82)))), ((int)(((byte)(105)))), ((int)(((byte)(136)))));
            this.lblCurrent.Location = new System.Drawing.Point(15, 116);
            this.lblCurrent.Name = "lblCurrent";
            this.lblCurrent.Size = new System.Drawing.Size(820, 28);
            this.lblCurrent.TabIndex = 5;
            this.lblCurrent.Text = "Current adviser";
            this.lblCurrent.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnSaveChoice
            // 
            this.btnSaveChoice.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(6)))), ((int)(((byte)(104)))), ((int)(((byte)(95)))));
            this.btnSaveChoice.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSaveChoice.FlatAppearance.BorderSize = 0;
            this.btnSaveChoice.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveChoice.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.btnSaveChoice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnSaveChoice.Location = new System.Drawing.Point(0, 172);
            this.btnSaveChoice.Name = "btnSaveChoice";
            this.btnSaveChoice.Size = new System.Drawing.Size(166, 42);
            this.btnSaveChoice.TabIndex = 1;
            this.btnSaveChoice.Text = "Save assignment";
            this.btnSaveChoice.UseVisualStyleBackColor = false;
            // 
            // btnCancelChoice
            // 
            this.btnCancelChoice.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnCancelChoice.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancelChoice.FlatAppearance.BorderSize = 0;
            this.btnCancelChoice.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancelChoice.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.btnCancelChoice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(39)))), ((int)(((byte)(62)))));
            this.btnCancelChoice.Location = new System.Drawing.Point(176, 172);
            this.btnCancelChoice.Name = "btnCancelChoice";
            this.btnCancelChoice.Size = new System.Drawing.Size(110, 42);
            this.btnCancelChoice.TabIndex = 2;
            this.btnCancelChoice.Text = "Cancel";
            this.btnCancelChoice.UseVisualStyleBackColor = false;
            // 
            // ManageUsersForm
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
            this.Name = "ManageUsersForm";
            this.Text = "SCAIS | Manage Users";
            this.pnlSidebar.ResumeLayout(false);
            this.pnlTopBar.ResumeLayout(false);
            this.pnlContent.ResumeLayout(false);
            this.pnlSearch.ResumeLayout(false);
            this.pnlSearch.PerformLayout();
            this.pnlList.ResumeLayout(false);
            this.pnlTable.ResumeLayout(false);
            this.pnlHeader.ResumeLayout(false);
            this.pnlEditor.ResumeLayout(false);
            this.pnlDetails.ResumeLayout(false);
            this.pnlName.ResumeLayout(false);
            this.pnlName.PerformLayout();
            this.pnlEmail.ResumeLayout(false);
            this.pnlEmail.PerformLayout();
            this.pnlRole.ResumeLayout(false);
            this.pnlStatus.ResumeLayout(false);
            this.pnlId.ResumeLayout(false);
            this.pnlId.PerformLayout();
            this.pnlMajor.ResumeLayout(false);
            this.pnlPassword.ResumeLayout(false);
            this.pnlPassword.PerformLayout();
            this.pnlConfirm.ResumeLayout(false);
            this.pnlConfirm.PerformLayout();
            this.pnlAssignment.ResumeLayout(false);
            this.pnlChoice.ResumeLayout(false);
            this.pnlStudent.ResumeLayout(false);
            this.pnlAdviser.ResumeLayout(false);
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
        private Panel pnlTopBar;
        private Label lblBreadcrumb;
        private Button btnSignOut;
        private Panel pnlContent;
        private Label lblTitle;
        private Label lblSubtitle;
        private Label lblSearch;
        private Panel pnlSearch;
        private TextBox txtSearch;
        private Panel pnlList;
        private Panel pnlEditor;
        private Panel pnlAssignment;
        private Panel pnlTable;
        private Panel pnlHeader;
        private Label lblHeadName;
        private Label lblHeadRole;
        private Label lblHeadStatus;
        private Label lblHeadAction;
        private Panel pnlRows;
        private Button btnAdd;
        private Button btnAssign;
        private Button btnPrevious;
        private Button btnNext;
        private Label lblPage;
        private Panel pnlDetails;
        private Label lblDetails;
        private Label lblName;
        private Panel pnlName;
        private TextBox txtName;
        private Label lblEmail;
        private Panel pnlEmail;
        private TextBox txtEmail;
        private Label lblRole;
        private Panel pnlRole;
        private ComboBox cmbRole;
        private Label lblStatus;
        private Panel pnlStatus;
        private ComboBox cmbStatus;
        private Label lblId;
        private Panel pnlId;
        private TextBox txtId;
        private Label lblMajor;
        private Panel pnlMajor;
        private ComboBox cmbMajor;
        private Label lblPassword;
        private Panel pnlPassword;
        private TextBox txtPassword;
        private Label lblConfirm;
        private Panel pnlConfirm;
        private TextBox txtConfirm;
        private Button btnRemove;
        private Button btnSaveDetails;
        private Button btnCancelDetails;
        private Panel pnlChoice;
        private Label lblChoice;
        private Label lblStudent;
        private Panel pnlStudent;
        private ComboBox cmbStudent;
        private Label lblAdviser;
        private Panel pnlAdviser;
        private ComboBox cmbAdviser;
        private Label lblCurrent;
        private Button btnSaveChoice;
        private Button btnCancelChoice;
    }
}
