using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Extensions;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Models;

public record InvoiceNotificationRateLimitedErrorError
{
    /// <summary>
    /// A description of the rate limit error.
    /// </summary>
    [JsonPropertyName("error")]
    public required string Error
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The requested channels that are rate limited.
    /// </summary>
    [JsonPropertyName("limitedChannels")]
    public required IReadOnlyList<InvoiceNotificationLimitedChannel> LimitedChannels
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The requested channels that are not rate limited and can be sent in a new request.
    /// </summary>
    [JsonPropertyName("availableChannels")]
    public required IReadOnlyList<NotificationChannel> AvailableChannels
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(InvoiceNotificationRateLimitedErrorError? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Error.ValueEquals(other.Error)
            && LimitedChannels.ValueEquals(other.LimitedChannels)
            && AvailableChannels.ValueEquals(other.AvailableChannels)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Error);
        hash.AddValue(LimitedChannels);
        hash.AddValue(AvailableChannels);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
