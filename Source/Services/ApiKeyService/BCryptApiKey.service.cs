using Microsoft.AspNetCore.WebUtilities;
using System.Security.Cryptography;

namespace Services;

public class BCryptApiKeyService : IApiKeyService
{
    private const int _bytesToId = 8;
    private const int _bytesToGenerate = 32;
    private const int _saltLength = 12;

    public (string apiKey, string hashedApiKey) GenerateApiKey(string prefix)
    {
        byte[] idBytes = RandomNumberGenerator.GetBytes(_bytesToId);
        byte[] keyBytes = RandomNumberGenerator.GetBytes(_bytesToGenerate);

        string keyId = WebEncoders.Base64UrlEncode(idBytes);
        string keySecret = WebEncoders.Base64UrlEncode(keyBytes);
        
        var apiKey = $"{keyId}.{keySecret}";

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
