using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SCAIS
{
    /// <summary>
    /// Where a student screen asks the navigator to go next.
    /// </summary>
    public enum StudentNavigationTarget
    {
        None,
        Dashboard,
        EligibleCourses,
        CourseSelection,
        MyCoursePlan,
        Progress,
        Reports,
        SignOut,
        Exit
    }

    /// <summary>
    /// Exposes the destination chosen before a student page closes.
    /// </summary>
    public interface IStudentPage
    {
        StudentNavigationTarget NavigationTarget { get; }
    }

    /// <summary>
    /// Everything the student screens share while one student is signed in:
    /// the profile, the planning semester and the Observer pair
    /// (CoursePlanService is the subject, StudentDashboard the observer).
    /// </summary>
    public class StudentSession : IDisposable
    {
        public int StudentId { get; private set; }
        public string FullName { get; private set; }
        public int SemesterId { get; private set; }
        public string SemesterLabel { get; private set; }
        public StudentProfile Profile { get; private set; }

        /// <summary>
        /// The stored plan the student chose to modify (0 = start a new
        /// plan). My course plan sets it; Course Selection reads it once.
        /// </summary>
        public int EditPlanId { get; set; }

        internal int SelectedPlanId { get; set; }

        /// <summary>Unsaved ticks survive page navigation only for this login.</summary>
        internal int[] PendingOfferings { get; set; }

        /// <summary>
        /// A stored plan whose courses should pre-fill a NEW plan
        /// (0 = none). The original plan is left untouched.
        /// </summary>
        public int CopyFromPlanId { get; set; }

        /// <summary>The Subject: saves, submits and loads course plans.</summary>
        public CoursePlanService Planner { get; private set; }

        /// <summary>The Observer: told whenever a plan changes status.</summary>
        public StudentDashboard Observer { get; private set; }

        /// <summary>
        /// Creates the shared state for one signed-in student: the services and the observer the pages use.
        /// </summary>
        public StudentSession(int studentId, string fullName, int semesterId)
        {
            AuthenticatedUserContext.RequireStudent(studentId);
            StudentId = studentId;
            SemesterId = semesterId;

            StudentRepository repository = new StudentRepository();
            Profile = repository.GetProfile(studentId);
            if (Profile == null)
            {
                throw new InvalidOperationException(
                    "No active student account was found for this sign-in.");
            }

            FullName = string.IsNullOrWhiteSpace(fullName)
                ? Profile.FullName
                : fullName;
            SemesterLabel = repository.GetSemesterLabel(semesterId);

            Student student = new Student();
            student.StudentId = studentId;
            student.SpecializationId = Profile.SpecializationId;

            Planner = new CoursePlanService();
            Observer = new StudentDashboard();
            Observer.m_Student = student;
            Observer.m_CoursePlanService = Planner;
            Observer.SemesterId = semesterId;
            Planner.Attach(Observer);
        }

        /// <summary>Detaches the session observer and releases its form callbacks.</summary>
        public void Dispose()
        {
            if (Planner != null && Observer != null)
            {
                Observer.StatusChanged = null;
                Observer.RefreshDashboardAction = null;
                Planner.Detach(Observer);
            }
        }
    }

    /// <summary>
    /// Runs one student page at a time with a shared session.
    /// </summary>
    public static class StudentNavigator
    {
        /// <summary>Disposes each page before following its requested destination.</summary>
        internal static async Task Run(ApplicationWindow window, int studentId, string fullName)
        {
            using (var session = new StudentSession(studentId, fullName, CoursePlanService.DevelopmentSemesterId))
            {
                var target = StudentNavigationTarget.Dashboard;
                while (target != StudentNavigationTarget.Exit && target != StudentNavigationTarget.SignOut)
                {
                    if (target == StudentNavigationTarget.Reports)
                    {
                        target = await ReportsForm.Run(window, session);
                        continue;
                    }
                    using (Form page = CreateForm(target, session))
                    {
                        await window.ShowPage(page);
                        target = ((IStudentPage)page).NavigationTarget;
                        var dashboard = page as StudentDashboardForm;
                        if (dashboard != null && target == StudentNavigationTarget.MyCoursePlan)
                            session.SelectedPlanId = dashboard.RequestedPlanId;
                        if (target == StudentNavigationTarget.None)
                            target = page is StudentDashboardForm
                                ? StudentNavigationTarget.Exit : StudentNavigationTarget.Dashboard;
                    }
                }
            }
        }

        /// <summary>Creates a fresh view so it reloads changes made on the previous page.</summary>
        private static Form CreateForm(StudentNavigationTarget target, StudentSession session)
        {
            switch (target)
            {
                case StudentNavigationTarget.Dashboard: return new StudentDashboardForm(session.StudentId, session.Observer);
                case StudentNavigationTarget.Progress: return new AcademicRecordForm(session);
                case StudentNavigationTarget.EligibleCourses: return new EligibleCoursesForm(session);
                case StudentNavigationTarget.CourseSelection: return new CourseSelectionForm(session);
                case StudentNavigationTarget.MyCoursePlan: return new MyCoursePlanForm(session);
                default: throw new ArgumentOutOfRangeException("target");
            }
        }
    }

    /// <summary>
    /// Small helpers shared by the student planning screens so that status
    /// wording and colours are identical everywhere.
    /// </summary>
    public static class StudentUi
    {
        /// <summary>
        /// Closing a planning page with the window's X button (rather than
        /// one of its own buttons) means the student wants to leave the
        /// application, so it is reported as Exit.
        /// </summary>
        public static StudentNavigationTarget TargetOnClose(
            StudentNavigationTarget chosen)
        {
            return chosen == StudentNavigationTarget.None
                ? StudentNavigationTarget.Exit
                : chosen;
        }

        /// <summary>
        /// Makes a planning screen usable on small or high-DPI displays. The
        /// window that hosts the page is shrunk to the screen's working area
        /// when it is taller or wider than the screen, and the content panel
        /// gets scroll bars so that everything below or beside the visible
        /// part can be reached. The scroll range is recalculated whenever the
        /// page is shown or resized, so the bars appear without having to
        /// minimise and restore the window.
        /// </summary>
        /// <param name="form">The planning screen.</param>
        /// <param name="content">The panel that holds the page's controls.</param>
        public static void EnableScrolling(Form form, Panel content)
        {
            content.AutoScroll = true;

            // Scroll only as far as the lowest and right-most control.
            Action updateRange = delegate
            {
                int right = 0;
                int bottom = 0;
                foreach (Control c in content.Controls)
                {
                    if (!c.Visible) continue;
                    right = Math.Max(right, c.Right);
                    bottom = Math.Max(bottom, c.Bottom);
                }
                Size range = new Size(right + 30, bottom + 20);
                if (content.AutoScrollMinSize != range)
                    content.AutoScrollMinSize = range;
            };

            form.Load += delegate
            {
                // The page is hosted inside the application window, so it is
                // the host window that has to fit on the screen.
                Form host = form.TopLevelControl as Form ?? form;
                if (host.WindowState == FormWindowState.Normal)
                {
                    Rectangle area = Screen.FromControl(host).WorkingArea;
                    int width = Math.Min(host.Width, area.Width);
                    int height = Math.Min(host.Height, area.Height);
                    if (width != host.Width || height != host.Height)
                    {
                        host.Size = new Size(width, height);
                        host.Location = new Point(
                            area.Left + (area.Width - width) / 2,
                            area.Top + (area.Height - height) / 2);
                    }
                }
                updateRange();
            };
            form.Shown += delegate { updateRange(); };
            content.SizeChanged += delegate { updateRange(); };
            content.Layout += delegate { updateRange(); };

            // The arrow, Page Up/Down, Home and End keys scroll the page.
            ScrollKeyFilter filter = new ScrollKeyFilter(form, content);
            form.Load += delegate { Application.AddMessageFilter(filter); };
            form.FormClosed += delegate { Application.RemoveMessageFilter(filter); };
        }

        /// <summary>
        /// Scrolls a page with the keyboard while its window is active. The
        /// keys are left alone when a table, text box or drop-down has the
        /// focus, because those need the arrow keys for themselves.
        /// </summary>
        private sealed class ScrollKeyFilter : IMessageFilter
        {
            private const int WM_KEYDOWN = 0x0100;
            private readonly Form form;
            private readonly Panel content;

            public ScrollKeyFilter(Form form, Panel content)
            {
                this.form = form;
                this.content = content;
            }

            public bool PreFilterMessage(ref Message m)
            {
                if (m.Msg != WM_KEYDOWN || Form.ActiveForm != form)
                    return false;

                Control focused = form.ActiveControl;
                if (focused is DataGridView || focused is TextBoxBase ||
                    focused is ComboBox || focused is ListControl)
                    return false;

                int step;
                switch ((Keys)(int)m.WParam)
                {
                    case Keys.Down: step = 40; break;
                    case Keys.Up: step = -40; break;
                    case Keys.PageDown: step = content.ClientSize.Height - 40; break;
                    case Keys.PageUp: step = -(content.ClientSize.Height - 40); break;
                    case Keys.End: step = int.MaxValue / 2; break;
                    case Keys.Home: step = int.MinValue / 2; break;
                    default: return false;
                }

                int current = -content.AutoScrollPosition.Y;
                content.AutoScrollPosition = new Point(
                    -content.AutoScrollPosition.X,
                    Math.Max(0, current + step));
                return true;
            }
        }

        /// <summary>
        /// Logs the technical error to a file and returns a message that is safe to show the user.
        /// </summary>
        public static string ReportError(Exception ex, string whatFailed)
        {
            try
            {
                Trace.TraceError(ex.ToString());
                string folder = Path.Combine(
                    Environment.GetFolderPath(
                        Environment.SpecialFolder.LocalApplicationData),
                    "SCAIS");
                Directory.CreateDirectory(folder);
                File.AppendAllText(
                    Path.Combine(folder, "errors.log"),
                    DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "  " +
                        whatFailed + Environment.NewLine + ex +
                        Environment.NewLine + Environment.NewLine);
            }
            catch
            {
                // Logging must never cause a second failure.
            }

            return whatFailed + " Please try again. If the problem " +
                "continues, contact your administrator.";
        }

        /// <summary>Readable text for a stored plan status.</summary>
        public static string StatusText(string status)
        {
            switch (status)
            {
                case "Rejected": return "Rejected";
                case "NeedsRevision":
                    return "Needs revision";
                case "Submitted":
                    return "Awaiting review";
                case "Approved":
                    return "Approved";
                default:
                    return "Draft";
            }
        }

        /// <summary>Colour used for a plan status label.</summary>
        public static Color StatusColor(string status)
        {
            switch (status)
            {
                case "Approved":
                    return Color.FromArgb(7, 103, 94);
                case "Submitted":
                    return Color.FromArgb(36, 77, 129);
                case "Rejected": return Color.FromArgb(172, 53, 45);
                case "NeedsRevision":
                    return Color.FromArgb(154, 90, 0);
                default:
                    return Color.FromArgb(80, 99, 121);
            }
        }

        /// <summary>True when the student may still change the plan.</summary>
        public static bool IsEditable(string status)
        {
            return status == "Draft" || status == "NeedsRevision";
        }

        /// <summary>
        /// Escapes text for use inside a DataView RowFilter LIKE pattern.
        /// </summary>
        public static string EscapeLike(string text)
        {
            return (text ?? string.Empty)
                .Replace("'", "''")
                .Replace("[", "[[]")
                .Replace("%", "[%]")
                .Replace("*", "[*]");
        }
    }
}
