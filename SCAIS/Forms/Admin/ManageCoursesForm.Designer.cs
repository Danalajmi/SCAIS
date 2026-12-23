using System;
using System.Drawing;
using System.Windows.Forms;

namespace SCAIS
{
    partial class ManageCoursesForm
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
            this.components = new System.ComponentModel.Container();
            this.pageCatalog = new Panel();
            this.pageCatalogTitle = new Label();
            this.pageCatalogSubtitle = new Label();
            this.gridCatalog = new DataGridView();
            this.gridCatalogCourseID = new DataGridViewTextBoxColumn();
            this.gridCatalogCourse = new DataGridViewTextBoxColumn();
            this.gridCatalogSpecialization = new DataGridViewTextBoxColumn();
            this.gridCatalogPrerequisites = new DataGridViewTextBoxColumn();
            this.gridCatalogCorequisites = new DataGridViewTextBoxColumn();
            this.gridCatalogOffering = new DataGridViewTextBoxColumn();
            this.cardCourseSelection = new Panel();
            this.lblSelectedTitle = new Label();
            this.tableSelectedRules = new TableLayoutPanel();
            this.lblSelectedRules = new Label();
            this.lblSelectedCorequisites = new Label();
            this.lblSelectedOffering = new Label();
            this.btnEditCourse = new Button();
            this.btnDeleteCourse = new Button();
            this.btnNewCourse = new Button();
            this.btnCatalogOfferings = new Button();
            this.lblCatalogStatus = new Label();
            this.pageCourseEditor = new Panel();
            this.pageCourseEditorTitle = new Label();
            this.pageCourseEditorSubtitle = new Label();
            this.cardCourseEditor = new Panel();
            this.lblCourseDetails = new Label();
            this.tableCourseFields = new TableLayoutPanel();
            this.txtCourseCodeField = new Panel();
            this.txtCourseCodeLabel = new Label();
            this.txtCourseCode = new TextBox();
            this.txtCourseTitleField = new Panel();
            this.txtCourseTitleLabel = new Label();
            this.txtCourseTitle = new TextBox();
            this.numCreditsField = new Panel();
            this.numCreditsLabel = new Label();
            this.numCredits = new NumericUpDown();
            this.listCourseSpecializationsField = new Panel();
            this.listCourseSpecializationsLabel = new Label();
            this.listCourseSpecializations = new CheckedListBox();
            this.listPrerequisitesField = new Panel();
            this.listPrerequisitesLabel = new Label();
            this.listPrerequisites = new CheckedListBox();
            this.listCorequisitesField = new Panel();
            this.listCorequisitesLabel = new Label();
            this.listCorequisites = new CheckedListBox();
            this.cmbCourseCategoryField = new Panel();
            this.cmbCourseCategoryLabel = new Label();
            this.cmbCourseCategory = new ComboBox();
            this.txtCourseDescriptionField = new Panel();
            this.txtCourseDescriptionLabel = new Label();
            this.txtCourseDescription = new TextBox();
            this.btnSaveCourse = new Button();
            this.btnCancelCourse = new Button();
            this.pageCourseSaved = new Panel();
            this.pageCourseSavedTitle = new Label();
            this.pageCourseSavedSubtitle = new Label();
            this.pageCourseSavedBanner = new Panel();
            this.pageCourseSavedBannerTitle = new Label();
            this.pageCourseSavedDetail = new Label();
            this.btnBackCatalog = new Button();
            this.btnSavedOfferings = new Button();
            this.pageOfferings = new Panel();
            this.pageOfferingsTitle = new Label();
            this.pageOfferingsSubtitle = new Label();
            this.gridOfferings = new DataGridView();
            this.gridOfferingsCourseOfferingID = new DataGridViewTextBoxColumn();
            this.gridOfferingsCourse = new DataGridViewTextBoxColumn();
            this.gridOfferingsAcademicYear = new DataGridViewTextBoxColumn();
            this.gridOfferingsSemester = new DataGridViewTextBoxColumn();
            this.gridOfferingsAvailability = new DataGridViewTextBoxColumn();
            this.btnNewOffering = new Button();
            this.btnEditOffering = new Button();
            this.btnDeleteOffering = new Button();
            this.lblOfferingStatus = new Label();
            this.pageOfferingEditor = new Panel();
            this.pageOfferingEditorTitle = new Label();
            this.pageOfferingEditorSubtitle = new Label();
            this.cardOfferingEditor = new Panel();
            this.lblOfferingDetails = new Label();
            this.tableOfferingFields = new TableLayoutPanel();
            this.cmbOfferingCourseField = new Panel();
            this.cmbOfferingCourseLabel = new Label();
            this.cmbOfferingCourse = new ComboBox();
            this.cmbAcademicYearField = new Panel();
            this.cmbAcademicYearLabel = new Label();
            this.cmbAcademicYear = new ComboBox();
            this.cmbOfferingSemesterField = new Panel();
            this.cmbOfferingSemesterLabel = new Label();
            this.cmbOfferingSemester = new ComboBox();
            this.btnSaveOffering = new Button();
            this.btnCancelOffering = new Button();
            this.pageOfferingSaved = new Panel();
            this.pageOfferingSavedTitle = new Label();
            this.pageOfferingSavedSubtitle = new Label();
            this.pageOfferingSavedBanner = new Panel();
            this.pageOfferingSavedBannerTitle = new Label();
            this.pageOfferingSavedDetail = new Label();
            this.btnBackOfferings = new Button();
            this.SuspendLayout();
            this.pageCatalog.SuspendLayout();
            this.cardCourseSelection.SuspendLayout();
            this.pageCourseEditor.SuspendLayout();
            this.cardCourseEditor.SuspendLayout();
            this.tableCourseFields.SuspendLayout();
            this.txtCourseCodeField.SuspendLayout();
            this.txtCourseTitleField.SuspendLayout();
            this.numCreditsField.SuspendLayout();
            this.listCourseSpecializationsField.SuspendLayout();
            this.listPrerequisitesField.SuspendLayout();
            this.listCorequisitesField.SuspendLayout();
            this.cmbCourseCategoryField.SuspendLayout();
            this.txtCourseDescriptionField.SuspendLayout();
            this.pageCourseSaved.SuspendLayout();
            this.pageCourseSavedBanner.SuspendLayout();
            this.pageOfferings.SuspendLayout();
            this.pageOfferingEditor.SuspendLayout();
            this.cardOfferingEditor.SuspendLayout();
            this.tableOfferingFields.SuspendLayout();
            this.cmbOfferingCourseField.SuspendLayout();
            this.cmbAcademicYearField.SuspendLayout();
            this.cmbOfferingSemesterField.SuspendLayout();
            this.pageOfferingSaved.SuspendLayout();
            this.pageOfferingSavedBanner.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridCatalog)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridOfferings)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCredits)).BeginInit();
            this.AutoScaleDimensions = new SizeF(96F, 96F);
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.BackColor = Color.FromArgb(241, 245, 248);
            this.ClientSize = new Size(860, 650);
            this.Font = new Font("Segoe UI", 13F, FontStyle.Regular, GraphicsUnit.Pixel);
            this.Name = "ManageCoursesForm";
            this.Text = "ManageCoursesForm";
            this.FormBorderStyle = FormBorderStyle.None;

            // pageCatalog
            this.pageCatalog.Name = "pageCatalog";
            this.pageCatalog.Location = new Point(0, 0);
            this.pageCatalog.Size = new Size(860, 650);
            this.pageCatalog.BackColor = Color.FromArgb(241, 245, 248);
            this.pageCatalog.Dock = DockStyle.Fill;
            this.pageCatalog.AutoScroll = true;
            this.pageCatalog.Visible = true;

            // pageCatalogTitle
            this.pageCatalogTitle.Name = "pageCatalogTitle";
            this.pageCatalogTitle.Location = new Point(0, 0);
            this.pageCatalogTitle.Size = new Size(850, 44);
            this.pageCatalogTitle.Text = "Manage course catalog";
            this.pageCatalogTitle.Font = new Font("Segoe UI", 32F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.pageCatalogTitle.ForeColor = Color.FromArgb(23, 37, 54);
            this.pageCatalogTitle.AutoSize = false;
            this.pageCatalogTitle.UseMnemonic = false;
            this.pageCatalogTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            // pageCatalogSubtitle
            this.pageCatalogSubtitle.Name = "pageCatalogSubtitle";
            this.pageCatalogSubtitle.Location = new Point(0, 48);
            this.pageCatalogSubtitle.Size = new Size(850, 30);
            this.pageCatalogSubtitle.Text = "Maintain prerequisite and corequisite rules and manage semester offerings.";
            this.pageCatalogSubtitle.Font = new Font("Segoe UI", 15F, FontStyle.Regular, GraphicsUnit.Pixel);
            this.pageCatalogSubtitle.ForeColor = Color.FromArgb(88, 103, 122);
            this.pageCatalogSubtitle.AutoSize = false;
            this.pageCatalogSubtitle.UseMnemonic = false;
            this.pageCatalogSubtitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            // gridCatalog
            this.gridCatalog.Name = "gridCatalog";
            this.gridCatalog.Location = new Point(0, 90);
            this.gridCatalog.Size = new Size(860, 210);
            this.gridCatalog.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.gridCatalog.BackgroundColor = Color.White;
            this.gridCatalog.BorderStyle = BorderStyle.FixedSingle;
            this.gridCatalog.ReadOnly = true;
            this.gridCatalog.AllowUserToAddRows = false;
            this.gridCatalog.AllowUserToDeleteRows = false;
            this.gridCatalog.AllowUserToResizeRows = false;
            this.gridCatalog.AutoGenerateColumns = false;
            this.gridCatalog.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.gridCatalog.ScrollBars = ScrollBars.Vertical;
            this.gridCatalog.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.gridCatalog.MultiSelect = false;
            this.gridCatalog.RowHeadersVisible = false;
            this.gridCatalog.ColumnHeadersHeight = 38;
            this.gridCatalog.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.gridCatalog.EnableHeadersVisualStyles = false;
            this.gridCatalog.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            this.gridCatalog.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            this.gridCatalog.GridColor = Color.FromArgb(215, 222, 227);
            this.gridCatalog.Font = new Font("Segoe UI", 13F, FontStyle.Regular, GraphicsUnit.Pixel);

            // gridCatalogCourseID
            this.gridCatalogCourseID.DataPropertyName = "CourseID";
            this.gridCatalogCourseID.HeaderText = "";
            this.gridCatalogCourseID.Name = "gridCatalogCourseID";
            this.gridCatalogCourseID.FillWeight = 10F;
            this.gridCatalogCourseID.Visible = false;

            // gridCatalogCourse
            this.gridCatalogCourse.DataPropertyName = "Course";
            this.gridCatalogCourse.HeaderText = "COURSE";
            this.gridCatalogCourse.Name = "gridCatalogCourse";
            this.gridCatalogCourse.FillWeight = 35F;
            this.gridCatalogCourse.Visible = true;

            // gridCatalogSpecialization
            this.gridCatalogSpecialization.DataPropertyName = "Specialization";
            this.gridCatalogSpecialization.HeaderText = "SPECIALIZATION";
            this.gridCatalogSpecialization.Name = "gridCatalogSpecialization";
            this.gridCatalogSpecialization.FillWeight = 17F;
            this.gridCatalogSpecialization.Visible = true;

            // gridCatalogPrerequisites
            this.gridCatalogPrerequisites.DataPropertyName = "Prerequisites";
            this.gridCatalogPrerequisites.HeaderText = "PREREQUISITES";
            this.gridCatalogPrerequisites.Name = "gridCatalogPrerequisites";
            this.gridCatalogPrerequisites.FillWeight = 18F;
            this.gridCatalogPrerequisites.Visible = true;

            // gridCatalogCorequisites
            this.gridCatalogCorequisites.DataPropertyName = "Corequisites";
            this.gridCatalogCorequisites.HeaderText = "COREQUISITES";
            this.gridCatalogCorequisites.Name = "gridCatalogCorequisites";
            this.gridCatalogCorequisites.FillWeight = 18F;
            this.gridCatalogCorequisites.Visible = true;

            // gridCatalogOffering
            this.gridCatalogOffering.DataPropertyName = "Offering";
            this.gridCatalogOffering.HeaderText = "OFFERING";
            this.gridCatalogOffering.Name = "gridCatalogOffering";
            this.gridCatalogOffering.FillWeight = 12F;
            this.gridCatalogOffering.Visible = true;

            // cardCourseSelection
            this.cardCourseSelection.Name = "cardCourseSelection";
            this.cardCourseSelection.Location = new Point(0, 312);
            this.cardCourseSelection.Size = new Size(860, 164);
            this.cardCourseSelection.BackColor = Color.White;
            this.cardCourseSelection.BorderStyle = BorderStyle.FixedSingle;
            this.cardCourseSelection.Anchor = AnchorStyles.Top | AnchorStyles.Left;

            // lblSelectedTitle
            this.lblSelectedTitle.Name = "lblSelectedTitle";
            this.lblSelectedTitle.Location = new Point(15, 12);
            this.lblSelectedTitle.Size = new Size(828, 26);
            this.lblSelectedTitle.Text = "No course selected";
            this.lblSelectedTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.lblSelectedTitle.ForeColor = Color.FromArgb(23, 37, 54);
            this.lblSelectedTitle.AutoSize = false;
            this.lblSelectedTitle.AutoEllipsis = true;
            this.lblSelectedTitle.UseMnemonic = false;
            this.lblSelectedTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            // tableSelectedRules
            this.tableSelectedRules.Name = "tableSelectedRules";
            this.tableSelectedRules.Location = new Point(15, 45);
            this.tableSelectedRules.Size = new Size(828, 55);
            this.tableSelectedRules.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.tableSelectedRules.ColumnCount = 3;
            this.tableSelectedRules.RowCount = 1;
            this.tableSelectedRules.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333F));
            this.tableSelectedRules.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333F));
            this.tableSelectedRules.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3334F));
            this.tableSelectedRules.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            // lblSelectedRules
            this.lblSelectedRules.Name = "lblSelectedRules";
            this.lblSelectedRules.Dock = DockStyle.Fill;
            this.lblSelectedRules.Margin = new Padding(0, 0, 8, 0);
            this.lblSelectedRules.Padding = new Padding(10, 4, 10, 4);
            this.lblSelectedRules.Text = "Prerequisites · —";
            this.lblSelectedRules.Font = new Font("Segoe UI", 13F, FontStyle.Regular, GraphicsUnit.Pixel);
            this.lblSelectedRules.BackColor = Color.FromArgb(237, 242, 247);
            this.lblSelectedRules.ForeColor = Color.FromArgb(23, 37, 54);
            this.lblSelectedRules.TextAlign = ContentAlignment.MiddleLeft;
            this.lblSelectedRules.AutoEllipsis = true;
            this.lblSelectedRules.UseMnemonic = false;

            // lblSelectedCorequisites
            this.lblSelectedCorequisites.Name = "lblSelectedCorequisites";
            this.lblSelectedCorequisites.Dock = DockStyle.Fill;
            this.lblSelectedCorequisites.Margin = new Padding(0, 0, 8, 0);
            this.lblSelectedCorequisites.Padding = new Padding(10, 4, 10, 4);
            this.lblSelectedCorequisites.Text = "Corequisites · —";
            this.lblSelectedCorequisites.Font = new Font("Segoe UI", 13F, FontStyle.Regular, GraphicsUnit.Pixel);
            this.lblSelectedCorequisites.BackColor = Color.FromArgb(237, 242, 247);
            this.lblSelectedCorequisites.ForeColor = Color.FromArgb(23, 37, 54);
            this.lblSelectedCorequisites.TextAlign = ContentAlignment.MiddleLeft;
            this.lblSelectedCorequisites.AutoEllipsis = true;
            this.lblSelectedCorequisites.UseMnemonic = false;

            // lblSelectedOffering
            this.lblSelectedOffering.Name = "lblSelectedOffering";
            this.lblSelectedOffering.Dock = DockStyle.Fill;
            this.lblSelectedOffering.Margin = new Padding(0);
            this.lblSelectedOffering.Padding = new Padding(10, 4, 10, 4);
            this.lblSelectedOffering.Text = "Offering · —";
            this.lblSelectedOffering.Font = new Font("Segoe UI", 13F, FontStyle.Regular, GraphicsUnit.Pixel);
            this.lblSelectedOffering.BackColor = Color.FromArgb(237, 242, 247);
            this.lblSelectedOffering.ForeColor = Color.FromArgb(23, 37, 54);
            this.lblSelectedOffering.TextAlign = ContentAlignment.MiddleLeft;
            this.lblSelectedOffering.AutoEllipsis = true;
            this.lblSelectedOffering.UseMnemonic = false;

            // btnEditCourse
            this.btnEditCourse.Name = "btnEditCourse";
            this.btnEditCourse.Location = new Point(15, 110);
            this.btnEditCourse.Size = new Size(174, 42);
            this.btnEditCourse.Text = "Edit selected course";
            this.btnEditCourse.Font = new Font("Segoe UI", 13F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.btnEditCourse.ForeColor = Color.White;
            this.btnEditCourse.BackColor = Color.FromArgb(8, 106, 98);
            this.btnEditCourse.FlatStyle = FlatStyle.Flat;
            this.btnEditCourse.UseVisualStyleBackColor = false;
            this.btnEditCourse.Cursor = Cursors.Hand;
            this.btnEditCourse.UseMnemonic = false;
            this.btnEditCourse.Anchor = AnchorStyles.Top | AnchorStyles.Left;

            // btnDeleteCourse
            this.btnDeleteCourse.Name = "btnDeleteCourse";
            this.btnDeleteCourse.Location = new Point(199, 110);
            this.btnDeleteCourse.Size = new Size(145, 42);
            this.btnDeleteCourse.Text = "Remove course";
            this.btnDeleteCourse.Font = new Font("Segoe UI", 13F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.btnDeleteCourse.ForeColor = Color.FromArgb(23, 37, 54);
            this.btnDeleteCourse.BackColor = Color.White;
            this.btnDeleteCourse.FlatStyle = FlatStyle.Flat;
            this.btnDeleteCourse.UseVisualStyleBackColor = false;
            this.btnDeleteCourse.Cursor = Cursors.Hand;
            this.btnDeleteCourse.UseMnemonic = false;
            this.btnDeleteCourse.Anchor = AnchorStyles.Top | AnchorStyles.Left;

            // btnNewCourse
            this.btnNewCourse.Name = "btnNewCourse";
            this.btnNewCourse.Location = new Point(0, 492);
            this.btnNewCourse.Size = new Size(165, 42);
            this.btnNewCourse.Text = "Add a course";
            this.btnNewCourse.Font = new Font("Segoe UI", 13F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.btnNewCourse.ForeColor = Color.White;
            this.btnNewCourse.BackColor = Color.FromArgb(8, 106, 98);
            this.btnNewCourse.FlatStyle = FlatStyle.Flat;
            this.btnNewCourse.UseVisualStyleBackColor = false;
            this.btnNewCourse.Cursor = Cursors.Hand;
            this.btnNewCourse.UseMnemonic = false;
            this.btnNewCourse.Anchor = AnchorStyles.Top | AnchorStyles.Left;

            // btnCatalogOfferings
            this.btnCatalogOfferings.Name = "btnCatalogOfferings";
            this.btnCatalogOfferings.Location = new Point(175, 492);
            this.btnCatalogOfferings.Size = new Size(165, 42);
            this.btnCatalogOfferings.Text = "Manage offerings";
            this.btnCatalogOfferings.Font = new Font("Segoe UI", 13F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.btnCatalogOfferings.ForeColor = Color.FromArgb(23, 37, 54);
            this.btnCatalogOfferings.BackColor = Color.White;
            this.btnCatalogOfferings.FlatStyle = FlatStyle.Flat;
            this.btnCatalogOfferings.UseVisualStyleBackColor = false;
            this.btnCatalogOfferings.Cursor = Cursors.Hand;
            this.btnCatalogOfferings.UseMnemonic = false;
            this.btnCatalogOfferings.Anchor = AnchorStyles.Top | AnchorStyles.Left;

            // lblCatalogStatus
            this.lblCatalogStatus.Name = "lblCatalogStatus";
            this.lblCatalogStatus.Location = new Point(0, 546);
            this.lblCatalogStatus.Size = new Size(850, 25);
            this.lblCatalogStatus.Text = "No catalog data loaded.";
            this.lblCatalogStatus.Font = new Font("Segoe UI", 13F, FontStyle.Regular, GraphicsUnit.Pixel);
            this.lblCatalogStatus.ForeColor = Color.FromArgb(88, 103, 122);
            this.lblCatalogStatus.AutoSize = false;
            this.lblCatalogStatus.UseMnemonic = false;
            this.lblCatalogStatus.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            // pageCourseEditor
            this.pageCourseEditor.Name = "pageCourseEditor";
            this.pageCourseEditor.Location = new Point(0, 0);
            this.pageCourseEditor.Size = new Size(860, 650);
            this.pageCourseEditor.BackColor = Color.FromArgb(241, 245, 248);
            this.pageCourseEditor.Dock = DockStyle.Fill;
            this.pageCourseEditor.AutoScroll = true;
            this.pageCourseEditor.Visible = false;

            // pageCourseEditorTitle
            this.pageCourseEditorTitle.Name = "pageCourseEditorTitle";
            this.pageCourseEditorTitle.Location = new Point(0, 0);
            this.pageCourseEditorTitle.Size = new Size(850, 44);
            this.pageCourseEditorTitle.Text = "Add or edit a course";
            this.pageCourseEditorTitle.Font = new Font("Segoe UI", 32F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.pageCourseEditorTitle.ForeColor = Color.FromArgb(23, 37, 54);
            this.pageCourseEditorTitle.AutoSize = false;
            this.pageCourseEditorTitle.UseMnemonic = false;
            this.pageCourseEditorTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            // pageCourseEditorSubtitle
            this.pageCourseEditorSubtitle.Name = "pageCourseEditorSubtitle";
            this.pageCourseEditorSubtitle.Location = new Point(0, 48);
            this.pageCourseEditorSubtitle.Size = new Size(850, 30);
            this.pageCourseEditorSubtitle.Text = "Set credit values and the rules used by the course planner.";
            this.pageCourseEditorSubtitle.Font = new Font("Segoe UI", 15F, FontStyle.Regular, GraphicsUnit.Pixel);
            this.pageCourseEditorSubtitle.ForeColor = Color.FromArgb(88, 103, 122);
            this.pageCourseEditorSubtitle.AutoSize = false;
            this.pageCourseEditorSubtitle.UseMnemonic = false;
            this.pageCourseEditorSubtitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            // cardCourseEditor
            this.cardCourseEditor.Name = "cardCourseEditor";
            this.cardCourseEditor.Location = new Point(0, 90);
            this.cardCourseEditor.Size = new Size(860, 486);
            this.cardCourseEditor.BackColor = Color.White;
            this.cardCourseEditor.BorderStyle = BorderStyle.FixedSingle;
            this.cardCourseEditor.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            // lblCourseDetails
            this.lblCourseDetails.Name = "lblCourseDetails";
            this.lblCourseDetails.Location = new Point(16, 12);
            this.lblCourseDetails.Size = new Size(828, 26);
            this.lblCourseDetails.Text = "Course details";
            this.lblCourseDetails.Font = new Font("Segoe UI", 17F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.lblCourseDetails.ForeColor = Color.FromArgb(23, 37, 54);
            this.lblCourseDetails.AutoSize = false;
            this.lblCourseDetails.UseMnemonic = false;
            this.lblCourseDetails.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            // tableCourseFields
            this.tableCourseFields.Name = "tableCourseFields";
            this.tableCourseFields.Location = new Point(16, 46);
            this.tableCourseFields.Size = new Size(826, 412);
            this.tableCourseFields.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.tableCourseFields.ColumnCount = 2;
            this.tableCourseFields.RowCount = 4;
            this.tableCourseFields.Margin = new Padding(0);
            this.tableCourseFields.Padding = new Padding(0);
            this.tableCourseFields.GrowStyle = TableLayoutPanelGrowStyle.FixedSize;

            // txtCourseCodeField
            this.txtCourseCodeField.Name = "txtCourseCodeField";
            this.txtCourseCodeField.Location = new Point(0, 0);
            this.txtCourseCodeField.Size = new Size(405, 64);
            this.txtCourseCodeField.Dock = DockStyle.Fill;
            this.txtCourseCodeField.Margin = new Padding(0, 0, 9, 8);

            // txtCourseCodeLabel
            this.txtCourseCodeLabel.Name = "txtCourseCodeLabel";
            this.txtCourseCodeLabel.Location = new Point(0, 0);
            this.txtCourseCodeLabel.Size = new Size(398, 20);
            this.txtCourseCodeLabel.Text = "Course code";
            this.txtCourseCodeLabel.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.txtCourseCodeLabel.ForeColor = Color.FromArgb(23, 37, 54);
            this.txtCourseCodeLabel.AutoSize = false;
            this.txtCourseCodeLabel.UseMnemonic = false;
            this.txtCourseCodeLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            // txtCourseCode
            this.txtCourseCode.Name = "txtCourseCode";
            this.txtCourseCode.Location = new Point(0, 23);
            this.txtCourseCode.Size = new Size(398, 35);
            this.txtCourseCode.Font = new Font("Segoe UI", 13F, FontStyle.Regular, GraphicsUnit.Pixel);
            this.txtCourseCode.ForeColor = Color.FromArgb(23, 37, 54);
            this.txtCourseCode.BackColor = Color.FromArgb(238, 242, 246);
            this.txtCourseCode.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.txtCourseCode.TabIndex = 0;
            this.txtCourseCode.BorderStyle = BorderStyle.FixedSingle;
            this.txtCourseCode.Multiline = false;
            this.txtCourseCode.MaxLength = 30;

            // txtCourseTitleField
            this.txtCourseTitleField.Name = "txtCourseTitleField";
            this.txtCourseTitleField.Location = new Point(0, 0);
            this.txtCourseTitleField.Size = new Size(405, 64);
            this.txtCourseTitleField.Dock = DockStyle.Fill;
            this.txtCourseTitleField.Margin = new Padding(0, 0, 0, 8);

            // txtCourseTitleLabel
            this.txtCourseTitleLabel.Name = "txtCourseTitleLabel";
            this.txtCourseTitleLabel.Location = new Point(0, 0);
            this.txtCourseTitleLabel.Size = new Size(398, 20);
            this.txtCourseTitleLabel.Text = "Course name";
            this.txtCourseTitleLabel.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.txtCourseTitleLabel.ForeColor = Color.FromArgb(23, 37, 54);
            this.txtCourseTitleLabel.AutoSize = false;
            this.txtCourseTitleLabel.UseMnemonic = false;
            this.txtCourseTitleLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            // txtCourseTitle
            this.txtCourseTitle.Name = "txtCourseTitle";
            this.txtCourseTitle.Location = new Point(0, 23);
            this.txtCourseTitle.Size = new Size(398, 35);
            this.txtCourseTitle.Font = new Font("Segoe UI", 13F, FontStyle.Regular, GraphicsUnit.Pixel);
            this.txtCourseTitle.ForeColor = Color.FromArgb(23, 37, 54);
            this.txtCourseTitle.BackColor = Color.FromArgb(238, 242, 246);
            this.txtCourseTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.txtCourseTitle.TabIndex = 0;
            this.txtCourseTitle.BorderStyle = BorderStyle.FixedSingle;
            this.txtCourseTitle.Multiline = false;
            this.txtCourseTitle.MaxLength = 160;

            // numCreditsField
            this.numCreditsField.Name = "numCreditsField";
            this.numCreditsField.Location = new Point(0, 0);
            this.numCreditsField.Size = new Size(405, 64);
            this.numCreditsField.Dock = DockStyle.Fill;
            this.numCreditsField.Margin = new Padding(0, 0, 9, 8);

            // numCreditsLabel
            this.numCreditsLabel.Name = "numCreditsLabel";
            this.numCreditsLabel.Location = new Point(0, 0);
            this.numCreditsLabel.Size = new Size(398, 20);
            this.numCreditsLabel.Text = "Credits";
            this.numCreditsLabel.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.numCreditsLabel.ForeColor = Color.FromArgb(23, 37, 54);
            this.numCreditsLabel.AutoSize = false;
            this.numCreditsLabel.UseMnemonic = false;
            this.numCreditsLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            // numCredits
            this.numCredits.Name = "numCredits";
            this.numCredits.Location = new Point(0, 23);
            this.numCredits.Size = new Size(398, 35);
            this.numCredits.Font = new Font("Segoe UI", 13F, FontStyle.Regular, GraphicsUnit.Pixel);
            this.numCredits.ForeColor = Color.FromArgb(23, 37, 54);
            this.numCredits.BackColor = Color.FromArgb(238, 242, 246);
            this.numCredits.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.numCredits.TabIndex = 0;
            this.numCredits.BorderStyle = BorderStyle.FixedSingle;
            this.numCredits.Minimum = 0;
            this.numCredits.Maximum = 120;
            this.numCredits.Value = 3;

            // listCourseSpecializationsField
            this.listCourseSpecializationsField.Name = "listCourseSpecializationsField";
            this.listCourseSpecializationsField.Location = new Point(0, 0);
            this.listCourseSpecializationsField.Size = new Size(405, 105);
            this.listCourseSpecializationsField.Dock = DockStyle.Fill;
            this.listCourseSpecializationsField.Margin = new Padding(0, 0, 0, 8);

            // listCourseSpecializationsLabel
            this.listCourseSpecializationsLabel.Name = "listCourseSpecializationsLabel";
            this.listCourseSpecializationsLabel.Location = new Point(0, 0);
            this.listCourseSpecializationsLabel.Size = new Size(398, 20);
            this.listCourseSpecializationsLabel.Text = "Track-specific specializations";
            this.listCourseSpecializationsLabel.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.listCourseSpecializationsLabel.ForeColor = Color.FromArgb(23, 37, 54);
            this.listCourseSpecializationsLabel.AutoSize = false;
            this.listCourseSpecializationsLabel.UseMnemonic = false;
            this.listCourseSpecializationsLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            // listCourseSpecializations
            this.listCourseSpecializations.Name = "listCourseSpecializations";
            this.listCourseSpecializations.Location = new Point(0, 23);
            this.listCourseSpecializations.Size = new Size(398, 76);
            this.listCourseSpecializations.Font = new Font("Segoe UI", 13F, FontStyle.Regular, GraphicsUnit.Pixel);
            this.listCourseSpecializations.ForeColor = Color.FromArgb(23, 37, 54);
            this.listCourseSpecializations.BackColor = Color.FromArgb(238, 242, 246);
            this.listCourseSpecializations.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.listCourseSpecializations.TabIndex = 0;
            this.listCourseSpecializations.BorderStyle = BorderStyle.FixedSingle;
            this.listCourseSpecializations.CheckOnClick = true;
            this.listCourseSpecializations.IntegralHeight = false;

            // listPrerequisitesField
            this.listPrerequisitesField.Name = "listPrerequisitesField";
            this.listPrerequisitesField.Location = new Point(0, 0);
            this.listPrerequisitesField.Size = new Size(405, 126);
            this.listPrerequisitesField.Dock = DockStyle.Fill;
            this.listPrerequisitesField.Margin = new Padding(0, 0, 9, 8);

            // listPrerequisitesLabel
            this.listPrerequisitesLabel.Name = "listPrerequisitesLabel";
            this.listPrerequisitesLabel.Location = new Point(0, 0);
            this.listPrerequisitesLabel.Size = new Size(398, 20);
            this.listPrerequisitesLabel.Text = "Prerequisites (select all that apply)";
            this.listPrerequisitesLabel.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.listPrerequisitesLabel.ForeColor = Color.FromArgb(23, 37, 54);
            this.listPrerequisitesLabel.AutoSize = false;
            this.listPrerequisitesLabel.UseMnemonic = false;
            this.listPrerequisitesLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            // listPrerequisites
            this.listPrerequisites.Name = "listPrerequisites";
            this.listPrerequisites.Location = new Point(0, 23);
            this.listPrerequisites.Size = new Size(398, 97);
            this.listPrerequisites.Font = new Font("Segoe UI", 13F, FontStyle.Regular, GraphicsUnit.Pixel);
            this.listPrerequisites.ForeColor = Color.FromArgb(23, 37, 54);
            this.listPrerequisites.BackColor = Color.FromArgb(238, 242, 246);
            this.listPrerequisites.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.listPrerequisites.TabIndex = 0;
            this.listPrerequisites.BorderStyle = BorderStyle.FixedSingle;
            this.listPrerequisites.CheckOnClick = true;
            this.listPrerequisites.IntegralHeight = false;

            // listCorequisitesField
            this.listCorequisitesField.Name = "listCorequisitesField";
            this.listCorequisitesField.Location = new Point(0, 0);
            this.listCorequisitesField.Size = new Size(405, 126);
            this.listCorequisitesField.Dock = DockStyle.Fill;
            this.listCorequisitesField.Margin = new Padding(0, 0, 0, 8);

            // listCorequisitesLabel
            this.listCorequisitesLabel.Name = "listCorequisitesLabel";
            this.listCorequisitesLabel.Location = new Point(0, 0);
            this.listCorequisitesLabel.Size = new Size(398, 20);
            this.listCorequisitesLabel.Text = "Corequisites (select all that apply)";
            this.listCorequisitesLabel.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.listCorequisitesLabel.ForeColor = Color.FromArgb(23, 37, 54);
            this.listCorequisitesLabel.AutoSize = false;
            this.listCorequisitesLabel.UseMnemonic = false;
            this.listCorequisitesLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            // listCorequisites
            this.listCorequisites.Name = "listCorequisites";
            this.listCorequisites.Location = new Point(0, 23);
            this.listCorequisites.Size = new Size(398, 97);
            this.listCorequisites.Font = new Font("Segoe UI", 13F, FontStyle.Regular, GraphicsUnit.Pixel);
            this.listCorequisites.ForeColor = Color.FromArgb(23, 37, 54);
            this.listCorequisites.BackColor = Color.FromArgb(238, 242, 246);
            this.listCorequisites.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.listCorequisites.TabIndex = 0;
            this.listCorequisites.BorderStyle = BorderStyle.FixedSingle;
            this.listCorequisites.CheckOnClick = true;
            this.listCorequisites.IntegralHeight = false;

            // cmbCourseCategoryField
            this.cmbCourseCategoryField.Name = "cmbCourseCategoryField";
            this.cmbCourseCategoryField.Location = new Point(0, 0);
            this.cmbCourseCategoryField.Size = new Size(405, 64);
            this.cmbCourseCategoryField.Dock = DockStyle.Fill;
            this.cmbCourseCategoryField.Margin = new Padding(0, 0, 9, 8);

            // cmbCourseCategoryLabel
            this.cmbCourseCategoryLabel.Name = "cmbCourseCategoryLabel";
            this.cmbCourseCategoryLabel.Location = new Point(0, 0);
            this.cmbCourseCategoryLabel.Size = new Size(398, 20);
            this.cmbCourseCategoryLabel.Text = "Course category";
            this.cmbCourseCategoryLabel.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.cmbCourseCategoryLabel.ForeColor = Color.FromArgb(23, 37, 54);
            this.cmbCourseCategoryLabel.AutoSize = false;
            this.cmbCourseCategoryLabel.UseMnemonic = false;
            this.cmbCourseCategoryLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            // cmbCourseCategory
            this.cmbCourseCategory.Name = "cmbCourseCategory";
            this.cmbCourseCategory.Location = new Point(0, 23);
            this.cmbCourseCategory.Size = new Size(398, 35);
            this.cmbCourseCategory.Font = new Font("Segoe UI", 13F, FontStyle.Regular, GraphicsUnit.Pixel);
            this.cmbCourseCategory.ForeColor = Color.FromArgb(23, 37, 54);
            this.cmbCourseCategory.BackColor = Color.FromArgb(238, 242, 246);
            this.cmbCourseCategory.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.cmbCourseCategory.TabIndex = 0;
            this.cmbCourseCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbCourseCategory.FlatStyle = FlatStyle.Flat;
            this.cmbCourseCategory.IntegralHeight = false;
            this.cmbCourseCategory.DropDownHeight = 240;

            // txtCourseDescriptionField
            this.txtCourseDescriptionField.Name = "txtCourseDescriptionField";
            this.txtCourseDescriptionField.Location = new Point(0, 0);
            this.txtCourseDescriptionField.Size = new Size(405, 84);
            this.txtCourseDescriptionField.Dock = DockStyle.Fill;
            this.txtCourseDescriptionField.Margin = new Padding(0, 0, 0, 8);

            // txtCourseDescriptionLabel
            this.txtCourseDescriptionLabel.Name = "txtCourseDescriptionLabel";
            this.txtCourseDescriptionLabel.Location = new Point(0, 0);
            this.txtCourseDescriptionLabel.Size = new Size(398, 20);
            this.txtCourseDescriptionLabel.Text = "Description";
            this.txtCourseDescriptionLabel.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.txtCourseDescriptionLabel.ForeColor = Color.FromArgb(23, 37, 54);
            this.txtCourseDescriptionLabel.AutoSize = false;
            this.txtCourseDescriptionLabel.UseMnemonic = false;
            this.txtCourseDescriptionLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            // txtCourseDescription
            this.txtCourseDescription.Name = "txtCourseDescription";
            this.txtCourseDescription.Location = new Point(0, 23);
            this.txtCourseDescription.Size = new Size(398, 55);
            this.txtCourseDescription.Font = new Font("Segoe UI", 13F, FontStyle.Regular, GraphicsUnit.Pixel);
            this.txtCourseDescription.ForeColor = Color.FromArgb(23, 37, 54);
            this.txtCourseDescription.BackColor = Color.FromArgb(238, 242, 246);
            this.txtCourseDescription.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.txtCourseDescription.TabIndex = 0;
            this.txtCourseDescription.BorderStyle = BorderStyle.FixedSingle;
            this.txtCourseDescription.Multiline = true;
            this.txtCourseDescription.MaxLength = 1500;
            this.txtCourseDescription.ScrollBars = ScrollBars.Vertical;

            // btnSaveCourse
            this.btnSaveCourse.Name = "btnSaveCourse";
            this.btnSaveCourse.Location = new Point(0, 592);
            this.btnSaveCourse.Size = new Size(155, 42);
            this.btnSaveCourse.Text = "Save course";
            this.btnSaveCourse.Font = new Font("Segoe UI", 13F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.btnSaveCourse.ForeColor = Color.White;
            this.btnSaveCourse.BackColor = Color.FromArgb(8, 106, 98);
            this.btnSaveCourse.FlatStyle = FlatStyle.Flat;
            this.btnSaveCourse.UseVisualStyleBackColor = false;
            this.btnSaveCourse.Cursor = Cursors.Hand;
            this.btnSaveCourse.UseMnemonic = false;
            this.btnSaveCourse.Anchor = AnchorStyles.Top | AnchorStyles.Left;

            // btnCancelCourse
            this.btnCancelCourse.Name = "btnCancelCourse";
            this.btnCancelCourse.Location = new Point(165, 592);
            this.btnCancelCourse.Size = new Size(110, 42);
            this.btnCancelCourse.Text = "Cancel";
            this.btnCancelCourse.Font = new Font("Segoe UI", 13F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.btnCancelCourse.ForeColor = Color.FromArgb(23, 37, 54);
            this.btnCancelCourse.BackColor = Color.White;
            this.btnCancelCourse.FlatStyle = FlatStyle.Flat;
            this.btnCancelCourse.UseVisualStyleBackColor = false;
            this.btnCancelCourse.Cursor = Cursors.Hand;
            this.btnCancelCourse.UseMnemonic = false;
            this.btnCancelCourse.Anchor = AnchorStyles.Top | AnchorStyles.Left;

            // pageCourseSaved
            this.pageCourseSaved.Name = "pageCourseSaved";
            this.pageCourseSaved.Location = new Point(0, 0);
            this.pageCourseSaved.Size = new Size(860, 650);
            this.pageCourseSaved.BackColor = Color.FromArgb(241, 245, 248);
            this.pageCourseSaved.Dock = DockStyle.Fill;
            this.pageCourseSaved.AutoScroll = true;
            this.pageCourseSaved.Visible = false;

            // pageCourseSavedTitle
            this.pageCourseSavedTitle.Name = "pageCourseSavedTitle";
            this.pageCourseSavedTitle.Location = new Point(0, 0);
            this.pageCourseSavedTitle.Size = new Size(850, 44);
            this.pageCourseSavedTitle.Text = "Course saved";
            this.pageCourseSavedTitle.Font = new Font("Segoe UI", 32F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.pageCourseSavedTitle.ForeColor = Color.FromArgb(23, 37, 54);
            this.pageCourseSavedTitle.AutoSize = false;
            this.pageCourseSavedTitle.UseMnemonic = false;
            this.pageCourseSavedTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            // pageCourseSavedSubtitle
            this.pageCourseSavedSubtitle.Name = "pageCourseSavedSubtitle";
            this.pageCourseSavedSubtitle.Location = new Point(0, 48);
            this.pageCourseSavedSubtitle.Size = new Size(850, 30);
            this.pageCourseSavedSubtitle.Text = "Course catalog";
            this.pageCourseSavedSubtitle.Font = new Font("Segoe UI", 15F, FontStyle.Regular, GraphicsUnit.Pixel);
            this.pageCourseSavedSubtitle.ForeColor = Color.FromArgb(88, 103, 122);
            this.pageCourseSavedSubtitle.AutoSize = false;
            this.pageCourseSavedSubtitle.UseMnemonic = false;
            this.pageCourseSavedSubtitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            // pageCourseSavedBanner
            this.pageCourseSavedBanner.Name = "pageCourseSavedBanner";
            this.pageCourseSavedBanner.Location = new Point(0, 90);
            this.pageCourseSavedBanner.Size = new Size(860, 96);
            this.pageCourseSavedBanner.BackColor = Color.FromArgb(220, 242, 233);
            this.pageCourseSavedBanner.BorderStyle = BorderStyle.FixedSingle;
            this.pageCourseSavedBanner.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            // pageCourseSavedBannerTitle
            this.pageCourseSavedBannerTitle.Name = "pageCourseSavedBannerTitle";
            this.pageCourseSavedBannerTitle.Location = new Point(14, 13);
            this.pageCourseSavedBannerTitle.Size = new Size(830, 24);
            this.pageCourseSavedBannerTitle.Text = "Catalog updated";
            this.pageCourseSavedBannerTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.pageCourseSavedBannerTitle.ForeColor = Color.FromArgb(23, 37, 54);
            this.pageCourseSavedBannerTitle.AutoSize = false;
            this.pageCourseSavedBannerTitle.UseMnemonic = false;
            this.pageCourseSavedBannerTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            // pageCourseSavedDetail
            this.pageCourseSavedDetail.Name = "pageCourseSavedDetail";
            this.pageCourseSavedDetail.Location = new Point(14, 41);
            this.pageCourseSavedDetail.Size = new Size(830, 42);
            this.pageCourseSavedDetail.Text = "The saved prerequisite and corequisite rules will be used by the course planner.";
            this.pageCourseSavedDetail.Font = new Font("Segoe UI", 13F, FontStyle.Regular, GraphicsUnit.Pixel);
            this.pageCourseSavedDetail.ForeColor = Color.FromArgb(23, 37, 54);
            this.pageCourseSavedDetail.AutoSize = false;
            this.pageCourseSavedDetail.UseMnemonic = false;
            this.pageCourseSavedDetail.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            // btnBackCatalog
            this.btnBackCatalog.Name = "btnBackCatalog";
            this.btnBackCatalog.Location = new Point(0, 202);
            this.btnBackCatalog.Size = new Size(155, 42);
            this.btnBackCatalog.Text = "Back to catalog";
            this.btnBackCatalog.Font = new Font("Segoe UI", 13F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.btnBackCatalog.ForeColor = Color.White;
            this.btnBackCatalog.BackColor = Color.FromArgb(8, 106, 98);
            this.btnBackCatalog.FlatStyle = FlatStyle.Flat;
            this.btnBackCatalog.UseVisualStyleBackColor = false;
            this.btnBackCatalog.Cursor = Cursors.Hand;
            this.btnBackCatalog.UseMnemonic = false;
            this.btnBackCatalog.Anchor = AnchorStyles.Top | AnchorStyles.Left;

            // btnSavedOfferings
            this.btnSavedOfferings.Name = "btnSavedOfferings";
            this.btnSavedOfferings.Location = new Point(165, 202);
            this.btnSavedOfferings.Size = new Size(155, 42);
            this.btnSavedOfferings.Text = "Manage offerings";
            this.btnSavedOfferings.Font = new Font("Segoe UI", 13F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.btnSavedOfferings.ForeColor = Color.FromArgb(23, 37, 54);
            this.btnSavedOfferings.BackColor = Color.White;
            this.btnSavedOfferings.FlatStyle = FlatStyle.Flat;
            this.btnSavedOfferings.UseVisualStyleBackColor = false;
            this.btnSavedOfferings.Cursor = Cursors.Hand;
            this.btnSavedOfferings.UseMnemonic = false;
            this.btnSavedOfferings.Anchor = AnchorStyles.Top | AnchorStyles.Left;

            // pageOfferings
            this.pageOfferings.Name = "pageOfferings";
            this.pageOfferings.Location = new Point(0, 0);
            this.pageOfferings.Size = new Size(860, 650);
            this.pageOfferings.BackColor = Color.FromArgb(241, 245, 248);
            this.pageOfferings.Dock = DockStyle.Fill;
            this.pageOfferings.AutoScroll = true;
            this.pageOfferings.Visible = false;

            // pageOfferingsTitle
            this.pageOfferingsTitle.Name = "pageOfferingsTitle";
            this.pageOfferingsTitle.Location = new Point(0, 0);
            this.pageOfferingsTitle.Size = new Size(850, 44);
            this.pageOfferingsTitle.Text = "Semester offerings";
            this.pageOfferingsTitle.Font = new Font("Segoe UI", 32F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.pageOfferingsTitle.ForeColor = Color.FromArgb(23, 37, 54);
            this.pageOfferingsTitle.AutoSize = false;
            this.pageOfferingsTitle.UseMnemonic = false;
            this.pageOfferingsTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            // pageOfferingsSubtitle
            this.pageOfferingsSubtitle.Name = "pageOfferingsSubtitle";
            this.pageOfferingsSubtitle.Location = new Point(0, 48);
            this.pageOfferingsSubtitle.Size = new Size(850, 30);
            this.pageOfferingsSubtitle.Text = "Review course availability and set offerings for a semester.";
            this.pageOfferingsSubtitle.Font = new Font("Segoe UI", 15F, FontStyle.Regular, GraphicsUnit.Pixel);
            this.pageOfferingsSubtitle.ForeColor = Color.FromArgb(88, 103, 122);
            this.pageOfferingsSubtitle.AutoSize = false;
            this.pageOfferingsSubtitle.UseMnemonic = false;
            this.pageOfferingsSubtitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            // gridOfferings
            this.gridOfferings.Name = "gridOfferings";
            this.gridOfferings.Location = new Point(0, 90);
            this.gridOfferings.Size = new Size(860, 260);
            this.gridOfferings.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.gridOfferings.BackgroundColor = Color.White;
            this.gridOfferings.BorderStyle = BorderStyle.FixedSingle;
            this.gridOfferings.ReadOnly = true;
            this.gridOfferings.AllowUserToAddRows = false;
            this.gridOfferings.AllowUserToDeleteRows = false;
            this.gridOfferings.AllowUserToResizeRows = false;
            this.gridOfferings.AutoGenerateColumns = false;
            this.gridOfferings.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.gridOfferings.ScrollBars = ScrollBars.Vertical;
            this.gridOfferings.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.gridOfferings.MultiSelect = false;
            this.gridOfferings.RowHeadersVisible = false;
            this.gridOfferings.ColumnHeadersHeight = 38;
            this.gridOfferings.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.gridOfferings.EnableHeadersVisualStyles = false;
            this.gridOfferings.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            this.gridOfferings.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            this.gridOfferings.GridColor = Color.FromArgb(215, 222, 227);
            this.gridOfferings.Font = new Font("Segoe UI", 13F, FontStyle.Regular, GraphicsUnit.Pixel);

            // gridOfferingsCourseOfferingID
            this.gridOfferingsCourseOfferingID.DataPropertyName = "CourseOfferingID";
            this.gridOfferingsCourseOfferingID.HeaderText = "";
            this.gridOfferingsCourseOfferingID.Name = "gridOfferingsCourseOfferingID";
            this.gridOfferingsCourseOfferingID.FillWeight = 10F;
            this.gridOfferingsCourseOfferingID.Visible = false;

            // gridOfferingsCourse
            this.gridOfferingsCourse.DataPropertyName = "Course";
            this.gridOfferingsCourse.HeaderText = "COURSE";
            this.gridOfferingsCourse.Name = "gridOfferingsCourse";
            this.gridOfferingsCourse.FillWeight = 42F;
            this.gridOfferingsCourse.Visible = true;

            // gridOfferingsAcademicYear
            this.gridOfferingsAcademicYear.DataPropertyName = "AcademicYear";
            this.gridOfferingsAcademicYear.HeaderText = "ACADEMIC YEAR";
            this.gridOfferingsAcademicYear.Name = "gridOfferingsAcademicYear";
            this.gridOfferingsAcademicYear.FillWeight = 22F;
            this.gridOfferingsAcademicYear.Visible = true;

            // gridOfferingsSemester
            this.gridOfferingsSemester.DataPropertyName = "Semester";
            this.gridOfferingsSemester.HeaderText = "SEMESTER";
            this.gridOfferingsSemester.Name = "gridOfferingsSemester";
            this.gridOfferingsSemester.FillWeight = 20F;
            this.gridOfferingsSemester.Visible = true;

            // gridOfferingsAvailability
            this.gridOfferingsAvailability.DataPropertyName = "Availability";
            this.gridOfferingsAvailability.HeaderText = "AVAILABILITY";
            this.gridOfferingsAvailability.Name = "gridOfferingsAvailability";
            this.gridOfferingsAvailability.FillWeight = 16F;
            this.gridOfferingsAvailability.Visible = true;

            // btnNewOffering
            this.btnNewOffering.Name = "btnNewOffering";
            this.btnNewOffering.Location = new Point(0, 366);
            this.btnNewOffering.Size = new Size(185, 42);
            this.btnNewOffering.Text = "Set semester offering";
            this.btnNewOffering.Font = new Font("Segoe UI", 13F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.btnNewOffering.ForeColor = Color.White;
            this.btnNewOffering.BackColor = Color.FromArgb(8, 106, 98);
            this.btnNewOffering.FlatStyle = FlatStyle.Flat;
            this.btnNewOffering.UseVisualStyleBackColor = false;
            this.btnNewOffering.Cursor = Cursors.Hand;
            this.btnNewOffering.UseMnemonic = false;
            this.btnNewOffering.Anchor = AnchorStyles.Top | AnchorStyles.Left;

            // btnEditOffering
            this.btnEditOffering.Name = "btnEditOffering";
            this.btnEditOffering.Location = new Point(195, 366);
            this.btnEditOffering.Size = new Size(142, 42);
            this.btnEditOffering.Text = "Edit selected";
            this.btnEditOffering.Font = new Font("Segoe UI", 13F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.btnEditOffering.ForeColor = Color.FromArgb(23, 37, 54);
            this.btnEditOffering.BackColor = Color.White;
            this.btnEditOffering.FlatStyle = FlatStyle.Flat;
            this.btnEditOffering.UseVisualStyleBackColor = false;
            this.btnEditOffering.Cursor = Cursors.Hand;
            this.btnEditOffering.UseMnemonic = false;
            this.btnEditOffering.Anchor = AnchorStyles.Top | AnchorStyles.Left;

            // btnDeleteOffering
            this.btnDeleteOffering.Name = "btnDeleteOffering";
            this.btnDeleteOffering.Location = new Point(347, 366);
            this.btnDeleteOffering.Size = new Size(145, 42);
            this.btnDeleteOffering.Text = "Remove offering";
            this.btnDeleteOffering.Font = new Font("Segoe UI", 13F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.btnDeleteOffering.ForeColor = Color.FromArgb(23, 37, 54);
            this.btnDeleteOffering.BackColor = Color.White;
            this.btnDeleteOffering.FlatStyle = FlatStyle.Flat;
            this.btnDeleteOffering.UseVisualStyleBackColor = false;
            this.btnDeleteOffering.Cursor = Cursors.Hand;
            this.btnDeleteOffering.UseMnemonic = false;
            this.btnDeleteOffering.Anchor = AnchorStyles.Top | AnchorStyles.Left;

            // lblOfferingStatus
            this.lblOfferingStatus.Name = "lblOfferingStatus";
            this.lblOfferingStatus.Location = new Point(0, 422);
            this.lblOfferingStatus.Size = new Size(850, 30);
            this.lblOfferingStatus.Text = "No semester offerings loaded.";
            this.lblOfferingStatus.Font = new Font("Segoe UI", 13F, FontStyle.Regular, GraphicsUnit.Pixel);
            this.lblOfferingStatus.ForeColor = Color.FromArgb(88, 103, 122);
            this.lblOfferingStatus.AutoSize = false;
            this.lblOfferingStatus.UseMnemonic = false;
            this.lblOfferingStatus.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            // pageOfferingEditor
            this.pageOfferingEditor.Name = "pageOfferingEditor";
            this.pageOfferingEditor.Location = new Point(0, 0);
            this.pageOfferingEditor.Size = new Size(860, 650);
            this.pageOfferingEditor.BackColor = Color.FromArgb(241, 245, 248);
            this.pageOfferingEditor.Dock = DockStyle.Fill;
            this.pageOfferingEditor.AutoScroll = true;
            this.pageOfferingEditor.Visible = false;

            // pageOfferingEditorTitle
            this.pageOfferingEditorTitle.Name = "pageOfferingEditorTitle";
            this.pageOfferingEditorTitle.Location = new Point(0, 0);
            this.pageOfferingEditorTitle.Size = new Size(850, 44);
            this.pageOfferingEditorTitle.Text = "Set semester offering";
            this.pageOfferingEditorTitle.Font = new Font("Segoe UI", 32F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.pageOfferingEditorTitle.ForeColor = Color.FromArgb(23, 37, 54);
            this.pageOfferingEditorTitle.AutoSize = false;
            this.pageOfferingEditorTitle.UseMnemonic = false;
            this.pageOfferingEditorTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            // pageOfferingEditorSubtitle
            this.pageOfferingEditorSubtitle.Name = "pageOfferingEditorSubtitle";
            this.pageOfferingEditorSubtitle.Location = new Point(0, 48);
            this.pageOfferingEditorSubtitle.Size = new Size(850, 30);
            this.pageOfferingEditorSubtitle.Text = "Choose when the course appears in the student planner.";
            this.pageOfferingEditorSubtitle.Font = new Font("Segoe UI", 15F, FontStyle.Regular, GraphicsUnit.Pixel);
            this.pageOfferingEditorSubtitle.ForeColor = Color.FromArgb(88, 103, 122);
            this.pageOfferingEditorSubtitle.AutoSize = false;
            this.pageOfferingEditorSubtitle.UseMnemonic = false;
            this.pageOfferingEditorSubtitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            // cardOfferingEditor
            this.cardOfferingEditor.Name = "cardOfferingEditor";
            this.cardOfferingEditor.Location = new Point(0, 90);
            this.cardOfferingEditor.Size = new Size(860, 212);
            this.cardOfferingEditor.BackColor = Color.White;
            this.cardOfferingEditor.BorderStyle = BorderStyle.FixedSingle;
            this.cardOfferingEditor.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            // lblOfferingDetails
            this.lblOfferingDetails.Name = "lblOfferingDetails";
            this.lblOfferingDetails.Location = new Point(16, 12);
            this.lblOfferingDetails.Size = new Size(828, 26);
            this.lblOfferingDetails.Text = "Offering details";
            this.lblOfferingDetails.Font = new Font("Segoe UI", 17F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.lblOfferingDetails.ForeColor = Color.FromArgb(23, 37, 54);
            this.lblOfferingDetails.AutoSize = false;
            this.lblOfferingDetails.UseMnemonic = false;
            this.lblOfferingDetails.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            // tableOfferingFields
            this.tableOfferingFields.Name = "tableOfferingFields";
            this.tableOfferingFields.Location = new Point(16, 46);
            this.tableOfferingFields.Size = new Size(826, 152);
            this.tableOfferingFields.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.tableOfferingFields.ColumnCount = 2;
            this.tableOfferingFields.RowCount = 2;
            this.tableOfferingFields.Margin = new Padding(0);
            this.tableOfferingFields.Padding = new Padding(0);
            this.tableOfferingFields.GrowStyle = TableLayoutPanelGrowStyle.FixedSize;

            // cmbOfferingCourseField
            this.cmbOfferingCourseField.Name = "cmbOfferingCourseField";
            this.cmbOfferingCourseField.Location = new Point(0, 0);
            this.cmbOfferingCourseField.Size = new Size(826, 64);
            this.cmbOfferingCourseField.Dock = DockStyle.Fill;
            this.cmbOfferingCourseField.Margin = new Padding(0, 0, 0, 8);

            // cmbOfferingCourseLabel
            this.cmbOfferingCourseLabel.Name = "cmbOfferingCourseLabel";
            this.cmbOfferingCourseLabel.Location = new Point(0, 0);
            this.cmbOfferingCourseLabel.Size = new Size(819, 20);
            this.cmbOfferingCourseLabel.Text = "Course";
            this.cmbOfferingCourseLabel.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.cmbOfferingCourseLabel.ForeColor = Color.FromArgb(23, 37, 54);
            this.cmbOfferingCourseLabel.AutoSize = false;
            this.cmbOfferingCourseLabel.UseMnemonic = false;
            this.cmbOfferingCourseLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            // cmbOfferingCourse
            this.cmbOfferingCourse.Name = "cmbOfferingCourse";
            this.cmbOfferingCourse.Location = new Point(0, 23);
            this.cmbOfferingCourse.Size = new Size(819, 35);
            this.cmbOfferingCourse.Font = new Font("Segoe UI", 13F, FontStyle.Regular, GraphicsUnit.Pixel);
            this.cmbOfferingCourse.ForeColor = Color.FromArgb(23, 37, 54);
            this.cmbOfferingCourse.BackColor = Color.FromArgb(238, 242, 246);
            this.cmbOfferingCourse.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.cmbOfferingCourse.TabIndex = 0;
            this.cmbOfferingCourse.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbOfferingCourse.FlatStyle = FlatStyle.Flat;
            this.cmbOfferingCourse.IntegralHeight = false;
            this.cmbOfferingCourse.DropDownHeight = 240;

            // cmbAcademicYearField
            this.cmbAcademicYearField.Name = "cmbAcademicYearField";
            this.cmbAcademicYearField.Location = new Point(0, 0);
            this.cmbAcademicYearField.Size = new Size(405, 64);
            this.cmbAcademicYearField.Dock = DockStyle.Fill;
            this.cmbAcademicYearField.Margin = new Padding(0, 0, 9, 8);

            // cmbAcademicYearLabel
            this.cmbAcademicYearLabel.Name = "cmbAcademicYearLabel";
            this.cmbAcademicYearLabel.Location = new Point(0, 0);
            this.cmbAcademicYearLabel.Size = new Size(398, 20);
            this.cmbAcademicYearLabel.Text = "Academic year";
            this.cmbAcademicYearLabel.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.cmbAcademicYearLabel.ForeColor = Color.FromArgb(23, 37, 54);
            this.cmbAcademicYearLabel.AutoSize = false;
            this.cmbAcademicYearLabel.UseMnemonic = false;
            this.cmbAcademicYearLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            // cmbAcademicYear
            this.cmbAcademicYear.Name = "cmbAcademicYear";
            this.cmbAcademicYear.Location = new Point(0, 23);
            this.cmbAcademicYear.Size = new Size(398, 35);
            this.cmbAcademicYear.Font = new Font("Segoe UI", 13F, FontStyle.Regular, GraphicsUnit.Pixel);
            this.cmbAcademicYear.ForeColor = Color.FromArgb(23, 37, 54);
            this.cmbAcademicYear.BackColor = Color.FromArgb(238, 242, 246);
            this.cmbAcademicYear.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.cmbAcademicYear.TabIndex = 0;
            this.cmbAcademicYear.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbAcademicYear.FlatStyle = FlatStyle.Flat;
            this.cmbAcademicYear.IntegralHeight = false;
            this.cmbAcademicYear.DropDownHeight = 240;

            // cmbOfferingSemesterField
            this.cmbOfferingSemesterField.Name = "cmbOfferingSemesterField";
            this.cmbOfferingSemesterField.Location = new Point(0, 0);
            this.cmbOfferingSemesterField.Size = new Size(405, 64);
            this.cmbOfferingSemesterField.Dock = DockStyle.Fill;
            this.cmbOfferingSemesterField.Margin = new Padding(0, 0, 0, 8);

            // cmbOfferingSemesterLabel
            this.cmbOfferingSemesterLabel.Name = "cmbOfferingSemesterLabel";
            this.cmbOfferingSemesterLabel.Location = new Point(0, 0);
            this.cmbOfferingSemesterLabel.Size = new Size(398, 20);
            this.cmbOfferingSemesterLabel.Text = "Semester";
            this.cmbOfferingSemesterLabel.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.cmbOfferingSemesterLabel.ForeColor = Color.FromArgb(23, 37, 54);
            this.cmbOfferingSemesterLabel.AutoSize = false;
            this.cmbOfferingSemesterLabel.UseMnemonic = false;
            this.cmbOfferingSemesterLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            // cmbOfferingSemester
            this.cmbOfferingSemester.Name = "cmbOfferingSemester";
            this.cmbOfferingSemester.Location = new Point(0, 23);
            this.cmbOfferingSemester.Size = new Size(398, 35);
            this.cmbOfferingSemester.Font = new Font("Segoe UI", 13F, FontStyle.Regular, GraphicsUnit.Pixel);
            this.cmbOfferingSemester.ForeColor = Color.FromArgb(23, 37, 54);
            this.cmbOfferingSemester.BackColor = Color.FromArgb(238, 242, 246);
            this.cmbOfferingSemester.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.cmbOfferingSemester.TabIndex = 0;
            this.cmbOfferingSemester.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbOfferingSemester.FlatStyle = FlatStyle.Flat;
            this.cmbOfferingSemester.IntegralHeight = false;
            this.cmbOfferingSemester.DropDownHeight = 240;

            // btnSaveOffering
            this.btnSaveOffering.Name = "btnSaveOffering";
            this.btnSaveOffering.Location = new Point(0, 318);
            this.btnSaveOffering.Size = new Size(155, 42);
            this.btnSaveOffering.Text = "Save offering";
            this.btnSaveOffering.Font = new Font("Segoe UI", 13F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.btnSaveOffering.ForeColor = Color.White;
            this.btnSaveOffering.BackColor = Color.FromArgb(8, 106, 98);
            this.btnSaveOffering.FlatStyle = FlatStyle.Flat;
            this.btnSaveOffering.UseVisualStyleBackColor = false;
            this.btnSaveOffering.Cursor = Cursors.Hand;
            this.btnSaveOffering.UseMnemonic = false;
            this.btnSaveOffering.Anchor = AnchorStyles.Top | AnchorStyles.Left;

            // btnCancelOffering
            this.btnCancelOffering.Name = "btnCancelOffering";
            this.btnCancelOffering.Location = new Point(165, 318);
            this.btnCancelOffering.Size = new Size(110, 42);
            this.btnCancelOffering.Text = "Cancel";
            this.btnCancelOffering.Font = new Font("Segoe UI", 13F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.btnCancelOffering.ForeColor = Color.FromArgb(23, 37, 54);
            this.btnCancelOffering.BackColor = Color.White;
            this.btnCancelOffering.FlatStyle = FlatStyle.Flat;
            this.btnCancelOffering.UseVisualStyleBackColor = false;
            this.btnCancelOffering.Cursor = Cursors.Hand;
            this.btnCancelOffering.UseMnemonic = false;
            this.btnCancelOffering.Anchor = AnchorStyles.Top | AnchorStyles.Left;

            // pageOfferingSaved
            this.pageOfferingSaved.Name = "pageOfferingSaved";
            this.pageOfferingSaved.Location = new Point(0, 0);
            this.pageOfferingSaved.Size = new Size(860, 650);
            this.pageOfferingSaved.BackColor = Color.FromArgb(241, 245, 248);
            this.pageOfferingSaved.Dock = DockStyle.Fill;
            this.pageOfferingSaved.AutoScroll = true;
            this.pageOfferingSaved.Visible = false;

            // pageOfferingSavedTitle
            this.pageOfferingSavedTitle.Name = "pageOfferingSavedTitle";
            this.pageOfferingSavedTitle.Location = new Point(0, 0);
            this.pageOfferingSavedTitle.Size = new Size(850, 44);
            this.pageOfferingSavedTitle.Text = "Offering saved";
            this.pageOfferingSavedTitle.Font = new Font("Segoe UI", 32F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.pageOfferingSavedTitle.ForeColor = Color.FromArgb(23, 37, 54);
            this.pageOfferingSavedTitle.AutoSize = false;
            this.pageOfferingSavedTitle.UseMnemonic = false;
            this.pageOfferingSavedTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            // pageOfferingSavedSubtitle
            this.pageOfferingSavedSubtitle.Name = "pageOfferingSavedSubtitle";
            this.pageOfferingSavedSubtitle.Location = new Point(0, 48);
            this.pageOfferingSavedSubtitle.Size = new Size(850, 30);
            this.pageOfferingSavedSubtitle.Text = "Semester offerings";
            this.pageOfferingSavedSubtitle.Font = new Font("Segoe UI", 15F, FontStyle.Regular, GraphicsUnit.Pixel);
            this.pageOfferingSavedSubtitle.ForeColor = Color.FromArgb(88, 103, 122);
            this.pageOfferingSavedSubtitle.AutoSize = false;
            this.pageOfferingSavedSubtitle.UseMnemonic = false;
            this.pageOfferingSavedSubtitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            // pageOfferingSavedBanner
            this.pageOfferingSavedBanner.Name = "pageOfferingSavedBanner";
            this.pageOfferingSavedBanner.Location = new Point(0, 90);
            this.pageOfferingSavedBanner.Size = new Size(860, 96);
            this.pageOfferingSavedBanner.BackColor = Color.FromArgb(220, 242, 233);
            this.pageOfferingSavedBanner.BorderStyle = BorderStyle.FixedSingle;
            this.pageOfferingSavedBanner.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            // pageOfferingSavedBannerTitle
            this.pageOfferingSavedBannerTitle.Name = "pageOfferingSavedBannerTitle";
            this.pageOfferingSavedBannerTitle.Location = new Point(14, 13);
            this.pageOfferingSavedBannerTitle.Size = new Size(830, 24);
            this.pageOfferingSavedBannerTitle.Text = "Semester offering updated";
            this.pageOfferingSavedBannerTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.pageOfferingSavedBannerTitle.ForeColor = Color.FromArgb(23, 37, 54);
            this.pageOfferingSavedBannerTitle.AutoSize = false;
            this.pageOfferingSavedBannerTitle.UseMnemonic = false;
            this.pageOfferingSavedBannerTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            // pageOfferingSavedDetail
            this.pageOfferingSavedDetail.Name = "pageOfferingSavedDetail";
            this.pageOfferingSavedDetail.Location = new Point(14, 41);
            this.pageOfferingSavedDetail.Size = new Size(830, 42);
            this.pageOfferingSavedDetail.Text = "The course is offered in the selected semester. Eligibility still depends on academic rules.";
            this.pageOfferingSavedDetail.Font = new Font("Segoe UI", 13F, FontStyle.Regular, GraphicsUnit.Pixel);
            this.pageOfferingSavedDetail.ForeColor = Color.FromArgb(23, 37, 54);
            this.pageOfferingSavedDetail.AutoSize = false;
            this.pageOfferingSavedDetail.UseMnemonic = false;
            this.pageOfferingSavedDetail.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            // btnBackOfferings
            this.btnBackOfferings.Name = "btnBackOfferings";
            this.btnBackOfferings.Location = new Point(0, 202);
            this.btnBackOfferings.Size = new Size(175, 42);
            this.btnBackOfferings.Text = "Back to offerings";
            this.btnBackOfferings.Font = new Font("Segoe UI", 13F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.btnBackOfferings.ForeColor = Color.White;
            this.btnBackOfferings.BackColor = Color.FromArgb(8, 106, 98);
            this.btnBackOfferings.FlatStyle = FlatStyle.Flat;
            this.btnBackOfferings.UseVisualStyleBackColor = false;
            this.btnBackOfferings.Cursor = Cursors.Hand;
            this.btnBackOfferings.UseMnemonic = false;
            this.btnBackOfferings.Anchor = AnchorStyles.Top | AnchorStyles.Left;

            this.gridCatalog.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(232, 239, 245);
            this.gridCatalog.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(88, 103, 122);
            this.gridCatalog.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.gridCatalog.DefaultCellStyle.ForeColor = Color.FromArgb(23, 37, 54);
            this.gridCatalog.DefaultCellStyle.SelectionBackColor = Color.FromArgb(220, 238, 236);
            this.gridCatalog.DefaultCellStyle.SelectionForeColor = Color.FromArgb(23, 37, 54);
            this.gridCatalog.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 251);
            this.gridCatalog.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            this.gridCatalog.RowTemplate.Height = 52;
            this.gridCatalog.Columns.Add(this.gridCatalogCourseID);
            this.gridCatalog.Columns.Add(this.gridCatalogCourse);
            this.gridCatalog.Columns.Add(this.gridCatalogSpecialization);
            this.gridCatalog.Columns.Add(this.gridCatalogPrerequisites);
            this.gridCatalog.Columns.Add(this.gridCatalogCorequisites);
            this.gridCatalog.Columns.Add(this.gridCatalogOffering);
            this.btnEditCourse.FlatAppearance.BorderSize = 0;
            this.btnEditCourse.FlatAppearance.BorderColor = Color.FromArgb(8, 106, 98);
            this.btnEditCourse.FlatAppearance.MouseOverBackColor = Color.FromArgb(6, 91, 84);
            this.btnDeleteCourse.FlatAppearance.BorderSize = 1;
            this.btnDeleteCourse.FlatAppearance.BorderColor = Color.FromArgb(215, 222, 227);
            this.btnDeleteCourse.FlatAppearance.MouseOverBackColor = Color.FromArgb(232, 239, 245);
            this.btnNewCourse.FlatAppearance.BorderSize = 0;
            this.btnNewCourse.FlatAppearance.BorderColor = Color.FromArgb(8, 106, 98);
            this.btnNewCourse.FlatAppearance.MouseOverBackColor = Color.FromArgb(6, 91, 84);
            this.btnCatalogOfferings.FlatAppearance.BorderSize = 1;
            this.btnCatalogOfferings.FlatAppearance.BorderColor = Color.FromArgb(215, 222, 227);
            this.btnCatalogOfferings.FlatAppearance.MouseOverBackColor = Color.FromArgb(232, 239, 245);
            this.tableCourseFields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            this.tableCourseFields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            this.tableCourseFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 76F));
            this.tableCourseFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 110F));
            this.tableCourseFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 131F));
            this.tableCourseFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 95F));
            this.btnSaveCourse.FlatAppearance.BorderSize = 0;
            this.btnSaveCourse.FlatAppearance.BorderColor = Color.FromArgb(8, 106, 98);
            this.btnSaveCourse.FlatAppearance.MouseOverBackColor = Color.FromArgb(6, 91, 84);
            this.btnCancelCourse.FlatAppearance.BorderSize = 1;
            this.btnCancelCourse.FlatAppearance.BorderColor = Color.FromArgb(215, 222, 227);
            this.btnCancelCourse.FlatAppearance.MouseOverBackColor = Color.FromArgb(232, 239, 245);
            this.btnBackCatalog.FlatAppearance.BorderSize = 0;
            this.btnBackCatalog.FlatAppearance.BorderColor = Color.FromArgb(8, 106, 98);
            this.btnBackCatalog.FlatAppearance.MouseOverBackColor = Color.FromArgb(6, 91, 84);
            this.btnSavedOfferings.FlatAppearance.BorderSize = 1;
            this.btnSavedOfferings.FlatAppearance.BorderColor = Color.FromArgb(215, 222, 227);
            this.btnSavedOfferings.FlatAppearance.MouseOverBackColor = Color.FromArgb(232, 239, 245);
            this.gridOfferings.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(232, 239, 245);
            this.gridOfferings.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(88, 103, 122);
            this.gridOfferings.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.gridOfferings.DefaultCellStyle.ForeColor = Color.FromArgb(23, 37, 54);
            this.gridOfferings.DefaultCellStyle.SelectionBackColor = Color.FromArgb(220, 238, 236);
            this.gridOfferings.DefaultCellStyle.SelectionForeColor = Color.FromArgb(23, 37, 54);
            this.gridOfferings.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 251);
            this.gridOfferings.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            this.gridOfferings.RowTemplate.Height = 52;
            this.gridOfferings.Columns.Add(this.gridOfferingsCourseOfferingID);
            this.gridOfferings.Columns.Add(this.gridOfferingsCourse);
            this.gridOfferings.Columns.Add(this.gridOfferingsAcademicYear);
            this.gridOfferings.Columns.Add(this.gridOfferingsSemester);
            this.gridOfferings.Columns.Add(this.gridOfferingsAvailability);
            this.btnNewOffering.FlatAppearance.BorderSize = 0;
            this.btnNewOffering.FlatAppearance.BorderColor = Color.FromArgb(8, 106, 98);
            this.btnNewOffering.FlatAppearance.MouseOverBackColor = Color.FromArgb(6, 91, 84);
            this.btnEditOffering.FlatAppearance.BorderSize = 1;
            this.btnEditOffering.FlatAppearance.BorderColor = Color.FromArgb(215, 222, 227);
            this.btnEditOffering.FlatAppearance.MouseOverBackColor = Color.FromArgb(232, 239, 245);
            this.btnDeleteOffering.FlatAppearance.BorderSize = 1;
            this.btnDeleteOffering.FlatAppearance.BorderColor = Color.FromArgb(215, 222, 227);
            this.btnDeleteOffering.FlatAppearance.MouseOverBackColor = Color.FromArgb(232, 239, 245);
            this.tableOfferingFields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            this.tableOfferingFields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            this.tableOfferingFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 76F));
            this.tableOfferingFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 76F));
            this.btnSaveOffering.FlatAppearance.BorderSize = 0;
            this.btnSaveOffering.FlatAppearance.BorderColor = Color.FromArgb(8, 106, 98);
            this.btnSaveOffering.FlatAppearance.MouseOverBackColor = Color.FromArgb(6, 91, 84);
            this.btnCancelOffering.FlatAppearance.BorderSize = 1;
            this.btnCancelOffering.FlatAppearance.BorderColor = Color.FromArgb(215, 222, 227);
            this.btnCancelOffering.FlatAppearance.MouseOverBackColor = Color.FromArgb(232, 239, 245);
            this.btnBackOfferings.FlatAppearance.BorderSize = 0;
            this.btnBackOfferings.FlatAppearance.BorderColor = Color.FromArgb(8, 106, 98);
            this.btnBackOfferings.FlatAppearance.MouseOverBackColor = Color.FromArgb(6, 91, 84);
            this.Controls.Add(this.pageCatalog);
            this.pageCatalog.Controls.Add(this.pageCatalogTitle);
            this.pageCatalog.Controls.Add(this.pageCatalogSubtitle);
            this.pageCatalog.Controls.Add(this.gridCatalog);
            this.pageCatalog.Controls.Add(this.cardCourseSelection);
            this.cardCourseSelection.Controls.Add(this.lblSelectedTitle);
            this.cardCourseSelection.Controls.Add(this.tableSelectedRules);
            this.tableSelectedRules.Controls.Add(this.lblSelectedRules, 0, 0);
            this.tableSelectedRules.Controls.Add(this.lblSelectedCorequisites, 1, 0);
            this.tableSelectedRules.Controls.Add(this.lblSelectedOffering, 2, 0);
            this.cardCourseSelection.Controls.Add(this.btnEditCourse);
            this.cardCourseSelection.Controls.Add(this.btnDeleteCourse);
            this.pageCatalog.Controls.Add(this.btnNewCourse);
            this.pageCatalog.Controls.Add(this.btnCatalogOfferings);
            this.pageCatalog.Controls.Add(this.lblCatalogStatus);
            this.Controls.Add(this.pageCourseEditor);
            this.pageCourseEditor.Controls.Add(this.pageCourseEditorTitle);
            this.pageCourseEditor.Controls.Add(this.pageCourseEditorSubtitle);
            this.pageCourseEditor.Controls.Add(this.cardCourseEditor);
            this.cardCourseEditor.Controls.Add(this.lblCourseDetails);
            this.cardCourseEditor.Controls.Add(this.tableCourseFields);
            this.tableCourseFields.Controls.Add(this.txtCourseCodeField, 0, 0);
            this.txtCourseCodeField.Controls.Add(this.txtCourseCodeLabel);
            this.txtCourseCodeField.Controls.Add(this.txtCourseCode);
            this.tableCourseFields.Controls.Add(this.txtCourseTitleField, 1, 0);
            this.txtCourseTitleField.Controls.Add(this.txtCourseTitleLabel);
            this.txtCourseTitleField.Controls.Add(this.txtCourseTitle);
            this.tableCourseFields.Controls.Add(this.numCreditsField, 0, 1);
            this.numCreditsField.Controls.Add(this.numCreditsLabel);
            this.numCreditsField.Controls.Add(this.numCredits);
            this.tableCourseFields.Controls.Add(this.listCourseSpecializationsField, 1, 1);
            this.listCourseSpecializationsField.Controls.Add(this.listCourseSpecializationsLabel);
            this.listCourseSpecializationsField.Controls.Add(this.listCourseSpecializations);
            this.tableCourseFields.Controls.Add(this.listPrerequisitesField, 0, 2);
            this.listPrerequisitesField.Controls.Add(this.listPrerequisitesLabel);
            this.listPrerequisitesField.Controls.Add(this.listPrerequisites);
            this.tableCourseFields.Controls.Add(this.listCorequisitesField, 1, 2);
            this.listCorequisitesField.Controls.Add(this.listCorequisitesLabel);
            this.listCorequisitesField.Controls.Add(this.listCorequisites);
            this.tableCourseFields.Controls.Add(this.cmbCourseCategoryField, 0, 3);
            this.cmbCourseCategoryField.Controls.Add(this.cmbCourseCategoryLabel);
            this.cmbCourseCategoryField.Controls.Add(this.cmbCourseCategory);
            this.tableCourseFields.Controls.Add(this.txtCourseDescriptionField, 1, 3);
            this.txtCourseDescriptionField.Controls.Add(this.txtCourseDescriptionLabel);
            this.txtCourseDescriptionField.Controls.Add(this.txtCourseDescription);
            this.pageCourseEditor.Controls.Add(this.btnSaveCourse);
            this.pageCourseEditor.Controls.Add(this.btnCancelCourse);
            this.Controls.Add(this.pageCourseSaved);
            this.pageCourseSaved.Controls.Add(this.pageCourseSavedTitle);
            this.pageCourseSaved.Controls.Add(this.pageCourseSavedSubtitle);
            this.pageCourseSaved.Controls.Add(this.pageCourseSavedBanner);
            this.pageCourseSavedBanner.Controls.Add(this.pageCourseSavedBannerTitle);
            this.pageCourseSavedBanner.Controls.Add(this.pageCourseSavedDetail);
            this.pageCourseSaved.Controls.Add(this.btnBackCatalog);
            this.pageCourseSaved.Controls.Add(this.btnSavedOfferings);
            this.Controls.Add(this.pageOfferings);
            this.pageOfferings.Controls.Add(this.pageOfferingsTitle);
            this.pageOfferings.Controls.Add(this.pageOfferingsSubtitle);
            this.pageOfferings.Controls.Add(this.gridOfferings);
            this.pageOfferings.Controls.Add(this.btnNewOffering);
            this.pageOfferings.Controls.Add(this.btnEditOffering);
            this.pageOfferings.Controls.Add(this.btnDeleteOffering);
            this.pageOfferings.Controls.Add(this.lblOfferingStatus);
            this.Controls.Add(this.pageOfferingEditor);
            this.pageOfferingEditor.Controls.Add(this.pageOfferingEditorTitle);
            this.pageOfferingEditor.Controls.Add(this.pageOfferingEditorSubtitle);
            this.pageOfferingEditor.Controls.Add(this.cardOfferingEditor);
            this.cardOfferingEditor.Controls.Add(this.lblOfferingDetails);
            this.cardOfferingEditor.Controls.Add(this.tableOfferingFields);
            this.tableOfferingFields.Controls.Add(this.cmbOfferingCourseField, 0, 0);
            this.tableOfferingFields.SetColumnSpan(this.cmbOfferingCourseField, 2);
            this.cmbOfferingCourseField.Controls.Add(this.cmbOfferingCourseLabel);
            this.cmbOfferingCourseField.Controls.Add(this.cmbOfferingCourse);
            this.tableOfferingFields.Controls.Add(this.cmbAcademicYearField, 0, 1);
            this.cmbAcademicYearField.Controls.Add(this.cmbAcademicYearLabel);
            this.cmbAcademicYearField.Controls.Add(this.cmbAcademicYear);
            this.tableOfferingFields.Controls.Add(this.cmbOfferingSemesterField, 1, 1);
            this.cmbOfferingSemesterField.Controls.Add(this.cmbOfferingSemesterLabel);
            this.cmbOfferingSemesterField.Controls.Add(this.cmbOfferingSemester);
            this.pageOfferingEditor.Controls.Add(this.btnSaveOffering);
            this.pageOfferingEditor.Controls.Add(this.btnCancelOffering);
            this.Controls.Add(this.pageOfferingSaved);
            this.pageOfferingSaved.Controls.Add(this.pageOfferingSavedTitle);
            this.pageOfferingSaved.Controls.Add(this.pageOfferingSavedSubtitle);
            this.pageOfferingSaved.Controls.Add(this.pageOfferingSavedBanner);
            this.pageOfferingSavedBanner.Controls.Add(this.pageOfferingSavedBannerTitle);
            this.pageOfferingSavedBanner.Controls.Add(this.pageOfferingSavedDetail);
            this.pageOfferingSaved.Controls.Add(this.btnBackOfferings);
            ((System.ComponentModel.ISupportInitialize)(this.gridCatalog)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridOfferings)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCredits)).EndInit();
            this.pageOfferingSavedBanner.ResumeLayout(false);
            this.pageOfferingSaved.ResumeLayout(false);
            this.cmbOfferingSemesterField.ResumeLayout(false);
            this.cmbAcademicYearField.ResumeLayout(false);
            this.cmbOfferingCourseField.ResumeLayout(false);
            this.tableOfferingFields.ResumeLayout(false);
            this.cardOfferingEditor.ResumeLayout(false);
            this.pageOfferingEditor.ResumeLayout(false);
            this.pageOfferings.ResumeLayout(false);
            this.pageCourseSavedBanner.ResumeLayout(false);
            this.pageCourseSaved.ResumeLayout(false);
            this.txtCourseDescriptionField.ResumeLayout(false);
            this.cmbCourseCategoryField.ResumeLayout(false);
            this.listCorequisitesField.ResumeLayout(false);
            this.listPrerequisitesField.ResumeLayout(false);
            this.listCourseSpecializationsField.ResumeLayout(false);
            this.numCreditsField.ResumeLayout(false);
            this.txtCourseTitleField.ResumeLayout(false);
            this.txtCourseCodeField.ResumeLayout(false);
            this.tableCourseFields.ResumeLayout(false);
            this.cardCourseEditor.ResumeLayout(false);
            this.pageCourseEditor.ResumeLayout(false);
            this.cardCourseSelection.ResumeLayout(false);
            this.pageCatalog.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private Panel pageCatalog;
        private Label pageCatalogTitle;
        private Label pageCatalogSubtitle;
        private DataGridView gridCatalog;
        private DataGridViewTextBoxColumn gridCatalogCourseID;
        private DataGridViewTextBoxColumn gridCatalogCourse;
        private DataGridViewTextBoxColumn gridCatalogSpecialization;
        private DataGridViewTextBoxColumn gridCatalogPrerequisites;
        private DataGridViewTextBoxColumn gridCatalogCorequisites;
        private DataGridViewTextBoxColumn gridCatalogOffering;
        private Panel cardCourseSelection;
        private Label lblSelectedTitle;
        private TableLayoutPanel tableSelectedRules;
        private Label lblSelectedRules;
        private Label lblSelectedCorequisites;
        private Label lblSelectedOffering;
        private Button btnEditCourse;
        private Button btnDeleteCourse;
        private Button btnNewCourse;
        private Button btnCatalogOfferings;
        private Label lblCatalogStatus;
        private Panel pageCourseEditor;
        private Label pageCourseEditorTitle;
        private Label pageCourseEditorSubtitle;
        private Panel cardCourseEditor;
        private Label lblCourseDetails;
        private TableLayoutPanel tableCourseFields;
        private Panel txtCourseCodeField;
        private Label txtCourseCodeLabel;
        private TextBox txtCourseCode;
        private Panel txtCourseTitleField;
        private Label txtCourseTitleLabel;
        private TextBox txtCourseTitle;
        private Panel numCreditsField;
        private Label numCreditsLabel;
        private NumericUpDown numCredits;
        private Panel listCourseSpecializationsField;
        private Label listCourseSpecializationsLabel;
        private CheckedListBox listCourseSpecializations;
        private Panel listPrerequisitesField;
        private Label listPrerequisitesLabel;
        private CheckedListBox listPrerequisites;
        private Panel listCorequisitesField;
        private Label listCorequisitesLabel;
        private CheckedListBox listCorequisites;
        private Panel cmbCourseCategoryField;
        private Label cmbCourseCategoryLabel;
        private ComboBox cmbCourseCategory;
        private Panel txtCourseDescriptionField;
        private Label txtCourseDescriptionLabel;
        private TextBox txtCourseDescription;
        private Button btnSaveCourse;
        private Button btnCancelCourse;
        private Panel pageCourseSaved;
        private Label pageCourseSavedTitle;
        private Label pageCourseSavedSubtitle;
        private Panel pageCourseSavedBanner;
        private Label pageCourseSavedBannerTitle;
        private Label pageCourseSavedDetail;
        private Button btnBackCatalog;
        private Button btnSavedOfferings;
        private Panel pageOfferings;
        private Label pageOfferingsTitle;
        private Label pageOfferingsSubtitle;
        private DataGridView gridOfferings;
        private DataGridViewTextBoxColumn gridOfferingsCourseOfferingID;
        private DataGridViewTextBoxColumn gridOfferingsCourse;
        private DataGridViewTextBoxColumn gridOfferingsAcademicYear;
        private DataGridViewTextBoxColumn gridOfferingsSemester;
        private DataGridViewTextBoxColumn gridOfferingsAvailability;
        private Button btnNewOffering;
        private Button btnEditOffering;
        private Button btnDeleteOffering;
        private Label lblOfferingStatus;
        private Panel pageOfferingEditor;
        private Label pageOfferingEditorTitle;
        private Label pageOfferingEditorSubtitle;
        private Panel cardOfferingEditor;
        private Label lblOfferingDetails;
        private TableLayoutPanel tableOfferingFields;
        private Panel cmbOfferingCourseField;
        private Label cmbOfferingCourseLabel;
        private ComboBox cmbOfferingCourse;
        private Panel cmbAcademicYearField;
        private Label cmbAcademicYearLabel;
        private ComboBox cmbAcademicYear;
        private Panel cmbOfferingSemesterField;
        private Label cmbOfferingSemesterLabel;
        private ComboBox cmbOfferingSemester;
        private Button btnSaveOffering;
        private Button btnCancelOffering;
        private Panel pageOfferingSaved;
        private Label pageOfferingSavedTitle;
        private Label pageOfferingSavedSubtitle;
        private Panel pageOfferingSavedBanner;
        private Label pageOfferingSavedBannerTitle;
        private Label pageOfferingSavedDetail;
        private Button btnBackOfferings;
    }
}
