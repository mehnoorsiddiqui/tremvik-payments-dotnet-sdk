using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Extensions;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// Spend controls applied to an spend card, including velocity runtime state.
/// </summary>
public record IssuedControls
{
    /// <summary>
    /// Indicates if the card is single-use. If true, the card closes after the first authorization.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("singleUse")]
    public bool? SingleUse { get; init; }

    /// <summary>
    /// The spending limits per time interval, including current runtime state.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("velocityLimits")]
    public IReadOnlyList<IssuedVelocityLimit>? VelocityLimits { get; init; }

    /// <summary>
    /// Restricts card usage by merchant category. When not set, all categories are allowed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("merchantCategoryRestrictions")]
    public MerchantCategoryRestrictions? MerchantCategoryRestrictions { get; init; }

    /// <summary>
    /// Restricts card usage to specific merchants, independent of merchant category.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("merchantRestrictions")]
    public MerchantRestrictions? MerchantRestrictions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("allowedSchedule")]
    public AllowedSchedule? AllowedSchedule { get; init; }

    /// <summary>
    /// A spend cutoff date and time. When set, all authorizations after this datetime are declined regardless of other controls.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("expiresOn")]
    public DateTimeOffset? ExpiresOn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(IssuedControls? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SingleUse.ValueEquals(other.SingleUse)
            && VelocityLimits.ValueEquals(other.VelocityLimits)
            && MerchantCategoryRestrictions.ValueEquals(other.MerchantCategoryRestrictions)
            && MerchantRestrictions.ValueEquals(other.MerchantRestrictions)
            && AllowedSchedule.ValueEquals(other.AllowedSchedule)
            && ExpiresOn.ValueEquals(other.ExpiresOn)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SingleUse);
        hash.AddValue(VelocityLimits);
        hash.AddValue(MerchantCategoryRestrictions);
        hash.AddValue(MerchantRestrictions);
        hash.AddValue(AllowedSchedule);
        hash.AddValue(ExpiresOn);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
