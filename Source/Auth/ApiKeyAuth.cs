using System.Security.Claims;
using System.Security.Principal;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;
using Repositories;
using Services;

sealed class ApikeyAuth(IOptionsMonitor<AuthenticationSchemeOptions> options,
                        ILoggerFactory logger,
                        UrlEncoder encoder,
                        IApiKeyService apiKeyService,
                        IClientApiKeyRepository clientApiKeyRepository)
    : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
{
    internal const string SchemeName = "ApiKey";
    internal const string HeaderName = "x-api-key";

    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        if (!IsApiKeyAuthEndpoint())
            return Task.FromResult(AuthenticateResult.NoResult());

        Request.Headers.TryGetValue(HeaderName, out var extractedApiKey);

        var headerApiKey = extractedApiKey.ToString();
        if (string.IsNullOrWhiteSpace(headerApiKey))
            return Task.FromResult(AuthenticateResult.Fail("Invalid API Key"));

        var (prefix, _) = apiKeyService.SplitApiKey(headerApiKey);
        if (string.IsNullOrWhiteSpace(prefix))
            return Task.FromResult(AuthenticateResult.Fail("Invalid API Key"));

        var clientApiKey = clientApiKeyRepository.GetByPrefix(prefix).Result;
        if (clientApiKey == null)
            return Task.FromResult(AuthenticateResult.Fail("Invalid API credentials!"));

        if (!apiKeyService.ValidateApiKey(headerApiKey, clientApiKey.KeyHash))
            return Task.FromResult(AuthenticateResult.Fail("Invalid API credentials!"));

        var identity = new ClaimsIdentity(
            claims: new[] { new Claim("ClientID", "Default") },
            authenticationType: Scheme.Name);
        var principal = new GenericPrincipal(identity, roles: null);
        var ticket = new AuthenticationTicket(principal, Scheme.Name);

        return Task.FromResult(AuthenticateResult.Success(ticket));
    }

    bool IsApiKeyAuthEndpoint()
        => Context.GetEndpoint()?.Metadata.GetOrderedMetadata<IAuthorizeData>()
            .Any(a => !string.IsNullOrEmpty(a.AuthenticationSchemes) && a.AuthenticationSchemes.Equals(SchemeName)) is true;
}
