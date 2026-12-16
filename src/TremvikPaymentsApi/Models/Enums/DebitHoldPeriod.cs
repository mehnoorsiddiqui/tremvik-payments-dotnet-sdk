using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

/// <summary>
/// An optional override of your default ACH hold period in banking days. The hold period must be longer than or equal to your default setting.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DebitHoldPeriod>))]
public sealed class DebitHoldPeriod : OpenStringEnum<DebitHoldPeriod>
{
    private DebitHoldPeriod(string value) : base(value)
    {
    }

    public static readonly DebitHoldPeriod NoHold = new("no-hold");

    public static readonly DebitHoldPeriod _1Day = new("1-day");

    public static readonly DebitHoldPeriod _2Days = new("2-days");

    public TResult Match<TResult>(Func<TResult> onNoHold,
        Func<TResult> on_1Day,
        Func<TResult> on_2Days,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == NoHold => onNoHold(),
            _ when this == _1Day => on_1Day(),
            _ when this == _2Days => on_2Days(),
            _ => otherwise(Value)
        };

    public void Match(Action onNoHold, Action on_1Day, Action on_2Days, Action<string> otherwise)
    {
        if (this == NoHold) onNoHold();
        else if (this == _1Day) on_1Day();
        else if (this == _2Days) on_2Days();
        else otherwise(Value);
    }
}
