namespace Domain.Entities;

public class Client : BaseEntity
{
    public string ClientName { get; init; } = default!;

    // * Navigation properties
    public List<ClientApiKey> ApiKeys { get; init; } = [];
}

// * Dto
public class ClientResponseDto
{
    public Guid Id { get; init; }
    public string ClientName { get; init; } = default!;
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
}
