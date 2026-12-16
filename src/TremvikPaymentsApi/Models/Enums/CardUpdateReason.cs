using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

/// <summary>
/// The results of the card update request.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CardUpdateReason>))]
public sealed class CardUpdateReason : OpenStringEnum<CardUpdateReason>
{
    private CardUpdateReason(string value) : base(value)
    {
    }

    public static readonly CardUpdateReason Unspecified = new("unspecified");

    public static readonly CardUpdateReason AccountClosed = new("account-closed");

    public static readonly CardUpdateReason ContactCardholder = new("contact-cardholder");

    public static readonly CardUpdateReason ExpirationUpdate = new("expiration-update");

    public static readonly CardUpdateReason NoChange = new("no-change");

    public static readonly CardUpdateReason NoMatch = new("no-match");

    public static readonly CardUpdateReason NumberUpdate = new("number-update");

    public TResult Match<TResult>(Func<TResult> onUnspecified,
        Func<TResult> onAccountClosed,
        Func<TResult> onContactCardholder,
        Func<TResult> onExpirationUpdate,
        Func<TResult> onNoChange,
        Func<TResult> onNoMatch,
        Func<TResult> onNumberUpdate,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Unspecified => onUnspecified(),
            _ when this == AccountClosed => onAccountClosed(),
            _ when this == ContactCardholder => onContactCardholder(),
            _ when this == ExpirationUpdate => onExpirationUpdate(),
            _ when this == NoChange => onNoChange(),
            _ when this == NoMatch => onNoMatch(),
            _ when this == NumberUpdate => onNumberUpdate(),
            _ => otherwise(Value)
        };

    public void Match(Action onUnspecified,
        Action onAccountClosed,
        Action onContactCardholder,
        Action onExpirationUpdate,
        Action onNoChange,
        Action onNoMatch,
        Action onNumberUpdate,
        Action<string> otherwise)
    {
        if (this == Unspecified) onUnspecified();
        else if (this == AccountClosed) onAccountClosed();
        else if (this == ContactCardholder) onContactCardholder();
        else if (this == ExpirationUpdate) onExpirationUpdate();
        else if (this == NoChange) onNoChange();
        else if (this == NoMatch) onNoMatch();
        else if (this == NumberUpdate) onNumberUpdate();
        else otherwise(Value);
    }
}
