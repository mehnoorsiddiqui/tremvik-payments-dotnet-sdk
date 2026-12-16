using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Extensions;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// The predefined merchant category groups available for spend card spend controls.
/// </summary>
public record MerchantCategories
{
    [JsonPropertyName("merchantCategories")]
    public required IReadOnlyList<MerchantCategory> MerchantCategoriesValue
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(MerchantCategories? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return MerchantCategoriesValue.ValueEquals(other.MerchantCategoriesValue)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(MerchantCategoriesValue);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
