using System;
using System.Data;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace SCAIS
{
    public sealed class ProgressReport : Report
    {
        internal readonly List<Course> CompletedCourses = new List<Course>();
        internal readonly List<Course> InProgressCourses = new List<Course>();
        internal readonly List<Course> PendingCourses = new List<Course>();
        public int ProgressSummary { get { return Snapshot.Percent ?? 0; } }

        internal ProgressReport(int studentId) : base(studentId, "Progress") { }
    }
}
