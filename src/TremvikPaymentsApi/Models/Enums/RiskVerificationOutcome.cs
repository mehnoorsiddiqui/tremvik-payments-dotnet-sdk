using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

/// <summary>
/// The outcome of a bank account risk-verification attempt.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RiskVerificationOutcome>))]
public sealed class RiskVerificationOutcome : OpenStringEnum<RiskVerificationOutcome>
{
    private RiskVerificationOutcome(string value) : base(value)
    {
    }

    public static readonly RiskVerificationOutcome NotAttempted = new("notAttempted");

    public static readonly RiskVerificationOutcome Success = new("success");

    public static readonly RiskVerificationOutcome Inconclusive = new("inconclusive");

    public static readonly RiskVerificationOutcome Decline = new("decline");

    public TResult Match<TResult>(Func<TResult> onNotAttempted,
        Func<TResult> onSuccess,
        Func<TResult> onInconclusive,
        Func<TResult> onDecline,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == NotAttempted => onNotAttempted(),
            _ when this == Success => onSuccess(),
            _ when this == Inconclusive => onInconclusive(),
            _ when this == Decline => onDecline(),
            _ => otherwise(Value)
        };

    public void Match(Action onNotAttempted,
        Action onSuccess,
        Action onInconclusive,
        Action onDecline,
        Action<string> otherwise)
    {
        if (this == NotAttempted) onNotAttempted();
        else if (this == Success) onSuccess();
        else if (this == Inconclusive) onInconclusive();
        else if (this == Decline) onDecline();
        else otherwise(Value);
    }
}
