using System.Data;
using System.Data.SqlClient;
using System.Drawing.Drawing2D;
using System.Drawing;
using System.Windows.Forms;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;

namespace SCAIS
{
    public partial class AdviseeProfileForm : Form
    {
        public AdviseeProfileForm()
        {
            InitializeComponent();
            AdviserDashboardForm.AdviserFormStyling.Apply(this);
            Round(btnNavDashboard, 6);
            Round(btnNavReview, 6);
            
            Round(lblSemester, 6);
            Round(btnSignOut, 7);
            Round(btnGenerate, 7);
            Round(btnReview, 7);
            Round(btnAcademicRecord, 7);
            Round(btnBack, 7);
            Round(pnlCompleted, 9);
            Round(pnlActive, 9);
            Round(pnlPlanned, 9);
            Round(pnlPlan, 9);
            Round(lblState, 6);
            Round(pnlTable, 9);
            StartPosition = FormStartPosition.CenterScreen;
            btnReview.Enabled = btnGenerate.Enabled =
                btnAcademicRecord.Enabled = false;
            btnBack.Click += delegate { Navigate("AssignedAdvisees"); };
            btnNavReview.Click += delegate { Navigate("AssignedAdvisees"); };
            btnNavDashboard.Click += delegate { Navigate("Dashboard"); };
            btnSignOut.Click += delegate { Navigate("SignOut"); };
            btnAcademicRecord.Click += btnAcademicRecord_Click;
            btnGenerate.Click += async delegate { await LoadStudent(true); };
            btnReview.Click += async delegate
            {
                if (ReviewPlan != null)
                {
                    ReviewPlan(planId);
                    if (!IsDisposed && Visible) await LoadStudent(false);
                }
                else ShowPlan();
            };
            foreach (var label in new[]{lblTitle,lblSubtitle,lblSummary,lblNotes,lblState,lblSemester})
            {
                label.AutoEllipsis = true;
                label.UseMnemonic = false;
            }
            FormClosed += delegate
            {
                if (academicRecord != null)
                {
                    academicRecord.Dispose();
                    academicRecord = null;
                }
            };
        }

        public event Action<int> ReviewPlan;
        public string Destination { get; private set; }
        public AdviserNavigationTarget NavigationTarget { get; private set; }
        private readonly int student, adviser, semesterId;
        private readonly CoursePlanService coursePlanService;
        private int planId;
        private string planDetails;
        private DataTable academicRecord;
        private bool showAcademicRecordWhenLoaded;

        public void NavigateTo(AdviserNavigationTarget target)
        {
            NavigationTarget = target;
            Destination = target == AdviserNavigationTarget.Dashboard
                ? "Dashboard"
                : target == AdviserNavigationTarget.SignOut
                    ? "SignOut"
                    : "AssignedAdvisees";
            Close();
        }

        public AdviseeProfileForm(int studentId, int adviserId)
            : this(
                studentId,
                adviserId,
                CoursePlanService.DevelopmentSemesterId,
                null)
        {
        }

        public AdviseeProfileForm(
            int studentId,
            int adviserId,
            int semesterId,
            CoursePlanService coursePlanService,
            bool openAcademicRecord = false) : this()
        {
            if (studentId <= 0 || adviserId <= 0 || semesterId <= 0)
            {
                throw new ArgumentException(
                    "Student, adviser and semester IDs are required.");
            }
            if (coursePlanService != null &&
                (coursePlanService.CurrentAdviserId != adviserId ||
                    coursePlanService.CurrentSemesterId != semesterId))
            {
                throw new InvalidOperationException(
                    "The student profile context does not match the shared adviser service.");
            }

            student = studentId;
            adviser = adviserId;
            this.semesterId = semesterId;
            this.coursePlanService = coursePlanService;
            showAcademicRecordWhenLoaded = openAcademicRecord;
            lblSubtitle.Text = "Loading profile…";
            Shown += async delegate { await LoadStudent(false); };
        }

        private void Navigate(string destination)
        {
            Destination = destination;
            NavigationTarget = destination == "Dashboard"
                ? AdviserNavigationTarget.Dashboard
                : destination == "SignOut"
                    ? AdviserNavigationTarget.SignOut
                    : AdviserNavigationTarget.AssignedAdvisees;
            Close();
        }

