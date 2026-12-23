using System.Drawing;
using System.Windows.Forms;

namespace SCAIS
{
    partial class ManageSpecializationsForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.pageSpecializations = new Panel();
            this.pageSpecializations.Name = "pageSpecializations";
            this.pageCurriculum = new Panel();
            this.pageCurriculum.Name = "pageCurriculum";
            this.pageSemester = new Panel();
            this.pageSemester.Name = "pageSemester";
            this.pageSpecializationsTitle = new Label();
            this.pageSpecializationsTitle.Name = "pageSpecializationsTitle";
            this.pageSpecializationsSubtitle = new Label();
            this.pageSpecializationsSubtitle.Name = "pageSpecializationsSubtitle";
            this.gridSpecializations = new DataGridView();
            this.gridSpecializations.Name = "gridSpecializations";
            this.trackIdColumn = new DataGridViewTextBoxColumn();
            this.trackNameColumn = new DataGridViewTextBoxColumn();
            this.trackStructureColumn = new DataGridViewTextBoxColumn();
            this.trackActionColumn = new DataGridViewButtonColumn();
            this.btnAddTrack = new Button();
            this.btnAddTrack.Name = "btnAddTrack";
            this.btnEditTrack = new Button();
            this.btnEditTrack.Name = "btnEditTrack";
            this.btnRemoveTrack = new Button();
            this.btnRemoveTrack.Name = "btnRemoveTrack";
            this.pageCurriculumTitle = new Label();
            this.pageCurriculumTitle.Name = "pageCurriculumTitle";
            this.pageCurriculumSubtitle = new Label();
            this.pageCurriculumSubtitle.Name = "pageCurriculumSubtitle";
            this.flowYears = new FlowLayoutPanel();
            this.flowYears.Name = "flowYears";
            this.btnAddYear = new Button();
            this.btnAddYear.Name = "btnAddYear";
            this.btnAllSpecializations = new Button();
            this.btnAllSpecializations.Name = "btnAllSpecializations";
            this.btnEditSpecialization = new Button();
            this.btnEditSpecialization.Name = "btnEditSpecialization";
            this.btnEditSpecialization.Text = "Edit specialization";
            this.btnEditSpecialization.Location = new Point(670,0);
            this.btnEditSpecialization.Size = new Size(180,42);
            this.btnEditSpecialization.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnDependencies = new Button();
            this.btnDependencies.Name = "btnDependencies";
            this.lblPlanStatus = new Label();
            this.lblPlanStatus.Name = "lblPlanStatus";
            this.pageSemesterTitle = new Label();
            this.pageSemesterTitle.Name = "pageSemesterTitle";
            this.pageSemesterSubtitle = new Label();
            this.pageSemesterSubtitle.Name = "pageSemesterSubtitle";
            this.gridSemesterCourses = new DataGridView();
            this.gridSemesterCourses.Name = "gridSemesterCourses";
            this.courseIdColumn = new DataGridViewTextBoxColumn();
            this.courseTitleColumn = new DataGridViewTextBoxColumn();
            this.courseCategoryColumn = new DataGridViewTextBoxColumn();
            this.courseCreditsColumn = new DataGridViewTextBoxColumn();
            this.courseActionColumn = new DataGridViewButtonColumn();
            this.btnAddCourse = new Button();
            this.btnAddCourse.Name = "btnAddCourse";
            this.btnSaveCurriculum = new Button();
            this.btnSaveCurriculum.Name = "btnSaveCurriculum";
            this.btnCancelCurriculum = new Button();
            this.btnCancelCurriculum.Name = "btnCancelCurriculum";
            this.lblSemesterStatus = new Label();
            this.lblSemesterStatus.Name = "lblSemesterStatus";
            ((System.ComponentModel.ISupportInitialize)(this.gridSpecializations)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridSemesterCourses)).BeginInit();
            this.SuspendLayout();

            this.AutoScaleDimensions = new SizeF(96F, 96F);
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.BackColor = Color.FromArgb(241, 245, 248);
            this.ClientSize = new Size(860, 650);
            this.Font = new Font("Segoe UI", 13F, FontStyle.Regular, GraphicsUnit.Pixel);
            this.Name = "ManageSpecializationsForm";
            this.Text = "ManageSpecializationsForm";
            this.FormBorderStyle = FormBorderStyle.None;

            this.pageSpecializations.Name = "pageSpecializations";
            this.pageSpecializations.Dock = DockStyle.Fill;
            this.pageSpecializations.Size = new Size(860,650);
            this.pageSpecializations.AutoScroll = true;
            this.pageCurriculum.Name = "pageCurriculum";
            this.pageCurriculum.Dock = DockStyle.Fill;
            this.pageCurriculum.Size = new Size(860,650);
            this.pageCurriculum.AutoScroll = true;
            this.pageCurriculum.Visible = false;
            this.pageSemester.Name = "pageSemester";
            this.pageSemester.Dock = DockStyle.Fill;
            this.pageSemester.Size = new Size(860,650);
            this.pageSemester.AutoScroll = true;
            this.pageSemester.Visible = false;

            this.pageSpecializationsTitle.Text = "Specializations";
            this.pageSpecializationsTitle.Location = new Point(0,0);
            this.pageSpecializationsTitle.Size = new Size(850,44);
            this.pageSpecializationsTitle.Font = new Font("Segoe UI",32F,FontStyle.Bold,GraphicsUnit.Pixel);
            this.pageSpecializationsTitle.ForeColor = Color.FromArgb(23,37,54);
            this.pageSpecializationsTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.pageSpecializationsSubtitle.Text = "Maintain each track's shared core courses, specialized courses and dependencies.";
            this.pageSpecializationsSubtitle.Location = new Point(0,48);
            this.pageSpecializationsSubtitle.Size = new Size(850,30);
            this.pageSpecializationsSubtitle.Font = new Font("Segoe UI",15F,FontStyle.Regular,GraphicsUnit.Pixel);
            this.pageSpecializationsSubtitle.ForeColor = Color.FromArgb(88,103,122);
            this.pageSpecializationsSubtitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            this.gridSpecializations.Name = "gridSpecializations";
            this.gridSpecializations.Location = new Point(0,90);
            this.gridSpecializations.Size = new Size(860,230);
            this.gridSpecializations.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.gridSpecializations.Columns.AddRange(new DataGridViewColumn[] {
                this.trackIdColumn, this.trackNameColumn, this.trackStructureColumn, this.trackActionColumn });
            this.trackIdColumn.Name = "SpecializationID";
            this.trackIdColumn.DataPropertyName = "SpecializationID";
            this.trackIdColumn.Visible = false;
            this.trackNameColumn.Name = "TrackName";
            this.trackNameColumn.DataPropertyName = "Name";
            this.trackNameColumn.HeaderText = "SPECIALIZATION";
            this.trackNameColumn.FillWeight = 28;
            this.trackStructureColumn.Name = "TrackStructure";
            this.trackStructureColumn.DataPropertyName = "Structure";
            this.trackStructureColumn.HeaderText = "STRUCTURE";
            this.trackStructureColumn.FillWeight = 44;
            this.trackActionColumn.Name = "TrackAction";
            this.trackActionColumn.HeaderText = "ACTION";
            this.trackActionColumn.Text = "Edit curriculum";
            this.trackActionColumn.UseColumnTextForButtonValue = true;
            this.trackActionColumn.FillWeight = 28;
            this.trackActionColumn.FlatStyle = FlatStyle.Flat;
            this.btnAddTrack.Text = "Add track";
            this.btnAddTrack.Location = new Point(0,336);
            this.btnAddTrack.Size = new Size(118,42);
            this.btnEditTrack.Text = "Edit track";
            this.btnEditTrack.Location = new Point(128,336);
            this.btnEditTrack.Size = new Size(118,42);
            this.btnRemoveTrack.Text = "Remove track";
            this.btnRemoveTrack.Location = new Point(256,336);
            this.btnRemoveTrack.Size = new Size(140,42);

            this.pageCurriculumTitle.Text = "Curriculum";
            this.pageCurriculumTitle.Location = new Point(0,0);
            this.pageCurriculumTitle.Size = new Size(650,44);
            this.pageCurriculumTitle.AutoEllipsis = true;
            this.pageCurriculumTitle.UseMnemonic = false;
            this.pageCurriculumTitle.Font = new Font("Segoe UI",32F,FontStyle.Bold,GraphicsUnit.Pixel);
            this.pageCurriculumTitle.ForeColor = Color.FromArgb(23,37,54);
            this.pageCurriculumTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.pageCurriculumSubtitle.Text = "Manage the specialization by year and semester.";
            this.pageCurriculumSubtitle.Location = new Point(0,48);
            this.pageCurriculumSubtitle.Size = new Size(850,30);
            this.pageCurriculumSubtitle.Font = new Font("Segoe UI",15F,FontStyle.Regular,GraphicsUnit.Pixel);
            this.pageCurriculumSubtitle.ForeColor = Color.FromArgb(88,103,122);
            this.pageCurriculumSubtitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.flowYears.Name = "flowYears";
            this.flowYears.Location = new Point(0,90);
            this.flowYears.Size = new Size(860,220);
            this.flowYears.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.flowYears.AutoScroll = true;
            this.flowYears.FlowDirection = FlowDirection.TopDown;
            this.flowYears.WrapContents = false;
            this.btnAddYear.Text = "+ Add year";
            this.btnAddYear.Location = new Point(350,324);
            this.btnAddYear.Size = new Size(140,42);
            this.btnAllSpecializations.Text = "All specializations";
            this.btnAllSpecializations.Location = new Point(0,380);
            this.btnAllSpecializations.Size = new Size(165,42);
            this.btnDependencies.Text = "View dependencies";
            this.btnDependencies.Location = new Point(175,380);
            this.btnDependencies.Size = new Size(165,42);
            this.lblPlanStatus.Location = new Point(0,432);
            this.lblPlanStatus.Size = new Size(850,44);
            this.lblPlanStatus.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.lblPlanStatus.ForeColor = Color.FromArgb(88,103,122);

            this.pageSemesterTitle.Text = "Edit Semester 1";
            this.pageSemesterTitle.Location = new Point(0,0);
            this.pageSemesterTitle.Size = new Size(850,44);
            this.pageSemesterTitle.Font = new Font("Segoe UI",32F,FontStyle.Bold,GraphicsUnit.Pixel);
            this.pageSemesterTitle.ForeColor = Color.FromArgb(23,37,54);
            this.pageSemesterTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.pageSemesterSubtitle.Text = "Specialization · Year 1";
            this.pageSemesterSubtitle.Location = new Point(0,48);
            this.pageSemesterSubtitle.Size = new Size(850,30);
            this.pageSemesterSubtitle.Font = new Font("Segoe UI",15F,FontStyle.Regular,GraphicsUnit.Pixel);
            this.pageSemesterSubtitle.ForeColor = Color.FromArgb(88,103,122);
            this.pageSemesterSubtitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.gridSemesterCourses.Name = "gridSemesterCourses";
            this.gridSemesterCourses.Location = new Point(0,90);
            this.gridSemesterCourses.Size = new Size(860,150);
            this.gridSemesterCourses.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.gridSemesterCourses.Columns.AddRange(new DataGridViewColumn[] {
                this.courseIdColumn, this.courseTitleColumn, this.courseCategoryColumn, this.courseCreditsColumn, this.courseActionColumn });
            this.courseIdColumn.Name = "CourseID";
            this.courseIdColumn.DataPropertyName = "CourseID";
            this.courseIdColumn.Visible = false;
            this.courseTitleColumn.Name = "CourseTitle";
            this.courseTitleColumn.DataPropertyName = "Course";
            this.courseTitleColumn.HeaderText = "COURSE TITLE";
            this.courseTitleColumn.FillWeight = 44;
            this.courseCategoryColumn.Name = "CourseCategory";
            this.courseCategoryColumn.DataPropertyName = "Category";
            this.courseCategoryColumn.HeaderText = "CATEGORY";
            this.courseCategoryColumn.FillWeight = 20;
            this.courseCreditsColumn.Name = "CreditHours";
            this.courseCreditsColumn.DataPropertyName = "Credits";
            this.courseCreditsColumn.HeaderText = "CREDIT HOURS";
            this.courseCreditsColumn.FillWeight = 19;
            this.courseActionColumn.Name = "CourseAction";
            this.courseActionColumn.HeaderText = "ACTION";
            this.courseActionColumn.Text = "Edit";
            this.courseActionColumn.UseColumnTextForButtonValue = true;
            this.courseActionColumn.FillWeight = 17;
            this.courseActionColumn.FlatStyle = FlatStyle.Flat;
            this.btnAddCourse.Text = "+ Add course";
            this.btnAddCourse.Location = new Point(350,256);
            this.btnAddCourse.Size = new Size(140,42);
            this.btnSaveCurriculum.Text = "Save curriculum";
            this.btnSaveCurriculum.Location = new Point(0,312);
            this.btnSaveCurriculum.Size = new Size(156,42);
            this.btnCancelCurriculum.Text = "Cancel";
            this.btnCancelCurriculum.Location = new Point(166,312);
            this.btnCancelCurriculum.Size = new Size(108,42);
            this.lblSemesterStatus.Location = new Point(0,365);
            this.lblSemesterStatus.Size = new Size(850,46);
            this.lblSemesterStatus.ForeColor = Color.FromArgb(88,103,122);
            this.lblSemesterStatus.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            this.pageSpecializations.Controls.AddRange(new Control[] { this.pageSpecializationsTitle,
                this.pageSpecializationsSubtitle,this.gridSpecializations,this.btnAddTrack,this.btnEditTrack,this.btnRemoveTrack });
            this.pageCurriculum.Controls.AddRange(new Control[] { this.pageCurriculumTitle,this.pageCurriculumSubtitle,
                this.btnEditSpecialization,this.flowYears,this.btnAddYear,this.btnAllSpecializations,this.btnDependencies,this.lblPlanStatus });
            this.pageSemester.Controls.AddRange(new Control[] { this.pageSemesterTitle,this.pageSemesterSubtitle,
                this.gridSemesterCourses,this.btnAddCourse,this.btnSaveCurriculum,this.btnCancelCurriculum,this.lblSemesterStatus });
            this.Controls.Add(this.pageSemester);
            this.Controls.Add(this.pageCurriculum);
            this.Controls.Add(this.pageSpecializations);
            ((System.ComponentModel.ISupportInitialize)(this.gridSpecializations)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridSemesterCourses)).EndInit();
            this.ResumeLayout(false);
        }

        private Panel pageSpecializations, pageCurriculum, pageSemester;
        private Label pageSpecializationsTitle, pageSpecializationsSubtitle, pageCurriculumTitle,
            pageCurriculumSubtitle, pageSemesterTitle, pageSemesterSubtitle, lblPlanStatus, lblSemesterStatus;
        private DataGridView gridSpecializations, gridSemesterCourses;
        private DataGridViewTextBoxColumn trackIdColumn, trackNameColumn, trackStructureColumn,
            courseIdColumn, courseTitleColumn, courseCategoryColumn, courseCreditsColumn;
        private DataGridViewButtonColumn trackActionColumn, courseActionColumn;
        private FlowLayoutPanel flowYears;
        private Button btnAddTrack, btnEditTrack, btnRemoveTrack, btnAddYear, btnAllSpecializations,
            btnEditSpecialization, btnDependencies, btnAddCourse, btnSaveCurriculum, btnCancelCurriculum;
    }
}
