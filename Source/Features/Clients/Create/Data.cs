namespace Features.Clients.Create;

public class Data(AppDb _db)
{
    public async Task<Domain.Entities.Client> Create(Domain.Entities.Client ent)
    {
        var client = _db.Clients.Add(ent).Entity;
        await _db.SaveChangesAsync();
        return client;
    }
}
