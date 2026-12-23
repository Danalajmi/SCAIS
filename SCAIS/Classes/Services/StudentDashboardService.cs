using System;
using System.Data;
using System.Data.SqlClient;

// Reads the numbers for the Student Dashboard.
// Rules (from the seed data conventions):
//   Completed  = Enrollment is 'Completed' AND FinalMark >= 60
//   InProgress = Enrollment is 'InProgress' (and the course is not already passed)
//   Pending    = every other course of the curriculum
//                (not started, or failed and still needs a retake)
public class StudentDashboardService
{
    private const decimal PassMark = 60m;

    /// <summary>Combines saved events with plan dates from before activity tracking was enabled.</summary>
    public DataTable RecentActivity(int studentId)
    {
        SCAIS.AuthenticatedUserContext.RequireStudent(studentId);
        using (var connection = new SqlConnection(SCAIS.Properties.Settings.Default.SCAISConnectionString))
        using (var command = connection.CreateCommand())
        {
            connection.Open();
            command.CommandText = "SELECT OBJECT_ID(N'dbo.PlanActivity', N'U')";
            bool tracked = command.ExecuteScalar() != DBNull.Value;
            // Never infer a draft save from a submitted plan or invent a timestamp for an old draft.
            command.CommandText = @"
                WITH Plans AS (
                    SELECT CoursePlanID, ROW_NUMBER() OVER (ORDER BY CoursePlanID) AS PlanNumber,
                           ISNULL(Status, 'Draft') AS Status, SubmittedDate, ReviewedDate, AdviserRemarks
                    FROM dbo.CoursePlan WHERE StudentID = @student
                ), History AS (" + (tracked ? @"
                    SELECT a.CoursePlanID, a.EventKind, a.OccurredAt, a.Remarks, a.ActivityID
                    FROM dbo.PlanActivity a JOIN Plans p ON p.CoursePlanID = a.CoursePlanID"
                    : @"SELECT CoursePlanID, Status AS EventKind, ReviewedDate AS OccurredAt,
                               AdviserRemarks AS Remarks, 0 AS ActivityID FROM Plans WHERE 1 = 0") + @"
                ), Events AS (
                    SELECT * FROM History
                    UNION ALL
                    SELECT p.CoursePlanID, e.Kind, e.EventTime, e.Notes, 0
                    FROM Plans p CROSS APPLY (VALUES
                        (CASE WHEN p.Status = 'Draft' THEN 'Draft' END, NULL, NULL),
                        (CASE WHEN p.SubmittedDate IS NOT NULL OR p.Status = 'Submitted' THEN 'Submitted' END, p.SubmittedDate, NULL),
                        (CASE WHEN p.Status IN ('Approved','NeedsRevision','Rejected') THEN p.Status END,
                         p.ReviewedDate, p.AdviserRemarks)
                    ) e(Kind, EventTime, Notes)
                    WHERE e.Kind IS NOT NULL
                      AND NOT EXISTS (SELECT 1 FROM History h WHERE h.CoursePlanID = p.CoursePlanID
                          AND h.EventKind = e.Kind AND (e.EventTime IS NULL OR h.OccurredAt = e.EventTime))
                )
                SELECT TOP (20) p.CoursePlanID, p.PlanNumber, e.EventKind, e.OccurredAt, e.Remarks, e.ActivityID
                FROM Events e JOIN Plans p ON e.CoursePlanID = p.CoursePlanID
                ORDER BY e.OccurredAt DESC, e.ActivityID DESC, p.PlanNumber DESC";
            command.Parameters.Add("@student", SqlDbType.Int).Value = studentId;
            var rows = new DataTable();
            using (var adapter = new SqlDataAdapter(command)) adapter.Fill(rows);
            return rows;
        }
    }

