using System.Security.Cryptography;
using System.Text;

namespace hqtcsdl1.Utilities;

/// <summary>
/// Helper class for password hashing and verification using SHA256
/// </summary>
public static class PasswordHelper
{
    /// <summary>
    /// Hash password using SHA256
    /// </summary>
    /// <param name="password">Plain text password</param>
    /// <returns>Hashed password (uppercase hex string)</returns>
    public static string HashPassword(string password)
    {
        using (var sha256 = SHA256.Create())
        {
            byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return BitConverter.ToString(bytes).Replace("-", "").ToUpper();
        }
    }

    /// <summary>
    /// Verify if password matches hash
    /// </summary>
    /// <param name="password">Plain text password</param>
    /// <param name="hash">Hashed password to verify against</param>
    /// <returns>True if password matches hash, false otherwise</returns>
    public static bool VerifyPassword(string password, string hash)
    {
        string hashOfInput = HashPassword(password);
        return hashOfInput.Equals(hash, StringComparison.OrdinalIgnoreCase);
    }
}
