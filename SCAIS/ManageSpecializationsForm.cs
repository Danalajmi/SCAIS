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
        private readonly Button btnManageMembership = new Button
        {
            Text="Manage courses",Size=new Size(150,42),Visible=false
        };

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
            StyleButton(btnManageMembership,false);
            btnManageMembership.Click += delegate { OpenSemester(null); };
            pageCurriculum.Controls.Add(btnManageMembership);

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
                    if (id.HasValue && (!selectedTerm.HasValue || plan.SchedulingSupported)) EditEntry(id);
                }
            };
            btnAddTrack.Click += delegate { Raise(AddTrackRequested); };
            btnEditTrack.Click += delegate { if (RequireSelectedTrack()) Raise(EditTrackRequested); };
            btnRemoveTrack.Click += delegate { if (RequireSelectedTrack()) Raise(RemoveTrackRequested); };
            btnAllSpecializations.Click += delegate { ShowSpecializations(); };
            btnDependencies.Click += delegate { ViewDependencies(); };
            btnAddYear.Click += delegate
            {
                if (plan!=null && MessageBox.Show(this,"Add Year "+(plan.PlannedYears+1)+" with Semester 1 and Semester 2?",
                    "Add study year",MessageBoxButtons.YesNo,MessageBoxIcon.Question)==DialogResult.Yes)
                    Raise(AddYearRequested);
            };
            btnAddCourse.Click += delegate
            {
                if (selectedTerm.HasValue) SelectSemesterCourses();
                else EditEntry(null);
            };
            btnSaveCurriculum.Click += delegate { if (dirty) Raise(CurriculumSaveRequested); else RenderOverview(); };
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
            grid.ColumnHeadersDefaultCellStyle.Font=new Font("Segoe UI",12F,FontStyle.Bold,GraphicsUnit.Pixel);
            grid.RowTemplate.Height=52;
            grid.DefaultCellStyle.BackColor=Color.White;
            grid.DefaultCellStyle.ForeColor=AdminManagementUi.Ink;
            grid.DefaultCellStyle.SelectionBackColor=Color.FromArgb(220,235,242);
            grid.DefaultCellStyle.SelectionForeColor=AdminManagementUi.Ink;
            grid.AlternatingRowsDefaultCellStyle.BackColor=Color.FromArgb(244,247,249);
            grid.CellBorderStyle=DataGridViewCellBorderStyle.SingleHorizontal;
            grid.GridColor=AdminManagementUi.Border;
            grid.ColumnHeadersBorderStyle=DataGridViewHeaderBorderStyle.None;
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

        private bool DiscardDraft()
        {
            return !dirty || MessageBox.Show(this,"Discard the unsaved curriculum changes?","Unsaved changes",
                MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)==DialogResult.Yes;
        }

        public void ShowSpecializations()
        {
            if (!DiscardDraft()) return;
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
                for (int year=1;year<=plan.PlannedYears;year++)
                    flowYears.Controls.Add(CreateYearCard(year));
                // Unassigned entries are shown in the semester's Add course selector instead.

            }
            finally { flowYears.ResumeLayout(); }

            btnAddYear.Enabled=plan.SchedulingSupported && plan.PlannedYears<AdminCurriculumPlan.MaxYears;
            btnManageMembership.Visible=!plan.SchedulingSupported;
            int unassigned=plan.Entries.Count(e=>!e.RecommendedTerm.HasValue);
            lblPlanStatus.Text=!plan.SchedulingSupported
                ? "Semester assignments are read-only until database scheduling is configured. Manage courses to edit membership."
                : unassigned>0 ? unassigned+" curriculum course(s) awaiting assignment. Find them under Add course."
                : plan.PlannedYears>=AdminCurriculumPlan.MaxYears
                    ? "All four study years supported by the current database have been added." : "";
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
                Panel block=CreateSemesterCard("Semester "+semester,term,plan.Entries.Where(e=>e.RecommendedTerm==term).ToList());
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
                btnManageMembership.Location=new Point(btnDependencies.Right+10,btnDependencies.Top);
                lblPlanStatus.Top=btnAllSpecializations.Bottom+10;
            }
            finally { resizing=false; }
        }

        private void OpenSemester(int? term)
        {
            if (plan==null) return;
            selectedTerm=term;
            staged=plan.Entries.Select(CopyEntry).ToList();
            dirty=false;
            pageSemesterTitle.Text=term.HasValue?"Edit Semester "+((term.Value-1)%2+1):"Manage curriculum courses";
            pageSemesterSubtitle.Text=plan.SpecializationName+(term.HasValue?" · Year "+((term.Value-1)/2+1):" · No study semester assigned");
            btnSaveCurriculum.Enabled=!term.HasValue || plan.SchedulingSupported;
            btnCancelCurriculum.Text=btnSaveCurriculum.Enabled?"Cancel":"Back";
            AdminManagementUi.ShowPage(pageSemester,pageSpecializations,pageCurriculum,pageSemester);
            BindSemesterRows();
        }

        private static AdminCurriculumEntry CopyEntry(AdminCurriculumEntry entry)
        {
            AdminCurriculumEntry copy=new AdminCurriculumEntry
            {
                SpecializationId=entry.SpecializationId,CourseId=entry.CourseId,CourseDisplay=entry.CourseDisplay,
                CreditHours=entry.CreditHours,Category=entry.Category,RecommendedTerm=entry.RecommendedTerm,
                PrecedingCourseId=entry.PrecedingCourseId,DependencyText=entry.DependencyText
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
            foreach (AdminCurriculumEntry entry in staged.Where(e=>e.RecommendedTerm==selectedTerm).OrderBy(e=>e.CourseDisplay))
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
            gridSemesterCourses.Height=Math.Max(94,Math.Min(302,42+gridSemesterCourses.Rows.Count*52));
            btnAddCourse.Top=gridSemesterCourses.Bottom+12;
            btnAddCourse.Left=Math.Max(0,(pageSemester.ClientSize.Width-btnAddCourse.Width)/2);
            btnSaveCurriculum.Top=btnCancelCurriculum.Top=btnAddCourse.Bottom+16;
            lblSemesterStatus.Top=btnSaveCurriculum.Bottom+10;
        }

        // Choose existing curriculum members first, then eligible catalog courses.
        // Calendar offerings guide the selection; they never determine the study year.
        private void SelectSemesterCourses()
        {
            if (plan==null || staged==null || !selectedTerm.HasValue) return;
            int term=selectedTerm.Value;
            int semester=(term-1)%AdminCurriculumPlan.SemestersPerYear+1;
            Dictionary<int,AdminCurriculumEntry> unassigned=staged.Where(e=>!e.RecommendedTerm.HasValue)
                .ToDictionary(e=>e.CourseId);
            HashSet<int> scheduled=new HashSet<int>(staged.Where(e=>e.RecommendedTerm.HasValue).Select(e=>e.CourseId));
            List<AdminCurriculumCourseOption> choices=plan.Catalog.Where(c=>!scheduled.Contains(c.CourseId) &&
                (unassigned.ContainsKey(c.CourseId) || c.RelevantToTrack)).ToList();

            using (Form dialog=new Form {Text="Add courses",ClientSize=new Size(850,530),
                MinimumSize=new Size(730,520),StartPosition=FormStartPosition.CenterParent,MaximizeBox=false,
                MinimizeBox=false,ShowInTaskbar=false,BackColor=Color.White,Font=new Font("Segoe UI",10F)})
            {
                Label heading=TextLabel("Add courses",24,true);
                heading.SetBounds(18,12,800,34);
                Label context=TextLabel(plan.SpecializationName+" · "+AdminCurriculumPlan.StudySemesterLabel(term),14,false);
                context.SetBounds(18,49,800,24);
                Label searchLabel=TextLabel("Search courses",13,true);
                searchLabel.SetBounds(18,85,350,20);
                TextBox search=new TextBox {Location=new Point(18,108),Size=new Size(420,27)};
                search.Anchor=AnchorStyles.Top|AnchorStyles.Left|AnchorStyles.Right;
                Label yearLabel=TextLabel("Availability · academic year",13,true);
                yearLabel.SetBounds(458,85,340,20);
                yearLabel.Anchor=AnchorStyles.Top|AnchorStyles.Right;
                ComboBox academicYear=new ComboBox {DropDownStyle=ComboBoxStyle.DropDownList,
                    Location=new Point(458,108),Size=new Size(220,27),Anchor=AnchorStyles.Top|AnchorStyles.Right};
                foreach (string year in plan.AcademicYears) academicYear.Items.Add(year);
                if (academicYear.Items.Count>0) academicYear.SelectedIndex=0;
                else academicYear.Enabled=false;

                ListView list=new ListView {View=View.Details,CheckBoxes=true,FullRowSelect=true,HideSelection=false,
                    GridLines=false,Location=new Point(18,150),Size=new Size(814,270),
                    Anchor=AnchorStyles.Top|AnchorStyles.Bottom|AnchorStyles.Left|AnchorStyles.Right,
                    BackColor=Color.White,ForeColor=AdminManagementUi.Ink,MultiSelect=false};
                list.Columns.Add("Course",300);
                list.Columns.Add("Category",105);
                list.Columns.Add("Credits",60);
                list.Columns.Add("Curriculum",135);
                list.Columns.Add("Availability",135);
                list.Resize+=delegate { list.Columns[0].Width=Math.Max(130,list.ClientSize.Width-465); };

                Label note=TextLabel("",13,false);
                note.SetBounds(18,428,814,42);
                note.Anchor=AnchorStyles.Bottom|AnchorStyles.Left|AnchorStyles.Right;
                Button add=new Button {Text="Add selected (0)",Location=new Point(18,478),Size=new Size(155,38),
                    Anchor=AnchorStyles.Bottom|AnchorStyles.Left,Enabled=false};
                Button cancel=new Button {Text="Cancel",Location=new Point(183,478),Size=new Size(100,38),
                    Anchor=AnchorStyles.Bottom|AnchorStyles.Left,DialogResult=DialogResult.Cancel};
                StyleButton(add,true); StyleButton(cancel,false);
                dialog.Controls.AddRange(new Control[]{heading,context,searchLabel,search,yearLabel,academicYear,list,note,add,cancel});
                dialog.CancelButton=cancel;

                HashSet<int> selected=new HashSet<int>();
                bool binding=false;
                Action updateSelection=delegate
                {
                    add.Text="Add selected ("+selected.Count+")";
                    add.Enabled=plan.SchedulingSupported && selected.Count>0;
                    note.Text=!plan.SchedulingSupported
                        ? "Preview only: assignments cannot be saved until database scheduling is configured."
                        : choices.Count==0 ? "No relevant unassigned or eligible catalog courses remain."
                        : "Unassigned curriculum courses appear first. Availability is advisory; courses need not be offered this year.";
                };
                Action refresh=delegate
                {
                    string query=search.Text.Trim();
                    string calendarYear=academicYear.SelectedItem as string;
                    string semesterName="Semester "+semester;
                    Dictionary<int,int> availability=plan.Offerings
                        .Where(o=>String.Equals(o.AcademicYear,calendarYear,StringComparison.OrdinalIgnoreCase) &&
                            String.Equals((o.SemesterName??"").Trim(),semesterName,StringComparison.OrdinalIgnoreCase))
                        .GroupBy(o=>o.CourseId).ToDictionary(g=>g.Key,g=>g.Any(o=>o.Published)?2:1);
                    Func<int,int> status=id=>availability.ContainsKey(id)?availability[id]:0;
                    binding=true;
                    list.BeginUpdate();
                    try
                    {
                        list.Items.Clear();
                        foreach (AdminCurriculumCourseOption option in choices
                            .Where(c=>c.Display.IndexOf(query,StringComparison.OrdinalIgnoreCase)>=0)
                            .OrderByDescending(c=>unassigned.ContainsKey(c.CourseId))
                            .ThenByDescending(c=>status(c.CourseId)).ThenBy(c=>c.Display))
                        {
                            AdminCurriculumEntry entry;
                            unassigned.TryGetValue(option.CourseId,out entry);
                            ListViewItem item=new ListViewItem(option.Display) {Tag=option.CourseId,
                                Checked=selected.Contains(option.CourseId)};
                            item.SubItems.Add((entry==null?option.Category:entry.Category).ToString());
                            item.SubItems.Add(option.CreditHours.ToString());
                            item.SubItems.Add(entry==null?"Catalog course":"Unassigned");
                            item.SubItems.Add(calendarYear==null?"No academic year":
                                status(option.CourseId)==2?"Published":status(option.CourseId)==1?"Unpublished":"Not offered");
                            if ((list.Items.Count%2)==1) item.BackColor=Color.FromArgb(244,247,249);
                            list.Items.Add(item);
                        }
                    }
                    finally { list.EndUpdate(); binding=false; }
                    updateSelection();
                };
                list.ItemChecked+=delegate(object sender,ItemCheckedEventArgs e)
                {
                    if (binding || !(e.Item.Tag is int)) return;
                    int id=(int)e.Item.Tag;
                    if (e.Item.Checked) selected.Add(id); else selected.Remove(id);
                    updateSelection();
                };
                search.TextChanged+=delegate { refresh(); };
                academicYear.SelectedIndexChanged+=delegate { refresh(); };
                add.Click+=delegate
                {
                    if (plan.SchedulingSupported && selected.Count>0) dialog.DialogResult=DialogResult.OK;
                };
                refresh();
                if (dialog.ShowDialog(TopLevelControl ?? (Control)this)!=DialogResult.OK) return;

                // Stage all chosen assignments; Save curriculum validates and commits them together.
                foreach (AdminCurriculumCourseOption option in choices.Where(c=>selected.Contains(c.CourseId)))
                {
                    AdminCurriculumEntry entry;
                    if (unassigned.TryGetValue(option.CourseId,out entry)) entry=CopyEntry(entry);
                    else entry=new AdminCurriculumEntry
                    {
                        SpecializationId=plan.SpecializationId,CourseId=option.CourseId,CourseDisplay=option.Display,
                        Category=option.Category,CreditHours=option.CreditHours
                    };
                    entry.RecommendedTerm=term;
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
            if (plan==null || staged==null) return;
            AdminCurriculumEntry existing=existingId.HasValue?staged.FirstOrDefault(e=>e.CourseId==existingId.Value):null;
            List<AdminCurriculumCourseOption> choices=plan.Catalog.Where(c=>existing!=null
                ?c.CourseId==existing.CourseId : c.RelevantToTrack &&
                !staged.Any(e=>e.CourseId==c.CourseId && (e.RecommendedTerm.HasValue || !selectedTerm.HasValue))).ToList();
            if (choices.Count==0)
            {
                MessageBox.Show(this,"No additional catalog courses are available. Create new courses in Course catalog.","SCAIS");
                return;
            }

            using (Form dialog=new Form {Text=existing!=null?"Edit curriculum course":"Add catalog course",
                ClientSize=new Size(540,357),FormBorderStyle=FormBorderStyle.FixedDialog,StartPosition=FormStartPosition.CenterParent,
                MinimizeBox=false,MaximizeBox=false,ShowInTaskbar=false,Font=new Font("Segoe UI",10F),BackColor=Color.White})
            {
                ComboBox course=AddField(dialog,"Course",12);
                ComboBox category=AddField(dialog,"Requirement category",81);
                ComboBox semester=AddField(dialog,"Study semester",150);
                ComboBox preceding=AddField(dialog,"Preceding course (optional)",219);
                foreach (AdminCurriculumCourseOption option in choices) course.Items.Add(option);
                course.Enabled=existing==null;
                category.Items.AddRange(new object[]{"Core","Specialized","Elective"});
                category.Enabled=plan.SchedulingSupported;
                semester.Items.Add(new TermChoice {Value=null});
                for (int term=1;term<=plan.PlannedYears*2;term++) semester.Items.Add(new TermChoice {Value=term});
                semester.Enabled=existing!=null && plan.SchedulingSupported;
                preceding.Enabled=plan.SchedulingSupported;

                Action selectCourse=delegate
                {
                    AdminCurriculumCourseOption option=course.SelectedItem as AdminCurriculumCourseOption;
                    if (option==null) return;
                    AdminCurriculumEntry found=staged.FirstOrDefault(e=>e.CourseId==option.CourseId);
                    category.SelectedItem=(found==null?option.Category:found.Category).ToString();
                    int? term=existing!=null?existing.RecommendedTerm:selectedTerm;
                    semester.SelectedItem=semester.Items.Cast<TermChoice>().FirstOrDefault(t=>t.Value==term);
                    List<AdminLookupItem> predecessors=new List<AdminLookupItem>{new AdminLookupItem(0,"None")};
                    predecessors.AddRange(staged.Where(e=>e.CourseId!=option.CourseId).Select(e=>new AdminLookupItem(e.CourseId,e.CourseDisplay)));
                    AdminManagementUi.FillLookup(preceding,predecessors);
                    AdminManagementUi.SelectId(preceding,found!=null?found.PrecedingCourseId??0:0);
                };
                course.SelectedIndexChanged+=delegate { selectCourse(); };
                course.SelectedIndex=0;

                Button save=new Button {Text="Apply to curriculum",Location=new Point(16,303),Size=new Size(155,38)};
                Button cancel=new Button {Text="Cancel",Location=new Point(181,303),Size=new Size(104,38),DialogResult=DialogResult.Cancel};
                StyleButton(save,true); StyleButton(cancel,false);
                dialog.Controls.Add(save); dialog.Controls.Add(cancel);
                dialog.CancelButton=cancel;
                dialog.AcceptButton=save;
                if (existing!=null)
                {
                    Button remove=new Button {Text="Remove entry",Location=new Point(380,303),Size=new Size(142,38)};
                    StyleButton(remove,false);
                    remove.Click+=delegate
                    {
                        if (MessageBox.Show(dialog,"Remove this course from the curriculum? The catalog course will remain.",
                            "Confirm removal",MessageBoxButtons.YesNo,MessageBoxIcon.Warning,MessageBoxDefaultButton.Button2)==DialogResult.Yes)
                            dialog.DialogResult=DialogResult.Abort;
                    };
                    dialog.Controls.Add(remove);
                }

                AdminCurriculumEntry edited=null;
                save.Click+=delegate
                {
                    AdminCurriculumCourseOption option=course.SelectedItem as AdminCurriculumCourseOption;
                    CourseCategory parsed;
                    TermChoice term=semester.SelectedItem as TermChoice;
                    if (option==null || term==null || !Enum.TryParse(category.Text,out parsed))
                    {
                        MessageBox.Show(dialog,"Select a course, category and study semester.","SCAIS");
                        return;
                    }
                    AdminCurriculumEntry found=staged.FirstOrDefault(e=>e.CourseId==option.CourseId);
                    edited=found!=null?CopyEntry(found):new AdminCurriculumEntry
                    {
                        SpecializationId=plan.SpecializationId,CourseId=option.CourseId,CourseDisplay=option.Display,
                        CreditHours=option.CreditHours
                    };
                    edited.Category=parsed;
                    edited.RecommendedTerm=term.Value;
                    int? precedingId=AdminManagementUi.SelectedId(preceding);
                    edited.PrecedingCourseId=precedingId.GetValueOrDefault()>0?precedingId:null;
                    dialog.DialogResult=DialogResult.OK;
                };
                DialogResult result=dialog.ShowDialog(TopLevelControl ?? (Control)this);
                if (result==DialogResult.Abort && existing!=null)
                {
                    staged.RemoveAll(e=>e.CourseId==existing.CourseId);
                    dirty=true;
                }
                else if (result==DialogResult.OK && edited!=null)
                {
                    staged.RemoveAll(e=>e.CourseId==edited.CourseId);
                    staged.Add(edited);
                    dirty=true;
                }
                else return;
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
                foreach (AdminCurriculumEntry entry in plan.Entries.OrderBy(e=>e.RecommendedTerm??Int32.MaxValue).ThenBy(e=>e.CourseDisplay))
                {
                    List<int> dependencies=entry.PrerequisiteIds.ToList();
                    if (entry.PrecedingCourseId.HasValue && !dependencies.Contains(entry.PrecedingCourseId.Value))
                        dependencies.Add(entry.PrecedingCourseId.Value);
                    string chain=dependencies.Count==0?"No required predecessor":String.Join(Environment.NewLine,
                        dependencies.Select(id=>names.ContainsKey(id)?names[id]:"Course "+id));
                    int height=Math.Max(100,34+dependencies.Count*25);
                    Panel row=new Panel {Width=830,Height=height,Margin=new Padding(0,0,0,10)};
                    Label left=TextLabel(chain,14,false);
                    left.Location=new Point(0,0); left.Size=new Size(328,height);
                    left.BackColor=Color.White; left.Padding=new Padding(10); left.TextAlign=ContentAlignment.MiddleLeft;
                    Label arrow=TextLabel(dependencies.Count==0?"":"→",25,true);
                    arrow.Location=new Point(338,0); arrow.Size=new Size(36,height); arrow.TextAlign=ContentAlignment.MiddleCenter;
                    Label right=TextLabel(entry.CourseDisplay+Environment.NewLine+AdminCurriculumPlan.StudySemesterLabel(entry.RecommendedTerm)+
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
