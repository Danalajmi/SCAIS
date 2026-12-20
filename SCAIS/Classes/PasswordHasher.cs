///////////////////////////////////////////////////////////
//  PasswordHasher.cs
//  Hashes and verifies passwords with PBKDF2 (salted and slow on purpose).
//  Stored format (fits User.PasswordHash varchar(255)):
//      PBKDF2-SHA256$iterations$saltBase64$hashBase64
///////////////////////////////////////////////////////////

using System;
using System.Security.Cryptography;

public static class PasswordHasher
{

    private const string Prefix = "PBKDF2-SHA256";
    private const int SaltSize = 16;
    private const int HashSize = 32;
    private const int Iterations = 100000;

    /// <summary>Creates a new salted hash for a password.</summary>
    public static string Hash(string password)
    {
        if (password == null)
        {
            throw new ArgumentNullException("password");
        }

        byte[] salt = new byte[SaltSize];
        using (RandomNumberGenerator rng = RandomNumberGenerator.Create())
        {
            rng.GetBytes(salt);
        }

        byte[] hash = Derive(password, salt, Iterations, HashSize);
        return Prefix + "$" + Iterations + "$" +
            Convert.ToBase64String(salt) + "$" + Convert.ToBase64String(hash);
    }

    /// <summary>
    /// True only when the password matches the stored hash.
    /// A malformed or placeholder hash simply returns false.
    /// </summary>
    public static bool Verify(string password, string storedHash)
    {
        if (password == null || string.IsNullOrEmpty(storedHash))
        {
            return false;
        }

        string[] parts = storedHash.Split('$');
        if (parts.Length != 4 || parts[0] != Prefix)
        {
            return false;
        }

        int iterations;
        if (!int.TryParse(parts[1], out iterations) || iterations <= 0)
        {
            return false;
        }

        byte[] salt;
        byte[] expected;
        try
        {
            salt = Convert.FromBase64String(parts[2]);
            expected = Convert.FromBase64String(parts[3]);
        }
        catch (FormatException)
        {
            return false;
        }

        if (salt.Length == 0 || expected.Length == 0)
        {
            return false;
        }

        byte[] actual = Derive(password, salt, iterations, expected.Length);
        return FixedTimeEquals(actual, expected);
    }

    private static byte[] Derive(string password, byte[] salt, int iterations,
        int length)
    {
        using (Rfc2898DeriveBytes pbkdf2 = new Rfc2898DeriveBytes(
            password, salt, iterations, HashAlgorithmName.SHA256))
        {
            return pbkdf2.GetBytes(length);
        }
    }

    // Compares every byte so the time taken does not reveal where they differ.
    private static bool FixedTimeEquals(byte[] a, byte[] b)
    {
        if (a.Length != b.Length)
        {
            return false;
        }

        int difference = 0;
        for (int i = 0; i < a.Length; i++)
        {
            difference |= a[i] ^ b[i];
        }

        return difference == 0;
    }

}//end PasswordHasher