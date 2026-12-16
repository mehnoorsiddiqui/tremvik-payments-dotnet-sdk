using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Extensions;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// A detailed breakdown of adjustment (correction) fees by fee name.
/// </summary>
public record AdjustmentFees
{
    /// <summary>
    /// Adjustment fees grouped by fee name.
    /// </summary>
    [JsonPropertyName("items")]
    public required IReadOnlyList<BillingAdjustment> Items
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Total adjustment fees.
    /// </summary>
    [JsonPropertyName("total")]
    public required BillingCountAndAmount Total
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AdjustmentFees? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Items.ValueEquals(other.Items)
            && Total.ValueEquals(other.Total)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Items);
        hash.AddValue(Total);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
