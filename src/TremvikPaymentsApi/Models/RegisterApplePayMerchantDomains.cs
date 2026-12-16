using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Extensions;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

public record RegisterApplePayMerchantDomains
{
    /// <summary>
    /// A UTF-8 string to display in the Buy button.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("displayName")]
    [MaxLength(64)]
    public string? DisplayName { get; init; }

    /// <summary>
    /// A unique list of fully-qualified, top-level or sub-domain names where you will accept Apple Pay.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("domains")]
    public IReadOnlyList<string>? Domains { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RegisterApplePayMerchantDomains? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DisplayName.ValueEquals(other.DisplayName)
            && Domains.ValueEquals(other.Domains)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DisplayName);
        hash.AddValue(Domains);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
