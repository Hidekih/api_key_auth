namespace Features.Clients.Create;

public class Endpoint : Endpoint<Request, Response>
{
    private readonly Data _data;

    public Endpoint(AppDb context)
    {
        _data = new Data(context);
    }

    public override void Configure()
    {
        Post("clients");
        AllowAnonymous(); // ! Only for test purposes
    }

    public override async Task HandleAsync(Request req, CancellationToken ct)
    {
        try
        {
            var createdClient = await _data.Create(new Domain.Entities.Client
            {
                ClientName = req.ClientName,
            });
 
            Response = new Response
            {
                Data = new Domain.Entities.ClientResponseDto
                {
                    Id = createdClient.Id,
                    ClientName = createdClient.ClientName,
                    CreatedAt = createdClient.CreatedAt,
                    UpdatedAt = createdClient.UpdatedAt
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
