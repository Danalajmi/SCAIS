///////////////////////////////////////////////////////////
//  UserRole.cs
//  The role of a signed-in user. It is not stored in the User table:
//  it is worked out from which subtype table holds the user's ID.
///////////////////////////////////////////////////////////

public enum UserRole
{
    Student,
    Adviser,
    Administrator
}
