using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

public record AuthToken
{
    /// <summary>
    /// An <see href="https://www.rfc-editor.org/rfc/rfc6750#section-6.1">RFC 6750</see> token type.
    /// </summary>
    [JsonInclude]
    [JsonPropertyName("token_type")]
    public string TokenType { get; private init; } = "Bearer";

    /// <summary>
    /// The token to send as a bearer token. It carries only the scopes that were requested.
    /// </summary>
    [JsonPropertyName("access_token")]
    [MaxLength(4096)]
    public required string AccessToken
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A value passed to the authorization server to obtain a new access token.
    /// </summary>
    [JsonPropertyName("refresh_token")]
    [MaxLength(4096)]
    public required string RefreshToken
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Unix timestamp indicating when this token expires.
    /// </summary>
    [JsonPropertyName("expires_in")]
    public required int ExpiresIn { get; init; }

    /// <summary>
    /// A space-delimited list of scopes that are allowed.
    /// </summary>
    [JsonPropertyName("scope")]
    public required string Scope
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
