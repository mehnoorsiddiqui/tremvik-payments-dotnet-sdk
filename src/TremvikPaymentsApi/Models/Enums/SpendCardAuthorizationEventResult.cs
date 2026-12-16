using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

/// <summary>
/// The result of an event.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SpendCardAuthorizationEventResult>))]
public sealed class SpendCardAuthorizationEventResult : OpenStringEnum<SpendCardAuthorizationEventResult>
{
    private SpendCardAuthorizationEventResult(string value) : base(value)
    {
    }

    public static readonly SpendCardAuthorizationEventResult Approved = new("approved");

    public static readonly SpendCardAuthorizationEventResult Declined = new("declined");

    public static readonly SpendCardAuthorizationEventResult Processed = new("processed");

    public TResult Match<TResult>(Func<TResult> onApproved,
        Func<TResult> onDeclined,
        Func<TResult> onProcessed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Approved => onApproved(),
            _ when this == Declined => onDeclined(),
            _ when this == Processed => onProcessed(),
            _ => otherwise(Value)
        };

    public void Match(Action onApproved, Action onDeclined, Action onProcessed, Action<string> otherwise)
    {
        if (this == Approved) onApproved();
        else if (this == Declined) onDeclined();
        else if (this == Processed) onProcessed();
        else otherwise(Value);
    }
}
