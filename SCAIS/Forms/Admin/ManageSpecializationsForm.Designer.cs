using System;
using System.Drawing;
using System.Windows.Forms;

namespace SCAIS
{
    partial class ManageSpecializationsForm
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
            this.pageSpecializations = new Panel();
            this.pageSpecializationsTitle = new Label();
            this.pageSpecializationsSubtitle = new Label();
            this.gridSpecializations = new DataGridView();
            this.gridSpecializationsSpecializationID = new DataGridViewTextBoxColumn();
            this.gridSpecializationsName = new DataGridViewTextBoxColumn();
            this.gridSpecializationsStructure = new DataGridViewTextBoxColumn();
            this.btnOpenCurriculum = new Button();
            this.btnEditFromList = new Button();
            this.btnAddTrack = new Button();
            this.btnEditTrack = new Button();
            this.btnRemoveTrack = new Button();
            this.lblSpecializationStatus = new Label();
            this.pageCurriculum = new Panel();
            this.pageCurriculumTitle = new Label();
            this.pageCurriculumSubtitle = new Label();
            this.flowCurriculum = new FlowLayoutPanel();
            this.lblCurriculumEmpty = new Label();
            this.btnEditCurriculum = new Button();
            this.btnAllSpecializations = new Button();
            this.pageCurriculumEditor = new Panel();
            this.pageCurriculumEditorTitle = new Label();
            this.pageCurriculumEditorSubtitle = new Label();
            this.cardCurriculumEditor = new Panel();
            this.lblCurriculumEntry = new Label();
            this.tableCurriculumFields = new TableLayoutPanel();
            this.cmbCurriculumSpecializationField = new Panel();
            this.cmbCurriculumSpecializationLabel = new Label();
            this.cmbCurriculumSpecialization = new ComboBox();
            this.cmbCurriculumCourseField = new Panel();
            this.cmbCurriculumCourseLabel = new Label();
            this.cmbCurriculumCourse = new ComboBox();
            this.cmbRequirementCategoryField = new Panel();
            this.cmbRequirementCategoryLabel = new Label();
            this.cmbRequirementCategory = new ComboBox();
            this.cmbRecommendedTermField = new Panel();
            this.cmbRecommendedTermLabel = new Label();
            this.cmbRecommendedTerm = new ComboBox();
            this.cmbPrecedingCourseField = new Panel();
            this.cmbPrecedingCourseLabel = new Label();
            this.cmbPrecedingCourse = new ComboBox();
            this.lblCurriculumSchema = new Label();
            this.btnSaveCurriculum = new Button();
            this.btnCancelCurriculum = new Button();
            this.btnRemoveCurriculumEntry = new Button();
            this.pageCurriculumSaved = new Panel();
            this.pageCurriculumSavedTitle = new Label();
            this.pageCurriculumSavedSubtitle = new Label();
            this.pageCurriculumSavedBanner = new Panel();
            this.pageCurriculumSavedBannerTitle = new Label();
            this.pageCurriculumSavedDetail = new Label();
            this.btnViewSavedCurriculum = new Button();
            this.SuspendLayout();
            this.pageSpecializations.SuspendLayout();
            this.pageCurriculum.SuspendLayout();
            this.pageCurriculumEditor.SuspendLayout();
            this.cardCurriculumEditor.SuspendLayout();
            this.tableCurriculumFields.SuspendLayout();
            this.cmbCurriculumSpecializationField.SuspendLayout();
            this.cmbCurriculumCourseField.SuspendLayout();
            this.cmbRequirementCategoryField.SuspendLayout();
            this.cmbRecommendedTermField.SuspendLayout();
            this.cmbPrecedingCourseField.SuspendLayout();
            this.pageCurriculumSaved.SuspendLayout();
            this.pageCurriculumSavedBanner.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridSpecializations)).BeginInit();
            this.AutoScaleDimensions = new SizeF(96F, 96F);
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.BackColor = Color.FromArgb(241, 245, 248);
            this.ClientSize = new Size(860, 650);
            this.Font = new Font("Segoe UI", 13F, FontStyle.Regular, GraphicsUnit.Pixel);
            this.Name = "ManageSpecializationsForm";
            this.Text = "ManageSpecializationsForm";
            this.FormBorderStyle = FormBorderStyle.None;

            // pageSpecializations
            this.pageSpecializations.Name = "pageSpecializations";
            this.pageSpecializations.Location = new Point(0, 0);
            this.pageSpecializations.Size = new Size(860, 650);
            this.pageSpecializations.BackColor = Color.FromArgb(241, 245, 248);
            this.pageSpecializations.Dock = DockStyle.Fill;
            this.pageSpecializations.AutoScroll = true;
            this.pageSpecializations.Visible = true;

            // pageSpecializationsTitle
            this.pageSpecializationsTitle.Name = "pageSpecializationsTitle";
            this.pageSpecializationsTitle.Location = new Point(0, 0);
            this.pageSpecializationsTitle.Size = new Size(850, 44);
            this.pageSpecializationsTitle.Text = "Specializations";
            this.pageSpecializationsTitle.Font = new Font("Segoe UI", 32F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.pageSpecializationsTitle.ForeColor = Color.FromArgb(23, 37, 54);
            this.pageSpecializationsTitle.AutoSize = false;
            this.pageSpecializationsTitle.UseMnemonic = false;
            this.pageSpecializationsTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            // pageSpecializationsSubtitle
            this.pageSpecializationsSubtitle.Name = "pageSpecializationsSubtitle";
            this.pageSpecializationsSubtitle.Location = new Point(0, 48);
            this.pageSpecializationsSubtitle.Size = new Size(850, 30);
            this.pageSpecializationsSubtitle.Text = "Maintain each track’s shared core courses, specialized courses and dependencies.";
            this.pageSpecializationsSubtitle.Font = new Font("Segoe UI", 15F, FontStyle.Regular, GraphicsUnit.Pixel);
            this.pageSpecializationsSubtitle.ForeColor = Color.FromArgb(88, 103, 122);
            this.pageSpecializationsSubtitle.AutoSize = false;
            this.pageSpecializationsSubtitle.UseMnemonic = false;
            this.pageSpecializationsSubtitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            // gridSpecializations
            this.gridSpecializations.Name = "gridSpecializations";
            this.gridSpecializations.Location = new Point(0, 90);
            this.gridSpecializations.Size = new Size(860, 250);
            this.gridSpecializations.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.gridSpecializations.BackgroundColor = Color.White;
            this.gridSpecializations.BorderStyle = BorderStyle.FixedSingle;
            this.gridSpecializations.ReadOnly = true;
            this.gridSpecializations.AllowUserToAddRows = false;
            this.gridSpecializations.AllowUserToDeleteRows = false;
            this.gridSpecializations.AllowUserToResizeRows = false;
            this.gridSpecializations.AutoGenerateColumns = false;
            this.gridSpecializations.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.gridSpecializations.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.gridSpecializations.MultiSelect = false;
            this.gridSpecializations.RowHeadersVisible = false;
            this.gridSpecializations.ColumnHeadersHeight = 38;
            this.gridSpecializations.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.gridSpecializations.EnableHeadersVisualStyles = false;
            this.gridSpecializations.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            this.gridSpecializations.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            this.gridSpecializations.GridColor = Color.FromArgb(215, 222, 227);
            this.gridSpecializations.Font = new Font("Segoe UI", 13F, FontStyle.Regular, GraphicsUnit.Pixel);

            // gridSpecializationsSpecializationID
            this.gridSpecializationsSpecializationID.DataPropertyName = "SpecializationID";
            this.gridSpecializationsSpecializationID.HeaderText = "";
            this.gridSpecializationsSpecializationID.Name = "gridSpecializationsSpecializationID";
            this.gridSpecializationsSpecializationID.FillWeight = 10F;
            this.gridSpecializationsSpecializationID.Visible = false;

            // gridSpecializationsName
            this.gridSpecializationsName.DataPropertyName = "Name";
            this.gridSpecializationsName.HeaderText = "SPECIALIZATION";
            this.gridSpecializationsName.Name = "gridSpecializationsName";
            this.gridSpecializationsName.FillWeight = 33F;
            this.gridSpecializationsName.Visible = true;

            // gridSpecializationsStructure
            this.gridSpecializationsStructure.DataPropertyName = "Structure";
            this.gridSpecializationsStructure.HeaderText = "STRUCTURE";
            this.gridSpecializationsStructure.Name = "gridSpecializationsStructure";
            this.gridSpecializationsStructure.FillWeight = 67F;
            this.gridSpecializationsStructure.Visible = true;

            // btnOpenCurriculum
            this.btnOpenCurriculum.Name = "btnOpenCurriculum";
            this.btnOpenCurriculum.Location = new Point(0, 356);
            this.btnOpenCurriculum.Size = new Size(150, 42);
            this.btnOpenCurriculum.Text = "Open curriculum";
            this.btnOpenCurriculum.Font = new Font("Segoe UI", 13F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.btnOpenCurriculum.ForeColor = Color.White;
            this.btnOpenCurriculum.BackColor = Color.FromArgb(8, 106, 98);
            this.btnOpenCurriculum.FlatStyle = FlatStyle.Flat;
            this.btnOpenCurriculum.UseVisualStyleBackColor = false;
            this.btnOpenCurriculum.Cursor = Cursors.Hand;
            this.btnOpenCurriculum.UseMnemonic = false;
            this.btnOpenCurriculum.Anchor = AnchorStyles.Top | AnchorStyles.Left;

            // btnEditFromList
            this.btnEditFromList.Name = "btnEditFromList";
            this.btnEditFromList.Location = new Point(160, 356);
            this.btnEditFromList.Size = new Size(140, 42);
            this.btnEditFromList.Text = "Edit curriculum";
            this.btnEditFromList.Font = new Font("Segoe UI", 13F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.btnEditFromList.ForeColor = Color.FromArgb(23, 37, 54);
            this.btnEditFromList.BackColor = Color.White;
            this.btnEditFromList.FlatStyle = FlatStyle.Flat;
            this.btnEditFromList.UseVisualStyleBackColor = false;
            this.btnEditFromList.Cursor = Cursors.Hand;
            this.btnEditFromList.UseMnemonic = false;
            this.btnEditFromList.Anchor = AnchorStyles.Top | AnchorStyles.Left;

            // btnAddTrack
            this.btnAddTrack.Name = "btnAddTrack";
            this.btnAddTrack.Location = new Point(310, 356);
            this.btnAddTrack.Size = new Size(118, 42);
            this.btnAddTrack.Text = "Add track";
            this.btnAddTrack.Font = new Font("Segoe UI", 13F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.btnAddTrack.ForeColor = Color.FromArgb(23, 37, 54);
            this.btnAddTrack.BackColor = Color.White;
            this.btnAddTrack.FlatStyle = FlatStyle.Flat;
            this.btnAddTrack.UseVisualStyleBackColor = false;
            this.btnAddTrack.Cursor = Cursors.Hand;
            this.btnAddTrack.UseMnemonic = false;
            this.btnAddTrack.Anchor = AnchorStyles.Top | AnchorStyles.Left;

            // btnEditTrack
            this.btnEditTrack.Name = "btnEditTrack";
            this.btnEditTrack.Location = new Point(438, 356);
            this.btnEditTrack.Size = new Size(118, 42);
            this.btnEditTrack.Text = "Edit track";
            this.btnEditTrack.Font = new Font("Segoe UI", 13F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.btnEditTrack.ForeColor = Color.FromArgb(23, 37, 54);
            this.btnEditTrack.BackColor = Color.White;
            this.btnEditTrack.FlatStyle = FlatStyle.Flat;
            this.btnEditTrack.UseVisualStyleBackColor = false;
            this.btnEditTrack.Cursor = Cursors.Hand;
            this.btnEditTrack.UseMnemonic = false;
            this.btnEditTrack.Anchor = AnchorStyles.Top | AnchorStyles.Left;

            // btnRemoveTrack
            this.btnRemoveTrack.Name = "btnRemoveTrack";
            this.btnRemoveTrack.Location = new Point(566, 356);
            this.btnRemoveTrack.Size = new Size(132, 42);
            this.btnRemoveTrack.Text = "Remove track";
            this.btnRemoveTrack.Font = new Font("Segoe UI", 13F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.btnRemoveTrack.ForeColor = Color.FromArgb(23, 37, 54);
            this.btnRemoveTrack.BackColor = Color.White;
            this.btnRemoveTrack.FlatStyle = FlatStyle.Flat;
            this.btnRemoveTrack.UseVisualStyleBackColor = false;
            this.btnRemoveTrack.Cursor = Cursors.Hand;
            this.btnRemoveTrack.UseMnemonic = false;
            this.btnRemoveTrack.Anchor = AnchorStyles.Top | AnchorStyles.Left;

            // lblSpecializationStatus
            this.lblSpecializationStatus.Name = "lblSpecializationStatus";
            this.lblSpecializationStatus.Location = new Point(0, 412);
            this.lblSpecializationStatus.Size = new Size(850, 28);
            this.lblSpecializationStatus.Text = "No specialization data loaded.";
            this.lblSpecializationStatus.Font = new Font("Segoe UI", 13F, FontStyle.Regular, GraphicsUnit.Pixel);
            this.lblSpecializationStatus.ForeColor = Color.FromArgb(88, 103, 122);
            this.lblSpecializationStatus.AutoSize = false;
            this.lblSpecializationStatus.UseMnemonic = false;
            this.lblSpecializationStatus.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            // pageCurriculum
            this.pageCurriculum.Name = "pageCurriculum";
            this.pageCurriculum.Location = new Point(0, 0);
            this.pageCurriculum.Size = new Size(860, 650);
            this.pageCurriculum.BackColor = Color.FromArgb(241, 245, 248);
            this.pageCurriculum.Dock = DockStyle.Fill;
            this.pageCurriculum.AutoScroll = true;
            this.pageCurriculum.Visible = false;

            // pageCurriculumTitle
            this.pageCurriculumTitle.Name = "pageCurriculumTitle";
            this.pageCurriculumTitle.Location = new Point(0, 0);
            this.pageCurriculumTitle.Size = new Size(850, 44);
            this.pageCurriculumTitle.Text = "Curriculum";
            this.pageCurriculumTitle.Font = new Font("Segoe UI", 32F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.pageCurriculumTitle.ForeColor = Color.FromArgb(23, 37, 54);
            this.pageCurriculumTitle.AutoSize = false;
            this.pageCurriculumTitle.UseMnemonic = false;
            this.pageCurriculumTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            // pageCurriculumSubtitle
            this.pageCurriculumSubtitle.Name = "pageCurriculumSubtitle";
            this.pageCurriculumSubtitle.Location = new Point(0, 48);
            this.pageCurriculumSubtitle.Size = new Size(850, 30);
            this.pageCurriculumSubtitle.Text = "Review prerequisite dependencies and the saved study sequence.";
            this.pageCurriculumSubtitle.Font = new Font("Segoe UI", 15F, FontStyle.Regular, GraphicsUnit.Pixel);
            this.pageCurriculumSubtitle.ForeColor = Color.FromArgb(88, 103, 122);
            this.pageCurriculumSubtitle.AutoSize = false;
            this.pageCurriculumSubtitle.UseMnemonic = false;
            this.pageCurriculumSubtitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            // flowCurriculum
            this.flowCurriculum.Name = "flowCurriculum";
            this.flowCurriculum.Location = new Point(0, 90);
            this.flowCurriculum.Size = new Size(860, 330);
            this.flowCurriculum.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.flowCurriculum.AutoScroll = true;
            this.flowCurriculum.WrapContents = false;
            this.flowCurriculum.FlowDirection = FlowDirection.LeftToRight;
            this.flowCurriculum.BackColor = Color.FromArgb(241, 245, 248);

            // lblCurriculumEmpty
            this.lblCurriculumEmpty.Name = "lblCurriculumEmpty";
            this.lblCurriculumEmpty.Location = new Point(0, 0);
            this.lblCurriculumEmpty.Size = new Size(800, 36);
            this.lblCurriculumEmpty.Text = "No curriculum data loaded.";
            this.lblCurriculumEmpty.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            this.lblCurriculumEmpty.ForeColor = Color.FromArgb(88, 103, 122);
            this.lblCurriculumEmpty.AutoSize = false;
            this.lblCurriculumEmpty.UseMnemonic = false;
            this.lblCurriculumEmpty.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            // btnEditCurriculum
            this.btnEditCurriculum.Name = "btnEditCurriculum";
            this.btnEditCurriculum.Location = new Point(0, 436);
            this.btnEditCurriculum.Size = new Size(155, 42);
            this.btnEditCurriculum.Text = "Edit curriculum";
            this.btnEditCurriculum.Font = new Font("Segoe UI", 13F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.btnEditCurriculum.ForeColor = Color.White;
            this.btnEditCurriculum.BackColor = Color.FromArgb(8, 106, 98);
            this.btnEditCurriculum.FlatStyle = FlatStyle.Flat;
            this.btnEditCurriculum.UseVisualStyleBackColor = false;
            this.btnEditCurriculum.Cursor = Cursors.Hand;
            this.btnEditCurriculum.UseMnemonic = false;
            this.btnEditCurriculum.Anchor = AnchorStyles.Top | AnchorStyles.Left;

            // btnAllSpecializations
            this.btnAllSpecializations.Name = "btnAllSpecializations";
            this.btnAllSpecializations.Location = new Point(165, 436);
            this.btnAllSpecializations.Size = new Size(170, 42);
            this.btnAllSpecializations.Text = "All specializations";
            this.btnAllSpecializations.Font = new Font("Segoe UI", 13F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.btnAllSpecializations.ForeColor = Color.FromArgb(23, 37, 54);
            this.btnAllSpecializations.BackColor = Color.White;
            this.btnAllSpecializations.FlatStyle = FlatStyle.Flat;
            this.btnAllSpecializations.UseVisualStyleBackColor = false;
            this.btnAllSpecializations.Cursor = Cursors.Hand;
            this.btnAllSpecializations.UseMnemonic = false;
            this.btnAllSpecializations.Anchor = AnchorStyles.Top | AnchorStyles.Left;

            // pageCurriculumEditor
            this.pageCurriculumEditor.Name = "pageCurriculumEditor";
            this.pageCurriculumEditor.Location = new Point(0, 0);
            this.pageCurriculumEditor.Size = new Size(860, 650);
            this.pageCurriculumEditor.BackColor = Color.FromArgb(241, 245, 248);
            this.pageCurriculumEditor.Dock = DockStyle.Fill;
            this.pageCurriculumEditor.AutoScroll = true;
            this.pageCurriculumEditor.Visible = false;

            // pageCurriculumEditorTitle
            this.pageCurriculumEditorTitle.Name = "pageCurriculumEditorTitle";
            this.pageCurriculumEditorTitle.Location = new Point(0, 0);
            this.pageCurriculumEditorTitle.Size = new Size(850, 44);
            this.pageCurriculumEditorTitle.Text = "Edit curriculum";
            this.pageCurriculumEditorTitle.Font = new Font("Segoe UI", 32F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.pageCurriculumEditorTitle.ForeColor = Color.FromArgb(23, 37, 54);
            this.pageCurriculumEditorTitle.AutoSize = false;
            this.pageCurriculumEditorTitle.UseMnemonic = false;
            this.pageCurriculumEditorTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            // pageCurriculumEditorSubtitle
            this.pageCurriculumEditorSubtitle.Name = "pageCurriculumEditorSubtitle";
            this.pageCurriculumEditorSubtitle.Location = new Point(0, 48);
            this.pageCurriculumEditorSubtitle.Size = new Size(850, 30);
            this.pageCurriculumEditorSubtitle.Text = "Maintain the planned order and requirement category for a specialization.";
            this.pageCurriculumEditorSubtitle.Font = new Font("Segoe UI", 15F, FontStyle.Regular, GraphicsUnit.Pixel);
            this.pageCurriculumEditorSubtitle.ForeColor = Color.FromArgb(88, 103, 122);
            this.pageCurriculumEditorSubtitle.AutoSize = false;
            this.pageCurriculumEditorSubtitle.UseMnemonic = false;
            this.pageCurriculumEditorSubtitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            // cardCurriculumEditor
            this.cardCurriculumEditor.Name = "cardCurriculumEditor";
            this.cardCurriculumEditor.Location = new Point(0, 90);
            this.cardCurriculumEditor.Size = new Size(860, 300);
            this.cardCurriculumEditor.BackColor = Color.White;
            this.cardCurriculumEditor.BorderStyle = BorderStyle.FixedSingle;
            this.cardCurriculumEditor.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            // lblCurriculumEntry
            this.lblCurriculumEntry.Name = "lblCurriculumEntry";
            this.lblCurriculumEntry.Location = new Point(16, 12);
            this.lblCurriculumEntry.Size = new Size(828, 26);
            this.lblCurriculumEntry.Text = "Curriculum entry";
            this.lblCurriculumEntry.Font = new Font("Segoe UI", 17F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.lblCurriculumEntry.ForeColor = Color.FromArgb(23, 37, 54);
            this.lblCurriculumEntry.AutoSize = false;
            this.lblCurriculumEntry.UseMnemonic = false;
            this.lblCurriculumEntry.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            // tableCurriculumFields
            this.tableCurriculumFields.Name = "tableCurriculumFields";
            this.tableCurriculumFields.Location = new Point(16, 46);
            this.tableCurriculumFields.Size = new Size(826, 228);
            this.tableCurriculumFields.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.tableCurriculumFields.ColumnCount = 2;
            this.tableCurriculumFields.RowCount = 3;
            this.tableCurriculumFields.Margin = new Padding(0);
            this.tableCurriculumFields.Padding = new Padding(0);
            this.tableCurriculumFields.GrowStyle = TableLayoutPanelGrowStyle.FixedSize;

            // cmbCurriculumSpecializationField
            this.cmbCurriculumSpecializationField.Name = "cmbCurriculumSpecializationField";
            this.cmbCurriculumSpecializationField.Location = new Point(0, 0);
            this.cmbCurriculumSpecializationField.Size = new Size(405, 64);
            this.cmbCurriculumSpecializationField.Dock = DockStyle.Fill;
            this.cmbCurriculumSpecializationField.Margin = new Padding(0, 0, 9, 8);

            // cmbCurriculumSpecializationLabel
            this.cmbCurriculumSpecializationLabel.Name = "cmbCurriculumSpecializationLabel";
            this.cmbCurriculumSpecializationLabel.Location = new Point(0, 0);
            this.cmbCurriculumSpecializationLabel.Size = new Size(398, 20);
            this.cmbCurriculumSpecializationLabel.Text = "Specialization";
            this.cmbCurriculumSpecializationLabel.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.cmbCurriculumSpecializationLabel.ForeColor = Color.FromArgb(23, 37, 54);
            this.cmbCurriculumSpecializationLabel.AutoSize = false;
            this.cmbCurriculumSpecializationLabel.UseMnemonic = false;
            this.cmbCurriculumSpecializationLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            // cmbCurriculumSpecialization
            this.cmbCurriculumSpecialization.Name = "cmbCurriculumSpecialization";
            this.cmbCurriculumSpecialization.Location = new Point(0, 23);
            this.cmbCurriculumSpecialization.Size = new Size(398, 35);
            this.cmbCurriculumSpecialization.Font = new Font("Segoe UI", 13F, FontStyle.Regular, GraphicsUnit.Pixel);
            this.cmbCurriculumSpecialization.ForeColor = Color.FromArgb(23, 37, 54);
            this.cmbCurriculumSpecialization.BackColor = Color.FromArgb(238, 242, 246);
            this.cmbCurriculumSpecialization.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.cmbCurriculumSpecialization.TabIndex = 0;
            this.cmbCurriculumSpecialization.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbCurriculumSpecialization.FlatStyle = FlatStyle.Flat;
            this.cmbCurriculumSpecialization.IntegralHeight = false;
            this.cmbCurriculumSpecialization.DropDownHeight = 240;

            // cmbCurriculumCourseField
            this.cmbCurriculumCourseField.Name = "cmbCurriculumCourseField";
            this.cmbCurriculumCourseField.Location = new Point(0, 0);
            this.cmbCurriculumCourseField.Size = new Size(405, 64);
            this.cmbCurriculumCourseField.Dock = DockStyle.Fill;
            this.cmbCurriculumCourseField.Margin = new Padding(0, 0, 0, 8);

            // cmbCurriculumCourseLabel
            this.cmbCurriculumCourseLabel.Name = "cmbCurriculumCourseLabel";
            this.cmbCurriculumCourseLabel.Location = new Point(0, 0);
            this.cmbCurriculumCourseLabel.Size = new Size(398, 20);
            this.cmbCurriculumCourseLabel.Text = "Course";
            this.cmbCurriculumCourseLabel.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.cmbCurriculumCourseLabel.ForeColor = Color.FromArgb(23, 37, 54);
            this.cmbCurriculumCourseLabel.AutoSize = false;
            this.cmbCurriculumCourseLabel.UseMnemonic = false;
            this.cmbCurriculumCourseLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            // cmbCurriculumCourse
            this.cmbCurriculumCourse.Name = "cmbCurriculumCourse";
            this.cmbCurriculumCourse.Location = new Point(0, 23);
            this.cmbCurriculumCourse.Size = new Size(398, 35);
            this.cmbCurriculumCourse.Font = new Font("Segoe UI", 13F, FontStyle.Regular, GraphicsUnit.Pixel);
            this.cmbCurriculumCourse.ForeColor = Color.FromArgb(23, 37, 54);
            this.cmbCurriculumCourse.BackColor = Color.FromArgb(238, 242, 246);
            this.cmbCurriculumCourse.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.cmbCurriculumCourse.TabIndex = 0;
            this.cmbCurriculumCourse.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbCurriculumCourse.FlatStyle = FlatStyle.Flat;
            this.cmbCurriculumCourse.IntegralHeight = false;
            this.cmbCurriculumCourse.DropDownHeight = 240;

            // cmbRequirementCategoryField
            this.cmbRequirementCategoryField.Name = "cmbRequirementCategoryField";
            this.cmbRequirementCategoryField.Location = new Point(0, 0);
            this.cmbRequirementCategoryField.Size = new Size(405, 64);
            this.cmbRequirementCategoryField.Dock = DockStyle.Fill;
            this.cmbRequirementCategoryField.Margin = new Padding(0, 0, 9, 8);

            // cmbRequirementCategoryLabel
            this.cmbRequirementCategoryLabel.Name = "cmbRequirementCategoryLabel";
            this.cmbRequirementCategoryLabel.Location = new Point(0, 0);
            this.cmbRequirementCategoryLabel.Size = new Size(398, 20);
            this.cmbRequirementCategoryLabel.Text = "Requirement category";
            this.cmbRequirementCategoryLabel.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.cmbRequirementCategoryLabel.ForeColor = Color.FromArgb(23, 37, 54);
            this.cmbRequirementCategoryLabel.AutoSize = false;
            this.cmbRequirementCategoryLabel.UseMnemonic = false;
            this.cmbRequirementCategoryLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            // cmbRequirementCategory
            this.cmbRequirementCategory.Name = "cmbRequirementCategory";
            this.cmbRequirementCategory.Location = new Point(0, 23);
            this.cmbRequirementCategory.Size = new Size(398, 35);
            this.cmbRequirementCategory.Font = new Font("Segoe UI", 13F, FontStyle.Regular, GraphicsUnit.Pixel);
            this.cmbRequirementCategory.ForeColor = Color.FromArgb(23, 37, 54);
            this.cmbRequirementCategory.BackColor = Color.FromArgb(238, 242, 246);
            this.cmbRequirementCategory.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.cmbRequirementCategory.TabIndex = 0;
            this.cmbRequirementCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbRequirementCategory.FlatStyle = FlatStyle.Flat;
            this.cmbRequirementCategory.IntegralHeight = false;
            this.cmbRequirementCategory.DropDownHeight = 240;

            // cmbRecommendedTermField
            this.cmbRecommendedTermField.Name = "cmbRecommendedTermField";
            this.cmbRecommendedTermField.Location = new Point(0, 0);
            this.cmbRecommendedTermField.Size = new Size(405, 64);
            this.cmbRecommendedTermField.Dock = DockStyle.Fill;
            this.cmbRecommendedTermField.Margin = new Padding(0, 0, 0, 8);

            // cmbRecommendedTermLabel
            this.cmbRecommendedTermLabel.Name = "cmbRecommendedTermLabel";
            this.cmbRecommendedTermLabel.Location = new Point(0, 0);
            this.cmbRecommendedTermLabel.Size = new Size(398, 20);
            this.cmbRecommendedTermLabel.Text = "Recommended study semester";
            this.cmbRecommendedTermLabel.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.cmbRecommendedTermLabel.ForeColor = Color.FromArgb(23, 37, 54);
            this.cmbRecommendedTermLabel.AutoSize = false;
            this.cmbRecommendedTermLabel.UseMnemonic = false;
            this.cmbRecommendedTermLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            // cmbRecommendedTerm
            this.cmbRecommendedTerm.Name = "cmbRecommendedTerm";
            this.cmbRecommendedTerm.Location = new Point(0, 23);
            this.cmbRecommendedTerm.Size = new Size(398, 35);
            this.cmbRecommendedTerm.Font = new Font("Segoe UI", 13F, FontStyle.Regular, GraphicsUnit.Pixel);
            this.cmbRecommendedTerm.ForeColor = Color.FromArgb(23, 37, 54);
            this.cmbRecommendedTerm.BackColor = Color.FromArgb(238, 242, 246);
            this.cmbRecommendedTerm.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.cmbRecommendedTerm.TabIndex = 0;
            this.cmbRecommendedTerm.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbRecommendedTerm.FlatStyle = FlatStyle.Flat;
            this.cmbRecommendedTerm.IntegralHeight = false;
            this.cmbRecommendedTerm.DropDownHeight = 240;

            // cmbPrecedingCourseField
            this.cmbPrecedingCourseField.Name = "cmbPrecedingCourseField";
            this.cmbPrecedingCourseField.Location = new Point(0, 0);
            this.cmbPrecedingCourseField.Size = new Size(405, 64);
            this.cmbPrecedingCourseField.Dock = DockStyle.Fill;
            this.cmbPrecedingCourseField.Margin = new Padding(0, 0, 9, 8);

            // cmbPrecedingCourseLabel
            this.cmbPrecedingCourseLabel.Name = "cmbPrecedingCourseLabel";
            this.cmbPrecedingCourseLabel.Location = new Point(0, 0);
            this.cmbPrecedingCourseLabel.Size = new Size(398, 20);
            this.cmbPrecedingCourseLabel.Text = "Preceding course";
            this.cmbPrecedingCourseLabel.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.cmbPrecedingCourseLabel.ForeColor = Color.FromArgb(23, 37, 54);
            this.cmbPrecedingCourseLabel.AutoSize = false;
            this.cmbPrecedingCourseLabel.UseMnemonic = false;
            this.cmbPrecedingCourseLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            // cmbPrecedingCourse
            this.cmbPrecedingCourse.Name = "cmbPrecedingCourse";
            this.cmbPrecedingCourse.Location = new Point(0, 23);
            this.cmbPrecedingCourse.Size = new Size(398, 35);
            this.cmbPrecedingCourse.Font = new Font("Segoe UI", 13F, FontStyle.Regular, GraphicsUnit.Pixel);
            this.cmbPrecedingCourse.ForeColor = Color.FromArgb(23, 37, 54);
            this.cmbPrecedingCourse.BackColor = Color.FromArgb(238, 242, 246);
            this.cmbPrecedingCourse.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.cmbPrecedingCourse.TabIndex = 0;
            this.cmbPrecedingCourse.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbPrecedingCourse.FlatStyle = FlatStyle.Flat;
            this.cmbPrecedingCourse.IntegralHeight = false;
            this.cmbPrecedingCourse.DropDownHeight = 240;

            // lblCurriculumSchema
            this.lblCurriculumSchema.Name = "lblCurriculumSchema";
            this.lblCurriculumSchema.Location = new Point(16, 274);
            this.lblCurriculumSchema.Size = new Size(828, 23);
            this.lblCurriculumSchema.Text = "Recommended sequence does not replace catalog prerequisite rules.";
            this.lblCurriculumSchema.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Pixel);
            this.lblCurriculumSchema.ForeColor = Color.FromArgb(88, 103, 122);
            this.lblCurriculumSchema.AutoSize = false;
            this.lblCurriculumSchema.UseMnemonic = false;
            this.lblCurriculumSchema.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            // btnSaveCurriculum
            this.btnSaveCurriculum.Name = "btnSaveCurriculum";
            this.btnSaveCurriculum.Location = new Point(0, 406);
            this.btnSaveCurriculum.Size = new Size(155, 42);
            this.btnSaveCurriculum.Text = "Save curriculum";
            this.btnSaveCurriculum.Font = new Font("Segoe UI", 13F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.btnSaveCurriculum.ForeColor = Color.White;
            this.btnSaveCurriculum.BackColor = Color.FromArgb(8, 106, 98);
            this.btnSaveCurriculum.FlatStyle = FlatStyle.Flat;
            this.btnSaveCurriculum.UseVisualStyleBackColor = false;
            this.btnSaveCurriculum.Cursor = Cursors.Hand;
            this.btnSaveCurriculum.UseMnemonic = false;
            this.btnSaveCurriculum.Anchor = AnchorStyles.Top | AnchorStyles.Left;

            // btnCancelCurriculum
            this.btnCancelCurriculum.Name = "btnCancelCurriculum";
            this.btnCancelCurriculum.Location = new Point(165, 406);
            this.btnCancelCurriculum.Size = new Size(110, 42);
            this.btnCancelCurriculum.Text = "Cancel";
            this.btnCancelCurriculum.Font = new Font("Segoe UI", 13F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.btnCancelCurriculum.ForeColor = Color.FromArgb(23, 37, 54);
            this.btnCancelCurriculum.BackColor = Color.White;
            this.btnCancelCurriculum.FlatStyle = FlatStyle.Flat;
            this.btnCancelCurriculum.UseVisualStyleBackColor = false;
            this.btnCancelCurriculum.Cursor = Cursors.Hand;
            this.btnCancelCurriculum.UseMnemonic = false;
            this.btnCancelCurriculum.Anchor = AnchorStyles.Top | AnchorStyles.Left;

            // btnRemoveCurriculumEntry
            this.btnRemoveCurriculumEntry.Name = "btnRemoveCurriculumEntry";
            this.btnRemoveCurriculumEntry.Location = new Point(285, 406);
            this.btnRemoveCurriculumEntry.Size = new Size(140, 42);
            this.btnRemoveCurriculumEntry.Text = "Remove entry";
            this.btnRemoveCurriculumEntry.Font = new Font("Segoe UI", 13F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.btnRemoveCurriculumEntry.ForeColor = Color.FromArgb(23, 37, 54);
            this.btnRemoveCurriculumEntry.BackColor = Color.White;
            this.btnRemoveCurriculumEntry.FlatStyle = FlatStyle.Flat;
            this.btnRemoveCurriculumEntry.UseVisualStyleBackColor = false;
            this.btnRemoveCurriculumEntry.Cursor = Cursors.Hand;
            this.btnRemoveCurriculumEntry.UseMnemonic = false;
            this.btnRemoveCurriculumEntry.Anchor = AnchorStyles.Top | AnchorStyles.Left;

            // pageCurriculumSaved
            this.pageCurriculumSaved.Name = "pageCurriculumSaved";
            this.pageCurriculumSaved.Location = new Point(0, 0);
            this.pageCurriculumSaved.Size = new Size(860, 650);
            this.pageCurriculumSaved.BackColor = Color.FromArgb(241, 245, 248);
            this.pageCurriculumSaved.Dock = DockStyle.Fill;
            this.pageCurriculumSaved.AutoScroll = true;
            this.pageCurriculumSaved.Visible = false;

            // pageCurriculumSavedTitle
            this.pageCurriculumSavedTitle.Name = "pageCurriculumSavedTitle";
            this.pageCurriculumSavedTitle.Location = new Point(0, 0);
            this.pageCurriculumSavedTitle.Size = new Size(850, 44);
            this.pageCurriculumSavedTitle.Text = "Curriculum saved";
            this.pageCurriculumSavedTitle.Font = new Font("Segoe UI", 32F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.pageCurriculumSavedTitle.ForeColor = Color.FromArgb(23, 37, 54);
            this.pageCurriculumSavedTitle.AutoSize = false;
            this.pageCurriculumSavedTitle.UseMnemonic = false;
            this.pageCurriculumSavedTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            // pageCurriculumSavedSubtitle
            this.pageCurriculumSavedSubtitle.Name = "pageCurriculumSavedSubtitle";
            this.pageCurriculumSavedSubtitle.Location = new Point(0, 48);
            this.pageCurriculumSavedSubtitle.Size = new Size(850, 30);
            this.pageCurriculumSavedSubtitle.Text = "Specializations";
            this.pageCurriculumSavedSubtitle.Font = new Font("Segoe UI", 15F, FontStyle.Regular, GraphicsUnit.Pixel);
            this.pageCurriculumSavedSubtitle.ForeColor = Color.FromArgb(88, 103, 122);
            this.pageCurriculumSavedSubtitle.AutoSize = false;
            this.pageCurriculumSavedSubtitle.UseMnemonic = false;
            this.pageCurriculumSavedSubtitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            // pageCurriculumSavedBanner
            this.pageCurriculumSavedBanner.Name = "pageCurriculumSavedBanner";
            this.pageCurriculumSavedBanner.Location = new Point(0, 90);
            this.pageCurriculumSavedBanner.Size = new Size(860, 96);
            this.pageCurriculumSavedBanner.BackColor = Color.FromArgb(220, 242, 233);
            this.pageCurriculumSavedBanner.BorderStyle = BorderStyle.FixedSingle;
            this.pageCurriculumSavedBanner.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            // pageCurriculumSavedBannerTitle
            this.pageCurriculumSavedBannerTitle.Name = "pageCurriculumSavedBannerTitle";
            this.pageCurriculumSavedBannerTitle.Location = new Point(14, 13);
            this.pageCurriculumSavedBannerTitle.Size = new Size(830, 24);
            this.pageCurriculumSavedBannerTitle.Text = "Curriculum updated";
            this.pageCurriculumSavedBannerTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.pageCurriculumSavedBannerTitle.ForeColor = Color.FromArgb(23, 37, 54);
            this.pageCurriculumSavedBannerTitle.AutoSize = false;
            this.pageCurriculumSavedBannerTitle.UseMnemonic = false;
            this.pageCurriculumSavedBannerTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            // pageCurriculumSavedDetail
            this.pageCurriculumSavedDetail.Name = "pageCurriculumSavedDetail";
            this.pageCurriculumSavedDetail.Location = new Point(14, 41);
            this.pageCurriculumSavedDetail.Size = new Size(830, 42);
            this.pageCurriculumSavedDetail.Text = "The updated curriculum is available in the curriculum view.";
            this.pageCurriculumSavedDetail.Font = new Font("Segoe UI", 13F, FontStyle.Regular, GraphicsUnit.Pixel);
            this.pageCurriculumSavedDetail.ForeColor = Color.FromArgb(23, 37, 54);
            this.pageCurriculumSavedDetail.AutoSize = false;
            this.pageCurriculumSavedDetail.UseMnemonic = false;
            this.pageCurriculumSavedDetail.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            // btnViewSavedCurriculum
            this.btnViewSavedCurriculum.Name = "btnViewSavedCurriculum";
            this.btnViewSavedCurriculum.Location = new Point(0, 202);
            this.btnViewSavedCurriculum.Size = new Size(155, 42);
            this.btnViewSavedCurriculum.Text = "View curriculum";
            this.btnViewSavedCurriculum.Font = new Font("Segoe UI", 13F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.btnViewSavedCurriculum.ForeColor = Color.White;
            this.btnViewSavedCurriculum.BackColor = Color.FromArgb(8, 106, 98);
            this.btnViewSavedCurriculum.FlatStyle = FlatStyle.Flat;
            this.btnViewSavedCurriculum.UseVisualStyleBackColor = false;
            this.btnViewSavedCurriculum.Cursor = Cursors.Hand;
            this.btnViewSavedCurriculum.UseMnemonic = false;
            this.btnViewSavedCurriculum.Anchor = AnchorStyles.Top | AnchorStyles.Left;

            this.gridSpecializations.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(232, 239, 245);
            this.gridSpecializations.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(88, 103, 122);
            this.gridSpecializations.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.gridSpecializations.DefaultCellStyle.ForeColor = Color.FromArgb(23, 37, 54);
            this.gridSpecializations.DefaultCellStyle.SelectionBackColor = Color.FromArgb(220, 238, 236);
            this.gridSpecializations.DefaultCellStyle.SelectionForeColor = Color.FromArgb(23, 37, 54);
            this.gridSpecializations.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 251);
            this.gridSpecializations.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            this.gridSpecializations.RowTemplate.Height = 52;
            this.gridSpecializations.Columns.Add(this.gridSpecializationsSpecializationID);
            this.gridSpecializations.Columns.Add(this.gridSpecializationsName);
            this.gridSpecializations.Columns.Add(this.gridSpecializationsStructure);
            this.btnOpenCurriculum.FlatAppearance.BorderSize = 0;
            this.btnOpenCurriculum.FlatAppearance.BorderColor = Color.FromArgb(8, 106, 98);
            this.btnOpenCurriculum.FlatAppearance.MouseOverBackColor = Color.FromArgb(6, 91, 84);
            this.btnEditFromList.FlatAppearance.BorderSize = 1;
            this.btnEditFromList.FlatAppearance.BorderColor = Color.FromArgb(215, 222, 227);
            this.btnEditFromList.FlatAppearance.MouseOverBackColor = Color.FromArgb(232, 239, 245);
            this.btnAddTrack.FlatAppearance.BorderSize = 1;
            this.btnAddTrack.FlatAppearance.BorderColor = Color.FromArgb(215, 222, 227);
            this.btnAddTrack.FlatAppearance.MouseOverBackColor = Color.FromArgb(232, 239, 245);
            this.btnEditTrack.FlatAppearance.BorderSize = 1;
            this.btnEditTrack.FlatAppearance.BorderColor = Color.FromArgb(215, 222, 227);
            this.btnEditTrack.FlatAppearance.MouseOverBackColor = Color.FromArgb(232, 239, 245);
            this.btnRemoveTrack.FlatAppearance.BorderSize = 1;
            this.btnRemoveTrack.FlatAppearance.BorderColor = Color.FromArgb(215, 222, 227);
            this.btnRemoveTrack.FlatAppearance.MouseOverBackColor = Color.FromArgb(232, 239, 245);
            this.btnEditCurriculum.FlatAppearance.BorderSize = 0;
            this.btnEditCurriculum.FlatAppearance.BorderColor = Color.FromArgb(8, 106, 98);
            this.btnEditCurriculum.FlatAppearance.MouseOverBackColor = Color.FromArgb(6, 91, 84);
            this.btnAllSpecializations.FlatAppearance.BorderSize = 1;
            this.btnAllSpecializations.FlatAppearance.BorderColor = Color.FromArgb(215, 222, 227);
            this.btnAllSpecializations.FlatAppearance.MouseOverBackColor = Color.FromArgb(232, 239, 245);
            this.tableCurriculumFields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            this.tableCurriculumFields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            this.tableCurriculumFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 76F));
            this.tableCurriculumFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 76F));
            this.tableCurriculumFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 76F));
            this.btnSaveCurriculum.FlatAppearance.BorderSize = 0;
            this.btnSaveCurriculum.FlatAppearance.BorderColor = Color.FromArgb(8, 106, 98);
            this.btnSaveCurriculum.FlatAppearance.MouseOverBackColor = Color.FromArgb(6, 91, 84);
            this.btnCancelCurriculum.FlatAppearance.BorderSize = 1;
            this.btnCancelCurriculum.FlatAppearance.BorderColor = Color.FromArgb(215, 222, 227);
            this.btnCancelCurriculum.FlatAppearance.MouseOverBackColor = Color.FromArgb(232, 239, 245);
            this.btnRemoveCurriculumEntry.FlatAppearance.BorderSize = 1;
            this.btnRemoveCurriculumEntry.FlatAppearance.BorderColor = Color.FromArgb(215, 222, 227);
            this.btnRemoveCurriculumEntry.FlatAppearance.MouseOverBackColor = Color.FromArgb(232, 239, 245);
            this.btnViewSavedCurriculum.FlatAppearance.BorderSize = 0;
            this.btnViewSavedCurriculum.FlatAppearance.BorderColor = Color.FromArgb(8, 106, 98);
            this.btnViewSavedCurriculum.FlatAppearance.MouseOverBackColor = Color.FromArgb(6, 91, 84);
            this.Controls.Add(this.pageSpecializations);
            this.pageSpecializations.Controls.Add(this.pageSpecializationsTitle);
            this.pageSpecializations.Controls.Add(this.pageSpecializationsSubtitle);
            this.pageSpecializations.Controls.Add(this.gridSpecializations);
            this.pageSpecializations.Controls.Add(this.btnOpenCurriculum);
            this.pageSpecializations.Controls.Add(this.btnEditFromList);
            this.pageSpecializations.Controls.Add(this.btnAddTrack);
            this.pageSpecializations.Controls.Add(this.btnEditTrack);
            this.pageSpecializations.Controls.Add(this.btnRemoveTrack);
            this.pageSpecializations.Controls.Add(this.lblSpecializationStatus);
            this.Controls.Add(this.pageCurriculum);
            this.pageCurriculum.Controls.Add(this.pageCurriculumTitle);
            this.pageCurriculum.Controls.Add(this.pageCurriculumSubtitle);
            this.pageCurriculum.Controls.Add(this.flowCurriculum);
            this.flowCurriculum.Controls.Add(this.lblCurriculumEmpty);
            this.pageCurriculum.Controls.Add(this.btnEditCurriculum);
            this.pageCurriculum.Controls.Add(this.btnAllSpecializations);
            this.Controls.Add(this.pageCurriculumEditor);
            this.pageCurriculumEditor.Controls.Add(this.pageCurriculumEditorTitle);
            this.pageCurriculumEditor.Controls.Add(this.pageCurriculumEditorSubtitle);
            this.pageCurriculumEditor.Controls.Add(this.cardCurriculumEditor);
            this.cardCurriculumEditor.Controls.Add(this.lblCurriculumEntry);
            this.cardCurriculumEditor.Controls.Add(this.tableCurriculumFields);
            this.tableCurriculumFields.Controls.Add(this.cmbCurriculumSpecializationField, 0, 0);
            this.cmbCurriculumSpecializationField.Controls.Add(this.cmbCurriculumSpecializationLabel);
            this.cmbCurriculumSpecializationField.Controls.Add(this.cmbCurriculumSpecialization);
            this.tableCurriculumFields.Controls.Add(this.cmbCurriculumCourseField, 1, 0);
            this.cmbCurriculumCourseField.Controls.Add(this.cmbCurriculumCourseLabel);
            this.cmbCurriculumCourseField.Controls.Add(this.cmbCurriculumCourse);
            this.tableCurriculumFields.Controls.Add(this.cmbRequirementCategoryField, 0, 1);
            this.cmbRequirementCategoryField.Controls.Add(this.cmbRequirementCategoryLabel);
            this.cmbRequirementCategoryField.Controls.Add(this.cmbRequirementCategory);
            this.tableCurriculumFields.Controls.Add(this.cmbRecommendedTermField, 1, 1);
            this.cmbRecommendedTermField.Controls.Add(this.cmbRecommendedTermLabel);
            this.cmbRecommendedTermField.Controls.Add(this.cmbRecommendedTerm);
            this.tableCurriculumFields.Controls.Add(this.cmbPrecedingCourseField, 0, 2);
            this.cmbPrecedingCourseField.Controls.Add(this.cmbPrecedingCourseLabel);
            this.cmbPrecedingCourseField.Controls.Add(this.cmbPrecedingCourse);
            this.cardCurriculumEditor.Controls.Add(this.lblCurriculumSchema);
            this.pageCurriculumEditor.Controls.Add(this.btnSaveCurriculum);
            this.pageCurriculumEditor.Controls.Add(this.btnCancelCurriculum);
            this.pageCurriculumEditor.Controls.Add(this.btnRemoveCurriculumEntry);
            this.Controls.Add(this.pageCurriculumSaved);
            this.pageCurriculumSaved.Controls.Add(this.pageCurriculumSavedTitle);
            this.pageCurriculumSaved.Controls.Add(this.pageCurriculumSavedSubtitle);
            this.pageCurriculumSaved.Controls.Add(this.pageCurriculumSavedBanner);
            this.pageCurriculumSavedBanner.Controls.Add(this.pageCurriculumSavedBannerTitle);
            this.pageCurriculumSavedBanner.Controls.Add(this.pageCurriculumSavedDetail);
            this.pageCurriculumSaved.Controls.Add(this.btnViewSavedCurriculum);
            ((System.ComponentModel.ISupportInitialize)(this.gridSpecializations)).EndInit();
            this.pageCurriculumSavedBanner.ResumeLayout(false);
            this.pageCurriculumSaved.ResumeLayout(false);
            this.cmbPrecedingCourseField.ResumeLayout(false);
            this.cmbRecommendedTermField.ResumeLayout(false);
            this.cmbRequirementCategoryField.ResumeLayout(false);
            this.cmbCurriculumCourseField.ResumeLayout(false);
            this.cmbCurriculumSpecializationField.ResumeLayout(false);
            this.tableCurriculumFields.ResumeLayout(false);
            this.cardCurriculumEditor.ResumeLayout(false);
            this.pageCurriculumEditor.ResumeLayout(false);
            this.pageCurriculum.ResumeLayout(false);
            this.pageSpecializations.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private Panel pageSpecializations;
        private Label pageSpecializationsTitle;
        private Label pageSpecializationsSubtitle;
        private DataGridView gridSpecializations;
        private DataGridViewTextBoxColumn gridSpecializationsSpecializationID;
        private DataGridViewTextBoxColumn gridSpecializationsName;
        private DataGridViewTextBoxColumn gridSpecializationsStructure;
        private Button btnOpenCurriculum;
        private Button btnEditFromList;
        private Button btnAddTrack;
        private Button btnEditTrack;
        private Button btnRemoveTrack;
        private Label lblSpecializationStatus;
        private Panel pageCurriculum;
        private Label pageCurriculumTitle;
        private Label pageCurriculumSubtitle;
        private FlowLayoutPanel flowCurriculum;
        private Label lblCurriculumEmpty;
        private Button btnEditCurriculum;
        private Button btnAllSpecializations;
        private Panel pageCurriculumEditor;
        private Label pageCurriculumEditorTitle;
        private Label pageCurriculumEditorSubtitle;
        private Panel cardCurriculumEditor;
        private Label lblCurriculumEntry;
        private TableLayoutPanel tableCurriculumFields;
        private Panel cmbCurriculumSpecializationField;
        private Label cmbCurriculumSpecializationLabel;
        private ComboBox cmbCurriculumSpecialization;
        private Panel cmbCurriculumCourseField;
        private Label cmbCurriculumCourseLabel;
        private ComboBox cmbCurriculumCourse;
        private Panel cmbRequirementCategoryField;
        private Label cmbRequirementCategoryLabel;
        private ComboBox cmbRequirementCategory;
        private Panel cmbRecommendedTermField;
        private Label cmbRecommendedTermLabel;
        private ComboBox cmbRecommendedTerm;
        private Panel cmbPrecedingCourseField;
        private Label cmbPrecedingCourseLabel;
        private ComboBox cmbPrecedingCourse;
        private Label lblCurriculumSchema;
        private Button btnSaveCurriculum;
        private Button btnCancelCurriculum;
        private Button btnRemoveCurriculumEntry;
        private Panel pageCurriculumSaved;
        private Label pageCurriculumSavedTitle;
        private Label pageCurriculumSavedSubtitle;
        private Panel pageCurriculumSavedBanner;
        private Label pageCurriculumSavedBannerTitle;
        private Label pageCurriculumSavedDetail;
        private Button btnViewSavedCurriculum;
    }
}
