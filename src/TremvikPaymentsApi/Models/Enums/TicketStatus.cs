using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<TicketStatus>))]
public sealed class TicketStatus : OpenStringEnum<TicketStatus>
{
    private TicketStatus(string value) : base(value)
    {
    }

    public static readonly TicketStatus New = new("new");

    public static readonly TicketStatus InProgress = new("in-progress");

    public static readonly TicketStatus OnHold = new("on-hold");

    public static readonly TicketStatus Closed = new("closed");

    public TResult Match<TResult>(Func<TResult> onNew,
        Func<TResult> onInProgress,
        Func<TResult> onOnHold,
        Func<TResult> onClosed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == New => onNew(),
            _ when this == InProgress => onInProgress(),
            _ when this == OnHold => onOnHold(),
            _ when this == Closed => onClosed(),
            _ => otherwise(Value)
        };

    public void Match(Action onNew, Action onInProgress, Action onOnHold, Action onClosed, Action<string> otherwise)
    {
        if (this == New) onNew();
        else if (this == InProgress) onInProgress();
        else if (this == OnHold) onOnHold();
        else if (this == Closed) onClosed();
        else otherwise(Value);
    }
}
