using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

// Reads the "My progress" data of one student. The list has three parts,
// oldest first:
//   1. enrollments    -> Completed (mark >= 60), Failed (mark < 60), In progress
//   2. courses of the student's latest course plan -> "Pending - <plan state>"
//   3. the rest of the curriculum                  -> Pending, "Future semester"
// The pass rule is the same as on the Student Dashboard.
public class AcademicRecordService
{
    private const string FutureTerm = "Future semester";

    public AcademicRecordData Load(int studentId, bool preferSubmitted = false)
    {
        AcademicRecordData data = new AcademicRecordData();

        // Courses the student passed or is taking now: they never come back as pending.
        HashSet<string> settled = new HashSet<string>();
        // Courses already shown from the plan: not repeated as "Future semester".
        HashSet<string> planned = new HashSet<string>();

        using (SqlConnection connection = new SqlConnection(
            SCAIS.Properties.Settings.Default.SCAISConnectionString))
        {
            connection.Open();

            LoadEnrollments(connection, studentId, data, settled);

            int planId = LoadLatestPlan(connection, studentId, data, preferSubmitted);
            if (planId > 0)
            {
                LoadPlanCourses(connection, planId, data, settled, planned);
            }

            LoadFutureCourses(connection, studentId, data, settled, planned);
        }

        return data;
    }

