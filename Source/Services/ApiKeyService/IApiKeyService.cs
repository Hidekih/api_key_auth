namespace Services;

public interface IApiKeyService
{
    (string apiKey, string hashedApiKey) GenerateApiKey(string prefix);
    (string clientId, string key) SplitApiKey(string apiKey);
    bool ValidateApiKey(string apiKey, string hashedKey);
}
