using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<BankAccountVerificationMethod>))]
public sealed class BankAccountVerificationMethod : OpenStringEnum<BankAccountVerificationMethod>
{
    private BankAccountVerificationMethod(string value) : base(value)
    {
    }

    public static readonly BankAccountVerificationMethod Instant = new("instant");

    public static readonly BankAccountVerificationMethod Ach = new("ach");

    public TResult Match<TResult>(Func<TResult> onInstant, Func<TResult> onAch, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Instant => onInstant(),
            _ when this == Ach => onAch(),
            _ => otherwise(Value)
        };

    public void Match(Action onInstant, Action onAch, Action<string> otherwise)
    {
        if (this == Instant) onInstant();
        else if (this == Ach) onAch();
        else otherwise(Value);
    }
}
