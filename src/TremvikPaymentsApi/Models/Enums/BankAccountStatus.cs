using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<BankAccountStatus>))]
public sealed class BankAccountStatus : OpenStringEnum<BankAccountStatus>
{
    private BankAccountStatus(string value) : base(value)
    {
    }

    public static readonly BankAccountStatus New = new("new");

    public static readonly BankAccountStatus Verified = new("verified");

    public static readonly BankAccountStatus VerificationFailed = new("verificationFailed");

    public static readonly BankAccountStatus Pending = new("pending");

    public static readonly BankAccountStatus Errored = new("errored");

    public TResult Match<TResult>(Func<TResult> onNew,
        Func<TResult> onVerified,
        Func<TResult> onVerificationFailed,
        Func<TResult> onPending,
        Func<TResult> onErrored,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == New => onNew(),
            _ when this == Verified => onVerified(),
            _ when this == VerificationFailed => onVerificationFailed(),
            _ when this == Pending => onPending(),
            _ when this == Errored => onErrored(),
            _ => otherwise(Value)
        };

    public void Match(Action onNew,
        Action onVerified,
        Action onVerificationFailed,
        Action onPending,
        Action onErrored,
        Action<string> otherwise)
    {
        if (this == New) onNew();
        else if (this == Verified) onVerified();
        else if (this == VerificationFailed) onVerificationFailed();
        else if (this == Pending) onPending();
        else if (this == Errored) onErrored();
        else otherwise(Value);
    }
}
