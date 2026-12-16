using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

/// <summary>
/// Specifies the nature and initiator of a transaction.
/// <para>
/// Crucial for recurring and merchant-initiated transactions as per card scheme rules.
/// Omit for customer-initiated e-commerce transactions.
/// </para>
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TransactionSource>))]
public sealed class TransactionSource : OpenStringEnum<TransactionSource>
{
    private TransactionSource(string value) : base(value)
    {
    }

    public static readonly TransactionSource FirstRecurring = new("first-recurring");

    public static readonly TransactionSource Recurring = new("recurring");

    public static readonly TransactionSource Unscheduled = new("unscheduled");

    public TResult Match<TResult>(Func<TResult> onFirstRecurring,
        Func<TResult> onRecurring,
        Func<TResult> onUnscheduled,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == FirstRecurring => onFirstRecurring(),
            _ when this == Recurring => onRecurring(),
            _ when this == Unscheduled => onUnscheduled(),
            _ => otherwise(Value)
        };

    public void Match(Action onFirstRecurring, Action onRecurring, Action onUnscheduled, Action<string> otherwise)
    {
        if (this == FirstRecurring) onFirstRecurring();
        else if (this == Recurring) onRecurring();
        else if (this == Unscheduled) onUnscheduled();
        else otherwise(Value);
    }
}
