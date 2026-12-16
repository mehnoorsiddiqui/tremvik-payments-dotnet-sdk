using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// The one error type of refund, void and account operations: a short code, a readable message and the original error body.
/// </summary>
public record ErrorDetailsError
{
    /// <summary>
    /// Machine-readable reason: <c>bad_request</c>, <c>not_found</c>, <c>conflict</c> or <c>validation_failed</c>.
    /// </summary>
    [JsonPropertyName("code")]
    public required string Code
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A readable description of the error.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("message")]
    public string? Message { get; init; }

    /// <summary>
    /// The full error body as text, for details such as the failed refund or the fields that failed validation.
    /// </summary>
    [JsonPropertyName("rawBody")]
    public required string RawBody
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
