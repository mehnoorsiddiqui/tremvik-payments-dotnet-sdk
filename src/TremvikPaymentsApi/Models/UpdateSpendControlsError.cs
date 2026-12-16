using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Extensions;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

public record UpdateSpendControlsError
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("velocityLimits")]
    public IReadOnlyDictionary<string, SpendVelocityLimitError>? VelocityLimits
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("merchantCategoryRestrictions")]
    public MerchantCategoryRestrictionsError? MerchantCategoryRestrictions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("merchantRestrictions")]
    public MerchantRestrictionsError? MerchantRestrictions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("allowedSchedule")]
    public AllowedScheduleError? AllowedSchedule { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("expiresOn")]
    public string? ExpiresOn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UpdateSpendControlsError? other)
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
