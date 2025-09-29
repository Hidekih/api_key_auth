namespace Respositories;

public class ClientRepository(AppDb db) : IClientRepository
{
    public async Task<Domain.Entities.Client?> ReadOneWithApiKey(Guid clientId)
    {
        var client = await db.Clients
            .Include(c => c.ApiKeys)
            .Where(c => c.Id == clientId)
            .FirstOrDefaultAsync();

        return client;
    }

    public async Task<Domain.Entities.Client> Create(Domain.Entities.Client client)
    {
        db.Clients.Add(client);
        await db.SaveChangesAsync();
        return client;
    }
}
