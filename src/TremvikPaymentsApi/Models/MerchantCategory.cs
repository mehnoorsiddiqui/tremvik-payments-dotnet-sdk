using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Extensions;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// A predefined merchant category group and the merchant category codes (MCCs) it covers.
/// </summary>
public record MerchantCategory
{
    /// <summary>
    /// The predefined category group.
    /// </summary>
    [JsonPropertyName("category")]
    public required SpendMerchantCategory Category
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The merchant category codes (MCCs) covered by this category. Each entry is either a single
    /// 4-digit MCC, such as <c>4511</c>, or an inclusive range of MCCs, such as <c>3000-3299</c>.
    /// </summary>
    [JsonPropertyName("mccs")]
    public required IReadOnlyList<string> Mccs
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(MerchantCategory? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Category.ValueEquals(other.Category)
            && Mccs.ValueEquals(other.Mccs)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Category);
        hash.AddValue(Mccs);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
