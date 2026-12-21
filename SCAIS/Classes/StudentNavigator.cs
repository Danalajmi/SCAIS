///////////////////////////////////////////////////////////
//  StudentNavigator.cs
//  Routing between the student planning screens
//  (Eligible Courses, Course Selection, My Course Plan) and the
//  per-login session they share.
///////////////////////////////////////////////////////////

using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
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
        SignOut,
        Exit
    }

    /// <summary>
    /// Implemented by every student planning screen so the navigator can
    /// read where the student wants to go after the screen closes.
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
    /// Opens the student planning screens one after another. Each screen is
    /// shown modally and reports where the student wants to go next, so the
    /// forms never need to know about each other.
    /// </summary>
    public static class StudentNavigator
    {
        /// <summary>
        /// Runs the planning screens starting at <paramref name="start"/>.
        /// </summary>
        /// <param name="owner">The window to show the screens over.</param>
        /// <param name="studentId">The signed-in student.</param>
        /// <param name="fullName">The student's display name.</param>
        /// <param name="semesterId">The planning semester.</param>
        /// <param name="start">The first screen to show.</param>
        /// <returns>
        /// Dashboard when the student goes back to the dashboard, or SignOut
        /// when they chose to sign out.
        /// </returns>
        public static StudentNavigationTarget Run(
            IWin32Window owner,
            int studentId,
            string fullName,
            int semesterId,
            StudentNavigationTarget start)
        {
            StudentSession session;
            try
            {
                session = new StudentSession(studentId, fullName, semesterId);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex is InvalidOperationException
                        ? ex.Message
                        : StudentUi.ReportError(
                            ex,
                            "Course planning could not be opened."),
                    "Course planning",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return StudentNavigationTarget.Dashboard;
            }

            using (session)
            {
                return Run(owner, session, start);
            }
        }

        /// <summary>
        /// Runs the student screens using a session owned by the dashboard.
        /// </summary>
        public static StudentNavigationTarget Run(
            IWin32Window owner,
            StudentSession session,
            StudentNavigationTarget start)
        {
            if (session == null)
            {
                throw new ArgumentNullException("session");
            }

            StudentNavigationTarget target = start;
            while (target == StudentNavigationTarget.EligibleCourses ||
                   target == StudentNavigationTarget.CourseSelection ||
                   target == StudentNavigationTarget.MyCoursePlan)
            {
                using (Form form = CreateForm(target, session))
                {
                    form.ShowDialog(owner);
                    target = ((IStudentPage)form).NavigationTarget;
                }
            }

            return target == StudentNavigationTarget.SignOut ||
                target == StudentNavigationTarget.Exit
                ? target
                : StudentNavigationTarget.Dashboard;
        }

        /// <summary>
        /// Creates the page form for a navigation target.
        /// </summary>
        private static Form CreateForm(
            StudentNavigationTarget target,
            StudentSession session)
        {
            switch (target)
            {
                case StudentNavigationTarget.CourseSelection:
                    return new CourseSelectionForm(session);
                case StudentNavigationTarget.MyCoursePlan:
                    return new MyCoursePlanForm(session);
                default:
                    return new EligibleCoursesForm(session);
            }
        }
    }

    /// <summary>
    /// Small helpers shared by the student planning screens so that status
    /// wording and colours are identical everywhere.
    /// </summary>
    public static class StudentUi
    {
        internal static StudentNavigationTarget OpenProgress(
            Form owner, StudentSession session)
        {
            using (var progress = new AcademicRecordForm(session))
            {
                switch (progress.ShowDialog(owner))
                {
                    case DialogResult.Abort: return StudentNavigationTarget.SignOut;
                    case DialogResult.OK: return StudentNavigationTarget.Dashboard;
                    case DialogResult.Retry: return StudentNavigationTarget.MyCoursePlan;
                    default: return StudentNavigationTarget.None;
                }
            }
        }

        internal static StudentNavigationTarget OpenReports(
            Form owner, StudentSession session)
        {
            if (session == null)
            {
                MessageBox.Show(
                    owner,
                    "No authenticated student context is available.",
                    "Reports",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return StudentNavigationTarget.None;
            }

            using (ReportsForm reports = new ReportsForm(session.StudentId))
            {
                if (reports.ShowDialog(owner) == DialogResult.Abort)
                {
                    return StudentNavigationTarget.SignOut;
                }

                if (reports.Destination == "Dashboard")
                {
                    return StudentNavigationTarget.Dashboard;
                }

                if (reports.Destination == "Progress")
                {
                    return OpenProgress(owner, session);
                }

                if (reports.Destination == "Plan")
                {
                    return StudentNavigationTarget.MyCoursePlan;
                }

                return StudentNavigationTarget.None;
            }
        }

        /// <summary>
        /// Handles an unexpected failure (database, connection, code error).
        /// The technical detail goes to a log file for support, never to the
        /// student; the student gets a plain sentence and what to do next.
        /// </summary>
        /// <param name="ex">What went wrong.</param>
        /// <param name="whatFailed">
        /// What the student was doing, for example
        /// "Your draft could not be saved."
        /// </param>
        /// <returns>The message that is safe to show the student.</returns>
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
