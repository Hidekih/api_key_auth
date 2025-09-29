namespace Domain.Entities;

public class ClientApiKey : BaseEntity
{
    public string KeyPrefix { get; init; } = default!;
    public string KeyHash { get; init; } = default!;
    // public string[] Scopes { get; init; } = default!; // [music:read, music:write] 

    // * Foreign keys
    public Guid ClientId { get; init; }

    // * Navigation properties
    public Client Client { get; init; } = default!;
}

// * Dto
public class ApiKeyResponseDto
{
    public Guid Id { get; init; }
    public string KeyPrefix { get; init; } = default!;
}

public class ApiKeyCreateDto
{
    public Guid Id { get; init; }
    public string ClientName { get; init; } = default!;
}
