using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// Defines the volume ranges for tiered pricing models.
/// </summary>
public record VolumeRange
{
    /// <summary>
    /// Specifies the lower value of a tier for the fee.
    /// </summary>
    [JsonPropertyName("fromValue")]
    public required int FromValue { get; init; }

    /// <summary>
    /// Specifies the upper value of a tier for the fee.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("toValue")]
    public int? ToValue { get; init; }

    /// <summary>
    /// The flat amount for a whole tier of the fee.
    /// </summary>
    [JsonPropertyName("flatAmount")]
    public required AmountDecimal FlatAmount
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unit price for a specific tier of the fee.
    /// </summary>
    [JsonPropertyName("perUnitAmount")]
    public required AmountDecimal PerUnitAmount
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
