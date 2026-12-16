using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

/// <summary>
/// The type of the card.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CardType>))]
public sealed class CardType : OpenStringEnum<CardType>
{
    private CardType(string value) : base(value)
    {
    }

    public static readonly CardType Debit = new("debit");

    public static readonly CardType Credit = new("credit");

    public static readonly CardType Prepaid = new("prepaid");

    public static readonly CardType Unknown = new("unknown");

    public TResult Match<TResult>(Func<TResult> onDebit,
        Func<TResult> onCredit,
        Func<TResult> onPrepaid,
        Func<TResult> onUnknown,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Debit => onDebit(),
            _ when this == Credit => onCredit(),
            _ when this == Prepaid => onPrepaid(),
            _ when this == Unknown => onUnknown(),
            _ => otherwise(Value)
        };

    public void Match(Action onDebit, Action onCredit, Action onPrepaid, Action onUnknown, Action<string> otherwise)
    {
        if (this == Debit) onDebit();
        else if (this == Credit) onCredit();
        else if (this == Prepaid) onPrepaid();
        else if (this == Unknown) onUnknown();
        else otherwise(Value);
    }
}
