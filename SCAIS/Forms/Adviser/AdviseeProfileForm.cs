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
            AuthenticatedUserContext.RequireRole(UserRole.Adviser);
            InitializeComponent();
            ReportStyle.Metric(lblCompletedCaption, lblCompleted);
            ReportStyle.Metric(lblActiveCaption, lblActive);
            ReportStyle.Metric(lblPlannedCaption, lblPlanned);
            Round(btnSavePdf, 7);
            btnSavePdf.Visible = false;
            Round(btnAdvising, 7);
            AdviserDashboardForm.AdviserFormStyling.Apply(this);
            Round(btnNavDashboard, 6);
            Round(btnNavReview, 6);
            
            profileTableTop = pnlTable.Top;
            profileRecordTop = lblRecord.Top;
            ReportStyle.SignOut(btnSignOut);
            ReportStyle.TableHeader(pnlHeader);
            Round(btnGenerate, 7);
            Round(btnReview, 7);

            Round(btnBack, 7);
            Round(pnlCompleted, 9);
            Round(pnlActive, 9);
            Round(pnlPlanned, 9);
            Round(pnlPlan, 9);
            Round(lblState, 6);
            Round(pnlTable, 9);
            StartPosition = FormStartPosition.CenterScreen;
            btnSavePdf.Enabled = btnAdvising.Enabled = btnReview.Enabled = btnGenerate.Enabled = false;
            btnReview.EnabledChanged += delegate
            {
                btnReview.BackColor = btnReview.Enabled ? Color.White : Color.FromArgb(229, 233, 237);
                btnReview.ForeColor = btnReview.Enabled ? Color.FromArgb(22, 39, 62) : Color.FromArgb(110, 120, 130);
                btnReview.Cursor = btnReview.Enabled ? Cursors.Hand : Cursors.Default;
            };
            btnReview.BackColor = Color.FromArgb(229, 233, 237);
            btnReview.ForeColor = Color.FromArgb(110, 120, 130);
            btnReview.Cursor = Cursors.Default;

            foreach (var label in new[]{lblTitle,lblSubtitle,lblSummary,lblNotes,lblState})
            {
                label.AutoEllipsis = true;
                label.UseMnemonic = false;
            }
        }

        internal int RequestedPlanId { get; private set; }
        public string Destination { get; private set; }
        public AdviserNavigationTarget NavigationTarget { get; private set; }
        private readonly int student, adviser, semesterId;
        private readonly CoursePlanService coursePlanService;
        private int planId;
        private bool planViewable;

        private bool showingProgress;
        private bool openProgressOnLoad;
        private readonly int profileTableTop, profileRecordTop;

        public void NavigateTo(AdviserNavigationTarget target)
        {
            if (IsDisposed || NavigationTarget == AdviserNavigationTarget.SignOut) return;
            NavigationTarget = target;
            Destination = target == AdviserNavigationTarget.Dashboard
                ? "Dashboard"
                : target == AdviserNavigationTarget.SignOut
                    ? "SignOut"
                    : "AssignedAdvisees";
            if (target == AdviserNavigationTarget.SignOut)
            {
                btnSignOut.Enabled = false;
                DialogResult = DialogResult.Cancel;
            }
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
            AuthenticatedUserContext.RequireAdviser(adviserId);
            ReportsForm.VerifyAssignment(studentId, adviserId);

            student = studentId;
            adviser = adviserId;
            this.semesterId = semesterId;
            this.coursePlanService = coursePlanService;
            openProgressOnLoad = openAcademicRecord;
            lblSubtitle.Text = "Loading profile…";
            Shown += AdviseeProfileForm_Shown;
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

";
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
            btnSavePdf.Enabled = btnAdvising.Enabled = btnReview.Enabled = btnGenerate.Enabled = false;
            UseWaitCursor = true;
            bool loaded = false;
            try
            {
                using (var data = await Task.Run(() => Read()))
                {
                    if (IsDisposed || !Visible || NavigationTarget == AdviserNavigationTarget.SignOut) return;
                    bool reportMode = generate || openProgressOnLoad;
                    openProgressOnLoad = false;
                    var report = Display(data, reportMode);
                    loaded = true;
                    if (generate && report != null) SaveGeneratedReport(report);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError(ex.ToString());
                if (IsDisposed || !Visible || NavigationTarget == AdviserNavigationTarget.SignOut) return;
                pnlContent.Visible=false;

                MessageBox.Show(this,"Profile unavailable. Check your adviser assignment and database connection.");
                Close();
            }
            finally
            {
                if (!IsDisposed && NavigationTarget != AdviserNavigationTarget.SignOut)
                {
                    UseWaitCursor = false;
                    btnGenerate.Enabled = loaded;
                    btnAdvising.Enabled = loaded && !showingProgress;
                    btnSavePdf.Enabled = loaded && showingProgress && currentProgress != null;
                    btnReview.Enabled =
                        loaded && !showingProgress && planViewable &&
                        coursePlanService != null;
                }
            }
        }

        private static int Credits(DataRow r) { return r.IsNull("Credits") ? 0 : (int)r["Credits"]; }

        private void SaveGeneratedReport(ReportSnapshot report)
        {
            try
            {
                ReportHistory.SaveForAdviser(student, adviser, report);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError(ex.ToString());
                if (!IsDisposed && NavigationTarget != AdviserNavigationTarget.SignOut)
                {
                    MessageBox.Show(
                        this,
                        "The report was displayed but could not be saved. Check report history setup and your adviser assignment.");
                }
            }
        }

        private ReportSnapshot Display(DataSet data, bool progress)
        {
            DataRow info=data.Tables[0].Rows[0];
            var plan=data.Tables[1].Rows.Cast<DataRow>().ToList();
            planId=info.IsNull("CoursePlanID") ? 0 : (int)info["CoursePlanID"];
            lblTitle.Text=info["FullName"].ToString();
            lblSubtitle.Text =
                "Student ID: " + student + " · Email: " + info["Email"] +
                Environment.NewLine + "Specialization: " + info["Major"] +
                " · Adviser: " + info["AdviserName"];
            string term = planId == 0 ? "No plan" : info["Term"] + " · " + info["AcademicYear"];
            showingProgress = progress;
            Text = progress ? "SCAIS | Progression Report" : "SCAIS | Advisee Profile";
            lblBreadcrumb.Text = progress ? "Academic Advising  /  Progression Report"
                : "Academic Advising  /  Advisee Profile";
            btnReview.Visible = pnlPlan.Visible = !progress;
            btnGenerate.Left = progress ? btnReview.Left : btnReview.Right + 10;
            btnGenerate.Text = progress ? "Back to profile" : "View progression report";
            lblRecord.Text = progress ? "Curriculum progress" : "Current plan courses";
            int offset = progress ? profileRecordTop - pnlPlan.Top : 0;
            lblRecord.Top = profileRecordTop - offset;
            pnlTable.Top = profileTableTop - offset;
            pnlTable.Height = pnlContent.Height - pnlTable.Top - 1;
            pnlRows.Height = pnlTable.Height - pnlRows.Top - 1;
            string status=info["Status"].ToString().Trim();
            planViewable = planId != 0 && status != "" && status != "Draft";
            if (status == "NeedsRevision") status = "Needs revision";
            bool pending=new[]{"submitted","pending","pending review","awaiting review"}.Contains(status.ToLowerInvariant());
            lblState.Text=planId==0?"No plan":pending?"Awaiting review":status==""?"Unspecified":status;
            Style(lblState,lblState.Text);
            string submitted=info.IsNull("SubmittedDate")?"Not submitted":"Submitted "+((DateTime)info["SubmittedDate"]).ToString("d MMMM yyyy",System.Globalization.CultureInfo.InvariantCulture);
            lblSummary.Text = planId == 0 || status == "Draft" ? "This student has not submitted a course plan for this semester." :
                term + " · " + submitted + " · " + plan.Count + (plan.Count == 1 ? " course" : " courses");
            lblNotes.Text=info["AdviserRemarks"].ToString();
            if (planId!=0 && lblNotes.Text.Trim()=="") lblNotes.Text="No adviser remarks yet.";
            lblPlanned.Text=plan.Sum(Credits).ToString();
            lblPlannedCaption.Text=planId!=0 && info.IsNull("SubmittedDate")?"Credits in current plan":"Credits in submitted plan";
            var dashboard = new AdviserDashboard {
                m_Adviser = new Adviser { AdviserId = adviser }, Curriculum = data.Tables[2]
            };
            var summary = dashboard.GenerateProgressReport(new Student { StudentId = student, FullName = lblTitle.Text });
            int earned = summary.CompletedCourses.Sum(c => c.Credits);
            int active = summary.InProgressCourses.Sum(c => c.Credits);
            int total = earned + active + summary.PendingCourses.Sum(c => c.Credits);
            lblCompleted.Text=earned+" / "+total;
            lblActive.Text=active.ToString();
            ReportSnapshot report = null;
            if (progress)
            {
                lblPlannedCaption.Text = "Curriculum completion";
                lblPlanned.Text = total == 0 ? "—" : summary.ProgressSummary + "%";
                report = summary.Snapshot;
            }
            pnlRows.AutoScrollPosition = Point.Empty;
            pnlRows.SuspendLayout();
            try
            {
                while (pnlRows.Controls.Count > 0) pnlRows.Controls[0].Dispose();
                if (progress)
                {
                    foreach (DataRow r in data.Tables[2].Rows)
                    {
                        string courseTerm = r["Term"].ToString();
                        string state = r["Status"].ToString();
                        AddRow(r, courseTerm, state);
                    }
                }
                else
                {
                    foreach (var course in plan)
                        AddRow(course, term, pending ? "Pending review" : lblState.Text);
                }
                if (pnlRows.Controls.Count == 0) AddRow(null, "", "");
            }
            finally { pnlRows.ResumeLayout(true); }
            currentProgress = report;
            btnSavePdf.Visible = progress;
            btnAdvising.Visible = !progress;
            return report;
        }

        private void AddRow(DataRow r,string term,string status)
        {
            int i=pnlRows.Controls.Count;
            int h = (int)Math.Round(pnlHeader.Height * 55.0 / 40), y = i * h;
            var row=new Panel { Top=y, Width=pnlRows.Width-SystemInformation.VerticalScrollBarWidth,
                Height=h, Margin=Padding.Empty,BackColor=Color.White };
            Label[] heads={lblCourse,lblTerm,lblStatus,lblCredits};
            string[] values={r==null?"No courses recorded yet.":r["CourseCode"]+" · "+r["Title"],term,status,r==null?"":r["Credits"].ToString()};
            for(int j=0;j<4;j++)
            {
                var cell=new Label {Text=values[j],Left=heads[j].Left,Width=heads[j].Width,Height=h,
                    AutoEllipsis=true,UseMnemonic=false,Font=ReportStyle.Body,
                    ForeColor=j==0?ReportStyle.Blue:ReportStyle.Ink,TextAlign=ContentAlignment.MiddleLeft};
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
            ReportStyle.Row(row);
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

        private void btnReview_Click(object sender, EventArgs e)
        {
            if (!planViewable || coursePlanService == null) return;
            RequestedPlanId = planId;
            Close();
        }

        private async void AdviseeProfileForm_Shown(object sender, EventArgs e)
        {
            await LoadStudent(false);
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            NavigateTo(AdviserNavigationTarget.AssignedAdvisees);
        }

        private void btnNavReview_Click(object sender, EventArgs e)
        {
            NavigateTo(AdviserNavigationTarget.AssignedAdvisees);
        }

        private void btnNavDashboard_Click(object sender, EventArgs e)
        {
            NavigateTo(AdviserNavigationTarget.Dashboard);
        }

        private void btnSignOut_Click(object sender, EventArgs e)
        {
            NavigateTo(AdviserNavigationTarget.SignOut);
        }

        private async void btnGenerate_Click(object sender, EventArgs e)
        {
            await LoadStudent(!showingProgress);
        }

        private ReportSnapshot currentProgress;

        private void btnSavePdf_Click(object sender, EventArgs e)
        {
            if (currentProgress == null) return;
            using (var courses = currentProgress.Courses())
            {
                var lines = ReportPdf.Courses(courses);
                lines.Metrics = new[] { "Credits earned", lblCompleted.Text, "Credits in progress", lblActive.Text,
                    "Curriculum completion", lblPlanned.Text };
                ReportPdf.Save(this, "ProgressionReport-" + student, "Progression Report",
                    currentProgress.Get("Subtitle"), lines);
            }
        }

        internal bool OpenAdvising { get; private set; }

        /// <summary>Returns the report request to the adviser session.</summary>
        private void btnAdvising_Click(object sender, EventArgs e)
        {
            OpenAdvising = true;
            Close();
        }
    }
}
