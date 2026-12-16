using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

/// <summary>
/// Delivery speed options for card-credit payouts.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PushDeliverySpeed>))]
public sealed class PushDeliverySpeed : OpenStringEnum<PushDeliverySpeed>
{
    private PushDeliverySpeed(string value) : base(value)
    {
    }

    public static readonly PushDeliverySpeed Instant = new("instant");

    public static readonly PushDeliverySpeed Deferred = new("deferred");

    public TResult Match<TResult>(Func<TResult> onInstant, Func<TResult> onDeferred, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Instant => onInstant(),
            _ when this == Deferred => onDeferred(),
            _ => otherwise(Value)
        };

    public void Match(Action onInstant, Action onDeferred, Action<string> otherwise)
    {
        if (this == Instant) onInstant();
        else if (this == Deferred) onDeferred();
        else otherwise(Value);
    }
}
