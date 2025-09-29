namespace Features.Clients.ReadList;

public class Data(AppDb _db)
{
    public async Task<List<Domain.Entities.ClientResponseDto>> ReadList()
    {
        return await _db.Clients.Select(client => new Domain.Entities.ClientResponseDto
        {
            Id = client.Id,
            ClientName = client.ClientName,
            CreatedAt = client.CreatedAt,
            UpdatedAt = client.UpdatedAt
        }).ToListAsync();
    }
}
