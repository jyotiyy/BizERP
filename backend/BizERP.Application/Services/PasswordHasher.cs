
using System.Security.Cryptography;

namespace BizERP.Application.Services;

public static class PasswordHasher
{
    public static string Hash(string password)
    {
        using var rng = RandomNumberGenerator.Create();

        var salt = new byte[16];
        rng.GetBytes(salt);

        var key = Rfc2898DeriveBytes.Pbkdf2(
            password,
            salt,
            120000,
            HashAlgorithmName.SHA256,
            32);

        return $"PBKDF2$120000${Convert.ToBase64String(salt)}${Convert.ToBase64String(key)}";
    }

    public static bool Verify(string password, string hash)
    {
        var p = hash.Split('$');

        if (p.Length != 4)
            return false;

        var salt = Convert.FromBase64String(p[2]);
        var expected = Convert.FromBase64String(p[3]);

        var actual = Rfc2898DeriveBytes.Pbkdf2(
            password,
            salt,
            int.Parse(p[1]),
            HashAlgorithmName.SHA256,
            32);

        return CryptographicOperations.FixedTimeEquals(actual, expected);
    }
}
