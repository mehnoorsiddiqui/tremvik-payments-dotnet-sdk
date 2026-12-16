using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// Processing and pass-through costs that add up to the tremvikFee.
/// </summary>
public record TremvikFeeDetails
{
    /// <summary>
    /// Card scheme fees accrued during authorization and settlement. String type represents dollars with up to 9 decimal place precision.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cardScheme")]
    public AmountDecimal? CardScheme { get; init; }

    /// <summary>
    /// Network interchange fee for Visa, Mastercard, or Discover. String type represents dollars with up to 9 decimal place precision.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("interchange")]
    public AmountDecimal? Interchange { get; init; }

    /// <summary>
    /// Network discount fee for American Express. String type represents dollars with up to 9 decimal place precision.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("discount")]
    public AmountDecimal? Discount { get; init; }

    /// <summary>
    /// Tremvik processing fee. String type represents dollars with up to 9 decimal place precision.
    /// </summary>
    [JsonPropertyName("tremvikProcessing")]
    public required AmountDecimal TremvikProcessing
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
