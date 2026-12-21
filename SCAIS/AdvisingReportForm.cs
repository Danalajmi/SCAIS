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
            AuthenticatedUserContext.RequireReportRole();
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
                    var director = new ReportDirector();
                    director.SetBuilder(new CourseAdvisingReportBuilder(semesterID));
                    var saved = await Task.Run(() => director.ConstructReport(studentID).Snapshot);
                    if (!IsDisposed && Visible)
                    {
                        Display(saved);
                        if (Generated != null) Generated(saved);
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Trace.TraceError(ex.ToString());
                    if (!IsDisposed && Visible) lblSubtitle.Text = "Report unavailable. Check the student ID and database connection.";
                }
            };
        }

        internal event Action<ReportSnapshot> Generated;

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
            Display(saved);
        }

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
            btnDownload.Enabled = btnPrint.Enabled = true;
        }

        private void AddLine(DataRow course, string status, bool eligible)
        {
            string code = course == null ? "" : course["CourseCode"].ToString();
            string title = course == null ? "" : course["Title"].ToString();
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

        public AdviserNavigationTarget NavigationTarget { get; private set; }
        private int adviserContext;

        internal void SetAdviser(int studentId, int adviserId)
        {
            AuthenticatedUserContext.RequireAdviser(adviserId);
            ReportsForm.VerifyAssignment(studentId, adviserId);
            adviserContext = adviserId;
            btnNavPlan.Text = "Advisee review";
            lblRole.Text = "ADVISER";
            lblBreadcrumb.Text = "Academic Advising  /  Course Advising Report";
        }

        private void btnSignOut_Click(object sender, EventArgs e)
        {
            NavigationTarget = AdviserNavigationTarget.SignOut;
            Destination = "SignOut";
            if (adviserContext == 0) AdviserDashboardForm.ReturnToLogin(Owner);
            DialogResult = DialogResult.Abort;
            Close();
        }

        private void btnNavDashboard_Click(object sender, EventArgs e)
        {
            Destination = "Dashboard";
            NavigationTarget = AdviserNavigationTarget.Dashboard;
            Close();
        }

        private void btnNavPlan_Click(object sender, EventArgs e)
        {
            if (adviserContext > 0) NavigationTarget = AdviserNavigationTarget.AssignedAdvisees;
            else Destination = "Plan";
            Close();
        }

        public string Destination { get; private set; }

        public AdvisingReportForm(int studentId, int adviserId, int semesterId) : this(studentId, (int?)semesterId)
        {
            SetAdviser(studentId, adviserId);
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            PrintReport(false);
        }

        private void btnDownload_Click(object sender, EventArgs e)
        {
            PrintReport(true);
        }

        private void btnNavReport_Click(object sender, EventArgs e)
        {
            Close();
        }

    }
}
