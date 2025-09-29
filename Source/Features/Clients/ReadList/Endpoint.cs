namespace Features.Clients.ReadList;

public class Endpoint : EndpointWithoutRequest<Response>
{
    private readonly Data _data;

    public Endpoint(AppDb context)
    {
        _data = new Data(context);
    }

    public override void Configure()
    {
        Get("clients");
        AllowAnonymous(); // ! Only for test purposes
    }

    public override async Task HandleAsync(CancellationToken ct)
    {
        try
        {
            var clients = await _data.ReadList();
 
            Response = new Response
            {
                Data = clients
            };

            await Send.OkAsync(Response, ct);
        }
        catch (Exception e)
        {
            ThrowError(e.Message);
        }
    }
}
