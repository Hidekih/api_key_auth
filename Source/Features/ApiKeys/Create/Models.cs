namespace Features.ApiKeys.Create;

public class Request
{
    public Guid ClientId { get; set; }
    // public string[] Scopes { get; set; } = Array.Empty<string>();
}

public class Response
{
    public ApiKey Data { get; set; } = new();
    
    public class ApiKey
    {
        public Guid ClientId { get; set; }
        public string Key { get; set; } = string.Empty;
    }
}
