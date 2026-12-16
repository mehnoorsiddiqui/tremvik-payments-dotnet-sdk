using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<FulfillmentTimeframe>))]
public sealed class FulfillmentTimeframe : OpenStringEnum<FulfillmentTimeframe>
{
    private FulfillmentTimeframe(string value) : base(value)
    {
    }

    public static readonly FulfillmentTimeframe Immediate = new("immediate");

    public static readonly FulfillmentTimeframe Other = new("other");

    public static readonly FulfillmentTimeframe Over30Days = new("over-30-days");

    public static readonly FulfillmentTimeframe PreOrder = new("pre-order");

    public static readonly FulfillmentTimeframe RecurringSchedule = new("recurring-schedule");

    public static readonly FulfillmentTimeframe ScheduledEvent = new("scheduled-event");

    public static readonly FulfillmentTimeframe Within30Days = new("within-30-days");

    public static readonly FulfillmentTimeframe Within7Days = new("within-7-days");

    public TResult Match<TResult>(Func<TResult> onImmediate,
        Func<TResult> onOther,
        Func<TResult> onOver30Days,
        Func<TResult> onPreOrder,
        Func<TResult> onRecurringSchedule,
        Func<TResult> onScheduledEvent,
        Func<TResult> onWithin30Days,
        Func<TResult> onWithin7Days,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Immediate => onImmediate(),
            _ when this == Other => onOther(),
            _ when this == Over30Days => onOver30Days(),
            _ when this == PreOrder => onPreOrder(),
            _ when this == RecurringSchedule => onRecurringSchedule(),
            _ when this == ScheduledEvent => onScheduledEvent(),
            _ when this == Within30Days => onWithin30Days(),
            _ when this == Within7Days => onWithin7Days(),
            _ => otherwise(Value)
        };

    public void Match(Action onImmediate,
        Action onOther,
        Action onOver30Days,
        Action onPreOrder,
        Action onRecurringSchedule,
        Action onScheduledEvent,
        Action onWithin30Days,
        Action onWithin7Days,
        Action<string> otherwise)
    {
        if (this == Immediate) onImmediate();
        else if (this == Other) onOther();
        else if (this == Over30Days) onOver30Days();
        else if (this == PreOrder) onPreOrder();
        else if (this == RecurringSchedule) onRecurringSchedule();
        else if (this == ScheduledEvent) onScheduledEvent();
        else if (this == Within30Days) onWithin30Days();
        else if (this == Within7Days) onWithin7Days();
        else otherwise(Value);
    }
}