    // Returns null when the student does not exist.
    public StudentDashboardData Load(int studentId)
    {
        const string studentQuery = @"
			SELECT
				u.FullName,
				sp.Name AS SpecializationName,
				adviserUser.FullName AS AdviserName,
				adviserUser.Email AS AdviserEmail,
				(SELECT COUNT(DISTINCT cc.CourseID)
				 FROM Curriculum cu
				 INNER JOIN CurriculumCourse cc ON cc.CurriculumID = cu.CurriculumID
				 WHERE cu.SpecializationID = s.SpecializationID) AS RequiredCourses,
				(SELECT COUNT(DISTINCT cc.CourseID)
				 FROM Curriculum cu
				 INNER JOIN CurriculumCourse cc ON cc.CurriculumID = cu.CurriculumID
				 WHERE cu.SpecializationID = s.SpecializationID
				 AND EXISTS (
					SELECT 1
					FROM Enrollment e
					INNER JOIN CourseOffering co ON co.CourseOfferingID = e.CourseOfferingID
					WHERE e.StudentID = s.StudentID
					AND co.CourseID = cc.CourseID
					AND e.Status = 'Completed'
					AND e.FinalMark >= @PassMark)) AS PassedCourses,
				(SELECT COUNT(DISTINCT cc.CourseID)
				 FROM Curriculum cu
				 INNER JOIN CurriculumCourse cc ON cc.CurriculumID = cu.CurriculumID
				 WHERE cu.SpecializationID = s.SpecializationID
				 AND EXISTS (
					SELECT 1
					FROM Enrollment e
					INNER JOIN CourseOffering co ON co.CourseOfferingID = e.CourseOfferingID
					WHERE e.StudentID = s.StudentID
					AND co.CourseID = cc.CourseID
					AND e.Status = 'InProgress')
				 AND NOT EXISTS (
					SELECT 1
					FROM Enrollment e
					INNER JOIN CourseOffering co ON co.CourseOfferingID = e.CourseOfferingID
					WHERE e.StudentID = s.StudentID
					AND co.CourseID = cc.CourseID
					AND e.Status = 'Completed'
					AND e.FinalMark >= @PassMark)) AS InProgressCourses
			FROM Student s
			INNER JOIN [User] u ON u.UserID = s.StudentID
			INNER JOIN Specialization sp ON sp.SpecializationID = s.SpecializationID
			LEFT JOIN [User] adviserUser ON adviserUser.UserID = s.AdviserID
			WHERE s.StudentID = @StudentID";

        // The current semester is the first one that has not ended yet.
        const string semesterQuery = @"
			SELECT TOP 1 Name, AcademicYear
			FROM Semester
			WHERE EndDate >= @Today
			ORDER BY StartDate";

        using (SqlConnection connection = new SqlConnection(
            SCAIS.Properties.Settings.Default.SCAISConnectionString))
        {
            connection.Open();

            StudentDashboardData data = null;
            using (SqlCommand command = new SqlCommand(studentQuery, connection))
            {
                command.Parameters.Add("@StudentID", SqlDbType.Int).Value = studentId;
                SqlParameter passMark = command.Parameters.Add(
                    "@PassMark", SqlDbType.Decimal);
                passMark.Precision = 5;
                passMark.Scale = 2;
                passMark.Value = PassMark;

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        return null;
                    }

                    int required = Convert.ToInt32(reader["RequiredCourses"]);
                    int passed = Convert.ToInt32(reader["PassedCourses"]);
                    int inProgress = Convert.ToInt32(reader["InProgressCourses"]);

                    data = new StudentDashboardData
                    {
                        StudentId = studentId,
                        FullName = Convert.ToString(reader["FullName"]),
                        SpecializationName = Convert.ToString(reader["SpecializationName"]),
                        AdviserName = reader["AdviserName"] == DBNull.Value
                            ? null : Convert.ToString(reader["AdviserName"]),
                        AdviserEmail = reader["AdviserEmail"] == DBNull.Value
                            ? null : Convert.ToString(reader["AdviserEmail"]),
                        CompletedCourses = passed,
                        InProgressCourses = inProgress,
                        PendingCourses = Math.Max(0, required - passed - inProgress),
                        SemesterLabel = string.Empty
                    };
                }
            }

            using (SqlCommand command = new SqlCommand(semesterQuery, connection))
            {
                command.Parameters.Add("@Today", SqlDbType.Date).Value = DateTime.Today;

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        data.SemesterLabel = Convert.ToString(reader["Name"])
                            + " \u00B7 " + Convert.ToString(reader["AcademicYear"]);
                    }
                }
            }

            return data;
        }
    }
}