using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing.Printing;
using System.Threading.Tasks;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SCAIS
{
    public partial class AdvisingReportForm : Form
    {
        public AdvisingReportForm()
        {
            InitializeComponent();
            Round(btnNavDashboard, 6);
            Round(btnNavPlan, 6);
            Round(btnNavReport, 6);
            Round(lblSemester, 6);
            Round(btnSignOut, 7);
            Round(pnlPrepared, 10);
            Round(pnlOverview, 10);
            Round(pnlCourses, 10);
            Round(pnlNotes, 10);
            Round(pnlActions, 10);
            Round(btnDownload, 7);
            Round(btnPrint, 7);
            StartPosition = FormStartPosition.CenterScreen;
            btnPrint.Click += delegate { PrintReport(false); };
            btnDownload.Click += delegate { PrintReport(true); };
            btnNavReport.Click += delegate { Close(); };
            foreach (Control c in new Control[] {lblCode0,lblCode1,lblCode2,lblCourse0,lblCourse1,
                lblCourse2,lblStatus0,lblStatus1,lblStatus2,pnlRuleIT7008,pnlRuleIT7011})
                c.Visible = false;
            list.SetBounds(15,50,500,160);
            list.AutoScroll = true;
            list.WrapContents = false;
            list.FlowDirection = FlowDirection.TopDown;
            pnlCourses.Controls.Add(list);
            lblCourses.Text = "Planned and eligible courses";
            lblPrepared.AutoEllipsis = lblSubtitle.AutoEllipsis = true;
            lblAdvice.AutoEllipsis = true;
            foreach (Label l in new[]{lblSubtitle,lblPrepared,lblAdvice,lblTerm,lblSemester,
                lblCredits,lblGpa,lblCompletion}) { l.UseMnemonic=false; l.Text="—"; }
            btnPrint.Enabled = btnDownload.Enabled = false;
            lblSubtitle.Text = "Open this report with a student ID.";
        }

        private readonly FlowLayoutPanel list = new FlowLayoutPanel();
        private readonly List<string> reportRows = new List<string>();

        public AdvisingReportForm(int studentID, int? semesterID = null) : this()
        {
            lblSubtitle.Text = "Loading student " + studentID + "…";
            Shown += async delegate
            {
                try
                {
                    var data = await Task.Run(() => Read(studentID, semesterID));
                    if (!IsDisposed && Visible)
                    {
                        Display(data);
                        if (Generated != null) Generated(captured);
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Trace.TraceError(ex.ToString());
                    if (!IsDisposed) lblSubtitle.Text = "Report unavailable. Check the student ID and database connection.";
                }
            };
        }

        private sealed class Snapshot
        {
            public DataSet Tables = new DataSet();
            public Dictionary<int,string> Checks = new Dictionary<int,string>();
            public DataTable Candidates = new DataTable();
        }

        private static Snapshot Read(int student, int? semester)
        {
            const string sql = @"
DECLARE @plan int;
SELECT TOP (1) @plan = cp.CoursePlanID
FROM dbo.CoursePlan cp JOIN dbo.Semester s ON s.SemesterID=cp.SemesterID
WHERE cp.StudentID=@student AND (@semester IS NULL OR cp.SemesterID=@semester)
ORDER BY s.StartDate DESC, cp.SubmittedDate DESC, cp.CoursePlanID DESC;

SELECT st.StudentID, u.FullName, sp.Name AS Major, a.FullName AS Adviser,
       COALESCE(cp.AdviserID, st.AdviserID) AS ReportAdviserID, cp.CoursePlanID, sm.Name AS Term, sm.AcademicYear,
       cp.AdviserRemarks AS StudentNotes
FROM dbo.Student st
JOIN dbo.[User] u ON u.UserID=st.StudentID
JOIN dbo.Specialization sp ON sp.SpecializationID=st.SpecializationID
LEFT JOIN dbo.CoursePlan cp ON cp.CoursePlanID=@plan AND cp.StudentID=st.StudentID
LEFT JOIN dbo.[User] a ON a.UserID=COALESCE(cp.AdviserID,st.AdviserID)
LEFT JOIN dbo.Semester sm ON sm.SemesterID=COALESCE(cp.SemesterID,@semester)
WHERE st.StudentID=@student;

SELECT DISTINCT CourseID, CourseCode, Title, Credits, Status, FinalMark
FROM dbo.vw_StudentCurriculumProgress WHERE StudentID=@student ORDER BY CourseCode;

SELECT co.CourseOfferingID, c.CourseID, c.CourseCode, c.Title
FROM dbo.CoursePlanCourseOffering link
JOIN dbo.CourseOffering co ON co.CourseOfferingID=link.CourseOfferingID
JOIN dbo.Course c ON c.CourseID=co.CourseID
WHERE link.CoursePlanID=@plan ORDER BY c.CourseCode;";
            var data = new Snapshot();
            using (var connection = new SqlConnection(Properties.Settings.Default.SCAISConnectionString))
            using (var command = new SqlCommand(sql, connection))
            using (var adapter = new SqlDataAdapter(command))
            {
                command.Parameters.Add("@student", SqlDbType.Int).Value = student;
                command.Parameters.Add("@semester", SqlDbType.Int).Value = (object)semester ?? DBNull.Value;
                adapter.Fill(data.Tables);
            }
            if (data.Tables.Tables[0].Rows.Count == 0)
                throw new InvalidOperationException("Student not found.");
            object plan = data.Tables.Tables[0].Rows[0]["CoursePlanID"];
            if (plan != DBNull.Value)
            {
                var service = new EligibilityService();
                data.Checks = service.GetPlanValidationResults((int)plan);
                data.Candidates = service.GetRecommendationResults((int)plan);
            }
            return data;
        }

        private static decimal GradePoints(decimal mark)
        {
            if (mark >= 95) return 4m;
            if (mark >= 90) return 3.75m;
            if (mark >= 85) return 3.5m;
            if (mark >= 80) return 3.25m;
            if (mark >= 75) return 3m;
            if (mark >= 70) return 2.75m;
            if (mark >= 65) return 2.5m;
            if (mark >= 60) return 2.25m;
            return 0m;
        }

        internal event Action<ReportSnapshot> Generated;
        private ReportSnapshot captured;

        private void ShowNotes()
        {
            var notes = new TextBox {
                Bounds = lblAdvice.Bounds, Text = lblAdvice.Text, ReadOnly = true,
                Multiline = true, BorderStyle = BorderStyle.None, WordWrap = true,
                ScrollBars = ScrollBars.Vertical, Font = lblAdvice.Font,
                ForeColor = lblAdvice.ForeColor, BackColor = Color.White
            };
            lblAdvice.Visible = false;
            pnlNotes.Controls.Add(notes);
        }

        internal AdvisingReportForm(ReportSnapshot saved) : this()
        {
            lblSubtitle.Text = saved.Get("Subtitle");
            lblPrepared.Text = saved.Get("Prepared");
            lblTerm.Text = saved.Get("Term");
            lblSemester.Text = saved.Get("Semester");
            lblCredits.Text = saved.Get("Credits");
            lblGpa.Text = saved.Get("Gpa");
            lblCompletion.Text = saved.Get("Completion");
            lblAdvice.Text = saved.Get("Advice");
            ShowNotes();
            using (var rows = saved.Courses())
            foreach (DataRow row in rows.Rows)
            {
                var status = row["Status"].ToString();
                AddLine(row["CourseCode"].ToString() == "" ? null : row, status, status == "Eligible");
            }
            btnDownload.Enabled = btnPrint.Enabled = true;
        }

        private void Display(Snapshot data)
        {
            var tables = data.Tables.Tables;
            DataRow info = tables[0].Rows[0];
            bool hasPlan = !info.IsNull("CoursePlanID");
            string term = (info["Term"] + " · " + info["AcademicYear"]).Trim(' ', '·');
            lblSemester.Text = term == "" ? "No plan" : term;
            lblTerm.Text = "ACADEMIC ADVISING  /  " + lblSemester.Text.ToUpperInvariant();
            lblSubtitle.Text = info["FullName"] + " · Student " + info["StudentID"] + " · " + info["Major"];
            lblPrepared.Text = "Prepared for " + info["FullName"] + " · " + info["Major"] +
                " · Adviser: " + (info.IsNull("Adviser") ? "Unassigned" : info["Adviser"].ToString());
            lblAdvice.Text = string.IsNullOrWhiteSpace(info["StudentNotes"].ToString())
                ? "No student-facing notes available." : info["StudentNotes"].ToString();
            ShowNotes();
            int gradedCredits = 0;
            decimal weightedPoints = 0m;

            int earned = 0, total = 0;
            var pending = new Dictionary<int,DataRow>();
            foreach (DataRow r in tables[1].Rows)
            {
                int credits = r.IsNull("Credits") ? 0 : (int)r["Credits"];
                total += credits;
                string status = r["Status"].ToString().Trim().ToLowerInvariant();
                if ((status == "completed" || status == "failed") && !r.IsNull("FinalMark"))
                {
                    decimal mark = Convert.ToDecimal(r["FinalMark"]);
                    if (mark < 0 || mark > 100) throw new DataException("Invalid final mark.");
                    gradedCredits += credits;
                    weightedPoints += GradePoints(mark) * credits;
                    if (status == "completed" && mark >= 60) earned += credits;
                    else pending[(int)r["CourseID"]] = r;
                }
                else if (status == "pending" || status == "failed" || status == "withdrawn")
                    pending[(int)r["CourseID"]] = r;
            }
            lblGpa.Text = gradedCredits == 0 ? "—" :
                Math.Round(weightedPoints / gradedCredits, 2, MidpointRounding.AwayFromZero).ToString("0.00");
            lblCredits.Text = earned + " / " + total;
            lblCompletion.Text = total == 0 ? "—" : Math.Round(100m * earned / total) + "%";

            captured = new ReportSnapshot((int)info["StudentID"], "Advising");
            captured.Adviser = info.IsNull("ReportAdviserID") ? (int?)null : (int)info["ReportAdviserID"];
            captured.Notes = info.IsNull("StudentNotes") ? null : info["StudentNotes"].ToString();
            captured.Set("Subtitle", lblSubtitle.Text);
            captured.Set("Prepared", lblPrepared.Text);
            captured.Set("Term", lblTerm.Text);
            captured.Set("Semester", lblSemester.Text);
            captured.Set("Credits", lblCredits.Text);
            captured.Set("Gpa", lblGpa.Text);
            captured.Set("Completion", lblCompletion.Text);
            captured.Set("Advice", lblAdvice.Text);
            foreach (DataRow r in tables[2].Rows)
            {
                string check;
                if (!data.Checks.TryGetValue((int)r["CourseOfferingID"], out check)) check = "Not validated";
                AddLine(r, check == "Passed" ? "Planned" : "Planned · " + check, false);
                pending.Remove((int)r["CourseID"]);
            }
            foreach (DataRow r in data.Candidates.Rows)
            {
                DataRow course;
                int id = (int)r["CourseID"];
                if (r["Validation"].ToString() != "Passed" || !pending.TryGetValue(id, out course)) continue;
                AddLine(course, "Eligible", true);
                pending.Remove(id);
            }
            if (reportRows.Count == 0)
                AddLine(null, hasPlan ? "No planned or eligible courses for this term." :
                    "No course plan found. Create a plan to check eligibility.", false);
            btnDownload.Enabled = btnPrint.Enabled = true;
        }

        private void AddLine(DataRow course, string status, bool eligible)
        {
            string code = course == null ? "" : course["CourseCode"].ToString();
            string title = course == null ? "" : course["Title"].ToString();
            if (captured != null) captured.Add(course == null ? "" : course["CourseID"].ToString(),code, title, status, "", "");
            reportRows.Add((code + "  " + title + "  " + status).Trim());
            int w = list.Width - SystemInformation.VerticalScrollBarWidth - 4;
            var row = new Panel { Width=w, Height=50, Margin=Padding.Empty };
            bool detail = course == null || status.Length > 12;
            if (course != null)
            {
                row.Controls.Add(Field(code,0,3,82,40,lblCode0.ForeColor));
                row.Controls.Add(Field(title,83,3,w-182,40,lblTitle.ForeColor));
            }
            var label = Field(status, detail ? 0 : w-94, detail && course != null ? 41 : 3,
                detail ? w : 94, 40, eligible ? lblStatus0.ForeColor : lblSubtitle.ForeColor);
            if (detail)
            {
                label.Height = Math.Max(34, label.GetPreferredSize(new Size(w,0)).Height+5);
                row.Height = label.Bottom+5;
            }
            row.Controls.Add(label);
            row.Controls.Add(new Panel { Dock=DockStyle.Bottom, Height=1, BackColor=pnlRuleCourses.BackColor });
            list.Controls.Add(row);
        }

        private Label Field(string text,int x,int y,int w,int h,Color color)
        {
            return new Label {Text=text, Left=x, Top=y, Width=w, Height=h, Font=lblCourse0.Font,
                AutoEllipsis=true, UseMnemonic=false, ForeColor=color, TextAlign=ContentAlignment.MiddleLeft};
        }

        private string PrintableText()
        {
            return string.Join(Environment.NewLine, new[] {
                lblTerm.Text, lblSubtitle.Text, lblPrepared.Text, "",
                "Academic overview", "Credits earned: " + lblCredits.Text + "     " +
                lblGpaCaption.Text + ": " + lblGpa.Text + "     Programme complete: " + lblCompletion.Text,
                "", lblCourses.Text, string.Join(Environment.NewLine, reportRows), "",
                "Adviser notes", lblAdvice.Text });
        }

        private void PrintReport(bool pdf)
        {
            try
            {
                using (var doc = new PrintDocument())
                using (var dialog = new PrintDialog {Document=doc, UseEXDialog=true})
                using (var save = new SaveFileDialog {Filter="PDF files|*.pdf", FileName="AdvisingReport.pdf"})
                using (var body = new Font("Segoe UI", 10))
                using (var heading = new Font("Segoe UI", 15, FontStyle.Bold))
                using (var format = new StringFormat {FormatFlags=StringFormatFlags.LineLimit})
                {
                    doc.DocumentName = "SCAIS advising report";
                    if (pdf)
                    {
                        doc.PrinterSettings.PrinterName = "Microsoft Print to PDF";
                        if (!doc.PrinterSettings.IsValid)
                        {
                            MessageBox.Show(this,"Enable Microsoft Print to PDF in Windows or select a PDF printer using Print report.");
                            return;
                        }
                        if (save.ShowDialog(this) != DialogResult.OK) return;
                        doc.PrinterSettings.PrintToFile = true;
                        doc.PrinterSettings.PrintFileName = save.FileName;
                        doc.PrintController = new StandardPrintController();
                    }
                    else if (dialog.ShowDialog(this) != DialogResult.OK) return;

                    string remaining = PrintableText();
                    int page = 0;
                    doc.PrintPage += delegate(object sender, PrintPageEventArgs e)
                    {
                        RectangleF area = e.MarginBounds;
                        e.Graphics.DrawString("SCAIS   /   Course advising report    ·    " + (++page),
                            heading, Brushes.MidnightBlue, area.Location);
                        area.Y += 45; area.Height -= 45;
                        int fit, lines;
                        e.Graphics.MeasureString(remaining, body, area.Size, format, out fit, out lines);
                        if (fit <= 0) throw new InvalidOperationException("Page too small.");
                        e.Graphics.DrawString(remaining.Substring(0, fit), body, Brushes.Black, area, format);
                        remaining = remaining.Substring(fit);
                        e.HasMorePages = remaining.Length > 0;
                    };
                    doc.Print();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Could not print the report. " + ex.Message);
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
            if (!(control is Panel) && control != btnSignOut) return;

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
