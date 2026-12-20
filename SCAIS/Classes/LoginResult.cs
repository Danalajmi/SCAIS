///////////////////////////////////////////////////////////
//  LoginResult.cs
//  The outcome of a sign-in attempt, returned by AuthenticationService.
//  The form only reads this object; it never decides who may sign in.
///////////////////////////////////////////////////////////

public class LoginResult
{

    private LoginResult(bool isSuccess, string message, int userId,
        string fullName, UserRole? role)
    {
        IsSuccess = isSuccess;
        Message = message;
        UserId = userId;
        FullName = fullName;
        Role = role;
    }

    public bool IsSuccess { get; private set; }
    public string Message { get; private set; }
    public int UserId { get; private set; }
    public string FullName { get; private set; }
    public UserRole? Role { get; private set; }

    public static LoginResult Success(int userId, string fullName, UserRole role)
    {
        return new LoginResult(true, string.Empty, userId, fullName, role);
    }

    public static LoginResult Failure(string message)
    {
        return new LoginResult(false, message, 0, null, null);
    }

}//end LoginResult