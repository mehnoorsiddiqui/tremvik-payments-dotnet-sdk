using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// An EIN (employer identification number) for the business. For sole proprietors, an SSN can be used as the EIN.
/// </summary>
public record TaxId
{
    [JsonPropertyName("ein")]
    public required Ein Ein
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
