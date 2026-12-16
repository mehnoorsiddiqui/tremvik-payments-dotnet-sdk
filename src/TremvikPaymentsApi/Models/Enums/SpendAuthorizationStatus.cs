using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

/// <summary>
/// Status of a card program authorization.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SpendAuthorizationStatus>))]
public sealed class SpendAuthorizationStatus : OpenStringEnum<SpendAuthorizationStatus>
{
    private SpendAuthorizationStatus(string value) : base(value)
    {
    }

    public static readonly SpendAuthorizationStatus Pending = new("pending");

    public static readonly SpendAuthorizationStatus Declined = new("declined");

    public static readonly SpendAuthorizationStatus Canceled = new("canceled");

    public static readonly SpendAuthorizationStatus Cleared = new("cleared");

    public static readonly SpendAuthorizationStatus Expired = new("expired");

    public TResult Match<TResult>(Func<TResult> onPending,
        Func<TResult> onDeclined,
        Func<TResult> onCanceled,
        Func<TResult> onCleared,
        Func<TResult> onExpired,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pending => onPending(),
            _ when this == Declined => onDeclined(),
            _ when this == Canceled => onCanceled(),
            _ when this == Cleared => onCleared(),
            _ when this == Expired => onExpired(),
            _ => otherwise(Value)
        };

    public void Match(Action onPending,
        Action onDeclined,
        Action onCanceled,
        Action onCleared,
        Action onExpired,
        Action<string> otherwise)
    {
        if (this == Pending) onPending();
        else if (this == Declined) onDeclined();
        else if (this == Canceled) onCanceled();
        else if (this == Cleared) onCleared();
        else if (this == Expired) onExpired();
        else otherwise(Value);
    }
}
