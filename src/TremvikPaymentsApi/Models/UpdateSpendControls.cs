using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Extensions;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// Each field replaces the entire corresponding value.
/// </summary>
public record UpdateSpendControls
{
    /// <summary>
    /// Replaces the entire set of velocity limits. Send an empty array to clear all limits.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("velocityLimits")]
    public IReadOnlyList<SpendVelocityLimit>? VelocityLimits { get; init; }

    /// <summary>
    /// Restricts card usage by merchant category. Set to <c>null</c> to remove all category restrictions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("merchantCategoryRestrictions")]
    public MerchantCategoryRestrictionsUpdate? MerchantCategoryRestrictions { get; init; }

    /// <summary>
    /// Restricts card usage to specific merchants, independent of merchant category. Set to <c>null</c> to remove merchant restrictions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("merchantRestrictions")]
    public MerchantRestrictionsUpdate? MerchantRestrictions { get; init; }

    /// <summary>
    /// Limits card usage to specific days and times. Set to <c>null</c> to remove all schedule restrictions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("allowedSchedule")]
    public AllowedScheduleUpdate? AllowedSchedule { get; init; }

    /// <summary>
    /// A spend cutoff date and time. Set to <c>null</c> to remove the spend cutoff.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("expiresOn")]
    public DateTimeOffset? ExpiresOn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UpdateSpendControls? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return VelocityLimits.ValueEquals(other.VelocityLimits)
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
        hash.AddValue(VelocityLimits);
        hash.AddValue(MerchantCategoryRestrictions);
        hash.AddValue(MerchantRestrictions);
        hash.AddValue(AllowedSchedule);
        hash.AddValue(ExpiresOn);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
