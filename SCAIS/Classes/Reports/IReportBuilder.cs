using System;
using System.Data;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace SCAIS
{
    internal interface IReportBuilder
    {
        void BuildStudentInfo(int studentId);
        void BuildAcademicHistory(int studentId);
        void BuildContent(int studentId);
        void BuildSummary(int studentId);
        Report GetResult();
    }
}