        private DataSet Read()
        {
            const string sql = @"
IF NOT EXISTS (SELECT 1 FROM dbo.Student WITH (HOLDLOCK)
               WHERE StudentID=@student AND AdviserID=@adviser)
    THROW 50001, 'Student is not assigned to this adviser.', 1;

DECLARE @plan int;
SELECT TOP (1) @plan=p.CoursePlanID
FROM dbo.CoursePlan p JOIN dbo.Semester s ON p.SemesterID=s.SemesterID
WHERE p.StudentID=@student AND p.AdviserID=@adviser
  AND p.SemesterID=@semester
ORDER BY s.StartDate DESC,p.SubmittedDate DESC,p.CoursePlanID DESC;

SELECT u.FullName, u.Email, sp.Name AS Major, a.FullName AS AdviserName, p.CoursePlanID,
       p.Status, p.SubmittedDate, p.AdviserRemarks, s.Name AS Term, s.AcademicYear
FROM dbo.Student st JOIN dbo.[User] u ON u.UserID=st.StudentID
JOIN dbo.[User] a ON a.UserID=st.AdviserID
JOIN dbo.Specialization sp ON sp.SpecializationID=st.SpecializationID
LEFT JOIN dbo.CoursePlan p ON p.CoursePlanID=@plan AND p.StudentID=st.StudentID
    AND p.AdviserID=@adviser AND p.SemesterID=@semester
LEFT JOIN dbo.Semester s ON s.SemesterID=p.SemesterID
WHERE st.StudentID=@student AND st.AdviserID=@adviser;

SELECT DISTINCT c.CourseID,c.CourseCode,c.Title,c.CreditHours AS Credits
FROM dbo.CoursePlanCourseOffering l JOIN dbo.CourseOffering o ON o.CourseOfferingID=l.CourseOfferingID
JOIN dbo.Course c ON c.CourseID=o.CourseID WHERE l.CoursePlanID=@plan ORDER BY c.CourseCode;

SELECT DISTINCT CourseID,CourseCode,Title,Credits,Term,Status,FinalMark,SemesterStartDate
FROM dbo.vw_StudentCurriculumProgress WHERE StudentID=@student ORDER BY SemesterStartDate DESC,CourseCode;

SELECT c.CourseCode,c.Title,c.CreditHours AS Credits,e.Status,e.FinalMark,
       CONCAT(s.Name,' · ',s.AcademicYear) AS Term
FROM dbo.Enrollment e JOIN dbo.CourseOffering o ON o.CourseOfferingID=e.CourseOfferingID
JOIN dbo.Course c ON c.CourseID=o.CourseID JOIN dbo.Semester s ON s.SemesterID=o.SemesterID
WHERE e.StudentID=@student ORDER BY s.StartDate DESC,e.EnrollmentID DESC;";
            using (var db = new SqlConnection(Properties.Settings.Default.SCAISConnectionString))
            {
                db.Open();
                using (var tx = db.BeginTransaction())
                using (var cmd = new SqlCommand(sql,db,tx))
                using (var adapter = new SqlDataAdapter(cmd))
                {
                    cmd.Parameters.Add("@student",SqlDbType.Int).Value=student;
                    cmd.Parameters.Add("@adviser",SqlDbType.Int).Value=adviser;
                    cmd.Parameters.Add("@semester",SqlDbType.Int).Value=semesterId;
                    var result = new DataSet();
                    adapter.Fill(result);
                    if (result.Tables[0].Rows.Count != 1) throw new InvalidOperationException();
                    tx.Commit();
                    return result;
                }
            }
        }

