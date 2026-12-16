using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<PaymentEventAuthorizationStatus>))]
public sealed class PaymentEventAuthorizationStatus : OpenStringEnum<PaymentEventAuthorizationStatus>
{
    private PaymentEventAuthorizationStatus(string value) : base(value)
    {
    }

    public static readonly PaymentEventAuthorizationStatus Approved = new("approved");

    public static readonly PaymentEventAuthorizationStatus Declined = new("declined");

    public static readonly PaymentEventAuthorizationStatus Reversed = new("reversed");

    public TResult Match<TResult>(Func<TResult> onApproved,
        Func<TResult> onDeclined,
        Func<TResult> onReversed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Approved => onApproved(),
            _ when this == Declined => onDeclined(),
            _ when this == Reversed => onReversed(),
            _ => otherwise(Value)
        };

    public void Match(Action onApproved, Action onDeclined, Action onReversed, Action<string> otherwise)
    {
        if (this == Approved) onApproved();
        else if (this == Declined) onDeclined();
        else if (this == Reversed) onReversed();
        else otherwise(Value);
    }
}
