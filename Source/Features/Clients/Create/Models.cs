namespace Features.Clients.Create;

public class Request
{
    public string ClientName { get; set; } = string.Empty;
}

public class Response
{
    public Domain.Entities.ClientResponseDto Data { get; set; } = new();
}
