namespace Repositories;

public interface IClientApiKeyRepository
{
    Task<Domain.Entities.ClientApiKey?> GetByPrefix(string keyPrefix);
}
