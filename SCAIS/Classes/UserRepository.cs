///////////////////////////////////////////////////////////
//  UserRepository.cs
//  Reads sign-in data from the database. It only fetches rows:
//  it does not decide whether the sign-in is allowed.
///////////////////////////////////////////////////////////

using System;
using System.Data;
using System.Data.SqlClient;

/// <summary>The sign-in data of one user, as stored in the database.</summary>
public class UserCredentials
{
    public int UserId { get; set; }
    public string Email { get; set; }
    public string FullName { get; set; }
    public string PasswordHash { get; set; }
    public bool IsActive { get; set; }
    public UserRole? Role { get; set; }
}

public class UserRepository
{

    // [User] needs brackets because USER is a reserved word in T-SQL.
    // The role is the subtype table that contains this user's ID.
    private const string FindByEmailQuery = @"
		SELECT u.UserID, u.FullName, u.PasswordHash, u.IsActive,
			CASE
				WHEN
					(CASE WHEN EXISTS (SELECT 1 FROM [Administrator] a
						WHERE a.AdministratorID = u.UserID) THEN 1 ELSE 0 END) +
					(CASE WHEN EXISTS (SELECT 1 FROM [Adviser] v
						WHERE v.AdviserID = u.UserID) THEN 1 ELSE 0 END) +
					(CASE WHEN EXISTS (SELECT 1 FROM [Student] s
						WHERE s.StudentID = u.UserID) THEN 1 ELSE 0 END) = 1
				THEN
					CASE
						WHEN EXISTS (SELECT 1 FROM [Administrator] a
							WHERE a.AdministratorID = u.UserID) THEN 'Administrator'
						WHEN EXISTS (SELECT 1 FROM [Adviser] v
							WHERE v.AdviserID = u.UserID) THEN 'Adviser'
						ELSE 'Student'
					END
				ELSE NULL
			END AS Role
		FROM [User] u
		WHERE u.Email = @Email";

    /// <summary>Returns the user with this email, or null if none exists.</summary>
    public UserCredentials FindByEmail(string email)
    {
        using (SqlConnection connection = new SqlConnection(
            SCAIS.Properties.Settings.Default.SCAISConnectionString))
        using (SqlCommand command = new SqlCommand(FindByEmailQuery, connection))
        {
            // A parameter (never string concatenation) prevents SQL injection.
            command.Parameters.Add("@Email", SqlDbType.VarChar, 254).Value = email;
            connection.Open();

            using (SqlDataReader reader = command.ExecuteReader())
            {
                if (!reader.Read())
                {
                    return null;
                }

                UserCredentials user = new UserCredentials
                {
                    UserId = Convert.ToInt32(reader["UserID"]),
                    Email = email,
                    FullName = Convert.ToString(reader["FullName"]),
                    PasswordHash = Convert.ToString(reader["PasswordHash"]),
                    IsActive = Convert.ToBoolean(reader["IsActive"])
                };

                object role = reader["Role"];
                if (role != DBNull.Value)
                {
                    user.Role = (UserRole)Enum.Parse(
                        typeof(UserRole), Convert.ToString(role));
                }

                return user;
            }
        }
    }

}//end UserRepository