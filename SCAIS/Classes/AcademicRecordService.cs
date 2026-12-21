using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

// Reads the academic record of one student: every course enrollment,
// newest semester first.
// Same pass rule as the Student Dashboard:
//   Completed and FinalMark >= 60 -> Passed
//   Completed and FinalMark <  60 -> Failed
//   InProgress                    -> In progress
public class AcademicRecordService
{
    private const decimal PassMark = 60m;

    public List<AcademicRecordRow> Load(int studentId)
    {
        const string query = @"
			SELECT
				c.CourseCode,
				c.Title,
				c.CreditHours,
				s.Name AS SemesterName,
				s.AcademicYear,
				e.Status,
				e.FinalMark
			FROM Enrollment e
			INNER JOIN CourseOffering co ON co.CourseOfferingID = e.CourseOfferingID
			INNER JOIN Course c ON c.CourseID = co.CourseID
			INNER JOIN Semester s ON s.SemesterID = co.SemesterID
			WHERE e.StudentID = @StudentID
			ORDER BY s.StartDate DESC, c.CourseCode";

        List<AcademicRecordRow> rows = new List<AcademicRecordRow>();

        using (SqlConnection connection = new SqlConnection(
            SCAIS.Properties.Settings.Default.SCAISConnectionString))
        using (SqlCommand command = new SqlCommand(query, connection))
        {
            command.Parameters.Add("@StudentID", SqlDbType.Int).Value = studentId;
            connection.Open();

            using (SqlDataReader reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    string status = Convert.ToString(reader["Status"]);
                    decimal? finalMark = reader["FinalMark"] == DBNull.Value
                        ? (decimal?)null
                        : Convert.ToDecimal(reader["FinalMark"]);

                    rows.Add(new AcademicRecordRow
                    {
                        CourseCode = Convert.ToString(reader["CourseCode"]),
                        Title = reader["Title"] == DBNull.Value
                            ? string.Empty : Convert.ToString(reader["Title"]),
                        Credits = reader["CreditHours"] == DBNull.Value
                            ? 0 : Convert.ToInt32(reader["CreditHours"]),
                        Term = Convert.ToString(reader["SemesterName"])
                            + " \u00B7 " + Convert.ToString(reader["AcademicYear"]),
                        Status = status,
                        FinalMark = finalMark,
                        Result = GetResult(status, finalMark)
                    });
                }
            }
        }

        return rows;
    }

    // Credits of the courses the student passed.
    public int CountEarnedCredits(List<AcademicRecordRow> rows)
    {
        int total = 0;
        foreach (AcademicRecordRow row in rows)
        {
            if (row.Result == "Passed")
            {
                total += row.Credits;
            }
        }
        return total;
    }

    public static string GetResult(string status, decimal? finalMark)
    {
        if (status == "Completed")
        {
            return finalMark.HasValue && finalMark.Value >= PassMark
                ? "Passed" : "Failed";
        }
        if (status == "InProgress")
        {
            return "In progress";
        }
        return "Not started";
    }
}
