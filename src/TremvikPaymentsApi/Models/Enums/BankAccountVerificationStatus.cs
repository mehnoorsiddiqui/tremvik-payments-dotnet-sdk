using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<BankAccountVerificationStatus>))]
public sealed class BankAccountVerificationStatus : OpenStringEnum<BankAccountVerificationStatus>
{
    private BankAccountVerificationStatus(string value) : base(value)
    {
    }

    public static readonly BankAccountVerificationStatus New = new("new");

    public static readonly BankAccountVerificationStatus SentCredit = new("sent-credit");

    public static readonly BankAccountVerificationStatus MaxAttemptsExceeded = new("max-attempts-exceeded");

    public static readonly BankAccountVerificationStatus Failed = new("failed");

    public static readonly BankAccountVerificationStatus Expired = new("expired");

    public static readonly BankAccountVerificationStatus Successful = new("successful");

    public TResult Match<TResult>(Func<TResult> onNew,
        Func<TResult> onSentCredit,
        Func<TResult> onMaxAttemptsExceeded,
        Func<TResult> onFailed,
        Func<TResult> onExpired,
        Func<TResult> onSuccessful,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == New => onNew(),
            _ when this == SentCredit => onSentCredit(),
            _ when this == MaxAttemptsExceeded => onMaxAttemptsExceeded(),
            _ when this == Failed => onFailed(),
            _ when this == Expired => onExpired(),
            _ when this == Successful => onSuccessful(),
            _ => otherwise(Value)
        };

    public void Match(Action onNew,
        Action onSentCredit,
        Action onMaxAttemptsExceeded,
        Action onFailed,
        Action onExpired,
        Action onSuccessful,
        Action<string> otherwise)
    {
        if (this == New) onNew();
        else if (this == SentCredit) onSentCredit();
        else if (this == MaxAttemptsExceeded) onMaxAttemptsExceeded();
        else if (this == Failed) onFailed();
        else if (this == Expired) onExpired();
        else if (this == Successful) onSuccessful();
        else otherwise(Value);
    }
}
