namespace Repositories;

public class ClientApiKeyRepository(AppDb db) : IClientApiKeyRepository
{
    public async Task<Domain.Entities.ClientApiKey?> GetByPrefix(string keyPrefix)
    {
        var apiKey = await db.ClientApiKeys
            .Where(c => c.KeyPrefix == keyPrefix)
            .FirstOrDefaultAsync();

        return apiKey;
    }
}
