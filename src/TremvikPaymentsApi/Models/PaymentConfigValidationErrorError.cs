using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Extensions;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

public record PaymentConfigValidationErrorError
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TipPresets.CalculationBasis")]
    public string? TipPresetsCalculationBasis { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TipPresets.PercentageOptions")]
    public IReadOnlyDictionary<string, string>? TipPresetsPercentageOptions
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TipPresets.FixedAmountOptions")]
    public IReadOnlyDictionary<string, AmountDecimalValidationError>? TipPresetsFixedAmountOptions
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PaymentConfigValidationErrorError? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TipPresetsCalculationBasis.ValueEquals(other.TipPresetsCalculationBasis)
            && TipPresetsPercentageOptions.ValueEquals(other.TipPresetsPercentageOptions)
            && TipPresetsFixedAmountOptions.ValueEquals(other.TipPresetsFixedAmountOptions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TipPresetsCalculationBasis);
        hash.AddValue(TipPresetsPercentageOptions);
        hash.AddValue(TipPresetsFixedAmountOptions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
