///////////////////////////////////////////////////////////
//  AuthenticationService.cs
//  The sign-in rules. The form checks the SHAPE of the input;
//  this service checks the TRUTH (does this user exist, is the
//  password right, is the account active, which role is it).
///////////////////////////////////////////////////////////

using System;
using System.Data.SqlClient;

public class AuthenticationService
{

    // One message for "no such user" and "wrong password", so an attacker
    // cannot learn which emails are registered.
    private const string InvalidCredentials = "Invalid email or password.";
    private const int MaxEmailLength = 254;

    private readonly UserRepository repository;

    public AuthenticationService()
        : this(new UserRepository())
    {
    }

    public AuthenticationService(UserRepository repository)
    {
        if (repository == null)
        {
            throw new ArgumentNullException("repository");
        }

        this.repository = repository;
    }

    /// <summary>Checks the credentials and returns the outcome.</summary>
    public LoginResult Login(string email, string password)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrEmpty(password))
        {
            return LoginResult.Failure("Email and password are required.");
        }

        email = email.Trim();
        if (email.Length > MaxEmailLength)
        {
            return LoginResult.Failure(InvalidCredentials);
        }

        UserCredentials user;
        try
        {
            user = repository.FindByEmail(email);
        }
        catch (SqlException)
        {
            return LoginResult.Failure(
                "Cannot reach the database. Please try again.");
        }

        if (user == null || !PasswordHasher.Verify(password, user.PasswordHash))
        {
            return LoginResult.Failure(InvalidCredentials);
        }

        if (!user.IsActive)
        {
            return LoginResult.Failure(
                "This account is inactive. Please contact the administrator.");
        }

        if (user.Role == null)
        {
            return LoginResult.Failure(
                "This account must have exactly one role assigned. " +
                "Please contact the administrator.");
        }

        return LoginResult.Success(user.UserId, user.FullName, user.Role.Value);
    }

}//end AuthenticationService