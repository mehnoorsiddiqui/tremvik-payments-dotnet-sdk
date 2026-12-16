using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

public record BrandProperties
{
    /// <summary>
    /// Brand colors for light and dark modes.
    /// </summary>
    [JsonPropertyName("colors")]
    public required BrandColors Colors
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
