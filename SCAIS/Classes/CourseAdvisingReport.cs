using System;
using System.Data;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace SCAIS
{
    public sealed class CourseAdvisingReport : Report
    {
        internal readonly List<Course> EligibleCourses = new List<Course>();
        internal readonly List<Course> IneligibleCourses = new List<Course>();
        internal readonly List<Course> RecommendedCourses = new List<Course>();
        public string AdvisingNotes { get { return Snapshot.Notes; } }
        public int RecommendedCreditHours { get; internal set; }

        internal CourseAdvisingReport(int studentId) : base(studentId, "Advising") { }
    }
}
