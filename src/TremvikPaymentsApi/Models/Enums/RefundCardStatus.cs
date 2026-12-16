using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

/// <summary>
/// State of the card side of a refund.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RefundCardStatus>))]
public sealed class RefundCardStatus : OpenStringEnum<RefundCardStatus>
{
    private RefundCardStatus(string value) : base(value)
    {
    }

    public static readonly RefundCardStatus Initiated = new("initiated");

    public static readonly RefundCardStatus Confirmed = new("confirmed");

    public static readonly RefundCardStatus Settled = new("settled");

    public static readonly RefundCardStatus Failed = new("failed");

    public static readonly RefundCardStatus Completed = new("completed");

    public static readonly RefundCardStatus ClearedExternally = new("cleared-externally");

    public TResult Match<TResult>(Func<TResult> onInitiated,
        Func<TResult> onConfirmed,
        Func<TResult> onSettled,
        Func<TResult> onFailed,
        Func<TResult> onCompleted,
        Func<TResult> onClearedExternally,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Initiated => onInitiated(),
            _ when this == Confirmed => onConfirmed(),
            _ when this == Settled => onSettled(),
            _ when this == Failed => onFailed(),
            _ when this == Completed => onCompleted(),
            _ when this == ClearedExternally => onClearedExternally(),
            _ => otherwise(Value)
        };

    public void Match(Action onInitiated,
        Action onConfirmed,
        Action onSettled,
        Action onFailed,
        Action onCompleted,
        Action onClearedExternally,
        Action<string> otherwise)
    {
        if (this == Initiated) onInitiated();
        else if (this == Confirmed) onConfirmed();
        else if (this == Settled) onSettled();
        else if (this == Failed) onFailed();
        else if (this == Completed) onCompleted();
        else if (this == ClearedExternally) onClearedExternally();
        else otherwise(Value);
    }
}
