using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Extensions;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// Tip presets when calculating tips for a payment.
/// </summary>
public record TipPresets
{
    /// <summary>
    /// Defines which amount should be used when calculating the final payment total. This calculation applies for percentage tip values.
    /// - <c>pre-tax</c>: Tip amounts are calculated using the subtotal amount before taxes
    /// - <c>post-tax</c>: Tip amounts are calculated using the subtotal amount + taxes
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("calculationBasis")]
    public TipCalculationBasis? CalculationBasis { get; init; }

    /// <summary>
    /// Defines the set of suggested tip preset values presented to customers. Percentages must be between 0 and 100 (exclusive) and must be unique. A maximum of 3 values are allowed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("percentageOptions")]
    [MaxLength(3)]
    public IReadOnlyList<int>? PercentageOptions { get; init; }

    /// <summary>
    /// Defines the set of suggested tip preset values presented to customers. Fixed amounts must be positive and unique. A maximum of 3 values are allowed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fixedAmountOptions")]
    [MaxLength(3)]
    public IReadOnlyList<AmountDecimal>? FixedAmountOptions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(TipPresets? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CalculationBasis.ValueEquals(other.CalculationBasis)
            && PercentageOptions.ValueEquals(other.PercentageOptions)
            && FixedAmountOptions.ValueEquals(other.FixedAmountOptions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CalculationBasis);
        hash.AddValue(PercentageOptions);
        hash.AddValue(FixedAmountOptions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
