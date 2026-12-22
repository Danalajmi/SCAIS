using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace SCAIS
{
    public partial class ManageSpecializationsForm : Form
    {
        private int? activeSpecializationId;
        private bool bindingEditor;
        private readonly ToolTip curriculumTips;

        public event EventHandler SpecializationsDisplayed;
        public event EventHandler CurriculumViewRequested;
        public event EventHandler CurriculumEditorRequested;
        public event EventHandler CurriculumSelectionChanged;
        public event EventHandler CurriculumSaveRequested;
        public event EventHandler CurriculumRemoveRequested;
        public event EventHandler AddTrackRequested;
        public event EventHandler EditTrackRequested;
        public event EventHandler RemoveTrackRequested;

        public int? SelectedSpecializationId { get { return AdminManagementUi.RowId(AdminManagementUi.SelectedRow(gridSpecializations),"SpecializationID"); } }
        public int? ActiveSpecializationId { get { return activeSpecializationId; } }
        public int? CurriculumSpecializationId { get { return AdminManagementUi.SelectedId(cmbCurriculumSpecialization); } }
        public int? CurriculumCourseId { get { return AdminManagementUi.SelectedId(cmbCurriculumCourse); } }
        public string RequirementCategoryText { get { return cmbRequirementCategory.Text; } }
        public string RecommendedTermText { get { return cmbRecommendedTerm.Text; } }
        public int? PrecedingCourseId
        {
            get
            {
                int? id=AdminManagementUi.SelectedId(cmbPrecedingCourse);
                return id.HasValue && id.Value>0 ? id : null;
            }
        }

        public ManageSpecializationsForm()
        {
            InitializeComponent();
            Shown += delegate { ReportStyle.Table(gridSpecializations); };
            curriculumTips=new ToolTip(components);
            foreach (Button button in new Button[]
            {
                btnOpenCurriculum,btnEditFromList,btnAddTrack,btnEditTrack,btnRemoveTrack,
                btnEditCurriculum,btnAllSpecializations,btnSaveCurriculum,btnCancelCurriculum,
                btnRemoveCurriculumEntry,btnViewSavedCurriculum
            })
                AdminManagementUi.RoundButton(button,button.BackColor!=AdminManagementUi.Teal);

            // The editor belongs to the specialization selected in the list.
            cmbCurriculumSpecialization.Enabled = false;
            cmbRequirementCategory.Items.AddRange(new object[] {"Core","Specialized","Elective"});
            cmbRecommendedTerm.Items.Add("Not specified");
            for (int term=1;term<=8;term++) cmbRecommendedTerm.Items.Add("Semester "+term);

            btnOpenCurriculum.Click+=delegate { OpenSelectedCurriculum(); };
            btnEditFromList.Click+=delegate
            {
                if (!RequireSelectedTrack()) return;
                ShowCurriculumEditor();
            };
            btnAddTrack.Click+=delegate { Raise(AddTrackRequested); };
            btnEditTrack.Click+=delegate { if (RequireSelectedTrack()) Raise(EditTrackRequested); };
            btnRemoveTrack.Click+=delegate { if (RequireSelectedTrack()) Raise(RemoveTrackRequested); };
            gridSpecializations.CellDoubleClick+=delegate(object sender,DataGridViewCellEventArgs e)
            {
                if (e.RowIndex>=0) OpenSelectedCurriculum();
            };
            btnEditCurriculum.Click+=delegate { ShowCurriculumEditor(); };
            btnAllSpecializations.Click+=delegate { ShowSpecializations(); };
            btnCancelCurriculum.Click+=delegate { OpenCurriculum(); };
            btnViewSavedCurriculum.Click+=delegate { OpenCurriculum(); };
            btnSaveCurriculum.Click+=delegate { AdminManagementUi.RequestSave(this,CurriculumSaveRequested,this); };
            btnRemoveCurriculumEntry.Click+=delegate { Raise(CurriculumRemoveRequested); };
            cmbCurriculumSpecialization.SelectedIndexChanged+=EditorSelectionChanged;
            cmbCurriculumCourse.SelectedIndexChanged+=EditorSelectionChanged;

            ShowSpecializations();
        }

        private void Raise(EventHandler handler)
        {
            if (handler!=null) handler(this,EventArgs.Empty);
        }

        private void EditorSelectionChanged(object sender, EventArgs e)
        {
            if (!bindingEditor) Raise(CurriculumSelectionChanged);
        }

        private bool RequireSelectedTrack()
        {
            activeSpecializationId=SelectedSpecializationId;
            if (activeSpecializationId.HasValue) return true;
            MessageBox.Show(this,"Select a specialization first.","SCAIS",MessageBoxButtons.OK,MessageBoxIcon.Information);
            return false;
        }

        private void ShowView(Panel selected)
        {
            AdminManagementUi.ShowPage(selected,pageSpecializations,pageCurriculum,pageCurriculumEditor,pageCurriculumSaved);
        }

        public void ShowSpecializations()
        {
            ShowView(pageSpecializations);
            Raise(SpecializationsDisplayed);
        }

        private void OpenSelectedCurriculum()
        {
            if (!RequireSelectedTrack()) return;
            OpenCurriculum();
        }

        private void OpenCurriculum()
        {
            ShowView(pageCurriculum);
            Raise(CurriculumViewRequested);
        }

        public void ShowCurriculumEditor()
        {
            SetCurriculumEditor(activeSpecializationId,null,"","Not specified",null);
            ShowView(pageCurriculumEditor);
            Raise(CurriculumEditorRequested);
        }

        public void BindSpecializations(DataTable specializations)
        {
            AdminManagementUi.BindGrid(gridSpecializations,specializations);
            lblSpecializationStatus.Text=specializations==null?"No specialization data loaded.":
                specializations.Rows.Count==0?"No specializations found.":specializations.Rows.Count+" specializations";
        }

        public void BindSpecializationChoices(IEnumerable<AdminLookupItem> specializations)
        {
            bindingEditor=true;
            try { AdminManagementUi.FillLookup(cmbCurriculumSpecialization,specializations); }
            finally { bindingEditor=false; }
        }

        public void BindCourseChoices(IEnumerable<AdminLookupItem> courses)
        {
            bindingEditor=true;
            try { AdminManagementUi.FillLookup(cmbCurriculumCourse,courses); }
            finally { bindingEditor=false; }
        }

        public void BindPrecedingChoices(IEnumerable<AdminLookupItem> courses)
        {
            List<AdminLookupItem> items=new List<AdminLookupItem> { new AdminLookupItem(0,"None") };
            if (courses!=null) items.AddRange(courses);
            AdminManagementUi.FillLookup(cmbPrecedingCourse,items);
        }

        public void SetSchedulingSupport(bool supported)
        {
            cmbRecommendedTerm.Enabled=supported;
            cmbPrecedingCourse.Enabled=supported;
            cmbRequirementCategory.Enabled=supported;
            lblCurriculumSchema.Text=supported
                ?"Study semesters are positions in the degree, not semesters within one year."
                :"Study semester, category and preceding course need the curriculum database fields.";
        }

        public void SetCurriculumEditor(int? specializationId,int? courseId,string category,string term,int? precedingId)
        {
            bindingEditor=true;
            try
            {
                AdminManagementUi.SelectId(cmbCurriculumSpecialization,specializationId);
                AdminManagementUi.SelectId(cmbCurriculumCourse,courseId);
                cmbRequirementCategory.SelectedIndex=cmbRequirementCategory.Items.IndexOf(category??"");
                cmbRecommendedTerm.SelectedIndex=cmbRecommendedTerm.Items.IndexOf(String.IsNullOrWhiteSpace(term)?"Not specified":term);
                AdminManagementUi.SelectId(cmbPrecedingCourse,precedingId??0);
            }
            finally { bindingEditor=false; }
        }

        // The presenter supplies validated dependencies and presentation order.
        public void RenderCurriculum(string specialization,IEnumerable<CurriculumDisplayItem> items)
        {
            pageCurriculumTitle.Text=String.IsNullOrWhiteSpace(specialization)?"Curriculum":specialization+" curriculum";
            flowCurriculum.SuspendLayout();
            try
            {
                for (int i=flowCurriculum.Controls.Count-1;i>=0;i--)
                {
                    Control old=flowCurriculum.Controls[i];
                    if (old==lblCurriculumEmpty) continue;
                    flowCurriculum.Controls.RemoveAt(i);
                    old.Dispose();
                }
                int count=0;
                if (items!=null)
                {
                    foreach (CurriculumDisplayItem item in items)
                    {
                        if (count>0 && item.LinkFromPrevious)
                        {
                            Label arrow=new Label { Text="→",Font=new Font("Segoe UI",23F,FontStyle.Bold,GraphicsUnit.Pixel),
                                ForeColor=AdminManagementUi.Muted,TextAlign=ContentAlignment.MiddleCenter,
                                Size=new Size(25,178),Margin=new Padding(0,0,10,14) };
                            flowCurriculum.Controls.Add(arrow);
                        }
                        Panel card=new Panel { Size=new Size(250,178),BackColor=Color.White,
                            BorderStyle=BorderStyle.FixedSingle,Margin=new Padding(0,0,12,14) };
                        AddCardLabel(card,item.Term,12,11,224,22,12,true,AdminManagementUi.Teal);
                        AddCardLabel(card,item.Course,12,35,224,48,16,true,AdminManagementUi.Ink);
                        Label detail=AddCardLabel(card,item.Dependency,12,84,224,83,12,false,AdminManagementUi.Muted);
                        curriculumTips.SetToolTip(detail,item.Dependency);
                        flowCurriculum.Controls.Add(card);
                        count++;
                    }
                }
                lblCurriculumEmpty.Text="No courses in this curriculum.";
                lblCurriculumEmpty.Visible=count==0;
            }
            finally { flowCurriculum.ResumeLayout(); }
        }

        private static Label AddCardLabel(Panel parent,string text,int x,int y,int w,int h,int size,bool bold,Color color)
        {
            Label label=new Label {Text=text,Location=new Point(x,y),Size=new Size(w,h),ForeColor=color,
                Font=new Font("Segoe UI",size,bold?FontStyle.Bold:FontStyle.Regular,GraphicsUnit.Pixel),UseMnemonic=false};
            parent.Controls.Add(label);
            return label;
        }

        public void ShowCurriculumSaved(int specializationId,string specialization)
        {
            activeSpecializationId=specializationId;
            pageCurriculumSavedSubtitle.Text=specialization??"";
            ShowView(pageCurriculumSaved);
        }

        public void ReturnToCurriculum(int specializationId)
        {
            activeSpecializationId=specializationId;
            OpenCurriculum();
        }
    }
}