        private async Task LoadStudent(bool generate)
        {
            btnReview.Enabled = btnGenerate.Enabled =
                btnAcademicRecord.Enabled = false;
            UseWaitCursor = true;
            bool loaded = false;
            try
            {
                using (var data = await Task.Run(() => Read()))
                {
                    if (IsDisposed || !Visible) return;
                    Display(data);
                    loaded = true;
                    if (showAcademicRecordWhenLoaded)
                    {
                        showAcademicRecordWhenLoaded = false;
                        btnAcademicRecord_Click(this, EventArgs.Empty);
                    }
                    if (!generate) return;

                    UseWaitCursor = false;
                    using (var form = new ProgressReportForm(student, adviser))
                    {
                        form.Generated += SaveProgressReport;
                        form.ShowDialog(this);
                        if (form.NavigationTarget != AdviserNavigationTarget.None)
                        {
                            NavigateTo(form.NavigationTarget);
                            return;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError(ex.ToString());
                if (IsDisposed) return;
                pnlContent.Visible=false;
                lblSemester.Text="—";
                MessageBox.Show(this,"Profile unavailable. Check your adviser assignment and database connection.");
                Close();
            }
            finally
            {
                if (!IsDisposed)
                {
                    UseWaitCursor = false;
                    btnGenerate.Enabled = loaded;
                    btnAcademicRecord.Enabled =
                        loaded && academicRecord != null;
                    btnReview.Enabled =
                        loaded && planId != 0 &&
                        coursePlanService != null;
                }
            }
        }

        private static int Credits(DataRow r) { return r.IsNull("Credits") ? 0 : (int)r["Credits"]; }

        private void SaveProgressReport(ReportSnapshot report)
        {
            try
            {
                ReportHistory.SaveForAdviser(student, adviser, report);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError(ex.ToString());
                if (!IsDisposed)
                {
                    MessageBox.Show(
                        this,
                        "The progression report was displayed but could not be saved. Check report history setup and your adviser assignment.");
                }
            }
        }

        private void Display(DataSet data)
        {
            DataRow info=data.Tables[0].Rows[0];
            var plan=data.Tables[1].Rows.Cast<DataRow>().ToList();
            planId=info.IsNull("CoursePlanID") ? 0 : (int)info["CoursePlanID"];
            lblTitle.Text=info["FullName"].ToString();
            lblSubtitle.Text =
                "Student ID: " + student + " · Email: " + info["Email"] +
                Environment.NewLine + "Specialization: " + info["Major"] +
                " · Adviser: " + info["AdviserName"];
            if (academicRecord != null)
            {
                academicRecord.Dispose();
            }
            academicRecord = data.Tables[3].Copy();
            lblSemester.Text=planId==0 ? "No plan" : info["Term"]+" · "+info["AcademicYear"];
            string status=info["Status"].ToString().Trim();
            bool pending=new[]{"submitted","pending","pending review","awaiting review"}.Contains(status.ToLowerInvariant());
            lblState.Text=planId==0?"No plan":pending?"Awaiting review":status==""?"Unspecified":status;
            Style(lblState,lblState.Text);
            string submitted=info.IsNull("SubmittedDate")?"Not submitted":"Submitted "+((DateTime)info["SubmittedDate"]).ToString("d MMMM yyyy",System.Globalization.CultureInfo.InvariantCulture);
            lblSummary.Text=planId==0?"No course plan is available.":submitted+" · "+
                (plan.Count==0?"No courses":string.Join(", ",plan.Select(x=>x["Title"].ToString())));
            lblNotes.Text=info["AdviserRemarks"].ToString();
            if (planId!=0 && lblNotes.Text.Trim()=="") lblNotes.Text="No adviser remarks yet.";
            lblPlanned.Text=plan.Sum(Credits).ToString();
            lblPlannedCaption.Text=planId!=0 && info.IsNull("SubmittedDate")?"Credits in current plan":"Credits in submitted plan";
            planDetails=lblTitle.Text+" · "+lblSemester.Text+Environment.NewLine+submitted+" · "+lblState.Text+
                Environment.NewLine+Environment.NewLine+string.Join(Environment.NewLine,plan.Select(r=>r["CourseCode"]+" · "+r["Title"]+" · "+Credits(r)+" credits"))+
                Environment.NewLine+Environment.NewLine+lblNotes.Text;

            int earned=0,total=0,active=0;
            foreach (DataRow r in data.Tables[2].Rows)
            {
                total+=Credits(r);
                string state=r["Status"].ToString().Trim().ToLowerInvariant();
                if(state=="completed" && !r.IsNull("FinalMark") && Convert.ToDecimal(r["FinalMark"])>=60) earned+=Credits(r);
                if(state.Replace(" ","")=="inprogress") active+=Credits(r);
            }
            lblCompleted.Text=earned+" / "+total;
            lblActive.Text=active.ToString();
            pnlRows.AutoScrollPosition=Point.Empty;
            pnlRows.SuspendLayout();
            try
            {
                while(pnlRows.Controls.Count>0) pnlRows.Controls[0].Dispose();
                var enrolled=new HashSet<string>();
                foreach(DataRow r in data.Tables[3].Rows)
                {
                    enrolled.Add(r["CourseCode"]+"|"+r["Term"]);
                    AddRow(r,r["Term"].ToString(),r["Status"].ToString());
                }
                foreach(var r in plan)
                    if(!enrolled.Contains(r["CourseCode"]+"|"+lblSemester.Text))
                        AddRow(r,lblSemester.Text,pending?"Pending review":lblState.Text);
                if(pnlRows.Controls.Count==0) AddRow(null,"","");
            }
            finally { pnlRows.ResumeLayout(true); }
            if (pnlRows.Controls.Count <= 4)
                foreach (Control row in pnlRows.Controls) row.Width = pnlRows.Width - 1;
        }

        private void btnAcademicRecord_Click(object sender, EventArgs e)
        {
            if (academicRecord == null)
            {
                return;
            }

            using (DataTable records = academicRecord.Copy())
            using (Form dialog = new Form
            {
                Text = "Academic record · " + lblTitle.Text,
                ClientSize = new Size(920, 540),
                StartPosition = FormStartPosition.CenterParent,
                BackColor = Color.FromArgb(241, 245, 248),
                MinimizeBox = false,
                ShowInTaskbar = false
            })
            using (DataGridView grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoGenerateColumns = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None,
                ColumnHeadersHeight = 40,
                ColumnHeadersHeightSizeMode =
                    DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                EnableHeadersVisualStyles = false,
                Font = lblSummary.Font,
                GridColor = Color.FromArgb(234, 241, 246),
                MultiSelect = false,
                ReadOnly = true,
                RowHeadersVisible = false,
                RowTemplate = { Height = 44 },
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            })
            {
                grid.ColumnHeadersDefaultCellStyle.BackColor =
                    Color.FromArgb(234, 241, 246);
                grid.ColumnHeadersDefaultCellStyle.ForeColor =
                    Color.FromArgb(82, 105, 136);
                grid.ColumnHeadersDefaultCellStyle.Font = lblCourse.Font;
                grid.ColumnHeadersDefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleLeft;
                grid.DefaultCellStyle.BackColor = Color.White;
                grid.DefaultCellStyle.ForeColor = Color.FromArgb(22, 39, 62);
                grid.DefaultCellStyle.SelectionBackColor =
                    Color.FromArgb(225, 237, 252);
                grid.DefaultCellStyle.SelectionForeColor =
                    Color.FromArgb(24, 76, 147);
                grid.DefaultCellStyle.Padding = new Padding(6, 4, 6, 4);
                grid.AlternatingRowsDefaultCellStyle.BackColor =
                    Color.FromArgb(248, 250, 252);

                // Create columns explicitly before setting DataSource
                var columnMappings = new[] {
                    new { DataPropertyName = "CourseCode", HeaderText = "Course", FillWeight = 18 },
                    new { DataPropertyName = "Title", HeaderText = "Title", FillWeight = 30 },
                    new { DataPropertyName = "Credits", HeaderText = "Credits", FillWeight = 10 },
                    new { DataPropertyName = "Status", HeaderText = "Status", FillWeight = 14 },
                    new { DataPropertyName = "FinalMark", HeaderText = "Final mark", FillWeight = 12 },
                    new { DataPropertyName = "Term", HeaderText = "Term", FillWeight = 24 }
                };

                foreach (var mapping in columnMappings)
                {
                    if (records.Columns.Contains(mapping.DataPropertyName))
                    {
                        var column = new DataGridViewTextBoxColumn
                        {
                            DataPropertyName = mapping.DataPropertyName,
                            HeaderText = mapping.HeaderText,
                            FillWeight = mapping.FillWeight
                        };
                        grid.Columns.Add(column);
                    }
                }

                grid.DataSource = records;
                dialog.ShowDialog(this);
            }
        }

        private void AddRow(DataRow r,string term,string status)
        {
            int i=pnlRows.Controls.Count;
            int y=i*pnlRows.Height/4, h=(i+1)*pnlRows.Height/4-y;
            var row=new Panel { Top=y, Width=pnlRows.Width-SystemInformation.VerticalScrollBarWidth,
                Height=h, Margin=Padding.Empty,BackColor=i%2==0?Color.White:Color.FromArgb(248,250,252) };
            Label[] heads={lblCourse,lblTerm,lblStatus,lblCredits};
            string[] values={r==null?"No courses recorded yet.":r["CourseCode"]+" · "+r["Title"],term,status,r==null?"":r["Credits"].ToString()};
            for(int j=0;j<4;j++)
            {
                var cell=new Label {Text=values[j],Left=heads[j].Left,Width=heads[j].Width,Height=h,
                    AutoEllipsis=true,UseMnemonic=false,Font=j==0?btnBack.Font:lblSummary.Font,
                    ForeColor=lblTitle.ForeColor,TextAlign=ContentAlignment.MiddleLeft};
                if(j==2 && status!="")
                {
                    cell.Font=lblState.Font;
                    cell.Width=Math.Min(cell.Width,TextRenderer.MeasureText(status,cell.Font).Width+14);
                    cell.Height=lblState.Height;
                    cell.Top=(h-cell.Height)/2;
                    cell.TextAlign=ContentAlignment.MiddleCenter;
                    Style(cell,status);
                    Round(cell,6);
                }
                row.Controls.Add(cell);
            }
            pnlRows.Controls.Add(row);
        }

        private static void Style(Label label,string status)
        {
            string key=status.ToLowerInvariant().Replace(" ","");
            bool ok=key=="completed"||key=="approved";
            bool wait=key=="pendingreview"||key=="awaitingreview";
            bool active=key=="inprogress";
            label.BackColor=ColorTranslator.FromHtml(ok?"#DDF3EC":wait?"#FFF0CF":active?"#E1EDFC":"#EAF1F6");
            label.ForeColor=ColorTranslator.FromHtml(ok?"#006C60":wait?"#805100":active?"#184C93":"#526988");
        }

        private void ShowPlan()
        {
            using(var dialog=new Form {Text="Course plan",ClientSize=new Size(560,330),StartPosition=FormStartPosition.CenterParent})
            {
                dialog.Controls.Add(new TextBox {Text=planDetails,ReadOnly=true,Multiline=true,ScrollBars=ScrollBars.Vertical,
                    Font=lblSummary.Font,Dock=DockStyle.Fill,BackColor=Color.White,SelectionLength=0});
                dialog.ShowDialog(this);
            }
        }

        private static GraphicsPath Outline(int width, int height, int radius)
        {
            int d = Math.Min(2 * radius, Math.Min(width, height));
            var path = new GraphicsPath();
            path.AddArc(0, 0, d, d, 180, 90);
            path.AddArc(width - d, 0, d, d, 270, 90);
            path.AddArc(width - d, height - d, d, d, 0, 90);
            path.AddArc(0, height - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        private void Round(Control control, int radius)
        {
            EventHandler resize = delegate
            {
                if (control.Width < 2 || control.Height < 2) return;
                using (var path = Outline(control.Width, control.Height, radius))
                    control.Region = new Region(path);
            };
            control.SizeChanged += resize;
            resize(control, EventArgs.Empty);
            if (!(control is Panel) && control != btnSignOut && control != btnReview && control != btnBack) return;

            control.Paint += delegate(object sender, PaintEventArgs e)
            {
                if (control.Width < 2 || control.Height < 2) return;
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var path = Outline(control.Width - 1, control.Height - 1, radius))
                using (var pen = new Pen(Color.FromArgb(220, 228, 235)))
                    e.Graphics.DrawPath(pen, path);
            };
        }
    }
}
