using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<TrialDepositStatus>))]
public sealed class TrialDepositStatus : OpenStringEnum<TrialDepositStatus>
{
    private TrialDepositStatus(string value) : base(value)
    {
    }

    public static readonly TrialDepositStatus Verified = new("verified");

    public TResult Match<TResult>(Func<TResult> onVerified, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Verified => onVerified(),
            _ => otherwise(Value)
        };

    public void Match(Action onVerified, Action<string> otherwise)
    {
        if (this == Verified) onVerified();
        else otherwise(Value);
    }
}
