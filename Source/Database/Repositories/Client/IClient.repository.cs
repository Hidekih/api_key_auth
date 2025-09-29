namespace Respositories;

public interface IClientRepository
{
    Task<Domain.Entities.Client?> ReadOneWithApiKey(Guid clientId);
    Task<Domain.Entities.Client> Create(Domain.Entities.Client client);
}
