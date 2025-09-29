namespace Features.ApiKeys.Create;

public class Data(AppDb _db)
{
    public async Task<Domain.Entities.ClientApiKey> Create(Domain.Entities.ClientApiKey ent)
    {
        var clientApiKey = _db.ClientApiKeys.Add(ent).Entity;
        await _db.SaveChangesAsync();
        return clientApiKey;
    }
}
