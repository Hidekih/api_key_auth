using System.Security.Cryptography;

namespace Services;

public class BCryptApiKeyService : IApiKeyService
{
    private const int _numberOfSecureBytesToGenerate = 32;
    private const int _saltLength = 12;

    public (string apiKey, string hashedApiKey) GenerateApiKey(string prefix)
    {
        var bytes = RandomNumberGenerator.GetBytes(_numberOfSecureBytesToGenerate);

        string base64String = Convert.ToBase64String(bytes)
            .Replace("+", "_")
            .Replace("/", "_");

        var apiKey = $"{prefix}.{base64String}";

        return (apiKey, HashString(apiKey));
    }

    public (string clientId, string key) SplitApiKey(string apiKey)
    {
        var parts = apiKey.Split('.');
        if (parts.Length != 2)
            return (string.Empty, string.Empty);

        var clientId = parts[0];
        var key = parts[1];

        return (clientId, key);
    }

    public bool ValidateApiKey(string apiKey, string hashedKey)
    {
        return BCrypt.Net.BCrypt.Verify(apiKey, hashedKey);
    }

    private static string HashString(string input)
    {
        var salt = BCrypt.Net.BCrypt.GenerateSalt(_saltLength);
        var hash = BCrypt.Net.BCrypt.HashPassword(input, salt);
        return hash;
    }
}
