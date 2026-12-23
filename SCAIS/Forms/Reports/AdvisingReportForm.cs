using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

using System.Threading.Tasks;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SCAIS
{
    /// <summary>Displays course eligibility and adviser notes from a live or saved report.</summary>
    public partial class AdvisingReportForm : Form
    {
        /// <summary>Initializes the report controls before any student data is loaded.</summary>
        public AdvisingReportForm()
        {
            AuthenticatedUserContext.RequireReportRole();
            InitializeComponent();
            ReportStyle.Metric(lblCreditsCaption, lblCredits);
            ReportStyle.Metric(lblGpaCaption, lblGpa);
            ReportStyle.Metric(lblCompletionCaption, lblCompletion);
            Round(btnNavDashboard, 6);
            Round(btnNavPlan, 6);
            Round(btnNavProgress, 6);
            Round(btnNavReport, 6);
            Round(lblSemester, 6);
            ReportStyle.SignOut(btnSignOut);
            Round(pnlPrepared, 10);
            Round(pnlOverview, 10);
            Round(pnlCourses, 10);
            Round(pnlNotes, 10);
            Round(pnlActions, 10);
            Round(btnDownload, 7);
            Round(btnBackToProfile, 7);
            Round(btnProfilePdf, 7);
            
            StartPosition = FormStartPosition.CenterScreen;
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
            btnProfilePdf.Enabled = btnDownload.Enabled = false;
            lblSubtitle.Text = "Open this report with a student ID.";
        }

        private readonly FlowLayoutPanel list = new FlowLayoutPanel();
        private readonly ReportPdf.Content reportRows = new ReportPdf.Content();

        /// <summary>Checks report access when the form is shown and generates a fresh snapshot.</summary>
        public AdvisingReportForm(int studentID, int? semesterID = null) : this()
        {
            lblSubtitle.Text = "Loading student " + studentID + "…";
            Shown += async delegate
            {
                try
                {
                    AuthenticatedUserContext.RequireReportAccess(
                        studentID, adviserContext);
                }
                catch (UnauthorizedAccessException)
                {
                    MessageBox.Show(
                        this,
                        "This report is not available for the selected student.",
                        "Access denied",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    Close();
                    return;
                }

                try
                {
                    var student = new Student { StudentId = studentID };
                    var saved = await Task.Run(() => (adviserContext > 0
                        ? new AdviserDashboard { m_Adviser = new Adviser { AdviserId = adviserContext }, ReportSemester = semesterID }
                            .GenerateCourseAdvisingReport(student)
                        : new StudentDashboard { m_Student = student, SemesterId = semesterID ?? 0 }
                            .GenerateCourseAdvisingReport(student)).Snapshot);
                    // The student may have closed the dialog while the report was being built.
                    if (!IsDisposed && Visible)
                    {
                        Display(saved);
                        if (Generated != null) Generated(saved);
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Trace.TraceError(ex.ToString());
                    // The student may have closed the dialog while the report was being built.
                    if (!IsDisposed && Visible) lblSubtitle.Text = "Report unavailable. Check the student ID and database connection.";
                }
            };
        }

        internal event Action<ReportSnapshot> Generated;

        /// <summary>Displays long adviser notes in a scrollable, read-only field.</summary>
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

        /// <summary>Displays a saved snapshot without querying current course data.</summary>
        internal AdvisingReportForm(ReportSnapshot saved) : this()
        {
            Display(saved);
        }

        /// <summary>Populates the advising view and export rows from the same snapshot.</summary>
        private void Display(ReportSnapshot saved)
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
            btnProfilePdf.Enabled = btnDownload.Enabled = true;
        }

        /// <summary>Adds a course or a full-width status message to the report and PDF data.</summary>
        private void AddLine(DataRow course, string status, bool eligible)
        {
            string code = course == null ? "" : course["CourseCode"].ToString();
            string title = course == null ? "" : course["Title"].ToString();
            reportRows.Rows.Add(new ReportPdf.Course { Code = code, Title = title, Status = status });
            int w = list.Width - SystemInformation.VerticalScrollBarWidth - 4;
            var row = new Panel { Width=w, Height=50, Margin=Padding.Empty };
            // Long eligibility explanations need the full row width.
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

        /// <summary>Creates a report cell with the requested bounds and text colour.</summary>
        private Label Field(string text,int x,int y,int w,int h,Color color)
        {
            return new Label {Text=text, Left=x, Top=y, Width=w, Height=h, Font=lblCourse0.Font,
                AutoEllipsis=true, UseMnemonic=false, ForeColor=color, TextAlign=ContentAlignment.MiddleLeft};
        }

        /// <summary>Builds a rounded path with a diameter that fits the control.</summary>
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

        /// <summary>Updates the control’s rounded region when its dimensions change.</summary>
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

        public AdviserNavigationTarget NavigationTarget { get; private set; }
        private int adviserContext;

        /// <summary>Verifies the adviser assignment and switches the sidebar to adviser navigation.</summary>
        internal void SetAdviser(int studentId, int adviserId)
        {
            AuthenticatedUserContext.RequireAdviser(adviserId);
            ReportsForm.VerifyAssignment(studentId, adviserId);
            adviserContext = adviserId;
            btnNavPlan.Text = "Advisee Review";
            btnNavProgress.Visible = false;
            btnNavReport.Visible = false;
            btnNavPlan.BackColor = btnNavReport.BackColor;
            btnNavPlan.ForeColor = btnNavReport.ForeColor;
            btnNavPlan.Font = btnNavReport.Font;
            lblRole.Text = "ADVISER";
            lblBreadcrumb.Text = "Academic Advising  /  Course Advising Report";
        }

        /// <summary>Propagates sign-out to the owning window.</summary>
        private void btnSignOut_Click(object sender, EventArgs e)
        {
            NavigationTarget = AdviserNavigationTarget.SignOut;
            Destination = "SignOut";
            DialogResult = DialogResult.Abort;
            Close();
        }

        /// <summary>Returns to the dashboard for the current role.</summary>
        private void btnNavDashboard_Click(object sender, EventArgs e)
        {
            Destination = "Dashboard";
            NavigationTarget = AdviserNavigationTarget.Dashboard;
            Close();
        }

        /// <summary>Routes students to their plans and advisers to their assigned advisees.</summary>
        private void btnNavPlan_Click(object sender, EventArgs e)
        {
            if (adviserContext > 0) NavigationTarget = AdviserNavigationTarget.AssignedAdvisees;
            else Destination = "Plan";
            Close();
        }

        /// <summary>Requests the academic record through the student navigation flow.</summary>
        private void btnNavProgress_Click(object sender, EventArgs e)
        {
            Destination = "Progress";
            Close();
        }

        public string Destination { get; private set; }

        /// <summary>Opens the report in the verified adviser context.</summary>
        public AdvisingReportForm(int studentId, int adviserId, int semesterId) : this(studentId, (int?)semesterId)
        {
            SetAdviser(studentId, adviserId);
        }

        /// <summary>Collects the displayed advising metrics and notes for PDF export.</summary>
        private void btnDownload_Click(object sender, EventArgs e)
        {
            reportRows.Advising = true;
            reportRows.Metrics = new[] { "Credits earned", lblCredits.Text, lblGpaCaption.Text,
                lblGpa.Text, "Programme completion", lblCompletion.Text };
            reportRows.Notes = lblAdvice.Text;
            string prepared = lblPrepared.Text;
            int index = prepared.LastIndexOf("Adviser:", StringComparison.OrdinalIgnoreCase);
            reportRows.Detail = lblSemester.Text + "     /     " + (index < 0 ? prepared : prepared.Substring(index));
            ReportPdf.Save(this, "CourseAdvisingReport", lblTitle.Text, lblSubtitle.Text, reportRows);
        }

        /// <summary>Replaces report actions with the controls used by the advisee profile.</summary>
        internal void UseProfileNavigation()
        {
            pnlActions.Visible = false;
            btnBackToProfile.Visible = btnProfilePdf.Visible = true;
            int top = btnBackToProfile.Bottom + btnBackToProfile.Height / 2;
            int shift = top - pnlPrepared.Top;
            pnlPrepared.Top = top;
            pnlOverview.Top += shift;
            pnlCourses.Top += shift;
            pnlNotes.Top += shift;
        }

        /// <summary>Returns to the advisee profile that opened this report.</summary>
        private void btnBackToProfile_Click(object sender, EventArgs e)
        {
            Close();
        }

        /// <summary>Closes the report detail so the reports list becomes visible again.</summary>
        private void btnNavReport_Click(object sender, EventArgs e)
        {
            Close();
        }

    }
    /// <summary>Renders both report types to PDF using the fonts installed on the client.</summary>
    internal static class ReportPdf
    {
        /// <summary>Prompts for a PDF destination and reports export failures to the user.</summary>
        internal static void Save(Form owner, string name, string title, string subtitle, Content lines)
        {
            using (var dialog = new SaveFileDialog {
                Filter = "PDF document (*.pdf)|*.pdf", DefaultExt = "pdf", AddExtension = true,
                FileName = name + ".pdf", OverwritePrompt = true, Title = "Save as PDF" })
            {
                if (dialog.ShowDialog(owner) != DialogResult.OK) return;
                string temp = System.IO.Path.Combine(System.IO.Path.GetDirectoryName(dialog.FileName),
                    Guid.NewGuid().ToString("N") + ".tmp");
                try
                {
                    owner.UseWaitCursor = true;
                    using (var output = new System.IO.FileStream(temp, System.IO.FileMode.CreateNew, System.IO.FileAccess.Write))
                        Write(output, title, subtitle, lines);
                    if (System.IO.File.Exists(dialog.FileName)) System.IO.File.Replace(temp, dialog.FileName, null);
                    else System.IO.File.Move(temp, dialog.FileName);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(owner, "Could not save the PDF. " + ex.Message, "Save as PDF",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    owner.UseWaitCursor = false;
                    try { System.IO.File.Delete(temp); }
                    catch (Exception ex) { System.Diagnostics.Trace.TraceError(ex.ToString()); }
                }
            }
        }

        /// <summary>Holds the summary, course rows and notes for one PDF export.</summary>
        internal sealed class Content
        {
            public readonly List<Course> Rows = new List<Course>();
            public bool Advising;
            public string[] Metrics;
            public string Detail, Notes;
        }

        /// <summary>Carries the display values for one report row.</summary>
        internal sealed class Course
        {
            public string Code, Title, Status, Term, Credits;
        }

        /// <summary>Builds PDF rows and counts completed and active courses using normalized statuses.</summary>
        internal static Content Courses(DataTable courses)
        {
            var result = new Content();
            int completed = 0, active = 0;
            foreach (DataRow row in courses.Rows)
            {
                string status = Normalize(row["Status"].ToString());
                if (status == "Completed") completed++;
                if (status == "In progress") active++;
                result.Rows.Add(new Course {
                    Code = row["CourseCode"].ToString(), Title = row["Title"].ToString(),
                    Status = status, Term = row["Term"].ToString(), Credits = row["Credits"].ToString()
                });
            }
            result.Metrics = new[] { "Total courses", result.Rows.Count.ToString(),
                "Completed", completed.ToString(), "In progress", active.ToString() };
            return result;
        }

        /// <summary>Maps spelling and spacing variants to the report’s status labels.</summary>
        private static string Normalize(string status)
        {
            switch (status.Replace(" ", "").Replace("_","").ToLowerInvariant())
            {
                case "inprogress": return "In progress";
                case "eligible": return "Eligible";
                case "completed": return "Completed";
                case "pending": case "": return "Pending";
                case "noteligible": return "Not eligible";
                default: return status.Trim();
            }
        }

        /// <summary>Paints a rounded background on the PDF page.</summary>
        private static void Box(Graphics g, Color color, int x, int y, int width, int height, int radius)
        {
            using (var path = new GraphicsPath())
            using (var fill = new SolidBrush(color))
            {
                int d = radius * 2;
                path.AddArc(x,y,d,d,180,90);
                path.AddArc(x+width-d,y,d,d,270,90);
                path.AddArc(x+width-d,y+height-d,d,d,0,90);
                path.AddArc(x,y+height-d,d,d,90,90);
                path.CloseFigure();
                g.FillPath(fill,path);
            }
        }

        /// <summary>Writes an A4 PDF one page at a time using the system fonts for multilingual text.</summary>
        internal static void Write(System.IO.Stream output, string title, string subtitle, Content lines)
        {
            // Reserve the catalog and page tree entries until the final page count is known.
            var offsets = new List<long> { 0, 0, 0 };
            Action<string> emit = text => {
                byte[] data = System.Text.Encoding.ASCII.GetBytes(text);
                output.Write(data, 0, data.Length);
            };
            emit("%PDF-1.4\n");
            var kids = new System.Text.StringBuilder();
            int page = 0;
            using (var image = new Bitmap(1190,1684))
            using (var g = Graphics.FromImage(image))
            using (var body = new Font("Segoe UI", 21, GraphicsUnit.Pixel))
            using (var header = new Font("Segoe UI", 46, FontStyle.Bold, GraphicsUnit.Pixel))
            using (var ink = new SolidBrush(Color.FromArgb(22,41,67)))
            using (var teal = new SolidBrush(Color.FromArgb(6,104,95)))
            using (var format = new StringFormat(StringFormatFlags.LineLimit))
            {
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using (var small = new Font("Segoe UI", 18, FontStyle.Bold, GraphicsUnit.Pixel))
                using (var section = new Font("Segoe UI", 27, FontStyle.Bold, GraphicsUnit.Pixel))
                using (var number = new Font("Segoe UI", 36, FontStyle.Bold, GraphicsUnit.Pixel))
                using (var muted = new SolidBrush(Color.FromArgb(73,96,120)))
                using (var rule = new Pen(Color.FromArgb(215,226,235), 2))
                using (var center = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                {
                int y = 0;
                bool advising = lines.Advising;
                Action begin = () => {
                    page++;
                    g.Clear(Color.White);
                    g.FillRectangle(ink,0,0,1190,166);
                    g.FillRectangle(teal,0,166,1190,7);
                    g.DrawString("SCAIS    /    ACADEMIC ADVISING",small,Brushes.White,65,33);
                    g.DrawString(title,header,Brushes.White,62,72);
                    y = 202;
                    foreach (string text in new[]{subtitle,lines.Detail})
                    {
                        if (string.IsNullOrWhiteSpace(text)) continue;
                        Font font = text == subtitle ? section : body;
                        int h = (int)Math.Ceiling(g.MeasureString(text,font,1050).Height)+9;
                        g.DrawString(text,font,text == subtitle ? ink : muted,new RectangleF(65,y,1050,h));
                        y += h;
                    }
                    y += 20;
                    g.DrawLine(rule,65,1584,1125,1584);
                    g.DrawString("Bahrain Institute of Technology",body,muted,65,1607);
                    g.DrawString("Page "+page,small,muted,1030,1609);
                };
                Action finish = () => {
                    int id = offsets.Count;
                    kids.Append(id + " 0 R ");
                    offsets.Add(output.Position);
                    emit(id+" 0 obj\n<< /Type /Page /Parent 2 0 R /MediaBox [0 0 595 842] /Resources << /XObject << /Im "+(id+2)+" 0 R >> >> /Contents "+(id+1)+" 0 R >>\nendobj\n");
                    offsets.Add(output.Position);
                    const string draw = "q 595 0 0 842 0 0 cm /Im Do Q\n";
                    emit((id+1)+" 0 obj\n<< /Length "+draw.Length+" >>\nstream\n"+draw+"endstream\nendobj\n");
                    offsets.Add(output.Position);
                    using (var jpeg = new System.IO.MemoryStream())
                    {
                        image.Save(jpeg,System.Drawing.Imaging.ImageFormat.Jpeg);
                        emit((id+2)+" 0 obj\n<< /Type /XObject /Subtype /Image /Width 1190 /Height 1684 /ColorSpace /DeviceRGB /BitsPerComponent 8 /Filter /DCTDecode /Length "+jpeg.Length+" >>\nstream\n");
                        jpeg.WriteTo(output);
                        emit("\nendstream\nendobj\n");
                    }
                };
                begin();
                for (int i=0; i<3; i++)
                {
                    int x = 65+i*359;
                    Box(g, i==0 ? Color.FromArgb(225,245,239) : Color.FromArgb(240,245,250),x,y,342,125,14);
                    g.DrawString(lines.Metrics[i*2],small,muted,x+21,y+20);
                    g.DrawString(lines.Metrics[i*2+1],number,i==0 ? teal : ink,x+20,y+54);
                }
                y += 168;
                Action tableHeader = () => {
                    g.DrawString(advising ? "Course recommendations" : "Curriculum progress",section,ink,63,y);
                    y += 53;
                    Box(g,Color.FromArgb(232,239,245),65,y,1060,56,8);
                    g.DrawString("CODE",small,muted,82,y+16);
                    g.DrawString("COURSE",small,muted,208,y+16);
                    if (!advising)
                    {
                        g.DrawString("SEMESTER",small,muted,599,y+16);
                        g.DrawString("CREDITS",small,muted,new RectangleF(1000,y,120,56),center);
                    }
                    g.DrawString("STATUS",small,muted,new RectangleF(advising?878:803,y,190,56),center);
                    y += 56;
                };
                tableHeader();
                foreach (Course row in lines.Rows)
                {
                    string status = Normalize(row.Status);
                    string detail = "";
                    int split = status.IndexOf('·');
                    if (split > 0)
                    {
                        detail = status.Substring(split+1).Trim();
                        status = status.Substring(0,split).Trim();
                    }
                    string course = row.Title;
                    if (String.IsNullOrWhiteSpace(row.Code) && String.IsNullOrWhiteSpace(course))
                    {
                        course = row.Status;
                        status = "";
                    }
                    if (g.MeasureString(status,small).Width > 176)
                    {
                        detail = (status+" "+detail).Trim();
                        status = "Review";
                    }
                    int width = advising ? 633 : 372;
                    int h = Math.Max(88,(int)Math.Ceiling(g.MeasureString(course,body,width).Height)+32);
                    string term = (row.Term ?? "").Replace(" · ","\n");
                    if (!advising) h = Math.Max(h,(int)Math.Ceiling(g.MeasureString(term,body,192).Height)+22);
                    int extra = detail.Length==0 ? 0 : (int)Math.Ceiling(g.MeasureString(detail,body,882).Height)+16;
                    if (y+h+extra>1545) { finish(); begin(); tableHeader(); }
                    g.DrawString(row.Code,small,ink,82,y+h/2-12);
                    var cell = new RectangleF(208,y+4,width,h-8);
                    format.LineAlignment = StringAlignment.Center;
                    g.DrawString(course,body,ink,cell,format);
                    if (!advising)
                    {
                        g.DrawString(term,body,muted,new RectangleF(599,y+3,192,h-6),format);
                        g.DrawString(row.Credits,body,ink,new RectangleF(1000,y,120,h),center);
                    }
                    format.LineAlignment = StringAlignment.Near;
                    if (status.Length>0)
                    {
                        string bg = "#EAF1F6", fg = "#486079";
                        switch (status.ToLowerInvariant())
                        {
                            case "completed": case "eligible": case "approved":
                                bg="#DDF3EC"; fg="#006C60"; break;
                            case "in progress": case "planned":
                                bg="#E1EDFC"; fg="#184C93"; break;
                            case "failed": case "ineligible": case "not eligible":
                                bg="#FCE6E6"; fg="#9C3232"; break;
                            case "review": case "withdrawn":
                                bg="#FFF0CF"; fg="#805100"; break;
                        }
                        int w = Math.Max(136,(int)Math.Ceiling(g.MeasureString(status,small).Width)+32);
                        int x = (advising?973:898)-w/2;
                        Box(g,ColorTranslator.FromHtml(bg),x,y+h/2-21,w,42,21);
                        using(var brush=new SolidBrush(ColorTranslator.FromHtml(fg)))
                            g.DrawString(status,small,brush,new RectangleF(x,y,w,h),center);
                    }
                    y+=h;
                    if (extra>0) g.DrawString(detail,body,muted,new RectangleF(208,y-7,882,extra));
                    y+=extra;
                    g.DrawLine(rule,65,y,1125,y);
                }
                if (advising)
                {
                    string notes = String.IsNullOrWhiteSpace(lines.Notes) ? "No adviser notes." : lines.Notes.Trim();
                    bool continued = false;
                    while (notes.Length>0)
                    {
                        y+=38;
                        if (y>1390) { finish(); begin(); }
                        int count, rows;
                        SizeF measured = g.MeasureString(notes,body,new SizeF(998,1540-y-95),format,out count,out rows);
                        if (count<1) throw new InvalidOperationException("Unable to fit adviser notes.");
                        int height = (int)Math.Ceiling(measured.Height)+96;
                        Box(g,Color.FromArgb(239,248,246),65,y,1060,height,14);
                        g.DrawString(continued?"Adviser notes (continued)":"Adviser notes",section,teal,94,y+17);
                        g.DrawString(notes.Substring(0,count),body,ink,new RectangleF(95,y+65,998,height-65),format);
                        notes=notes.Substring(count).TrimStart();
                        y+=height;
                        continued=true;
                    }
                }
                finish();
                }
            }
            // Write the catalog and page tree before indexing every object by its byte offset.
            offsets[1] = output.Position;
            emit("1 0 obj\n<< /Type /Catalog /Pages 2 0 R >>\nendobj\n");
            offsets[2] = output.Position;
            emit("2 0 obj\n<< /Type /Pages /Count "+page+" /Kids ["+kids+"] >>\nendobj\n");
            long start = output.Position;
            emit("xref\n0 "+offsets.Count+"\n0000000000 65535 f \n");
            for (int i=1; i<offsets.Count; i++) emit(offsets[i].ToString("D10")+" 00000 n \n");
            emit("trailer\n<< /Size "+offsets.Count+" /Root 1 0 R >>\nstartxref\n"+start+"\n%%EOF\n");
        }
    }
}
