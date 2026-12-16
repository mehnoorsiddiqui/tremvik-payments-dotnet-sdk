using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Extensions;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Models;

public record MerchantRestrictionsUpdate
{
    /// <summary>
    /// Whether the listed items should be allowed (<c>allow</c>) or blocked (<c>block</c>).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mode")]
    public SpendControlsRestrictionMode? Mode { get; init; }

    /// <summary>
    /// The merchants to allow or block.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("merchants")]
    public IReadOnlyList<MerchantEntry>? Merchants { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(MerchantRestrictionsUpdate? other)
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
