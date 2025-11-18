using System.Security.Cryptography;
using System.Text;

namespace FastForumApi.Common.Infrastructure;

public static class HashGenerator
{
    public static string GenerateUniqueHash()
    {
        // Generate a unique hash using timestamp + random bytes
        var timestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        var randomBytes = RandomNumberGenerator.GetBytes(16);
        var combined = Encoding.UTF8.GetBytes(timestamp.ToString()).Concat(randomBytes).ToArray();

        using var sha256 = SHA256.Create();
        var hash = sha256.ComputeHash(combined);

        // Convert to URL-safe base64 string and take first 32 characters
        return Convert.ToBase64String(hash)
            .Replace("+", "-")
            .Replace("/", "_")
            .Replace("=", "")
            .Substring(0, 32);
    }
}
