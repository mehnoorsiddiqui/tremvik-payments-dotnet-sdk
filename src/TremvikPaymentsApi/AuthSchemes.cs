using TremvikPaymentsApi.Core;
using TremvikPaymentsApi.Core.Authentication;
using TremvikPaymentsApi.Core.Authentication.OAuth2;
using TremvikPaymentsApi.Core.Authentication.OAuth2.ClientCredentials;

namespace TremvikPaymentsApi;

internal sealed class AuthSchemes
{
    public IAuthScheme OAuth2Auth { get; }

    public AuthSchemes(TremvikPaymentsApiClientOptions options, Server server, RawClient rawClient)
    {
        OAuth2Auth =
            OAuth2Scheme<OAuth2ClientCredentials>.Create(
                "OAuth2Auth",
                options.OAuth2Auth.WithEnvironmentDefaults(
                    "TREMVIK_PAYMENTS_API_OAUTH2_AUTH_CLIENT_ID",
                    "TREMVIK_PAYMENTS_API_OAUTH2_AUTH_CLIENT_SECRET",
                    "TREMVIK_PAYMENTS_API_OAUTH2_AUTH_SCOPE"),
                OAuth2ClientCredentialsStrategy.ForBasicAuthRequest(server.Default("/auth/token"), rawClient),
                options.TimeProvider);
    }
}
