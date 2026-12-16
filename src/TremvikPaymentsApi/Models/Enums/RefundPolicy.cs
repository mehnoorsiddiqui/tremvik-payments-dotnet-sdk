using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<RefundPolicy>))]
public sealed class RefundPolicy : OpenStringEnum<RefundPolicy>
{
    private RefundPolicy(string value) : base(value)
    {
    }

    public static readonly RefundPolicy ConditionalRefund = new("conditional-refund");

    public static readonly RefundPolicy CustomPolicy = new("custom-policy");

    public static readonly RefundPolicy EventBasedPolicy = new("event-based-policy");

    public static readonly RefundPolicy FullRefundExtendedWindow = new("full-refund-extended-window");

    public static readonly RefundPolicy FullRefundWithin30Days = new("full-refund-within-30-days");

    public static readonly RefundPolicy NoRefunds = new("no-refunds");

    public static readonly RefundPolicy PartialRefund = new("partial-refund");

    public static readonly RefundPolicy ProratedRefund = new("prorated-refund");

    public static readonly RefundPolicy StoreCreditOnly = new("store-credit-only");

    public TResult Match<TResult>(Func<TResult> onConditionalRefund,
        Func<TResult> onCustomPolicy,
        Func<TResult> onEventBasedPolicy,
        Func<TResult> onFullRefundExtendedWindow,
        Func<TResult> onFullRefundWithin30Days,
        Func<TResult> onNoRefunds,
        Func<TResult> onPartialRefund,
        Func<TResult> onProratedRefund,
        Func<TResult> onStoreCreditOnly,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ConditionalRefund => onConditionalRefund(),
            _ when this == CustomPolicy => onCustomPolicy(),
            _ when this == EventBasedPolicy => onEventBasedPolicy(),
            _ when this == FullRefundExtendedWindow => onFullRefundExtendedWindow(),
            _ when this == FullRefundWithin30Days => onFullRefundWithin30Days(),
            _ when this == NoRefunds => onNoRefunds(),
            _ when this == PartialRefund => onPartialRefund(),
            _ when this == ProratedRefund => onProratedRefund(),
            _ when this == StoreCreditOnly => onStoreCreditOnly(),
            _ => otherwise(Value)
        };

    public void Match(Action onConditionalRefund,
        Action onCustomPolicy,
        Action onEventBasedPolicy,
        Action onFullRefundExtendedWindow,
        Action onFullRefundWithin30Days,
        Action onNoRefunds,
        Action onPartialRefund,
        Action onProratedRefund,
        Action onStoreCreditOnly,
        Action<string> otherwise)
    {
        if (this == ConditionalRefund) onConditionalRefund();
        else if (this == CustomPolicy) onCustomPolicy();
        else if (this == EventBasedPolicy) onEventBasedPolicy();
        else if (this == FullRefundExtendedWindow) onFullRefundExtendedWindow();
        else if (this == FullRefundWithin30Days) onFullRefundWithin30Days();
        else if (this == NoRefunds) onNoRefunds();
        else if (this == PartialRefund) onPartialRefund();
        else if (this == ProratedRefund) onProratedRefund();
        else if (this == StoreCreditOnly) onStoreCreditOnly();
        else otherwise(Value);
    }
}
