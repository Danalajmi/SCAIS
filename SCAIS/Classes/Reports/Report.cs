using System;
using System.Data;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace SCAIS
{
    public abstract class Report
    {
        internal ReportSnapshot Snapshot { get; private set; }
        public int StudentId { get { return Snapshot.Student; } }
        public int? AdvisorId { get { return Snapshot.Adviser; } }
        public DateTime GeneratedDate { get; private set; }
        // History assigns the database ID when the report is saved.
        public int? ReportId { get; internal set; }

        protected Report(int studentId, string kind)
        {
            GeneratedDate = DateTime.Now;
            Snapshot = new ReportSnapshot(studentId, kind);
        }

        // Projection of a course for reporting, independent of the catalog entity.
        internal sealed class Course
        {
            internal readonly int Id, Credits;
            internal readonly string Code, Title;

            internal Course(DataRow row)
            {
                Id = Convert.ToInt32(row["CourseID"]);
                Code = row["CourseCode"].ToString();
                Title = row["Title"].ToString();
                Credits = row.IsNull("Credits") ? 0 : Convert.ToInt32(row["Credits"]);
            }
        }
    }
}
