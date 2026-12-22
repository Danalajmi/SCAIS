using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;

namespace SCAIS
{
    public partial class ManageCoursesForm : Form
    {
        private int? editingCourseId;
        private int? editingOfferingId;

        // The administration service can subscribe to these presentation events.
        public event EventHandler SectionChanged;
        public event EventHandler CourseEditorRequested;
        public event EventHandler CourseSaveRequested;
        public event EventHandler OfferingEditorRequested;
        public event EventHandler OfferingSaveRequested;
        public event EventHandler AcademicYearChanged;
        public event EventHandler CourseDeleteRequested;
        public event EventHandler OfferingDeleteRequested;

        public string CurrentSection { get; private set; }
        public string CurrentPage { get; private set; }
        public int? SelectedCourseId { get { return AdminManagementUi.RowId(AdminManagementUi.SelectedRow(gridCatalog), "CourseID"); } }
        public int? SelectedOfferingId { get { return AdminManagementUi.RowId(AdminManagementUi.SelectedRow(gridOfferings), "CourseOfferingID"); } }

        // Values collected by the presentation layer, not persisted here.
        public int? EditingCourseId { get { return editingCourseId; } }
        public string CourseCodeText { get { return txtCourseCode.Text; } }
        public string CourseTitleText { get { return txtCourseTitle.Text; } }
        public int CreditHours { get { return (int)numCredits.Value; } }
        public string CourseDescriptionText { get { return txtCourseDescription.Text; } }
        public string CourseCategoryText { get { return cmbCourseCategory.Text; } }
        public List<int> CourseSpecializationIds { get { return AdminManagementUi.CheckedIds(listCourseSpecializations); } }
        public List<int> PrerequisiteIds { get { return AdminManagementUi.CheckedIds(listPrerequisites); } }
        public List<int> CorequisiteIds { get { return AdminManagementUi.CheckedIds(listCorequisites); } }

        public int? EditingOfferingId { get { return editingOfferingId; } }
        public int? OfferingCourseId { get { return AdminManagementUi.SelectedId(cmbOfferingCourse); } }
        public int? OfferingSemesterId { get { return AdminManagementUi.SelectedId(cmbOfferingSemester); } }
        public string AcademicYearText { get { return cmbAcademicYear.Text; } }
        public string OfferingSemesterText { get { return cmbOfferingSemester.Text; } }
        public string AvailabilityText { get { return cmbAvailability.Text; } }

        public ManageCoursesForm()
        {
            InitializeComponent();
            Shown += delegate { ReportStyle.Table(gridCatalog); ReportStyle.Table(gridOfferings); };

            foreach (Button button in new Button[]
            {
                btnNewCourse, btnEditCourse, btnDeleteCourse, btnCatalogOfferings, btnSaveCourse, btnCancelCourse,
                btnBackCatalog, btnSavedOfferings, btnNewOffering, btnEditOffering, btnDeleteOffering,
                btnSaveOffering, btnCancelOffering, btnBackOfferings
            })
                AdminManagementUi.RoundButton(button, button.BackColor != AdminManagementUi.Teal);

            cmbCourseCategory.Items.AddRange(new object[] { "Core", "Specialized", "Elective" });
            cmbAvailability.Items.AddRange(new object[] { "Published", "Unpublished" });
            cmbAvailability.SelectedIndex = 0;
            cmbAvailability.SelectedIndexChanged += delegate
            {
                btnSaveOffering.Text = cmbAvailability.SelectedIndex == 1 ? "Save availability" : "Publish offering";
            };

            gridCatalog.SelectionChanged += delegate { RefreshSelectedCourse(); };
            gridCatalog.CellDoubleClick += delegate(object sender, DataGridViewCellEventArgs e)
            {
                if (e.RowIndex >= 0) OpenSelectedCourse();
            };
            gridOfferings.CellDoubleClick += delegate(object sender, DataGridViewCellEventArgs e)
            {
                if (e.RowIndex >= 0) OpenSelectedOffering();
            };

            btnNewCourse.Click += delegate { OpenCourseEditor(null); };
            btnDeleteCourse.Click += delegate { AdminManagementUi.RequestSave(this, CourseDeleteRequested, this); };
            btnEditCourse.Click += delegate { OpenSelectedCourse(); };
            btnCatalogOfferings.Click += delegate { ShowOfferings(); };
            btnCancelCourse.Click += delegate { ShowCatalog(); };
            btnSaveCourse.Click += delegate { AdminManagementUi.RequestSave(this, CourseSaveRequested, this); };
            btnBackCatalog.Click += delegate { ShowCatalog(); };
            btnSavedOfferings.Click += delegate { ShowOfferings(); };
            btnNewOffering.Click += delegate { OpenOfferingEditor(null); };
            btnDeleteOffering.Click += delegate { AdminManagementUi.RequestSave(this, OfferingDeleteRequested, this); };
            btnEditOffering.Click += delegate { OpenSelectedOffering(); };
            btnCancelOffering.Click += delegate { ShowOfferings(); };
            btnSaveOffering.Click += delegate { AdminManagementUi.RequestSave(this, OfferingSaveRequested, this); };
            btnBackOfferings.Click += delegate { ShowOfferings(); };
            cmbAcademicYear.SelectedIndexChanged += delegate
            {
                EventHandler handler = AcademicYearChanged;
                if (handler != null) handler(this, EventArgs.Empty);
            };

            ShowCatalog();
        }

