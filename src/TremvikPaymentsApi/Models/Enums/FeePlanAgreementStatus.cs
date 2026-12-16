using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<FeePlanAgreementStatus>))]
public sealed class FeePlanAgreementStatus : OpenStringEnum<FeePlanAgreementStatus>
{
    private FeePlanAgreementStatus(string value) : base(value)
    {
    }

    public static readonly FeePlanAgreementStatus Active = new("active");

    public static readonly FeePlanAgreementStatus Terminated = new("terminated");

    public TResult Match<TResult>(Func<TResult> onActive,
        Func<TResult> onTerminated,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Terminated => onTerminated(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive, Action onTerminated, Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Terminated) onTerminated();
        else otherwise(Value);
    }
}
