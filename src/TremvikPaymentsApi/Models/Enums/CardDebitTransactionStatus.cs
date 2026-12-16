using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

/// <summary>
/// Status of a card-debit transaction.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CardDebitTransactionStatus>))]
public sealed class CardDebitTransactionStatus : OpenStringEnum<CardDebitTransactionStatus>
{
    private CardDebitTransactionStatus(string value) : base(value)
    {
    }

    public static readonly CardDebitTransactionStatus Initiated = new("initiated");

    public static readonly CardDebitTransactionStatus Failed = new("failed");

    public static readonly CardDebitTransactionStatus Completed = new("completed");

    public TResult Match<TResult>(Func<TResult> onInitiated,
        Func<TResult> onFailed,
        Func<TResult> onCompleted,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Initiated => onInitiated(),
            _ when this == Failed => onFailed(),
            _ when this == Completed => onCompleted(),
            _ => otherwise(Value)
        };

    public void Match(Action onInitiated, Action onFailed, Action onCompleted, Action<string> otherwise)
    {
        if (this == Initiated) onInitiated();
        else if (this == Failed) onFailed();
        else if (this == Completed) onCompleted();
        else otherwise(Value);
    }
}