        private void OpenSelectedCourse()
        {
            int? id = AdminManagementUi.RowId(AdminManagementUi.SelectedRow(gridCatalog), "CourseID");
            if (id.HasValue) OpenCourseEditor(id);
            else MessageBox.Show(this, "Select a course in the catalog, or use Add a course.",
                "SCAIS", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void OpenSelectedOffering()
        {
            int? id = AdminManagementUi.RowId(AdminManagementUi.SelectedRow(gridOfferings), "CourseOfferingID");
            if (id.HasValue) OpenOfferingEditor(id);
            else MessageBox.Show(this, "Select an offering, or use Set semester offering.",
                "SCAIS", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void RefreshSelectedCourse()
        {
            DataRowView row = AdminManagementUi.SelectedRow(gridCatalog);
            lblSelectedTitle.Text = row == null ? "No course selected" : AdminManagementUi.CellText(row, "Course");
            lblSelectedRules.Text = row == null
                ? "Select a course to review its prerequisites, corequisites and availability."
                : "Prerequisites: " + AdminManagementUi.CellText(row, "Prerequisites") +
                  "     Corequisites: " + AdminManagementUi.CellText(row, "Corequisites") +
                  "     Offering: " + AdminManagementUi.CellText(row, "Offering");
        }

        private void ShowView(Panel page, string section)
        {
            AdminManagementUi.ShowPage(page, pageCatalog, pageCourseEditor, pageCourseSaved,
                pageOfferings, pageOfferingEditor, pageOfferingSaved);
            CurrentSection = section;
            CurrentPage = page.Name;
            EventHandler handler = SectionChanged;
            if (handler != null) handler(this, EventArgs.Empty);
        }

        public void ShowCatalog()
        {
            ShowView(pageCatalog, "Catalog");
        }

        public void ShowOfferings()
        {
            ShowView(pageOfferings, "Offerings");
        }

        public void OpenCourseEditor(int? courseId)
        {
            editingCourseId = courseId;
            SetCourseEditor("", "", 3, null, "Core", "", null, null);
            ShowView(pageCourseEditor, "Catalog");
            EventHandler handler = CourseEditorRequested;
            if (handler != null) handler(this, EventArgs.Empty);
        }

        public void OpenOfferingEditor(int? offeringId)
        {
            editingOfferingId = offeringId;
            SetOfferingEditor(null, "", null, "Published");
            ShowView(pageOfferingEditor, "Offerings");
            EventHandler handler = OfferingEditorRequested;
            if (handler != null) handler(this, EventArgs.Empty);
        }

        // The table uses the display column names defined in the grid designer.
        public void BindCatalog(DataTable courses)
        {
            AdminManagementUi.BindGrid(gridCatalog, courses);
            lblCatalogStatus.Text = courses == null ? "No catalog data loaded." : courses.Rows.Count == 0 ? "No courses found." : courses.Rows.Count + " courses";
            RefreshSelectedCourse();
        }

        public void BindOfferings(DataTable offerings)
        {
            AdminManagementUi.BindGrid(gridOfferings, offerings);
            lblOfferingStatus.Text = offerings == null ? "No semester offerings loaded." : offerings.Rows.Count == 0 ? "No offerings found." : offerings.Rows.Count + " offerings";
        }

        public void BindCourseChoices(IEnumerable<AdminLookupItem> courses)
        {
            // Materialize once so each selector receives its own independent items.
            List<AdminLookupItem> items = courses == null ? new List<AdminLookupItem>() : new List<AdminLookupItem>(courses);
            AdminManagementUi.FillChecklist(listPrerequisites, items);
            AdminManagementUi.FillChecklist(listCorequisites, items);
            AdminManagementUi.FillLookup(cmbOfferingCourse, items);
        }

        public void BindSpecializationChoices(IEnumerable<AdminLookupItem> specializations)
        {
            AdminManagementUi.FillChecklist(listCourseSpecializations, specializations);
        }

        public void BindAcademicYears(IEnumerable<string> years)
        {
            cmbAcademicYear.Items.Clear();
            if (years != null)
                foreach (string year in years) cmbAcademicYear.Items.Add(year);
            cmbAcademicYear.SelectedIndex = -1;
        }

        public void BindSemesterChoices(IEnumerable<AdminLookupItem> semesters)
        {
            AdminManagementUi.FillLookup(cmbOfferingSemester, semesters);
        }

        public void SetCourseEditor(string code, string title, int credits, IEnumerable<int> specializationIds,
            string category, string description, IEnumerable<int> prerequisites, IEnumerable<int> corequisites)
        {
            txtCourseCode.Text = code ?? String.Empty;
            txtCourseTitle.Text = title ?? String.Empty;
            numCredits.Value = Math.Max(numCredits.Minimum, Math.Min(numCredits.Maximum, credits));
            AdminManagementUi.SetCheckedIds(listCourseSpecializations, specializationIds);
            cmbCourseCategory.SelectedIndex = cmbCourseCategory.Items.IndexOf(category ?? "");
            txtCourseDescription.Text = description ?? String.Empty;
            AdminManagementUi.SetCheckedIds(listPrerequisites, prerequisites);
            AdminManagementUi.SetCheckedIds(listCorequisites, corequisites);
        }

        public void SetOfferingEditor(int? courseId, string academicYear, int? semesterId, string availability)
        {
            AdminManagementUi.SelectId(cmbOfferingCourse, courseId);
            cmbAcademicYear.SelectedIndex = cmbAcademicYear.Items.IndexOf(academicYear ?? "");
            AdminManagementUi.SelectId(cmbOfferingSemester, semesterId);
            cmbAvailability.SelectedIndex = cmbAvailability.Items.IndexOf(availability ?? "");
        }

        // Called by the service only after it has successfully saved the course.
        public void ShowCourseSaved(string courseDisplay)
        {
            pageCourseSavedSubtitle.Text = "Course catalog · " + (courseDisplay ?? "");
            ShowView(pageCourseSaved, "Catalog");
        }

        // Called by the service only after it has successfully saved availability.
        public void ShowOfferingSaved(string semesterDisplay, bool published)
        {
            pageOfferingSavedTitle.Text = published ? "Offering published" : "Offering updated";
            pageOfferingSavedSubtitle.Text = semesterDisplay ?? "";
            ShowView(pageOfferingSaved, "Offerings");
        }
    }
}
