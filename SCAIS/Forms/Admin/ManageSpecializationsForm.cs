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
        private Point overviewScroll;
        private Point yearScroll;
        private int? scrollTrackId;
        private int? openedYear;
        private string offeringAcademicYear;
        public int YearToRemove { get; private set; }
        public int CurriculumDurationYears { get { return plan.DurationYears; } }
        public event EventHandler SpecializationsDisplayed;
        public event EventHandler CurriculumViewRequested;
        public event EventHandler CurriculumSaveRequested;
        public event EventHandler AddYearRequested;
        public event EventHandler RemoveYearRequested;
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
            DoubleBuffered=true;
            StyleGrid(gridSpecializations);
            StyleGrid(gridSemesterCourses);
            gridSpecializations.CellPainting += PaintActionButton;
            gridSemesterCourses.CellPainting += PaintActionButton;
            foreach (Button button in new[] {btnAddTrack,btnEditTrack,btnRemoveTrack,btnAllSpecializations,btnEditSpecialization,btnDependencies,btnCancelCurriculum})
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
                        EditEntry(id);
                    }
                }
            };
            btnAddTrack.Click += delegate { Raise(AddTrackRequested); };
            btnEditTrack.Click += delegate { if (RequireSelectedTrack()) Raise(EditTrackRequested); };
            btnRemoveTrack.Click += delegate { if (RequireSelectedTrack()) Raise(RemoveTrackRequested); };
            btnAllSpecializations.Click += delegate { ShowSpecializations(); };
            btnEditSpecialization.Click += delegate { Raise(EditTrackRequested); };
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
            btnSaveCurriculum.Click += delegate { if (dirty) AdminManagementUi.RequestSave(this,CurriculumSaveRequested,this); else ReturnToOverview(); };
            btnCancelCurriculum.Click += delegate
            {
                if (DiscardDraft()) { staged=null; dirty=false; ReturnToOverview(); }
            };
            SizeChanged += delegate { LayoutList(); LayoutOverview(); LayoutSemester(); };
            ShowSpecializations();
        }

        private static void StyleGrid(DataGridView grid)
        {
            AdminManagementUi.StyleAdminTable(grid);
            grid.ReadOnly=true;
            grid.AutoGenerateColumns=false;
            grid.MultiSelect=false;
            grid.SelectionMode=DataGridViewSelectionMode.FullRowSelect;
            foreach (DataGridViewColumn column in grid.Columns)
            {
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
            CaptureOverviewScroll();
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
            CaptureOverviewScroll();
            if (scrollTrackId!=value.SpecializationId)
            {
                overviewScroll=Point.Empty;
                yearScroll=Point.Empty;
                openedYear=null;
                offeringAcademicYear=null;
                scrollTrackId=value.SpecializationId;
            }
            plan=value;
            if (offeringAcademicYear==null || !plan.AcademicYears.Contains(offeringAcademicYear))
                offeringAcademicYear=plan.AcademicYears.FirstOrDefault();
            activeSpecializationId=value.SpecializationId;
            staged=null;
            dirty=false;
            RenderOverview();
        }

        private void CaptureOverviewScroll()
        {
            if (plan==null || !pageCurriculum.Visible) return;
            overviewScroll=new Point(-pageCurriculum.AutoScrollPosition.X,-pageCurriculum.AutoScrollPosition.Y);
            yearScroll=new Point(-flowYears.AutoScrollPosition.X,-flowYears.AutoScrollPosition.Y);
            scrollTrackId=plan.SpecializationId;
        }

        private void RestoreOverviewScroll()
        {
            pageCurriculum.AutoScrollPosition=overviewScroll;
            flowYears.AutoScrollPosition=yearScroll;
            if (openedYear.HasValue && openedYear.Value<=flowYears.Controls.Count)
            {
                Control yearCard=flowYears.Controls[openedYear.Value-1];
                if (yearCard.Bottom<=0 || yearCard.Top>=flowYears.ClientSize.Height)
                    flowYears.ScrollControlIntoView(yearCard);
            }
        }

        private void ReturnToOverview()
        {
            SuspendLayout();
            try
            {
                AdminManagementUi.ShowPage(pageCurriculum,pageSpecializations,pageCurriculum,pageSemester);
                LayoutOverview();
            }
            finally { ResumeLayout(true); }
            RestoreOverviewScroll();
        }

        private void RenderOverview()
        {
            if (plan==null) return;
            SuspendLayout();
            flowYears.SuspendLayout();
            try
            {
                pageCurriculumTitle.Text=plan.SpecializationName+" curriculum";
                pageCurriculumSubtitle.Text="Manage the "+plan.SpecializationName+" specialization by year and semester.";
                while (flowYears.Controls.Count>0)
                {
                    Control old=flowYears.Controls[0];
                    flowYears.Controls.RemoveAt(0);
                    old.Dispose();
                }
                for (int year=1;year<=plan.DurationYears;year++)
                    flowYears.Controls.Add(CreateYearCard(year));
                btnAddYear.Enabled=plan.SchedulingSupported && plan.DurationYears<AdminCurriculumPlan.MaxYears;
                int unassigned=plan.Entries.Count(e=>!e.StudyOrder.HasValue);
                lblPlanStatus.Text=!plan.SchedulingSupported
                    ? "Database placement migration required. Curriculum editing is read-only."
                    : unassigned>0 ? unassigned+" curriculum course(s) awaiting assignment. Find them under Add course." : "";
            }
            finally { flowYears.ResumeLayout(true); ResumeLayout(true); }
            ReturnToOverview();
        }

        private Panel CreateYearCard(int year)
        {
            Panel card=new Panel {BackColor=Color.White,
                Height=168,Margin=new Padding(0,0,0,12),Padding=new Padding(14)};
            StyleCard(card);
            Label title=TextLabel("Year "+year,19,true);
            title.Dock=DockStyle.Fill;
            Panel yearHeader=new Panel {Dock=DockStyle.Top,Height=32};
            yearHeader.Controls.Add(title);
            if (year==plan.DurationYears && year>1 && plan.SchedulingSupported)
            {
                Button remove=new Button {Text="Remove year",Dock=DockStyle.Right,Width=124,Height=30};
                StyleButton(remove,false);
                remove.Click+=delegate
                {
                    int count=plan.Entries.Count(e=>e.RecommendedYear==year);
                    if (count>0)
                    {
                        MessageBox.Show(this,"Year "+year+" contains "+count+
                            " course placement(s). Move or remove them before deleting this year.",
                            "Year cannot be removed",MessageBoxButtons.OK,MessageBoxIcon.Information);
                        return;
                    }
                    AdminDeletionImpact impact=new AdminDeletionImpact(year,"Year "+year+" · "+plan.SpecializationName);
                    impact.Cleanup.Add("Empty study year: 1");
                    impact.Cleanup.Add("Empty semesters: 2");
                    impact.Notes.Add("The curriculum must retain at least one year. Catalog courses are not deleted.");
                    if (AdminManagementUi.ConfirmDeletion(TopLevelControl ?? (Control)this,impact))
                    {
                        YearToRemove=year;
                        Raise(RemoveYearRequested);
                    }
                };
                yearHeader.Controls.Add(remove);
            }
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
            card.Controls.Add(yearHeader);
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
                Enabled=plan.SchedulingSupported};
            StyleButton(edit,false);
            edit.Click+=delegate { OpenSemester(term); };
            card.Controls.Add(heading);
            card.Controls.Add(summary);
            card.Controls.Add(edit);
            card.Resize+=delegate
            {
                bool narrow=card.ClientSize.Width<310;
                summary.Location=new Point(narrow?12:142,narrow?34:11);
                summary.Width=Math.Max(0,card.ClientSize.Width-summary.Left-12);
                summary.TextAlign=narrow?ContentAlignment.MiddleLeft:ContentAlignment.MiddleRight;
                edit.Top=narrow?60:49;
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
                int scrollbarWidth = naturalHeight > flowYears.Height ? SystemInformation.VerticalScrollBarWidth : 0;
                int width=Math.Max(340,flowYears.ClientSize.Width-scrollbarWidth-3);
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
            CaptureOverviewScroll();
            openedYear=term.HasValue?(int?)((term.Value-1)/2+1):null;
            selectedTerm=term;
            staged=plan.Entries.Select(CopyEntry).ToList();
            dirty=false;
            pageSemesterTitle.Text=term.HasValue?"Edit Semester "+((term.Value-1)%2+1):"Manage curriculum courses";
            pageSemesterSubtitle.Text=plan.SpecializationName+(term.HasValue?" · Year "+((term.Value-1)/2+1):" · No study semester assigned");
            btnSaveCurriculum.Enabled=plan.SchedulingSupported;
            btnAddCourse.Enabled=plan.SchedulingSupported && plan.AcademicYears.Count>0;
            btnCancelCurriculum.Text=btnSaveCurriculum.Enabled?"Cancel":"Back";
            // Prepare the hidden page before switching, so the previous layout is never briefly shown.
            SuspendLayout();
            try
            {
                BindSemesterRows();
                AdminManagementUi.ShowPage(pageSemester,pageSpecializations,pageCurriculum,pageSemester);
            }
            finally { ResumeLayout(true); }
        }

        private static AdminCurriculumEntry CopyEntry(AdminCurriculumEntry entry)
        {
            AdminCurriculumEntry copy=new AdminCurriculumEntry
            {
                SpecializationId=entry.SpecializationId,CourseId=entry.CourseId,CourseDisplay=entry.CourseDisplay,
                CreditHours=entry.CreditHours,Category=entry.Category,RecommendedYear=entry.RecommendedYear,RecommendedTerm=entry.RecommendedTerm,
                OfferingAcademicYear=entry.OfferingAcademicYear,DependencyText=entry.DependencyText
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
                ? "Read-only: saving semester assignments requires database setup."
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
                btnAddCourse.Width=140;
                btnAddCourse.Left=gridSemesterCourses.Left+Math.Max(0,(gridSemesterCourses.Width-btnAddCourse.Width)/2);
                int bottom=btnAddCourse.Bottom;
                btnSaveCurriculum.Top=btnCancelCurriculum.Top=bottom+16;
                btnSaveCurriculum.Left=gridSemesterCourses.Left;
                btnCancelCurriculum.Left=btnSaveCurriculum.Right+10;
                btnCancelCurriculum.Height=btnSaveCurriculum.Height;
                lblSemesterStatus.Top=btnSaveCurriculum.Bottom+10;
            }
            finally { pageSemester.ResumeLayout(true); }
        }

        private static DataGridViewTextBoxColumn PickerColumn(string title,float weight,int minimumWidth)
        {
            return new DataGridViewTextBoxColumn
            {
                HeaderText=title,FillWeight=weight,MinimumWidth=minimumWidth,
                ReadOnly=true,SortMode=DataGridViewColumnSortMode.NotSortable
            };
        }

        private bool IsOffered(int courseId,string year,int term)
        {
            string semester="Semester "+((term-1)%AdminCurriculumPlan.SemestersPerYear+1);
            return plan.Offerings.Any(o=>o.CourseId==courseId && o.IsAvailable &&
                String.Equals(o.AcademicYear,year,StringComparison.OrdinalIgnoreCase) &&
                String.Equals((o.SemesterName??"").Trim(),semester,StringComparison.OrdinalIgnoreCase));
        }

        // The picker keeps selections across search filters, but never across academic years.
        private void SelectSemesterCourses()
        {
            if (plan==null || staged==null || !selectedTerm.HasValue || !plan.SchedulingSupported) return;
            int term=selectedTerm.Value;
            Dictionary<int,AdminCurriculumEntry> unassigned=staged.Where(e=>!e.StudyOrder.HasValue)
                .ToDictionary(e=>e.CourseId);
            HashSet<int> scheduled=new HashSet<int>(staged.Where(e=>e.StudyOrder.HasValue).Select(e=>e.CourseId));
            List<AdminCurriculumCourseOption> choices=plan.Catalog.Where(c=>!scheduled.Contains(c.CourseId) &&
                (unassigned.ContainsKey(c.CourseId) || c.RelevantToTrack)).ToList();

            using (Form dialog=new Form {Text="Add curriculum courses",ClientSize=new Size(850,550),
                MinimumSize=new Size(700,450),StartPosition=FormStartPosition.CenterParent,
                MinimizeBox=false,MaximizeBox=false,ShowInTaskbar=false,Font=new Font("Segoe UI",10F),
                BackColor=Color.White})
            {
                TableLayoutPanel layout=new TableLayoutPanel {Dock=DockStyle.Fill,ColumnCount=1,RowCount=6,Padding=new Padding(20)};
                layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));
                foreach (int height in new[]{33,26,66}) layout.RowStyles.Add(new RowStyle(SizeType.Absolute,height));
                layout.RowStyles.Add(new RowStyle(SizeType.Percent,100));
                layout.RowStyles.Add(new RowStyle(SizeType.Absolute,42));
                layout.RowStyles.Add(new RowStyle(SizeType.Absolute,44));
                Label title=TextLabel("Add courses",22,true);
                title.Dock=DockStyle.Fill;
                layout.Controls.Add(title,0,0);
                Label subtitle=TextLabel(plan.SpecializationName+" · "+AdminCurriculumPlan.StudySemesterLabel(term),13,false);
                subtitle.Dock=DockStyle.Fill;
                layout.Controls.Add(subtitle,0,1);

                TableLayoutPanel filters=new TableLayoutPanel {Dock=DockStyle.Fill,ColumnCount=3,RowCount=2,Margin=Padding.Empty};
                foreach (int percent in new[]{48,27,25}) filters.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,percent));
                filters.RowStyles.Add(new RowStyle(SizeType.Absolute,22));
                filters.RowStyles.Add(new RowStyle(SizeType.Percent,100));
                TextBox search=new TextBox {Dock=DockStyle.Fill,Margin=new Padding(3,3,9,3),AccessibleName="Search course code or name"};
                ComboBox academicYear=new ComboBox {DropDownStyle=ComboBoxStyle.DropDownList,Dock=DockStyle.Fill,
                    Margin=new Padding(3,3,9,3),AccessibleName="Offering academic year"};
                ComboBox category=new ComboBox {DropDownStyle=ComboBoxStyle.DropDownList,Dock=DockStyle.Fill,
                    Margin=new Padding(3,3,0,3),AccessibleName="Course category"};
                string[] captions={"Search by course code or name","Offering academic year","Category"};
                for (int i=0;i<captions.Length;i++)
                {
                    Label label=TextLabel(captions[i],13,true); label.Dock=DockStyle.Fill;
                    filters.Controls.Add(label,i,0);
                }
                filters.Controls.Add(search,0,1);
                filters.Controls.Add(academicYear,1,1);
                filters.Controls.Add(category,2,1);
                foreach (string year in plan.AcademicYears) academicYear.Items.Add(year);
                if (academicYear.Items.Count>0)
                    academicYear.SelectedIndex=academicYear.Items.Contains(offeringAcademicYear??"")?
                        academicYear.Items.IndexOf(offeringAcademicYear):0;
                category.Items.Add("All categories");
                foreach (string name in choices.Select(c=>unassigned.ContainsKey(c.CourseId)?
                    unassigned[c.CourseId].Category.ToString():c.Category.ToString()).Distinct().OrderBy(n=>n))
                    category.Items.Add(name);
                category.SelectedIndex=0;
                ReportStyle.CategorySelector(category);
                layout.Controls.Add(filters,0,2);

                DataGridView list=new DataGridView {Dock=DockStyle.Fill,Margin=Padding.Empty,AccessibleName="Offered courses"};
                list.Columns.Add(new DataGridViewCheckBoxColumn {Name="ChooseCourse",HeaderText="",ReadOnly=false,
                    AutoSizeMode=DataGridViewAutoSizeColumnMode.None,Width=48,SortMode=DataGridViewColumnSortMode.NotSortable});
                list.Columns[0].HeaderCell.ToolTipText="Select or deselect all displayed courses";
                list.Columns.Add(PickerColumn("COURSE",46,185));
                list.Columns.Add(PickerColumn("CATEGORY",19,88));
                list.Columns.Add(PickerColumn("CREDITS",12,65));
                list.Columns.Add(PickerColumn("CURRICULUM",23,110));
                StyleGrid(list);
                list.ReadOnly=false;
                for (int i=0;i<list.Columns.Count;i++) list.Columns[i].ReadOnly=i!=0;
                list.Columns[1].DefaultCellStyle.WrapMode=DataGridViewTriState.True;
                list.EditMode=DataGridViewEditMode.EditOnEnter;
                list.Columns[0].DefaultCellStyle.Alignment=DataGridViewContentAlignment.MiddleCenter;
                list.Columns[3].DefaultCellStyle.Alignment=DataGridViewContentAlignment.MiddleCenter;
                list.Columns[3].HeaderCell.Style.Alignment=DataGridViewContentAlignment.MiddleCenter;
                layout.Controls.Add(list,0,3);
                CheckBox selectAll=new CheckBox {AutoCheck=false,ThreeState=true,Size=new Size(18,18),
                    BackColor=list.ColumnHeadersDefaultCellStyle.BackColor,AccessibleName="Select or deselect all displayed courses",
                    Cursor=Cursors.Hand};
                list.Controls.Add(selectAll);
                Action positionCheck=delegate
                {
                    Rectangle cell=list.GetCellDisplayRectangle(0,-1,true);
                    selectAll.Location=new Point(cell.Left+(cell.Width-selectAll.Width)/2,cell.Top+(cell.Height-selectAll.Height)/2);
                    selectAll.BringToFront();
                };
                list.SizeChanged+=delegate { positionCheck(); };
                list.Scroll+=delegate { positionCheck(); };
                Label note=TextLabel("",13,false);
                note.Dock=DockStyle.Fill;
                note.Margin=new Padding(0,6,0,0);
                layout.Controls.Add(note,0,4);
                FlowLayoutPanel actions=new FlowLayoutPanel {Dock=DockStyle.Fill,WrapContents=false,Margin=Padding.Empty};
                Button add=new Button {Text="Add selected (0)",Size=new Size(164,38),Enabled=false,Margin=new Padding(0,0,10,0)};
                Button cancel=new Button {Text="Cancel",Size=new Size(110,38),DialogResult=DialogResult.Cancel};
                StyleButton(add,true); StyleButton(cancel,false);
                actions.Controls.AddRange(new Control[]{add,cancel});
                layout.Controls.Add(actions,0,5);
                dialog.Controls.Add(layout);
                dialog.CancelButton=cancel;
                HashSet<int> selected=new HashSet<int>();
                HashSet<int> visible=new HashSet<int>();
                bool binding=false;
                Action updateSelection=delegate
                {
                    int credits=choices.Where(c=>selected.Contains(c.CourseId)).Sum(c=>c.CreditHours);
                    int hidden=selected.Count(id=>!visible.Contains(id));
                    int checkedVisible=visible.Count(id=>selected.Contains(id));
                    selectAll.Enabled=visible.Count>0;
                    selectAll.CheckState=checkedVisible==0?CheckState.Unchecked:
                        checkedVisible==visible.Count?CheckState.Checked:CheckState.Indeterminate;
                    add.Text="Add selected ("+selected.Count+")";
                    add.Enabled=selected.Count>0;
                    string summary=selected.Count+" selected · "+credits+" credit hours";
                    if (hidden>0) summary+=" · "+hidden+" outside current filters";
                    if (visible.Count==0) summary+=" · No matching courses offered for this semester/year.";
                    note.Text=summary+"  |  Header checkbox selects displayed courses.";
                };
                Action refresh=delegate
                {
                    string query=search.Text.Trim();
                    string year=academicYear.SelectedItem as string;
                    string filter=category.SelectedItem as string;
                    binding=true;
                    list.SuspendLayout();
                    try
                    {
                        list.Rows.Clear(); visible.Clear();
                        foreach (AdminCurriculumCourseOption option in choices.Where(c=>IsOffered(c.CourseId,year,term) &&
                            c.Display.IndexOf(query,StringComparison.OrdinalIgnoreCase)>=0)
                            .OrderByDescending(c=>unassigned.ContainsKey(c.CourseId)).ThenBy(c=>c.Display))
                        {
                            AdminCurriculumEntry entry;
                            unassigned.TryGetValue(option.CourseId,out entry);
                            string courseCategory=(entry==null?option.Category:entry.Category).ToString();
                            if (filter!="All categories" && filter!=courseCategory) continue;
                            int index=list.Rows.Add(selected.Contains(option.CourseId),option.Display,
                                courseCategory,option.CreditHours,entry==null?"Catalog course":"Unassigned");
                            list.Rows[index].Tag=option.CourseId;
                            visible.Add(option.CourseId);
                        }
                        list.ClearSelection();
                    }
                    finally { list.ResumeLayout(); binding=false; }
                    positionCheck();
                    updateSelection();
                };
                list.CurrentCellDirtyStateChanged+=delegate
                {
                    if (!binding && list.IsCurrentCellDirty && list.CurrentCell is DataGridViewCheckBoxCell)
                        list.CommitEdit(DataGridViewDataErrorContexts.Commit);
                };
                list.CellValueChanged+=delegate(object sender,DataGridViewCellEventArgs e)
                {
                    if (binding || e.RowIndex<0 || e.ColumnIndex!=0) return;
                    DataGridViewRow row=list.Rows[e.RowIndex];
                    if (!(row.Tag is int)) return;
                    int id=(int)row.Tag;
                    if (row.Cells[0].Value is bool && (bool)row.Cells[0].Value) selected.Add(id);
                    else selected.Remove(id);
                    updateSelection();
                };
                selectAll.Click+=delegate
                {
                    list.EndEdit();
                    if (visible.Count>0 && visible.All(id=>selected.Contains(id))) selected.ExceptWith(visible);
                    else selected.UnionWith(visible);
                    refresh();
                };
                search.TextChanged+=delegate { refresh(); };
                category.SelectedIndexChanged+=delegate { refresh(); };
                academicYear.SelectedIndexChanged+=delegate { selected.Clear(); refresh(); };
                add.Click+=delegate
                {
                    list.EndEdit();
                    if (selected.Count>0 && selected.All(id=>IsOffered(id,academicYear.SelectedItem as string,term)))
                        dialog.DialogResult=DialogResult.OK;
                };
                dialog.Shown+=delegate { refresh(); search.Focus(); };
                if (dialog.ShowDialog(TopLevelControl ?? (Control)this)!=DialogResult.OK) return;

                // Only the semester draft changes here. Save curriculum commits it atomically.
                offeringAcademicYear=academicYear.SelectedItem as string;
                foreach (AdminCurriculumCourseOption option in choices.Where(c=>selected.Contains(c.CourseId)))
                {
                    AdminCurriculumEntry entry;
                    if (unassigned.TryGetValue(option.CourseId,out entry)) entry=CopyEntry(entry);
                    else entry=new AdminCurriculumEntry {SpecializationId=plan.SpecializationId,CourseId=option.CourseId,
                        CourseDisplay=option.Display,Category=option.Category,CreditHours=option.CreditHours};
                    entry.StudyOrder=term;
                    entry.OfferingAcademicYear=offeringAcademicYear;
                    staged.RemoveAll(e=>e.CourseId==entry.CourseId);
                    staged.Add(entry);
                }
                dirty=true;
                BindSemesterRows();
            }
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
            using (Form dialog=new Form {Text="Edit curriculum course",ClientSize=new Size(540,388),
                FormBorderStyle=FormBorderStyle.FixedDialog,StartPosition=FormStartPosition.CenterParent,
                MinimizeBox=false,MaximizeBox=false,ShowInTaskbar=false,Font=new Font("Segoe UI",10F),BackColor=Color.White})
            {
                Label heading=TextLabel(existing.CourseDisplay,18,true);
                heading.SetBounds(16,12,506,48);
                Label details=TextLabel(existing.Category+" · "+existing.CreditHours+" credit hours (from catalog)",13,false);
                Color categoryColor;
                if (ReportStyle.TryCategoryColor(existing.Category.ToString(), out categoryColor))
                    details.ForeColor=categoryColor;
                details.SetBounds(16,63,506,24);
                ComboBox year=AddField(dialog,"Offering academic year",98);
                foreach (string value in plan.AcademicYears) year.Items.Add(value);
                string preferred=existing.OfferingAcademicYear??offeringAcademicYear;
                if (year.Items.Count>0) year.SelectedIndex=year.Items.Contains(preferred??"")?year.Items.IndexOf(preferred):0;
                ComboBox semester=AddField(dialog,"Study semester",166);
                Action updateTerms=delegate
                {
                    TermChoice previous=semester.SelectedItem as TermChoice;
                    int? desired=previous==null?existing.StudyOrder:previous.Value;
                    semester.Items.Clear();
                    for (int term=1;term<=plan.DurationYears*2;term++)
                        if (existing.StudyOrder==term || IsOffered(existing.CourseId,year.SelectedItem as string,term))
                            semester.Items.Add(new TermChoice {Value=term});
                    semester.SelectedItem=semester.Items.Cast<TermChoice>().FirstOrDefault(t=>t.Value==desired)
                        ??semester.Items.Cast<TermChoice>().FirstOrDefault(t=>t.Value==existing.StudyOrder);
                };
                year.SelectedIndexChanged+=delegate { updateTerms(); };
                updateTerms();
                Label dependencies=TextLabel((existing.DependencyText??"Dependencies are defined in the course catalog.")+
                    " Moves require an offering in the destination semester.",13,false);
                dependencies.SetBounds(16,235,506,76);
                Button save=new Button {Text="Apply",Location=new Point(16,330),Size=new Size(125,38)};
                Button cancel=new Button {Text="Cancel",Location=new Point(151,330),Size=new Size(104,38),DialogResult=DialogResult.Cancel};
                Button remove=new Button {Text="Remove entry",Location=new Point(380,330),Size=new Size(142,38)};
                StyleButton(save,true); StyleButton(cancel,false); StyleButton(remove,false);
                dialog.Controls.AddRange(new Control[]{heading,details,dependencies,save,cancel,remove});
                dialog.CancelButton=cancel;
                dialog.AcceptButton=save;
                save.Click+=delegate
                {
                    if (semester.SelectedItem==null) { MessageBox.Show(dialog,"Select an offered study semester.","SCAIS"); return; }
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
                else if (result==DialogResult.OK)
                {
                    int? destination=((TermChoice)semester.SelectedItem).Value;
                    if (destination==existing.StudyOrder) return;
                    existing.StudyOrder=destination;
                    existing.OfferingAcademicYear=year.SelectedItem as string;
                    offeringAcademicYear=existing.OfferingAcademicYear;
                }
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
                    Color categoryColor;
                    if (ReportStyle.TryCategoryColor(entry.Category.ToString(), out categoryColor))
                        right.ForeColor=categoryColor;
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
