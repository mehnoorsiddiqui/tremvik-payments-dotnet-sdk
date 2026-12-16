using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Requests.AuthenticationApi;

/// <summary>
/// The inputs of the RevokeAccessToken operation.
/// </summary>
public sealed record RevokeAccessTokenRequest
{
    /// <summary>
    /// The access or refresh token to revoke.
    /// </summary>
    public required string Token { get; init; }

    /// <summary>
    /// The type of token being revoked.
    /// </summary>
    public TokenTypeHint? TokenTypeHint { get; init; }

    /// <summary>
    /// Client ID can be provided here in the body, or as the Username in HTTP Basic Auth.
    /// </summary>
    public string? ClientId { get; init; }

    /// <summary>
    /// Client secret can be provided here in the body, or as the Password in HTTP Basic Auth.
    /// </summary>
    public string? ClientSecret { get; init; }
}
