global using FastEndpoints;
global using Microsoft.EntityFrameworkCore;

using FastEndpoints.Swagger;
using Microsoft.AspNetCore.Authentication;
using NSwag;
using Repositories;
using Services;

var bld = WebApplication.CreateBuilder();

bld.Services.AddFastEndpoints();

// bld.Services.AddDbContext<AppDb>(opt => opt.UseInMemoryDatabase("InMemoryTestDb"));
bld.Services.AddDbContext<AppDb>(options =>
    options.UseSqlServer(bld.Configuration.GetConnectionString("sqlConnection"))
);


bld.Services.AddScoped<IClientApiKeyRepository, ClientApiKeyRepository>();

bld.Services.AddSingleton<IApiKeyService, BCryptApiKeyService>();

bld.Services.AddAuthorization();
bld.Services.AddAuthentication(ApikeyAuth.SchemeName)
   .AddScheme<AuthenticationSchemeOptions, ApikeyAuth>(ApikeyAuth.SchemeName, null);


bld.Services.SwaggerDocument(o =>
{
    o.EnableJWTBearerAuth = false;
    o.DocumentSettings = s =>
    {
        s.DocumentName = "Initial-Release";
        s.Title = "Web API";
        s.Version = "v1.0";
        s.AddAuth(ApikeyAuth.SchemeName, new()
        {
            Name = ApikeyAuth.HeaderName,
            In = OpenApiSecurityApiKeyLocation.Header,
            Type = OpenApiSecuritySchemeType.ApiKey,
        });
    };
});

var app = bld.Build();

app.UseAuthentication()
    .UseAuthorization()
    .UseFastEndpoints()
    .UseSwaggerGen();

app.Run();
