using System;
using System.Data;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace SCAIS
{
    internal sealed class ReportDirector
    {
        private IReportBuilder builder;

        public void SetBuilder(IReportBuilder builder)
        {
            if (builder == null) throw new ArgumentNullException("builder");
            this.builder = builder;
        }

        public Report ConstructReport(int studentId)
        {
            if (builder == null) throw new InvalidOperationException("Select a report builder first.");
            builder.BuildStudentInfo(studentId);
            builder.BuildAcademicHistory(studentId);
            builder.BuildContent(studentId);
            builder.BuildSummary(studentId);
            return builder.GetResult();
        }
    }
}
