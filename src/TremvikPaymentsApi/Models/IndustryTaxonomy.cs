using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// A structured industry taxonomy entry with category and mapped to a default MCC code.
/// </summary>
public record IndustryTaxonomy
{
    /// <summary>
    /// Classification identifier for the industry.
    /// </summary>
    [JsonPropertyName("industry")]
    public required string Industry
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Display name of the industry
    /// </summary>
    [JsonPropertyName("displayName")]
    public required string DisplayName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Category slug
    /// </summary>
    [JsonPropertyName("category")]
    public required string Category
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Human-readable category label
    /// </summary>
    [JsonPropertyName("categoryDisplayName")]
    public required string CategoryDisplayName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Default Merchant Category Code
    /// </summary>
    [JsonPropertyName("defaultMcc")]
    [MaxLength(4)]
    public required string DefaultMcc
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
