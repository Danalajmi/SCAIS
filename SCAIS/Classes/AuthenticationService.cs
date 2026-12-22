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

        // Verify credentials before disclosing disabled or ambiguous role information.
        if (user == null || ((!user.IsActive || !user.Role.HasValue) &&
            !PasswordHasher.Verify(password, user.PasswordHash)))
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

        // Factory Method: the factory chosen for this role builds the domain user.
        UserFactory factory = CreateFactory(user);
        User domainUser = factory.CreateUser();

        domainUser.PasswordHash = user.PasswordHash;
        if (!domainUser.login(email, password)) return LoginResult.Failure(InvalidCredentials);
        return LoginResult.Success(domainUser, user.Role.Value);
    }

    /// <summary>Picks the concrete factory that matches the user's role.</summary>
    internal static UserFactory CreateFactory(UserCredentials user)
    {
        switch (user.Role.Value)
        {
            case UserRole.Student:
                return new StudentFactory(user);
            case UserRole.Adviser:
                return new AdviserFactory(user);
            case UserRole.Administrator:
                return new AdministratorFactory(user);
            default:
                throw new ArgumentOutOfRangeException("user");
        }
    }

}//end AuthenticationService