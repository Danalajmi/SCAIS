using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace SCAIS
{
    public partial class ManageSpecializationsForm : Form
    {
        private int? activeSpecializationId;
        private int? selectedTerm;
        private AdminCurriculumPlan plan;
        private List<AdminCurriculumEntry> staged;
        private bool dirty;
        private bool resizing;
        private Panel coursePicker;
        public event EventHandler SpecializationsDisplayed;
        public event EventHandler CurriculumViewRequested;
        public event EventHandler CurriculumSaveRequested;
        public event EventHandler AddYearRequested;
        public event EventHandler AddTrackRequested;
        public event EventHandler EditTrackRequested;
        public event EventHandler RemoveTrackRequested;

        public int? SelectedSpecializationId { get { return AdminManagementUi.RowId(AdminManagementUi.SelectedRow(gridSpecializations),"SpecializationID"); } }
        public int? ActiveSpecializationId { get { return activeSpecializationId; } }
        public List<AdminCurriculumEntry> OriginalEntries { get { return plan.Entries.Select(CopyEntry).ToList(); } }
        public List<AdminCurriculumEntry> StagedEntries { get { return staged.Select(CopyEntry).ToList(); } }

        public ManageSpecializationsForm()
        {
            InitializeComponent();
            StyleGrid(gridSpecializations);
            StyleGrid(gridSemesterCourses);
            gridSpecializations.CellPainting += PaintActionButton;
            gridSemesterCourses.CellPainting += PaintActionButton;
            trackNameColumn.DefaultCellStyle.Font = new Font("Segoe UI",13F,FontStyle.Bold,GraphicsUnit.Pixel);
            courseTitleColumn.DefaultCellStyle.Font = new Font("Segoe UI",13F,FontStyle.Bold,GraphicsUnit.Pixel);
            foreach (Button button in new[] {btnAddTrack,btnEditTrack,btnRemoveTrack,btnAllSpecializations,btnDependencies,btnCancelCurriculum})
                StyleButton(button,false);
            foreach (Button button in new[] {btnAddYear,btnAddCourse,btnSaveCurriculum})
                StyleButton(button,true);
            gridSpecializations.CellContentClick += delegate(object sender,DataGridViewCellEventArgs e)
            {
                if (e.RowIndex>=0 && e.ColumnIndex==trackActionColumn.Index)
                    OpenTrack(AdminManagementUi.RowId(gridSpecializations.Rows[e.RowIndex].DataBoundItem as DataRowView,"SpecializationID"));
            };
            gridSpecializations.CellDoubleClick += delegate(object sender,DataGridViewCellEventArgs e)
            {
                if (e.RowIndex>=0 && e.ColumnIndex!=trackActionColumn.Index)
                    OpenTrack(AdminManagementUi.RowId(gridSpecializations.Rows[e.RowIndex].DataBoundItem as DataRowView,"SpecializationID"));
            };
            gridSemesterCourses.CellContentClick += delegate(object sender,DataGridViewCellEventArgs e)
            {
                if (e.RowIndex>=0 && e.ColumnIndex==courseActionColumn.Index)
                {
                    int? id=AdminManagementUi.RowId(gridSemesterCourses.Rows[e.RowIndex].DataBoundItem as DataRowView,"CourseID");
                    if (id.HasValue && plan.SchedulingSupported)
                    {
                        if (coursePicker!=null)
                        {
                            MessageBox.Show(this,"Finish or cancel the course selection first.","SCAIS",
                                MessageBoxButtons.OK,MessageBoxIcon.Information);
                            return;
                        }
                        EditEntry(id);
                    }
                }
            };
            btnAddTrack.Click += delegate { Raise(AddTrackRequested); };
            btnEditTrack.Click += delegate { if (RequireSelectedTrack()) Raise(EditTrackRequested); };
            btnRemoveTrack.Click += delegate { if (RequireSelectedTrack()) Raise(RemoveTrackRequested); };
            btnAllSpecializations.Click += delegate { ShowSpecializations(); };
            btnDependencies.Click += delegate { ViewDependencies(); };
            btnAddYear.Click += delegate
            {
                if (plan!=null && MessageBox.Show(this,"Add Year "+(plan.DurationYears+1)+" with Semester 1 and Semester 2?",
                    "Add study year",MessageBoxButtons.YesNo,MessageBoxIcon.Question)==DialogResult.Yes)
                    Raise(AddYearRequested);
            };
            btnAddCourse.Click += delegate
            {
                SelectSemesterCourses();
            };
            btnSaveCurriculum.Click += delegate { if (dirty) AdminManagementUi.RequestSave(this,CurriculumSaveRequested,this); else RenderOverview(); };
            btnCancelCurriculum.Click += delegate
            {
                if (DiscardDraft()) { staged=null; dirty=false; RenderOverview(); }
            };
            SizeChanged += delegate { LayoutList(); LayoutOverview(); LayoutSemester(); };
            ShowSpecializations();
        }

        private static void StyleGrid(DataGridView grid)
        {
            grid.BackgroundColor=Color.White;
            grid.BorderStyle=BorderStyle.None;
            grid.ReadOnly=true;
            grid.AllowUserToAddRows=false;
            grid.AllowUserToDeleteRows=false;
            grid.AllowUserToResizeRows=false;
            grid.AllowUserToResizeColumns=false;
            grid.AllowUserToOrderColumns=false;
            grid.ScrollBars=ScrollBars.Both;
            grid.AutoGenerateColumns=false;
            grid.AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill;
            grid.RowHeadersVisible=false;
            grid.MultiSelect=false;
            grid.SelectionMode=DataGridViewSelectionMode.FullRowSelect;
            grid.EnableHeadersVisualStyles=false;
            grid.ColumnHeadersHeight=40;
            grid.ColumnHeadersHeightSizeMode=DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.ColumnHeadersDefaultCellStyle.BackColor=Color.FromArgb(230,237,243);
            grid.ColumnHeadersDefaultCellStyle.ForeColor=AdminManagementUi.Muted;
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor=grid.ColumnHeadersDefaultCellStyle.BackColor;
            grid.ColumnHeadersDefaultCellStyle.SelectionForeColor=grid.ColumnHeadersDefaultCellStyle.ForeColor;
            grid.ColumnHeadersDefaultCellStyle.Font=new Font("Segoe UI",12F,FontStyle.Bold,GraphicsUnit.Pixel);
            grid.RowTemplate.Height=52;
            grid.DefaultCellStyle.BackColor=Color.White;
            grid.DefaultCellStyle.ForeColor=AdminManagementUi.Ink;
            grid.DefaultCellStyle.SelectionBackColor=Color.FromArgb(237,239,241);
            grid.DefaultCellStyle.SelectionForeColor=AdminManagementUi.Ink;
            grid.AlternatingRowsDefaultCellStyle.BackColor=Color.FromArgb(244,247,249);
            grid.CellBorderStyle=DataGridViewCellBorderStyle.SingleHorizontal;
            grid.GridColor=AdminManagementUi.Border;
            grid.ColumnHeadersBorderStyle=DataGridViewHeaderBorderStyle.None;
            foreach (DataGridViewColumn column in grid.Columns)
            {
                // The page uses a consistent catalog order, not clickable sort headers.
                column.SortMode=DataGridViewColumnSortMode.NotSortable;
                if (column is DataGridViewButtonColumn)
                {
                    column.HeaderCell.Style.Alignment=DataGridViewContentAlignment.MiddleCenter;
                    column.DefaultCellStyle.Alignment=DataGridViewContentAlignment.MiddleCenter;
                    column.MinimumWidth=column.Name=="TrackAction"?164:108;
                    column.AutoSizeMode=DataGridViewAutoSizeColumnMode.None;
                    column.Width=column.Name=="TrackAction"?174:116;
                }
            }
        }

        // Paint an inset, rounded action instead of the default full-cell button.
        private static void PaintActionButton(object sender, DataGridViewCellPaintingEventArgs e)
        {
            DataGridView grid=(DataGridView)sender;
            if (e.RowIndex<0 || e.ColumnIndex<0 || !(grid.Columns[e.ColumnIndex] is DataGridViewButtonColumn))
                return;

            e.Paint(e.ClipBounds,DataGridViewPaintParts.Background |
                DataGridViewPaintParts.SelectionBackground | DataGridViewPaintParts.Border);
            float scale=e.Graphics.DpiX/96F;
            bool track=grid.Columns[e.ColumnIndex].Name=="TrackAction";
            int width=Math.Min(e.CellBounds.Width-16,(int)((track?148:88)*scale));
            int height=Math.Min(e.CellBounds.Height-10,(int)(34*scale));
            if (width<12 || height<12) { e.Handled=true; return; }
            Rectangle bounds=new Rectangle(e.CellBounds.Left+(e.CellBounds.Width-width)/2,
                e.CellBounds.Top+(e.CellBounds.Height-height)/2,width,height);
            SmoothingMode old=e.Graphics.SmoothingMode;
            try
            {
                e.Graphics.SmoothingMode=SmoothingMode.AntiAlias;
                using (GraphicsPath path=AdminManagementUi.RoundedPath(bounds.X,bounds.Y,bounds.Width-1,bounds.Height-1,6))
                using (SolidBrush fill=new SolidBrush(Color.White))
                using (Pen border=new Pen(AdminManagementUi.Border))
                {
                    e.Graphics.FillPath(fill,path);
                    e.Graphics.DrawPath(border,path);
                }
                using (Font font=new Font("Segoe UI",10F,FontStyle.Bold,GraphicsUnit.Point))
                    TextRenderer.DrawText(e.Graphics,Convert.ToString(e.FormattedValue),font,bounds,
                        AdminManagementUi.Ink,TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter|
                        TextFormatFlags.SingleLine|TextFormatFlags.EndEllipsis);
            }
            finally { e.Graphics.SmoothingMode=old; }
            e.Handled=true;
        }

        private static void StyleButton(Button button,bool primary)
        {
            button.Font=new Font("Segoe UI",13F,FontStyle.Bold,GraphicsUnit.Pixel);
            button.FlatStyle=FlatStyle.Flat;
            button.UseVisualStyleBackColor=false;
            Action recolor=delegate
            {
                button.BackColor=!button.Enabled?Color.FromArgb(230,236,240):primary?AdminManagementUi.Teal:Color.White;
                button.ForeColor=!button.Enabled?AdminManagementUi.Muted:primary?Color.White:AdminManagementUi.Ink;
                button.Cursor=button.Enabled?Cursors.Hand:Cursors.Default;
            };
            button.EnabledChanged+=delegate { recolor(); };
            recolor();
            AdminManagementUi.RoundButton(button,!primary);
        }

        private static void StyleCard(Panel panel)
        {
            panel.BorderStyle=BorderStyle.None;
            EventHandler update=delegate
            {
                if (panel.Width<16 || panel.Height<16) return;
                using (GraphicsPath path=AdminManagementUi.RoundedPath(0,0,panel.Width,panel.Height,8))
                {
                    Region previous=panel.Region;
                    panel.Region=new Region(path);
                    if (previous!=null) previous.Dispose();
                }
            };
            panel.SizeChanged+=update;
            update(panel,EventArgs.Empty);
            panel.Paint+=delegate(object sender,PaintEventArgs e)
            {
                if (panel.Width<16 || panel.Height<16) return;
                e.Graphics.SmoothingMode=SmoothingMode.AntiAlias;
                using (GraphicsPath path=AdminManagementUi.RoundedPath(1,1,panel.Width-3,panel.Height-3,7))
                using (Pen border=new Pen(AdminManagementUi.Border))
                    e.Graphics.DrawPath(border,path);
            };
        }

        private static Label TextLabel(string text,int size,bool bold)
        {
            return new Label {Text=text,Font=new Font("Segoe UI",size,bold?FontStyle.Bold:FontStyle.Regular,GraphicsUnit.Pixel),
                ForeColor=bold?AdminManagementUi.Ink:AdminManagementUi.Muted,AutoEllipsis=true,UseMnemonic=false};
        }

        private void Raise(EventHandler handler) { if (handler!=null) handler(this,EventArgs.Empty); }

        private bool RequireSelectedTrack()
        {
            if (SelectedSpecializationId.HasValue) return true;
            MessageBox.Show(this,"Select a specialization first.","SCAIS",MessageBoxButtons.OK,MessageBoxIcon.Information);
            return false;
        }

        internal bool DiscardDraft()
        {
            return !dirty || MessageBox.Show(this,"Discard the unsaved curriculum changes?","Unsaved changes",
                MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)==DialogResult.Yes;
        }

        public void ShowSpecializations()
        {
            if (!DiscardDraft()) return;
            CloseCoursePicker();
            dirty=false;
            staged=null;
            plan=null;
            activeSpecializationId=null;
            AdminManagementUi.ShowPage(pageSpecializations,pageSpecializations,pageCurriculum,pageSemester);
            Raise(SpecializationsDisplayed);
        }

        public void BindSpecializations(DataTable rows)
        {
            AdminManagementUi.BindGrid(gridSpecializations,rows);
            LayoutList();
        }

        private void LayoutList()
        {
            if (gridSpecializations==null) return;
            gridSpecializations.Height=Math.Max(94,Math.Min(302,42+gridSpecializations.Rows.Count*52));
            int top=gridSpecializations.Bottom+16;
            btnAddTrack.Top=btnEditTrack.Top=btnRemoveTrack.Top=top;
            btnAddTrack.Left=gridSpecializations.Left;
            btnEditTrack.Left=btnAddTrack.Right+10;
            btnRemoveTrack.Left=btnEditTrack.Right+10;
            btnEditTrack.Height=btnRemoveTrack.Height=btnAddTrack.Height;
        }

        private void OpenTrack(int? id)
        {
            if (!id.HasValue) return;
            activeSpecializationId=id;
            Raise(CurriculumViewRequested);
        }

        public void SetPlan(AdminCurriculumPlan value)
        {
            plan=value;
            activeSpecializationId=value.SpecializationId;
            staged=null;
            dirty=false;
            RenderOverview();
        }

        // Called only after the service has committed; prevent a failed reload from resubmitting edits.
        public void MarkPlanSaved()
        {
            plan.Entries=staged.Select(CopyEntry).ToList();
            staged=null;
            dirty=false;
            RenderOverview();
        }

        private void RenderOverview()
        {
            if (plan==null) return;
            CloseCoursePicker();
            pageCurriculumTitle.Text=plan.SpecializationName+" curriculum";
            pageCurriculumSubtitle.Text="Manage the "+plan.SpecializationName+" specialization by year and semester.";
            flowYears.SuspendLayout();
            try
            {
                while (flowYears.Controls.Count>0)
                {
                    Control old=flowYears.Controls[0];
                    flowYears.Controls.RemoveAt(0);
                    old.Dispose();
                }
                for (int year=1;year<=plan.DurationYears;year++)
                    flowYears.Controls.Add(CreateYearCard(year));
                // Unassigned entries are shown in the semester's Add course selector instead.

            }
            finally { flowYears.ResumeLayout(); }

            btnAddYear.Enabled=plan.SchedulingSupported && plan.DurationYears<AdminCurriculumPlan.MaxYears;
            int unassigned=plan.Entries.Count(e=>!e.StudyOrder.HasValue);
            lblPlanStatus.Text=!plan.SchedulingSupported
                ? "Database placement migration required. Existing curriculum courses appear in Add course; editing is read-only."
                : unassigned>0 ? unassigned+" curriculum course(s) awaiting assignment. Find them under Add course." : "";
            AdminManagementUi.ShowPage(pageCurriculum,pageSpecializations,pageCurriculum,pageSemester);
            LayoutOverview();
        }

        private Panel CreateYearCard(int year)
        {
            Panel card=new Panel {BackColor=Color.White,
                Height=168,Margin=new Padding(0,0,0,12),Padding=new Padding(14)};
            StyleCard(card);
            Label title=TextLabel("Year "+year,19,true);
            title.Dock=DockStyle.Top;
            title.Height=30;
            TableLayoutPanel columns=new TableLayoutPanel {Dock=DockStyle.Fill,ColumnCount=2,RowCount=1,Padding=new Padding(0,5,0,0)};
            columns.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,50));
            columns.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,50));
            for (int semester=1;semester<=2;semester++)
            {
                int term=(year-1)*2+semester;
                Panel block=CreateSemesterCard("Semester "+semester,term,plan.Entries.Where(e=>e.StudyOrder==term).ToList());
                block.Dock=DockStyle.Fill;
                block.Margin=new Padding(0,0,semester==1?10:0,0);
                columns.Controls.Add(block,semester-1,0);
            }
            card.Controls.Add(columns);
            card.Controls.Add(title);
            return card;
        }

        private Panel CreateSemesterCard(string title,int term,List<AdminCurriculumEntry> entries)
        {
            Panel card=new Panel {BackColor=Color.FromArgb(237,242,247),
                Height=110,Margin=new Padding(0,0,0,12)};
            StyleCard(card);
            Label heading=TextLabel(title,17,true);
            heading.Location=new Point(12,10);
            heading.Size=new Size(125,24);
            Label summary=TextLabel(entries.Count+" courses · "+entries.Sum(e=>e.CreditHours)+" credit hours",12,false);
            summary.TextAlign=ContentAlignment.MiddleRight;
            summary.Location=new Point(142,11);
            summary.Size=new Size(110,22);
            Button edit=new Button {Text="Edit semester",Location=new Point(12,49),Size=new Size(135,33),
                Enabled=true};
            StyleButton(edit,false);
            edit.Click+=delegate { OpenSemester(term); };
            card.Controls.Add(heading);
            card.Controls.Add(summary);
            card.Controls.Add(edit);
            card.Resize+=delegate
            {
                summary.Width=Math.Max(0,card.ClientSize.Width-summary.Left-12);
            };
            return card;
        }

        private void LayoutOverview()
        {
            if (flowYears==null || plan==null || resizing) return;
            resizing=true;
            try
            {
                int naturalHeight=flowYears.Controls.Cast<Control>().Sum(c=>c.Height+c.Margin.Vertical)+3;
                flowYears.Height=Math.Max(110,Math.Min(naturalHeight,Math.Max(110,pageCurriculum.ClientSize.Height-245)));
                int width=Math.Max(340,flowYears.ClientSize.Width-20);
                foreach (Control card in flowYears.Controls) card.Width=width;
                btnAddYear.Top=flowYears.Bottom+8;
                btnAddYear.Left=Math.Max(0,(pageCurriculum.ClientSize.Width-btnAddYear.Width)/2);
                btnAllSpecializations.Top=btnDependencies.Top=btnAddYear.Bottom+14;
                lblPlanStatus.Top=btnAllSpecializations.Bottom+10;
            }
            finally { resizing=false; }
        }

        private void OpenSemester(int? term)
        {
            if (plan==null) return;
            CloseCoursePicker();
            selectedTerm=term;
            staged=plan.Entries.Select(CopyEntry).ToList();
            dirty=false;
            pageSemesterTitle.Text=term.HasValue?"Edit Semester "+((term.Value-1)%2+1):"Manage curriculum courses";
            pageSemesterSubtitle.Text=plan.SpecializationName+(term.HasValue?" · Year "+((term.Value-1)/2+1):" · No study semester assigned");
            btnSaveCurriculum.Enabled=plan.SchedulingSupported;
            btnCancelCurriculum.Text=btnSaveCurriculum.Enabled?"Cancel":"Back";
            AdminManagementUi.ShowPage(pageSemester,pageSpecializations,pageCurriculum,pageSemester);
            BindSemesterRows();
        }

        private static AdminCurriculumEntry CopyEntry(AdminCurriculumEntry entry)
        {
            AdminCurriculumEntry copy=new AdminCurriculumEntry
            {
                SpecializationId=entry.SpecializationId,CourseId=entry.CourseId,CourseDisplay=entry.CourseDisplay,
                CreditHours=entry.CreditHours,Category=entry.Category,RecommendedYear=entry.RecommendedYear,RecommendedTerm=entry.RecommendedTerm,
                DependencyText=entry.DependencyText
            };
            copy.PrerequisiteIds.AddRange(entry.PrerequisiteIds);
            return copy;
        }

        private void BindSemesterRows()
        {
            DataTable table=new DataTable();
            table.Columns.Add("CourseID",typeof(int));
            table.Columns.Add("Course");
            table.Columns.Add("Category");
            table.Columns.Add("Credits",typeof(int));
            foreach (AdminCurriculumEntry entry in staged.Where(e=>e.StudyOrder==selectedTerm).OrderBy(e=>e.CourseDisplay))
                table.Rows.Add(entry.CourseId,entry.CourseDisplay,entry.Category.ToString(),entry.CreditHours);
            AdminManagementUi.BindGrid(gridSemesterCourses,table);
            lblSemesterStatus.Text=selectedTerm.HasValue && !plan.SchedulingSupported
                ? "Preview only: use Add course to browse options. Saving semester assignments requires database setup."
                : dirty?"Unsaved changes — select Save curriculum to apply them.":
                table.Rows.Count==0?"No courses assigned. Use Add course to choose existing catalog courses.":"";
            LayoutSemester();
        }

        private void LayoutSemester()
        {
            if (gridSemesterCourses==null) return;
            pageSemester.SuspendLayout();
            try
            {
                gridSemesterCourses.Height=Math.Max(94,Math.Min(302,42+gridSemesterCourses.Rows.Count*52));
                btnAddCourse.Top=gridSemesterCourses.Bottom+12;
                btnAddCourse.Width=coursePicker==null?140:184;
                btnAddCourse.Left=gridSemesterCourses.Left+Math.Max(0,(gridSemesterCourses.Width-btnAddCourse.Width)/2);
                int bottom=btnAddCourse.Bottom;
                if (coursePicker!=null)
                {
                    coursePicker.SetBounds(gridSemesterCourses.Left,bottom+8,gridSemesterCourses.Width,390);
                    bottom=coursePicker.Bottom;
                }
                btnSaveCurriculum.Top=btnCancelCurriculum.Top=bottom+16;
                btnSaveCurriculum.Left=gridSemesterCourses.Left;
                btnCancelCurriculum.Left=btnSaveCurriculum.Right+10;
                btnCancelCurriculum.Height=btnSaveCurriculum.Height;
                lblSemesterStatus.Top=btnSaveCurriculum.Bottom+10;
            }
            finally { pageSemester.ResumeLayout(true); }
        }

        private void CloseCoursePicker()
        {
            if (coursePicker!=null)
            {
                Panel previous=coursePicker;
                coursePicker=null;
                pageSemester.Controls.Remove(previous);
                previous.Dispose();
                pageSemester.AutoScrollPosition=Point.Empty;
            }
            btnAddCourse.Text="+ Add course";
            btnSaveCurriculum.Enabled=plan!=null && plan.SchedulingSupported;
        }

        private static DataGridViewTextBoxColumn PickerColumn(string title,float weight,int minimumWidth)
        {
            return new DataGridViewTextBoxColumn
            {
                HeaderText=title,FillWeight=weight,MinimumWidth=minimumWidth,
                ReadOnly=true,SortMode=DataGridViewColumnSortMode.NotSortable
            };
        }

        // Expand a searchable table in the semester page, rather than opening another window.
        // Calendar offerings guide the selection; they never determine the study year.
        private void SelectSemesterCourses()
        {
            if (coursePicker!=null)
            {
                CloseCoursePicker();
                LayoutSemester();
                return;
            }
            if (plan==null || staged==null || !selectedTerm.HasValue) return;
            int term=selectedTerm.Value;
            int semester=(term-1)%AdminCurriculumPlan.SemestersPerYear+1;
            Dictionary<int,AdminCurriculumEntry> unassigned=staged.Where(e=>!e.StudyOrder.HasValue)
                .ToDictionary(e=>e.CourseId);
            HashSet<int> scheduled=new HashSet<int>(staged.Where(e=>e.StudyOrder.HasValue).Select(e=>e.CourseId));
            List<AdminCurriculumCourseOption> choices=plan.Catalog.Where(c=>!scheduled.Contains(c.CourseId) &&
                (unassigned.ContainsKey(c.CourseId) || c.RelevantToTrack)).ToList();

            Panel panel=new Panel {BackColor=Color.White,Anchor=AnchorStyles.Top|AnchorStyles.Left|AnchorStyles.Right};
            panel.SetBounds(gridSemesterCourses.Left,btnAddCourse.Bottom+8,gridSemesterCourses.Width,390);
            StyleCard(panel);
            TableLayoutPanel layout=new TableLayoutPanel {Dock=DockStyle.Fill,ColumnCount=1,RowCount=5,Padding=new Padding(12)};
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute,26));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute,58));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent,100));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute,38));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute,42));

            Label title=TextLabel("Select courses from catalog",17,true);
            title.Dock=DockStyle.Fill;
            title.Margin=Padding.Empty;
            layout.Controls.Add(title,0,0);

            TableLayoutPanel filters=new TableLayoutPanel {Dock=DockStyle.Fill,ColumnCount=3,RowCount=2,Margin=Padding.Empty};
            filters.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,44));
            filters.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,28));
            filters.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,28));
            filters.RowStyles.Add(new RowStyle(SizeType.Absolute,20));
            filters.RowStyles.Add(new RowStyle(SizeType.Percent,100));
            Label searchLabel=TextLabel("Search by course code or name",13,true);
            Label yearLabel=TextLabel("Academic year",13,true);
            Label availabilityLabel=TextLabel("Availability",13,true);
            searchLabel.Dock=yearLabel.Dock=availabilityLabel.Dock=DockStyle.Fill;
            TextBox search=new TextBox {Dock=DockStyle.Fill,Font=new Font("Segoe UI",10F),
                Margin=new Padding(3,3,9,3),AccessibleName="Search courses by code or name"};
            ComboBox academicYear=new ComboBox {DropDownStyle=ComboBoxStyle.DropDownList,Dock=DockStyle.Fill,
                Font=new Font("Segoe UI",10F),Margin=new Padding(3,3,9,3),AccessibleName="Academic year"};
            foreach (string year in plan.AcademicYears) academicYear.Items.Add(year);
            if (academicYear.Items.Count>0) academicYear.SelectedIndex=0;
            else academicYear.Enabled=false;
            ComboBox availabilityFilter=new ComboBox {DropDownStyle=ComboBoxStyle.DropDownList,Dock=DockStyle.Fill,
                Font=new Font("Segoe UI",10F),AccessibleName="Offering availability",Enabled=academicYear.Enabled};
            availabilityFilter.Items.AddRange(new object[]{"All","Published","Unpublished","Not offered"});
            availabilityFilter.SelectedIndex=0;
            filters.Controls.Add(searchLabel,0,0);
            filters.Controls.Add(yearLabel,1,0);
            filters.Controls.Add(availabilityLabel,2,0);
            filters.Controls.Add(search,0,1);
            filters.Controls.Add(academicYear,1,1);
            filters.Controls.Add(availabilityFilter,2,1);
            layout.Controls.Add(filters,0,1);

            DataGridView list=new DataGridView {Dock=DockStyle.Fill,Margin=Padding.Empty,AccessibleName="Eligible course selection"};
            list.Columns.Add(new DataGridViewCheckBoxColumn
            {
                Name="ChooseCourse",HeaderText="",ReadOnly=false,ThreeState=false,
                AutoSizeMode=DataGridViewAutoSizeColumnMode.None,Width=42,
                SortMode=DataGridViewColumnSortMode.NotSortable
            });
            list.Columns.Add(PickerColumn("COURSE",40,140));
            list.Columns.Add(PickerColumn("CATEGORY",18,82));
            list.Columns.Add(PickerColumn("CREDITS",11,60));
            list.Columns.Add(PickerColumn("CURRICULUM",16,88));
            list.Columns.Add(PickerColumn("OFFERING",18,96));
            StyleGrid(list);
            list.ReadOnly=false;
            list.Columns[0].ReadOnly=false;
            for (int column=1;column<list.Columns.Count;column++) list.Columns[column].ReadOnly=true;
            list.RowTemplate.Height=42;
            list.EditMode=DataGridViewEditMode.EditOnEnter;
            list.Columns[0].DefaultCellStyle.Alignment=DataGridViewContentAlignment.MiddleCenter;
            list.Columns[3].DefaultCellStyle.Alignment=DataGridViewContentAlignment.MiddleCenter;
            list.Columns[3].HeaderCell.Style.Alignment=DataGridViewContentAlignment.MiddleCenter;
            layout.Controls.Add(list,0,2);

            Label note=TextLabel("",13,false);
            note.Dock=DockStyle.Fill;
            note.Margin=new Padding(0,4,0,0);
            layout.Controls.Add(note,0,3);
            FlowLayoutPanel actions=new FlowLayoutPanel {Dock=DockStyle.Fill,WrapContents=false,Margin=Padding.Empty};
            Button add=new Button {Text="Add selected (0)",Size=new Size(150,34),Enabled=false,Margin=new Padding(0,0,8,0)};
            Button cancel=new Button {Text="Cancel selection",Size=new Size(128,34),Margin=new Padding(0,0,8,0)};
            Button clear=new Button {Text="Clear selection",Size=new Size(120,34),Enabled=false,Margin=Padding.Empty};
            StyleButton(add,true);
            StyleButton(cancel,false);
            StyleButton(clear,false);
            actions.Controls.AddRange(new Control[]{add,cancel,clear});
            layout.Controls.Add(actions,0,4);
            panel.Controls.Add(layout);

            HashSet<int> selected=new HashSet<int>();
            HashSet<int> visible=new HashSet<int>();
            bool binding=false;
            Action updateSelection=delegate
            {
                int credits=choices.Where(c=>selected.Contains(c.CourseId)).Sum(c=>c.CreditHours);
                int hidden=selected.Count(id=>!visible.Contains(id));
                add.Text="Add selected ("+selected.Count+")";
                add.Enabled=plan.SchedulingSupported && selected.Count>0;
                clear.Enabled=selected.Count>0;
                string summary=selected.Count+" courses selected · "+credits+" credit hours";
                if (hidden>0) summary+=" · "+hidden+" outside current filters";
                if (!plan.SchedulingSupported) summary+=". Preview only: database scheduling is required.";
                else if (choices.Count==0) summary+=". No eligible or unassigned courses remain.";
                else if (visible.Count==0) summary+=". No courses match the current filters.";
                note.Text=summary;
            };
            Action refresh=delegate
            {
                string query=search.Text.Trim();
                string year=academicYear.SelectedItem as string;
                string semesterName="Semester "+semester;
                Dictionary<int,int> availability=plan.Offerings
                    .Where(o=>String.Equals(o.AcademicYear,year,StringComparison.OrdinalIgnoreCase) &&
                        String.Equals((o.SemesterName??"").Trim(),semesterName,StringComparison.OrdinalIgnoreCase))
                    .GroupBy(o=>o.CourseId).ToDictionary(g=>g.Key,g=>g.Any(o=>o.Published)?2:1);
                Func<int,int> status=id=>availability.ContainsKey(id)?availability[id]:0;
                int filter=availabilityFilter.SelectedIndex;
                binding=true;
                list.SuspendLayout();
                try
                {
                    list.Rows.Clear();
                    visible.Clear();
                    foreach (AdminCurriculumCourseOption option in choices
                        .Where(c=>c.Display.IndexOf(query,StringComparison.OrdinalIgnoreCase)>=0 &&
                            (filter==0 || (filter==1 && status(c.CourseId)==2) ||
                                (filter==2 && status(c.CourseId)==1) || (filter==3 && status(c.CourseId)==0)))
                        .OrderByDescending(c=>unassigned.ContainsKey(c.CourseId))
                        .ThenByDescending(c=>status(c.CourseId)).ThenBy(c=>c.Display))
                    {
                        AdminCurriculumEntry entry;
                        unassigned.TryGetValue(option.CourseId,out entry);
                        int index=list.Rows.Add(selected.Contains(option.CourseId),option.Display,
                            (entry==null?option.Category:entry.Category).ToString(),option.CreditHours,
                            entry==null?"Catalog course":"Unassigned",
                            year==null?"No academic year":status(option.CourseId)==2?"Published":
                                status(option.CourseId)==1?"Unpublished":"Not offered");
                        DataGridViewRow row=list.Rows[index];
                        row.Tag=option.CourseId;
                        Color color=status(option.CourseId)==2?AdminManagementUi.Teal:
                            status(option.CourseId)==1?Color.FromArgb(130,91,22):AdminManagementUi.Muted;
                        row.Cells[5].Style.ForeColor=color;
                        row.Cells[5].Style.SelectionForeColor=color;
                        visible.Add(option.CourseId);
                    }
                    list.ClearSelection();
                }
                finally { list.ResumeLayout(); binding=false; }
                updateSelection();
            };

            // Commit each checkbox immediately, including keyboard toggles, before changing filters.
            list.CurrentCellDirtyStateChanged+=delegate
            {
                if (!binding && coursePicker==panel && list.IsCurrentCellDirty &&
                    list.CurrentCell is DataGridViewCheckBoxCell)
                    list.CommitEdit(DataGridViewDataErrorContexts.Commit);
            };
            list.CellValueChanged+=delegate(object sender,DataGridViewCellEventArgs e)
            {
                if (binding || coursePicker!=panel || e.RowIndex<0 || e.ColumnIndex!=0) return;
                DataGridViewRow row=list.Rows[e.RowIndex];
                if (!(row.Tag is int)) return;
                int id=(int)row.Tag;
                if (row.Cells[0].Value is bool && (bool)row.Cells[0].Value) selected.Add(id);
                else selected.Remove(id);
                updateSelection();
            };
            search.TextChanged+=delegate { refresh(); };
            academicYear.SelectedIndexChanged+=delegate { refresh(); };
            availabilityFilter.SelectedIndexChanged+=delegate { refresh(); };
            clear.Click+=delegate { selected.Clear(); refresh(); };
            cancel.Click+=delegate { CloseCoursePicker(); LayoutSemester(); btnAddCourse.Focus(); };
            add.Click+=delegate
            {
                list.EndEdit();
                if (coursePicker!=panel || selectedTerm!=term || !plan.SchedulingSupported || selected.Count==0) return;
                // Stage selected IDs only. Save curriculum is still the only database write.
                foreach (AdminCurriculumCourseOption option in choices.Where(c=>selected.Contains(c.CourseId)))
                {
                    AdminCurriculumEntry entry;
                    if (unassigned.TryGetValue(option.CourseId,out entry)) entry=CopyEntry(entry);
                    else entry=new AdminCurriculumEntry
                    {
                        SpecializationId=plan.SpecializationId,CourseId=option.CourseId,CourseDisplay=option.Display,
                        Category=option.Category,CreditHours=option.CreditHours
                    };
                    entry.StudyOrder=term;
                    staged.RemoveAll(e=>e.CourseId==entry.CourseId);
                    staged.Add(entry);
                }
                dirty=true;
                CloseCoursePicker();
                BindSemesterRows();
            };

            coursePicker=panel;
            pageSemester.Controls.Add(panel);
            panel.BringToFront();
            btnAddCourse.Text="Hide course selection";
            // Selection must be applied or cancelled before saving the semester draft.
            btnSaveCurriculum.Enabled=false;
            refresh();
            LayoutSemester();
            pageSemester.ScrollControlIntoView(panel);
            search.Focus();
        }

        private sealed class TermChoice
        {
            internal int? Value;
            public override string ToString() { return AdminCurriculumPlan.StudySemesterLabel(Value); }
        }

        private void EditEntry(int? existingId)
        {
            if (plan==null || staged==null || !plan.SchedulingSupported || !existingId.HasValue) return;
            AdminCurriculumEntry existing=staged.FirstOrDefault(e=>e.CourseId==existingId.Value);
            if (existing==null) return;
            using (Form dialog=new Form {Text="Edit curriculum course",ClientSize=new Size(540,310),
                FormBorderStyle=FormBorderStyle.FixedDialog,StartPosition=FormStartPosition.CenterParent,
                MinimizeBox=false,MaximizeBox=false,ShowInTaskbar=false,Font=new Font("Segoe UI",10F),BackColor=Color.White})
            {
                Label heading=TextLabel(existing.CourseDisplay,18,true);
                heading.SetBounds(16,12,506,48);
                Label details=TextLabel(existing.Category+" · "+existing.CreditHours+" credit hours (from catalog)",13,false);
                details.SetBounds(16,63,506,24);
                ComboBox semester=AddField(dialog,"Study semester",100);
                for (int term=1;term<=plan.DurationYears*2;term++) semester.Items.Add(new TermChoice {Value=term});
                semester.SelectedItem=semester.Items.Cast<TermChoice>().FirstOrDefault(t=>t.Value==existing.StudyOrder);
                Label dependencies=TextLabel(existing.DependencyText ?? "Dependencies are defined in the course catalog.",13,false);
                dependencies.SetBounds(16,168,506,55);
                Button save=new Button {Text="Apply",Location=new Point(16,254),Size=new Size(125,38)};
                Button cancel=new Button {Text="Cancel",Location=new Point(151,254),Size=new Size(104,38),DialogResult=DialogResult.Cancel};
                Button remove=new Button {Text="Remove entry",Location=new Point(380,254),Size=new Size(142,38)};
                StyleButton(save,true); StyleButton(cancel,false); StyleButton(remove,false);
                dialog.Controls.AddRange(new Control[]{heading,details,dependencies,save,cancel,remove});
                dialog.CancelButton=cancel;
                dialog.AcceptButton=save;
                save.Click+=delegate
                {
                    if (semester.SelectedItem==null) { MessageBox.Show(dialog,"Select a study semester.","SCAIS"); return; }
                    dialog.DialogResult=DialogResult.OK;
                };
                remove.Click+=delegate
                {
                    if (MessageBox.Show(dialog,"Remove this course from the curriculum? It remains in the catalog.",
                        "Confirm removal",MessageBoxButtons.YesNo,MessageBoxIcon.Warning,MessageBoxDefaultButton.Button2)==DialogResult.Yes)
                        dialog.DialogResult=DialogResult.Abort;
                };
                DialogResult result=dialog.ShowDialog(TopLevelControl ?? (Control)this);
                if (result==DialogResult.Abort) staged.RemoveAll(e=>e.CourseId==existing.CourseId);
                else if (result==DialogResult.OK) existing.StudyOrder=((TermChoice)semester.SelectedItem).Value;
                else return;
                dirty=true;
                BindSemesterRows();
            }
        }

        private static ComboBox AddField(Form form,string caption,int top)
        {
            Label label=new Label {Text=caption,Location=new Point(16,top),Size=new Size(506,21)};
            ComboBox box=new ComboBox {DropDownStyle=ComboBoxStyle.DropDownList,Location=new Point(16,top+24),Size=new Size(506,27)};
            form.Controls.Add(label); form.Controls.Add(box);
            return box;
        }

        // Keep the dependency flowchart available independently of the semester summary.
        private void ViewDependencies()
        {
            if (plan==null) return;
            using (Form dialog=new Form {Text=plan.SpecializationName+" curriculum dependencies",ClientSize=new Size(900,540),
                StartPosition=FormStartPosition.CenterParent,MinimizeBox=false,ShowInTaskbar=false,BackColor=Color.FromArgb(241,245,248)})
            {
                FlowLayoutPanel flow=new FlowLayoutPanel {Dock=DockStyle.Fill,AutoScroll=true,FlowDirection=FlowDirection.TopDown,
                    WrapContents=false,Padding=new Padding(12)};
                Dictionary<int,string> names=plan.Catalog.ToDictionary(c=>c.CourseId,c=>c.Display);
                foreach (AdminCurriculumEntry entry in plan.Entries.OrderBy(e=>e.StudyOrder??Int32.MaxValue).ThenBy(e=>e.CourseDisplay))
                {
                    List<int> dependencies=entry.PrerequisiteIds.ToList();
                    string chain=dependencies.Count==0?"No required predecessor":String.Join(Environment.NewLine,
                        dependencies.Select(id=>names.ContainsKey(id)?names[id]:"Course "+id));
                    int height=Math.Max(100,34+dependencies.Count*25);
                    Panel row=new Panel {Width=830,Height=height,Margin=new Padding(0,0,0,10)};
                    Label left=TextLabel(chain,14,false);
                    left.Location=new Point(0,0); left.Size=new Size(328,height);
                    left.BackColor=Color.White; left.Padding=new Padding(10); left.TextAlign=ContentAlignment.MiddleLeft;
                    Label arrow=TextLabel(dependencies.Count==0?"":"→",25,true);
                    arrow.Location=new Point(338,0); arrow.Size=new Size(36,height); arrow.TextAlign=ContentAlignment.MiddleCenter;
                    Label right=TextLabel(entry.CourseDisplay+Environment.NewLine+AdminCurriculumPlan.StudySemesterLabel(entry.StudyOrder)+
                        " · "+entry.Category+Environment.NewLine+entry.DependencyText,13,false);
                    right.Location=new Point(385,0); right.Size=new Size(435,height); right.BackColor=Color.White;
                    right.Padding=new Padding(10); right.TextAlign=ContentAlignment.MiddleLeft;
                    row.Controls.Add(left); row.Controls.Add(arrow); row.Controls.Add(right); flow.Controls.Add(row);
                }
                if (plan.Entries.Count==0) flow.Controls.Add(TextLabel("No courses in this curriculum.",15,true));
                dialog.Controls.Add(flow); dialog.ShowDialog(TopLevelControl ?? (Control)this);
            }
        }
    }
}
