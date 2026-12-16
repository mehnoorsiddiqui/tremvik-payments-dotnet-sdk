using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

/// <summary>
/// The type of event that occurred on the card.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SpendCardEventType>))]
public sealed class SpendCardEventType : OpenStringEnum<SpendCardEventType>
{
    private SpendCardEventType(string value) : base(value)
    {
    }

    public static readonly SpendCardEventType Authorization = new("authorization");

    public static readonly SpendCardEventType Reversal = new("reversal");

    public static readonly SpendCardEventType AuthorizationAdvice = new("authorization-advice");

    public static readonly SpendCardEventType AuthorizationExpiration = new("authorization-expiration");

    public static readonly SpendCardEventType AuthorizationIncremental = new("authorization-incremental");

    public static readonly SpendCardEventType Clearing = new("clearing");

    public TResult Match<TResult>(Func<TResult> onAuthorization,
        Func<TResult> onReversal,
        Func<TResult> onAuthorizationAdvice,
        Func<TResult> onAuthorizationExpiration,
        Func<TResult> onAuthorizationIncremental,
        Func<TResult> onClearing,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Authorization => onAuthorization(),
            _ when this == Reversal => onReversal(),
            _ when this == AuthorizationAdvice => onAuthorizationAdvice(),
            _ when this == AuthorizationExpiration => onAuthorizationExpiration(),
            _ when this == AuthorizationIncremental => onAuthorizationIncremental(),
            _ when this == Clearing => onClearing(),
            _ => otherwise(Value)
        };

    public void Match(Action onAuthorization,
        Action onReversal,
        Action onAuthorizationAdvice,
        Action onAuthorizationExpiration,
        Action onAuthorizationIncremental,
        Action onClearing,
        Action<string> otherwise)
    {
        if (this == Authorization) onAuthorization();
        else if (this == Reversal) onReversal();
        else if (this == AuthorizationAdvice) onAuthorizationAdvice();
        else if (this == AuthorizationExpiration) onAuthorizationExpiration();
        else if (this == AuthorizationIncremental) onAuthorizationIncremental();
        else if (this == Clearing) onClearing();
        else otherwise(Value);
    }
}
