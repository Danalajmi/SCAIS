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


    /// <summary>Compare the original hash so a concurrent reset cannot be overwritten.</summary>
    internal bool ChangePassword(int id, string original, string replacement)
    {
        using (var db = new SqlConnection(SCAIS.Properties.Settings.Default.SCAISConnectionString))
        using (var cmd = new SqlCommand(@"UPDATE dbo.[User] SET PasswordHash=@new
            WHERE UserID=@id AND IsActive=1 AND PasswordHash=@old", db))
        {
            cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
            cmd.Parameters.Add("@old", SqlDbType.VarChar, 255).Value = original;
            cmd.Parameters.Add("@new", SqlDbType.VarChar, 255).Value = replacement;
            db.Open();
            return cmd.ExecuteNonQuery() == 1;
        }
    }

    /// <summary>Limits self-service changes to the profile fields.</summary>
    internal void UpdateProfile(int id, string name, string email)
    {
        using (var db = new SqlConnection(SCAIS.Properties.Settings.Default.SCAISConnectionString))
        using (var cmd = new SqlCommand(@"UPDATE dbo.[User] SET FullName=@name, Email=@email
            WHERE UserID=@id AND IsActive=1", db))
        {
            cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
            cmd.Parameters.Add("@name", SqlDbType.VarChar, 160).Value = name;
            cmd.Parameters.Add("@email", SqlDbType.VarChar, 254).Value = email;
            db.Open();
            if (cmd.ExecuteNonQuery() != 1) throw new DBConcurrencyException("Account unavailable.");
        }
    }
}
