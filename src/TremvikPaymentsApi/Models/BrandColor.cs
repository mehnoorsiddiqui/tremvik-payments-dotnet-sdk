using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

public record BrandColor
{
    /// <summary>
    /// A CSS hex color representing an accent color.
    /// </summary>
    [JsonPropertyName("accent")]
    public required string Accent
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
