using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Extensions;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Models;

public record PushOptions
{
    /// <summary>
    /// Delivery speeds the recipient may choose from for <c>card-credit</c> and <c>apple-pay-credit</c>.
    /// Include <c>instant</c> to allow immediate delivery, <c>deferred</c> to allow delayed delivery, or both
    /// to let the recipient choose at checkout.
    /// </summary>
    [JsonPropertyName("allowedSpeeds")]
    [MinLength(1)]
    public required IReadOnlyList<PushDeliverySpeed> AllowedSpeeds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Delay before delivering a deferred payout. Required when <c>allowedSpeeds</c> includes <c>deferred</c>.
    /// Accepted values are <c>24h</c> or <c>48h</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deferredBy")]
    [RegularExpression("^(24h|48h)$")]
    public string? DeferredBy { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PushOptions? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AllowedSpeeds.ValueEquals(other.AllowedSpeeds)
            && DeferredBy.ValueEquals(other.DeferredBy)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AllowedSpeeds);
        hash.AddValue(DeferredBy);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
