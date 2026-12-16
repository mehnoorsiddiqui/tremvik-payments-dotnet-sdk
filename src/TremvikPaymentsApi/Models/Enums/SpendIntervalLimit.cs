using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

/// <summary>
/// Specifies the time frame for a velocity limit. <c>per-transaction</c> applies to each individual authorization and never resets. Time-based intervals (where supported) reset at midnight ET.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SpendIntervalLimit>))]
public sealed class SpendIntervalLimit : OpenStringEnum<SpendIntervalLimit>
{
    private SpendIntervalLimit(string value) : base(value)
    {
    }

    public static readonly SpendIntervalLimit PerTransaction = new("per-transaction");

    public static readonly SpendIntervalLimit Daily = new("daily");

    public static readonly SpendIntervalLimit Weekly = new("weekly");

    public static readonly SpendIntervalLimit Monthly = new("monthly");

    public TResult Match<TResult>(Func<TResult> onPerTransaction,
        Func<TResult> onDaily,
        Func<TResult> onWeekly,
        Func<TResult> onMonthly,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == PerTransaction => onPerTransaction(),
            _ when this == Daily => onDaily(),
            _ when this == Weekly => onWeekly(),
            _ when this == Monthly => onMonthly(),
            _ => otherwise(Value)
        };

    public void Match(Action onPerTransaction,
        Action onDaily,
        Action onWeekly,
        Action onMonthly,
        Action<string> otherwise)
    {
        if (this == PerTransaction) onPerTransaction();
        else if (this == Daily) onDaily();
        else if (this == Weekly) onWeekly();
        else if (this == Monthly) onMonthly();
        else otherwise(Value);
    }
}
