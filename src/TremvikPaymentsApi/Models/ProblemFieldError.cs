using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

public record ProblemFieldError
{
    /// <summary>
    /// RFC 6901 JSON Pointer to the failing field.
    /// </summary>
    [JsonPropertyName("pointer")]
    public required string Pointer
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Why the field failed validation.
    /// </summary>
    [JsonPropertyName("detail")]
    public required string Detail
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
