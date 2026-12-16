using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

/// <summary>
/// The funding source of the card. One of CREDIT, DEBIT, PREPAID, or UNKNOWN.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CardFundingSource>))]
public sealed class CardFundingSource : OpenStringEnum<CardFundingSource>
{
    private CardFundingSource(string value) : base(value)
    {
    }

    public static readonly CardFundingSource Credit = new("CREDIT");

    public static readonly CardFundingSource Debit = new("DEBIT");

    public static readonly CardFundingSource Prepaid = new("PREPAID");

    public static readonly CardFundingSource Unknown = new("UNKNOWN");

    public TResult Match<TResult>(Func<TResult> onCredit,
        Func<TResult> onDebit,
        Func<TResult> onPrepaid,
        Func<TResult> onUnknown,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Credit => onCredit(),
            _ when this == Debit => onDebit(),
            _ when this == Prepaid => onPrepaid(),
            _ when this == Unknown => onUnknown(),
            _ => otherwise(Value)
        };

    public void Match(Action onCredit, Action onDebit, Action onPrepaid, Action onUnknown, Action<string> otherwise)
    {
        if (this == Credit) onCredit();
        else if (this == Debit) onDebit();
        else if (this == Prepaid) onPrepaid();
        else if (this == Unknown) onUnknown();
        else otherwise(Value);
    }
}
