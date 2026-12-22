///////////////////////////////////////////////////////////
//  StudentRepository.cs
//  Reads the signed-in student's profile and semester label.
//  Like UserRepository, it only fetches rows: it contains no
//  business rules.
///////////////////////////////////////////////////////////

using System;
using System.Data;
using System.Data.SqlClient;

/// <summary>
/// A read-only snapshot of a student, shown in the headers of the
/// student screens.
/// </summary>
public class StudentProfile
{
	public int StudentId { get; set; }
	public string FullName { get; set; }
	public string Email { get; set; }
	public int SpecializationId { get; set; }
	public string SpecializationName { get; set; }

	/// <summary>The assigned adviser, or 0 when none is assigned.</summary>
	public int AdviserId { get; set; }
	public string AdviserName { get; set; }
	public string AdviserEmail { get; set; }
}

/// <summary>
/// Data access for student profile information.
/// </summary>
public class StudentRepository
{
	/// <summary>
	/// Loads the profile of an active student.
	/// </summary>
	/// <param name="studentId">The student's user id.</param>
	/// <returns>The profile, or null when no active student matches.</returns>
	public StudentProfile GetProfile(int studentId)
	{
		const string query = @"
            SELECT u.FullName, u.Email, s.SpecializationID,
                   sp.Name AS SpecializationName,
                   s.AdviserID, au.FullName AS AdviserName,
                   au.Email AS AdviserEmail
            FROM Student s
            INNER JOIN [User] u ON u.UserID = s.StudentID
            INNER JOIN Specialization sp
                ON sp.SpecializationID = s.SpecializationID
            LEFT JOIN [User] au ON au.UserID = s.AdviserID
            WHERE s.StudentID = @StudentID
            AND u.IsActive = 1";

		using (SqlConnection connection = new SqlConnection(
			SCAIS.Properties.Settings.Default.SCAISConnectionString))
		using (SqlCommand command = new SqlCommand(query, connection))
		{
			command.Parameters.Add("@StudentID", SqlDbType.Int).Value =
				studentId;
			connection.Open();

			using (SqlDataReader reader = command.ExecuteReader())
			{
				if (!reader.Read())
				{
					return null;
				}

				StudentProfile profile = new StudentProfile();
				profile.StudentId = studentId;
				profile.FullName = Convert.ToString(reader["FullName"]);
				profile.Email = Convert.ToString(reader["Email"]);
				profile.SpecializationId =
					Convert.ToInt32(reader["SpecializationID"]);
				profile.SpecializationName =
					Convert.ToString(reader["SpecializationName"]);
				profile.AdviserId = reader["AdviserID"] == DBNull.Value
					? 0
					: Convert.ToInt32(reader["AdviserID"]);
				profile.AdviserName = reader["AdviserName"] == DBNull.Value
					? string.Empty
					: Convert.ToString(reader["AdviserName"]);
				profile.AdviserEmail = reader["AdviserEmail"] == DBNull.Value
					? string.Empty
					: Convert.ToString(reader["AdviserEmail"]);
				return profile;
			}
		}
	}

	/// <summary>
	/// Builds the label shown in the top bar, for example
	/// "Semester 2 · 2026/27".
	/// </summary>
	/// <param name="semesterId">The semester to describe.</param>
	public string GetSemesterLabel(int semesterId)
	{
		const string query = @"
            SELECT Name, AcademicYear
            FROM Semester
            WHERE SemesterID = @SemesterID";

		using (SqlConnection connection = new SqlConnection(
			SCAIS.Properties.Settings.Default.SCAISConnectionString))
		using (SqlCommand command = new SqlCommand(query, connection))
		{
			command.Parameters.Add("@SemesterID", SqlDbType.Int).Value =
				semesterId;
			connection.Open();

			using (SqlDataReader reader = command.ExecuteReader())
			{
				if (!reader.Read())
				{
					return "Semester " + semesterId;
				}

				string name = reader["Name"] == DBNull.Value
					? string.Empty
					: Convert.ToString(reader["Name"]).Trim();
				string year = reader["AcademicYear"] == DBNull.Value
					? string.Empty
					: Convert.ToString(reader["AcademicYear"]).Trim();

				if (name.Length == 0)
				{
					name = "Semester " + semesterId;
				}
				return year.Length == 0 ? name : name + " \u00b7 " + year;
			}
		}
	}
}
