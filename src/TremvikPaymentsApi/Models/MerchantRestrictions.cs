using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Extensions;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// Restricts card usage to specific merchants, independent of merchant category.
/// </summary>
public record MerchantRestrictions
{
    /// <summary>
    /// Whether the listed items should be allowed (<c>allow</c>) or blocked (<c>block</c>).
    /// </summary>
    [JsonPropertyName("mode")]
    public required SpendControlsRestrictionMode Mode
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The merchants to allow or block.
    /// </summary>
    [JsonPropertyName("merchants")]
    public required IReadOnlyList<MerchantEntry> Merchants
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(MerchantRestrictions? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Mode.ValueEquals(other.Mode)
            && Merchants.ValueEquals(other.Merchants)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Mode);
        hash.AddValue(Merchants);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
