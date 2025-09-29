using Services;

namespace Features.ApiKeys.Create;

public class Endpoint : Endpoint<Request, Response>
{
    private readonly IApiKeyService _apiKeyService;
    private readonly Data _data;

    public Endpoint(AppDb context, IApiKeyService apiKeyService)
    {
        _apiKeyService = apiKeyService;
        _data = new Data(context);
    }

    public override void Configure()
    {
        Post("api-keys");
        AllowAnonymous(); // ! Only for test purposes
    }

    public override async Task HandleAsync(Request req, CancellationToken ct)
    {
        try
        {
            var prefix = Guid.NewGuid().ToString().Substring(0, 7);
            var (apiKey, hashedApiKey) = _apiKeyService.GenerateApiKey(prefix);

            var test = _apiKeyService.ValidateApiKey(apiKey, hashedApiKey);

            var createdApiKey = await _data.Create(new Domain.Entities.ClientApiKey
            {
                ClientId = req.ClientId,
                KeyPrefix = prefix,
                KeyHash = hashedApiKey,
            });
 
            Response = new Response
            {
                Data = new Response.ApiKey()
                {
                    ClientId = createdApiKey.ClientId,
                    Key = apiKey
                }
            };
            await Send.OkAsync(Response, ct);
        }
        catch (Exception e)
        {
            ThrowError(e.Message);
        }
    }
}
