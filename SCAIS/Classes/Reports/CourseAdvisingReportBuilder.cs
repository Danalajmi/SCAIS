using System;
using System.Data;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace SCAIS
{
    public class CourseAdvisingReportBuilder : IReportBuilder
    {
        private CourseAdvisingReport report;
        private int stage;

        private void Require(int studentId, int expected)
        {
            if (stage != expected || report == null || report.StudentId != studentId)
                throw new InvalidOperationException("Report steps must run in order for the same student.");
        }

        public Report GetResult()
        {
            if (stage != 4) throw new InvalidOperationException("Report is incomplete.");
            return report;
        }

        private readonly int? semesterId;
        private readonly int? adviserId;
        private Snapshot data;
        private readonly Dictionary<int,DataRow> pending = new Dictionary<int,DataRow>();
        private int gradedCredits, earned, total;
        private decimal weightedPoints;

        public CourseAdvisingReportBuilder(int? semesterId = null)
            : this(semesterId, null)
        {
        }

        public CourseAdvisingReportBuilder(
            int? semesterId,
            int? adviserId)
        {
            if (semesterId.HasValue && semesterId.Value <= 0)
            {
                throw new ArgumentOutOfRangeException("semesterId");
            }
            if (adviserId.HasValue && adviserId.Value <= 0)
            {
                throw new ArgumentOutOfRangeException("adviserId");
            }

            this.semesterId = semesterId;
            this.adviserId = adviserId;
        }

        private sealed class Snapshot
        {
            public DataSet Tables = new DataSet();
            public Dictionary<int,string> Checks = new Dictionary<int,string>();
            public DataTable Candidates = new DataTable();
        }

        private Snapshot Read(int student, int? semester)
        {
            const string sql = @"
IF @adviser IS NOT NULL AND NOT EXISTS
    (SELECT 1 FROM dbo.Student WHERE StudentID=@student AND AdviserID=@adviser)
    THROW 50001, 'Student is not assigned to this adviser.', 1;

DECLARE @plan int;
SELECT TOP (1) @plan = cp.CoursePlanID
FROM dbo.CoursePlan cp JOIN dbo.Semester s ON s.SemesterID=cp.SemesterID
WHERE cp.StudentID=@student
  AND (@semester IS NULL OR cp.SemesterID=@semester)
  AND (@adviser IS NULL OR cp.AdviserID=@adviser)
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
WHERE st.StudentID=@student
  AND (@adviser IS NULL OR st.AdviserID=@adviser);

SELECT DISTINCT CourseID, CourseCode, Title, Credits, Status, FinalMark
FROM dbo.vw_StudentCurriculumProgress WHERE StudentID=@student ORDER BY CourseCode;

SELECT co.CourseOfferingID, c.CourseID, c.CourseCode, c.Title, c.CreditHours AS Credits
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
                command.Parameters.Add("@adviser", SqlDbType.Int).Value = (object)adviserId ?? DBNull.Value;
                adapter.Fill(data.Tables);
            }
            if (data.Tables.Tables[0].Rows.Count == 0)
                throw new InvalidOperationException("Student not found.");
            object plan = data.Tables.Tables[0].Rows[0]["CoursePlanID"];
            if (plan != DBNull.Value)
            {
                var service = new EligibilityService();
                if (adviserId.HasValue && semesterId.HasValue)
                {
                    data.Checks = service.GetPlanValidationResults(
                        (int)plan,
                        adviserId.Value,
                        semesterId.Value);
                    data.Candidates = service.GetRecommendationResults(
                        (int)plan,
                        new List<int>(),
                        adviserId.Value,
                        semesterId.Value);
                }
                else
                {
                    data.Checks = service.GetPlanValidationResults((int)plan);
                    data.Candidates = service.GetRecommendationResults((int)plan);
                }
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

        public void BuildStudentInfo(int studentId)
        {
            stage = 0;
            data = Read(studentId, semesterId);
            report = new CourseAdvisingReport(studentId);
            var info = data.Tables.Tables[0].Rows[0];
            report.Snapshot.Adviser = info.IsNull("ReportAdviserID") ? (int?)null : (int)info["ReportAdviserID"];
            report.Snapshot.Notes = info.IsNull("StudentNotes") ? null : info["StudentNotes"].ToString();
            string term = (info["Term"] + " · " + info["AcademicYear"]).Trim(' ', '·');
            report.Snapshot.Set("Semester", term == "" ? "No plan" : term);
            report.Snapshot.Set("Term", "ACADEMIC ADVISING  /  " + report.Snapshot.Get("Semester").ToUpperInvariant());
            report.Snapshot.Set("Subtitle", info["FullName"] + " · Student " + info["StudentID"] + " · " + info["Major"]);
            report.Snapshot.Set("Prepared", "Prepared for " + info["FullName"] + " · " + info["Major"] +
                " · Adviser: " + (info.IsNull("Adviser") ? "Unassigned" : info["Adviser"].ToString()));
            report.Snapshot.Set("Advice", string.IsNullOrWhiteSpace(info["StudentNotes"].ToString())
                ? "No student-facing notes available." : info["StudentNotes"].ToString());
            stage = 1;
        }

        public void BuildAcademicHistory(int studentId)
        {
            Require(studentId, 1);
            stage = 0;
            pending.Clear();
            gradedCredits = earned = total = 0;
            weightedPoints = 0m;

            foreach (DataRow r in data.Tables.Tables[1].Rows)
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
            stage = 2;
        }

        public void BuildContent(int studentId)
        {
            GetCoursePlan(studentId);
            BuildRecommendation();
            stage = 3;
        }

        private void GetCoursePlan(int studentId)
        {
            Require(studentId, 2);
            stage = 0;
            foreach (DataRow r in data.Tables.Tables[2].Rows)
            {
                string check;
                if (!data.Checks.TryGetValue((int)r["CourseOfferingID"], out check)) check = "Not validated";
                if (check == "Passed") report.EligibleCourses.Add(new Report.Course(r));
                else report.IneligibleCourses.Add(new Report.Course(r));
                AddLine(r, check == "Passed" ? "Planned" : "Planned · " + check);
                pending.Remove((int)r["CourseID"]);
            }
        }

        private void BuildRecommendation()
        {
            bool hasPlan = !data.Tables.Tables[0].Rows[0].IsNull("CoursePlanID");
            foreach (DataRow r in data.Candidates.Rows)
            {
                DataRow course;
                int id = (int)r["CourseID"];
                if (!pending.TryGetValue(id, out course)) continue;
                if (r["Validation"].ToString() != "Passed") continue;
                var item = new Report.Course(course);
                report.EligibleCourses.Add(item);
                report.RecommendedCourses.Add(item);
                AddLine(course, "Eligible");
                pending.Remove(id);
            }
            foreach (var course in pending.Values)
                report.IneligibleCourses.Add(new Report.Course(course));
            if (!report.Snapshot.HasRows)
                AddLine(null, hasPlan ? "No planned or eligible courses for this term." :
                    "No course plan found. Create a plan to check eligibility.");
        }

        private void AddLine(DataRow course, string status)
        {
            string code = course == null ? "" : course["CourseCode"].ToString();
            string title = course == null ? "" : course["Title"].ToString();
            report.Snapshot.Add(course == null ? "" : course["CourseID"].ToString(),code, title, status, "", "");
        }

        private int CalculateCreditHours()
        {
            int hours = 0;
            foreach (var course in report.RecommendedCourses) hours += course.Credits;
            return hours;
        }

        public void BuildSummary(int studentId)
        {
            Require(studentId, 3);
            report.RecommendedCreditHours = CalculateCreditHours();
            report.Snapshot.Set("RecommendedCreditHours", report.RecommendedCreditHours.ToString());
            report.Snapshot.Set("Gpa", gradedCredits == 0 ? "—" :
                Math.Round(weightedPoints / gradedCredits, 2, MidpointRounding.AwayFromZero).ToString("0.00"));
            report.Snapshot.Set("Credits", earned + " / " + total);
            report.Snapshot.Set("Completion", total == 0 ? "—" : Math.Round(100m * earned / total) + "%");
            stage = 4;
        }
    }
}
