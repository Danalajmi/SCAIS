using System;
using System.Data;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace SCAIS
{
    /// <summary>Builds a progress report from an authorized profile snapshot or a fresh query.</summary>
    internal sealed class ProgressReportBuilder : IReportBuilder
    {
        private ProgressReport report;
        private int stage;
        private readonly int? adviserId;

        private readonly DataTable curriculum;
        private readonly string studentName;
        private DataTable academicHistory;

        public ProgressReportBuilder(int? adviserId = null, DataTable curriculum = null, string studentName = null)
        {
            if (adviserId.HasValue && adviserId.Value <= 0)
            {
                throw new ArgumentOutOfRangeException("adviserId");
            }

            this.adviserId = adviserId;
            this.curriculum = curriculum;
            this.studentName = studentName;
        }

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

        public void BuildStudentInfo(int studentId)
        {
            ClearAcademicHistory();
            stage = 0;
            report = new ProgressReport(studentId);
            report.Snapshot.Set("Subtitle", studentName == null ? "Student " + studentId : studentName + " · BIT-" + studentId);
            report.Snapshot.Adviser = adviserId;
            stage = 1;
        }

        public void BuildAcademicHistory(int studentId)
        {
            Require(studentId, 1);
            stage = 0;
            // The profile already read the assigned student's rows in its transaction.
            if (curriculum == null)
            {
                academicHistory = new DataTable();
                bool loaded = false;
                try
                {
                    using (var connection = new System.Data.SqlClient.SqlConnection(Properties.Settings.Default.SCAISConnectionString))
                    using (var command = connection.CreateCommand())
                    using (var adapter = new System.Data.SqlClient.SqlDataAdapter(command))
                    {
                        command.CommandText = @"IF @adviser IS NOT NULL AND NOT EXISTS
                      (SELECT 1 FROM dbo.Student WHERE StudentID=@student AND AdviserID=@adviser)
                        THROW 50001, 'Student is not assigned to this adviser.', 1;
                      SELECT CourseID, CourseCode, Title, Term, Status, Credits, FinalMark
                      FROM dbo.vw_StudentCurriculumProgress WHERE StudentID=@student
                      ORDER BY CASE WHEN SemesterStartDate IS NULL THEN 1 ELSE 0 END, SemesterStartDate, CourseCode";
                        command.Parameters.Add("@student",SqlDbType.Int).Value = studentId;
                        command.Parameters.Add("@adviser",SqlDbType.Int).Value =
                            (object)adviserId ?? DBNull.Value;
                        adapter.Fill(academicHistory);
                    }
                    loaded = true;
                }
                finally
                {
                    if (!loaded) ClearAcademicHistory();
                }
            }
            else
                academicHistory = curriculum;
            stage = 2;
        }

        public void BuildContent(int studentId)
        {
            Require(studentId, 2);
            stage = 0;
            try
            {
                AddCourses(academicHistory);
            }
            finally
            {
                ClearAcademicHistory();
            }
            stage = 3;
        }

        private void ClearAcademicHistory()
        {
            if (curriculum == null && academicHistory != null)
                academicHistory.Dispose();
            academicHistory = null;
        }

        private void AddCourses(DataTable courses)
        {
            foreach (DataRow r in courses.Rows)
            {
                var course = new Report.Course(r);
                string status = r["Status"].ToString().Trim().ToLowerInvariant();
                if (status == "completed" && !r.IsNull("FinalMark") && Convert.ToDecimal(r["FinalMark"]) >= 60)
                    report.CompletedCourses.Add(course);
                else if (status == "in progress" || status == "inprogress" || status == "enrolled")
                    report.InProgressCourses.Add(course);
                else
                    report.PendingCourses.Add(course);

                report.Snapshot.Add(course.Id.ToString(), course.Code, course.Title,
                    r["Status"].ToString(), r["Term"].ToString(), r["Credits"].ToString());
            }
        }

        private int CalculateProgress()
        {
            int earned = 0;
            foreach (var c in report.CompletedCourses) earned += c.Credits;
            int total = earned;
            foreach (var c in report.InProgressCourses) total += c.Credits;
            foreach (var c in report.PendingCourses) total += c.Credits;
            return total == 0 ? 0 : (int)Math.Round(100m * earned / total);
        }

        public void BuildSummary(int studentId)
        {
            Require(studentId, 3);
            report.Snapshot.Percent = CalculateProgress();
            stage = 4;
        }
    }
}
