using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace SCAIS
{
    public partial class ManageCoursesForm : Form
    {
        private int? editingCourseId;
        private int? editingOfferingId;
        private readonly ToolTip selectionDetails;
        private bool layingOutCatalog;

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

        public ManageCoursesForm()
        {
            InitializeComponent();
            DoubleBuffered = true;
            selectionDetails = new ToolTip(components);
            AdminManagementUi.StyleAdminTable(gridCatalog);
            AdminManagementUi.StyleAdminTable(gridOfferings);
            gridCatalog.CellFormatting += AdminManagementUi.FormatAvailability;
            gridOfferings.CellFormatting += AdminManagementUi.FormatAvailability;
            ReportStyle.Card(cardCourseSelection);
            gridCatalog.Layout += delegate { AlignSelectionCard(); };
            gridCatalog.ColumnWidthChanged += delegate { AlignSelectionCard(); };
            gridCatalog.DataBindingComplete += delegate { AlignSelectionCard(); };
            pageCatalog.SizeChanged += delegate { AlignSelectionCard(); };
            AlignSelectionCard();

            foreach (Button button in new Button[]
            {
                btnNewCourse, btnEditCourse, btnDeleteCourse, btnSaveCourse, btnCancelCourse,
                btnBackCatalog, btnSavedOfferings, btnNewOffering, btnEditOffering, btnDeleteOffering,
                btnSaveOffering, btnCancelOffering, btnBackOfferings
            })
            {
                AdminManagementUi.CenterActionButton(button);
                AdminManagementUi.RoundButton(button, button.BackColor != AdminManagementUi.Teal);
            }

            cmbCourseCategory.Items.AddRange(new object[] { "Core", "Specialized", "Elective" });
            ReportStyle.CategorySelector(cmbCourseCategory);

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
            btnCancelCourse.Click += delegate { ShowCatalog(); };
            btnSaveCourse.Click += delegate
            {
                if (String.Equals(CourseCategoryText, "Specialized", StringComparison.OrdinalIgnoreCase) &&
                    CourseSpecializationIds.Count == 0)
                {
                    MessageBox.Show(TopLevelControl ?? (Control)this,
                        "Select at least one specialization before saving a specialized course.",
                        "Specialization required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    pageCourseEditor.ScrollControlIntoView(listCourseSpecializations);
                    listCourseSpecializations.Focus();
                    return;
                }
                AdminManagementUi.RequestSave(this, CourseSaveRequested, this);
            };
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

        // The native scrollbar sits outside the visible column area. Keep the details card
        // aligned with the actual table, and move its actions down as requirements wrap.
        private void AlignSelectionCard()
        {
            if (layingOutCatalog || cardCourseSelection == null || tableSelectedRules == null) return;
            int columnsWidth = gridCatalog.Columns.GetColumnsWidth(DataGridViewElementStates.Visible);
            if (columnsWidth <= 0) return;
            int width = Math.Min(gridCatalog.ClientSize.Width, columnsWidth);
            if (width <= 40) return;

            layingOutCatalog = true;
            pageCatalog.SuspendLayout();
            try
            {
                cardCourseSelection.Width = width;
                cardCourseSelection.Top = gridCatalog.Bottom + 12;
                lblSelectedTitle.Width = Math.Max(1, cardCourseSelection.ClientSize.Width - 30);
                lblSelectedTitle.Height = Math.Max(26, MeasureLabelHeight(lblSelectedTitle));
                tableSelectedRules.Top = lblSelectedTitle.Bottom + 10;
                tableSelectedRules.Width = Math.Max(1, cardCourseSelection.ClientSize.Width - 30);
                // Allocate the column widths before measuring full text at the current window size.
                tableSelectedRules.PerformLayout();
                int[] columnWidths = tableSelectedRules.GetColumnWidths();
                Label[] details = { lblSelectedRules, lblSelectedCorequisites, lblSelectedOffering };
                if (columnWidths.Length != details.Length) return;
                int height = 38;
                for (int i = 0; i < details.Length; i++)
                    height = Math.Max(height, MeasureLabelHeight(details[i], columnWidths[i] - details[i].Margin.Horizontal));
                tableSelectedRules.Height = height;
                cardCourseSelection.Height = tableSelectedRules.Bottom + 15;

                btnNewCourse.Top = btnEditCourse.Top = btnDeleteCourse.Top = cardCourseSelection.Bottom + 14;
                lblCatalogStatus.Top = btnNewCourse.Bottom + 10;
            }
            finally
            {
                pageCatalog.ResumeLayout(true);
                layingOutCatalog = false;
            }
        }

        private static int MeasureLabelHeight(Label label, int? availableWidth = null)
        {
            int width = Math.Max(1, (availableWidth ?? label.Width) - label.Padding.Horizontal);
            Size textSize = TextRenderer.MeasureText(label.Text, label.Font, new Size(width, int.MaxValue),
                TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl | TextFormatFlags.NoPrefix);
            return textSize.Height + label.Padding.Vertical + 2;
        }

        private void RefreshSelectedCourse()
        {
            DataRowView row = AdminManagementUi.SelectedRow(gridCatalog);
            lblSelectedTitle.Text = row == null ? "No course selected" : "Edit " + AdminManagementUi.CellText(row, "Course");
            lblSelectedRules.Text = "Prerequisites · " + (row == null ? "—" : AdminManagementUi.CellText(row, "Prerequisites"));
            lblSelectedCorequisites.Text = "Corequisites · " + (row == null ? "—" : AdminManagementUi.CellText(row, "Corequisites"));
            string offering = row == null ? "—" : AdminManagementUi.CellText(row, "Offering");
            lblSelectedOffering.Text = "Offering · " + offering;
            lblSelectedOffering.ForeColor = AdminManagementUi.AvailabilityColor(offering);
            // Preserve the tooltips while displaying the full, wrapped details in the card.
            selectionDetails.SetToolTip(lblSelectedTitle, lblSelectedTitle.Text);
            selectionDetails.SetToolTip(lblSelectedRules, lblSelectedRules.Text);
            selectionDetails.SetToolTip(lblSelectedCorequisites, lblSelectedCorequisites.Text);
            selectionDetails.SetToolTip(lblSelectedOffering, lblSelectedOffering.Text);
            AlignSelectionCard();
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
            SetOfferingEditor(null, "", null, true);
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
            AlignSelectionCard();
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

        // Put existing requirements first while keeping every other course selectable.
        private static void ShowRequirements(CheckedListBox list, IEnumerable<int> ids)
        {
            var selected = new HashSet<int>(ids ?? new int[0]);
            var items = list.Items.Cast<AdminLookupItem>()
                .OrderByDescending(item => selected.Contains(item.Id)).ThenBy(item => item.Text).ToList();
            AdminManagementUi.FillChecklist(list, items);
            AdminManagementUi.SetCheckedIds(list, selected);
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
            ShowRequirements(listPrerequisites, prerequisites);
            ShowRequirements(listCorequisites, corequisites);
        }

        public void SetOfferingEditor(int? courseId, string academicYear, int? semesterId, bool currentlyOffered)
        {
            AdminManagementUi.SelectId(cmbOfferingCourse, courseId);
            cmbAcademicYear.SelectedIndex = cmbAcademicYear.Items.IndexOf(academicYear ?? "");
            AdminManagementUi.SelectId(cmbOfferingSemester, semesterId);
            pageOfferingEditorSubtitle.Text = currentlyOffered
                ? "Choose when the course appears in the student planner."
                : "Currently not offered. Saving makes it available in the selected semester.";
        }

        // Called by the service only after it has successfully saved the course.
        public void ShowCourseSaved(string courseDisplay)
        {
            pageCourseSavedSubtitle.Text = "Course catalog · " + (courseDisplay ?? "");
            ShowView(pageCourseSaved, "Catalog");
        }

        // Show confirmation only after the offering has been persisted.
        public void ShowOfferingSaved(string semesterDisplay)
        {
            pageOfferingSavedTitle.Text = "Offering saved";
            pageOfferingSavedSubtitle.Text = semesterDisplay ?? "";
            ShowView(pageOfferingSaved, "Offerings");
        }
    }
}
