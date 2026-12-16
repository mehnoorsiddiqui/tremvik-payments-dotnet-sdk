using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// An industry's MCC/SIC/NAICS codes, along with descriptive title.
/// </summary>
public record AugmentedIndustry
{
    [JsonPropertyName("title")]
    public required string Title
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// North American Industry Classification System
    /// </summary>
    [JsonPropertyName("naics")]
    [MaxLength(6)]
    public required string Naics
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Standard Industrial Classification
    /// </summary>
    [JsonPropertyName("sic")]
    [MaxLength(4)]
    public required string Sic
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Merchant Category Code
    /// </summary>
    [JsonPropertyName("mcc")]
    [MaxLength(4)]
    public required string Mcc
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
