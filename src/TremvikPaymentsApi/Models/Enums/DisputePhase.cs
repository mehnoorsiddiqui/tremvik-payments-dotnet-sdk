using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

/// <summary>
/// The phase of a dispute within the dispute lifecycle.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DisputePhase>))]
public sealed class DisputePhase : OpenStringEnum<DisputePhase>
{
    private DisputePhase(string value) : base(value)
    {
    }

    public static readonly DisputePhase PreDispute = new("pre-dispute");

    public static readonly DisputePhase Inquiry = new("inquiry");

    public static readonly DisputePhase Chargeback = new("chargeback");

    public static readonly DisputePhase Unknown = new("unknown");

    public TResult Match<TResult>(Func<TResult> onPreDispute,
        Func<TResult> onInquiry,
        Func<TResult> onChargeback,
        Func<TResult> onUnknown,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == PreDispute => onPreDispute(),
            _ when this == Inquiry => onInquiry(),
            _ when this == Chargeback => onChargeback(),
            _ when this == Unknown => onUnknown(),
            _ => otherwise(Value)
        };

    public void Match(Action onPreDispute,
        Action onInquiry,
        Action onChargeback,
        Action onUnknown,
        Action<string> otherwise)
    {
        if (this == PreDispute) onPreDispute();
        else if (this == Inquiry) onInquiry();
        else if (this == Chargeback) onChargeback();
        else if (this == Unknown) onUnknown();
        else otherwise(Value);
    }
}
