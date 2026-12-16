using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Extensions;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// Configurable options for a payment.
/// </summary>
public record PaymentConfig
{
    /// <summary>
    /// Tip presets when calculating tips for a payment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tipPresets")]
    public TipPresets? TipPresets { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("paymentControls")]
    public IReadOnlyList<PaymentControls>? PaymentControls { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PaymentConfig? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TipPresets.ValueEquals(other.TipPresets)
            && PaymentControls.ValueEquals(other.PaymentControls)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TipPresets);
        hash.AddValue(PaymentControls);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
