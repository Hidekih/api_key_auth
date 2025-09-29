namespace Features.Musics.ReadList;

public class Endpoint : EndpointWithoutRequest<Response>
{
    public Endpoint() { }

    public override void Configure()
    {
        Get("musics");
        AuthSchemes(ApikeyAuth.SchemeName);
    }

    public override async Task HandleAsync(CancellationToken ct)
    {
        try
        {
            Response = new Response
            {
                List = new List<Response.Item>
                {
                    new () { BandName = "One Ok Rock", Name = "The Beginning" },
                    new () { BandName = "One Ok Rock", Name = "Pierce" },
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
