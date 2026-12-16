using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Models;

public record AuthTokenRequest
{
    /// <summary>
    /// <c>client_credentials</c> to get a new token with the API key's ID and secret; <c>refresh_token</c> to renew a token.
    /// </summary>
    [JsonPropertyName("grant_type")]
    public required GrantType GrantType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Client ID can be provided here in the body, or as the Username in HTTP Basic Auth.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("client_id")]
    public string? ClientId { get; init; }

    /// <summary>
    /// Client secret can be provided here in the body, or as the Password in HTTP Basic Auth.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("client_secret")]
    public string? ClientSecret { get; init; }

    /// <summary>
    /// A space delimited list of scopes. Required when <c>grant_type</c> is <c>client_credentials</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scope")]
    public string? Scope { get; init; }

    /// <summary>
    /// The refresh_token returned alongside the access token being refreshed. Required when <c>grant_type</c> is <c>refresh_token</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("refresh_token")]
    public string? RefreshToken { get; init; }

    /// <summary>
    /// The client type requesting a token. <c>device</c> and <c>service</c> clients do not require browser origin binding. Defaults to <c>web</c> when omitted. This field applies to the <c>client_credentials</c> grant; refreshed tokens keep the original client type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("client_type")]
    public OAuth2ClientType? ClientType { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
