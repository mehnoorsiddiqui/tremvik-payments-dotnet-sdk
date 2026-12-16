using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Extensions;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

public record UpdateApplePayMerchantDomains
{
    /// <summary>
    /// A unique list of fully-qualified, top-level or sub-domain names to add.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("addDomains")]
    public IReadOnlyList<string>? AddDomains { get; init; }

    /// <summary>
    /// A unique list of fully-qualified, top-level or sub-domain names to remove.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("removeDomains")]
    public IReadOnlyList<string>? RemoveDomains { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UpdateApplePayMerchantDomains? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AddDomains.ValueEquals(other.AddDomains)
            && RemoveDomains.ValueEquals(other.RemoveDomains)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AddDomains);
        hash.AddValue(RemoveDomains);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