    private static void LoadEnrollments(
        SqlConnection connection,
        int studentId,
        AcademicRecordData data,
        HashSet<string> settled)
    {
        const string query = @"
			SELECT
				e.EnrollmentID, co.CourseOfferingID, co.CourseID, co.SemesterID,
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
			ORDER BY s.StartDate, c.CourseCode";

        using (SqlCommand command = new SqlCommand(query, connection))
        {
            command.Parameters.Add("@StudentID", SqlDbType.Int).Value = studentId;

            using (SqlDataReader reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    string code = Convert.ToString(reader["CourseCode"]);
                    string enrollmentStatus = Convert.ToString(reader["Status"]);
                    decimal? finalMark = reader["FinalMark"] == DBNull.Value
                        ? (decimal?)null
                        : Convert.ToDecimal(reader["FinalMark"]);

                    var attempt = new Enrollment {
                        EnrollmentId = ReadInt(reader, "EnrollmentID"), StudentId = studentId,
                        Offering = new CourseOffering { OfferingId = ReadInt(reader, "CourseOfferingID"),
                            CourseId = ReadInt(reader, "CourseID"), SemesterId = ReadInt(reader, "SemesterID") },
                        Status = enrollmentStatus == "Completed" ? EnrollmentStatus.Completed :
                            enrollmentStatus == "InProgress" || enrollmentStatus == "Enrolled" ?
                            EnrollmentStatus.InProgress : EnrollmentStatus.Pending,
                        FinalMark = finalMark
                    };
                    data.Enrollments.Add(attempt);

                    string status;
                    if (enrollmentStatus == "Completed")
                    {
                        if (attempt.Passed)
                        {
                            status = AcademicRecordRow.Completed;
                            settled.Add(code);
                        }
                        else
                        {
                            status = AcademicRecordRow.Failed;
                        }
                    }
                    else if (attempt.Status == EnrollmentStatus.InProgress)
                    {
                        status = AcademicRecordRow.InProgress;
                        settled.Add(code);
                    }
                    else
                    {
                        status = AcademicRecordRow.Pending;
                    }

                    data.Rows.Add(new AcademicRecordRow
                    {
                        CourseCode = code,
                        Title = ReadText(reader, "Title"),
                        Credits = ReadInt(reader, "CreditHours"),
                        Term = ReadText(reader, "SemesterName")
                            + " \u00B7 " + ReadText(reader, "AcademicYear"),
                        Status = status,
                        FinalMark = finalMark
                    });
                }
            }
        }
    }

    // Fills the plan state in "data" and returns the plan id (0 = no plan).
    private static int LoadLatestPlan(
        SqlConnection connection,
        int studentId,
        AcademicRecordData data,
        bool preferSubmitted)
    {
        const string query = @"
			SELECT TOP 1
				cp.CoursePlanID,
				cp.Status,
				cp.AdviserRemarks,
				u.FullName AS AdviserName
			FROM CoursePlan cp
			LEFT JOIN [User] u ON u.UserID = cp.AdviserID
			INNER JOIN Semester s ON s.SemesterID = cp.SemesterID
			WHERE cp.StudentID = @StudentID
			ORDER BY
                CASE WHEN @PreferSubmitted = 1 AND cp.Status IN
                    ('Submitted', 'Approved', 'NeedsRevision', 'Rejected') THEN 0
                     WHEN @PreferSubmitted = 1 THEN 1 ELSE 0 END,
                CASE WHEN @PreferSubmitted = 1 AND cp.Status IN
                    ('Submitted', 'Approved', 'NeedsRevision', 'Rejected') THEN
                    COALESCE(cp.ReviewedDate, cp.SubmittedDate, s.StartDate)
                    END DESC,
                CASE WHEN @PreferSubmitted = 0 THEN cp.SemesterID END DESC,
                cp.CoursePlanID DESC";

        using (SqlCommand command = new SqlCommand(query, connection))
        {
            command.Parameters.Add("@StudentID", SqlDbType.Int).Value = studentId;
            command.Parameters.Add("@PreferSubmitted", SqlDbType.Bit).Value = preferSubmitted;

            using (SqlDataReader reader = command.ExecuteReader())
            {
                if (!reader.Read())
                {
                    return 0;
                }

                PlanStatus planStatus;
                if (!Enum.TryParse(
                    Convert.ToString(reader["Status"]), true, out planStatus))
                {
                    return 0;
                }

                data.HasPlan = true;
                data.PlanStatus = planStatus;
                data.AdviserName = reader["AdviserName"] == DBNull.Value
                    ? null : Convert.ToString(reader["AdviserName"]);
                data.AdviserRemarks = reader["AdviserRemarks"] == DBNull.Value
                    ? null : Convert.ToString(reader["AdviserRemarks"]);

                return Convert.ToInt32(reader["CoursePlanID"]);
            }
        }
    }

    private static void LoadPlanCourses(
        SqlConnection connection,
        int planId,
        AcademicRecordData data,
        HashSet<string> settled,
        HashSet<string> planned)
    {
        const string query = @"
			SELECT DISTINCT
				c.CourseCode,
				c.Title,
				c.CreditHours,
				s.Name AS SemesterName,
				s.AcademicYear,
				s.StartDate
			FROM CoursePlanCourseOffering l
			INNER JOIN CourseOffering co ON co.CourseOfferingID = l.CourseOfferingID
			INNER JOIN Course c ON c.CourseID = co.CourseID
			INNER JOIN Semester s ON s.SemesterID = co.SemesterID
			WHERE l.CoursePlanID = @PlanID
			ORDER BY s.StartDate, c.CourseCode";

        string status = AcademicRecordRow.Pending + " \u00B7 "
            + PlanStateText(data.PlanStatus);

        using (SqlCommand command = new SqlCommand(query, connection))
        {
            command.Parameters.Add("@PlanID", SqlDbType.Int).Value = planId;

            using (SqlDataReader reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    string code = Convert.ToString(reader["CourseCode"]);
                    if (settled.Contains(code) || !planned.Add(code))
                    {
                        continue;
                    }

                    data.Rows.Add(new AcademicRecordRow
                    {
                        CourseCode = code,
                        Title = ReadText(reader, "Title"),
                        Credits = ReadInt(reader, "CreditHours"),
                        Term = ReadText(reader, "SemesterName")
                            + " \u00B7 " + ReadText(reader, "AcademicYear"),
                        Status = status
                    });
                }
            }
        }
    }

    private static void LoadFutureCourses(
        SqlConnection connection,
        int studentId,
        AcademicRecordData data,
        HashSet<string> settled,
        HashSet<string> planned)
    {
        const string query = @"
			SELECT DISTINCT c.CourseCode, c.Title, c.CreditHours
			FROM Student st
			INNER JOIN Curriculum cu ON cu.SpecializationID = st.SpecializationID
			INNER JOIN CurriculumCourse cc ON cc.CurriculumID = cu.CurriculumID
			INNER JOIN Course c ON c.CourseID = cc.CourseID
			WHERE st.StudentID = @StudentID
			ORDER BY c.CourseCode";

        using (SqlCommand command = new SqlCommand(query, connection))
        {
            command.Parameters.Add("@StudentID", SqlDbType.Int).Value = studentId;

            using (SqlDataReader reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    string code = Convert.ToString(reader["CourseCode"]);
                    if (settled.Contains(code) || planned.Contains(code))
                    {
                        continue;
                    }

                    data.Rows.Add(new AcademicRecordRow
                    {
                        CourseCode = code,
                        Title = ReadText(reader, "Title"),
                        Credits = ReadInt(reader, "CreditHours"),
                        Term = FutureTerm,
                        Status = AcademicRecordRow.Pending
                    });
                }
            }
        }
    }

    private static string PlanStateText(PlanStatus status)
    {
        switch (status)
        {
            case PlanStatus.Draft:
                return "Draft";
            case PlanStatus.Submitted:
                return "In review";
            case PlanStatus.Approved:
                return "Approved";
            case PlanStatus.NeedsRevision:
                return "Needs revision";
            default:
                return status.ToString();
        }
    }

    private static string ReadText(SqlDataReader reader, string column)
    {
        return reader[column] == DBNull.Value
            ? string.Empty : Convert.ToString(reader[column]);
    }

    private static int ReadInt(SqlDataReader reader, string column)
    {
        return reader[column] == DBNull.Value
            ? 0 : Convert.ToInt32(reader[column]);
    }
}
