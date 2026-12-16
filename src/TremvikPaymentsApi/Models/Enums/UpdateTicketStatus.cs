using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<UpdateTicketStatus>))]
public sealed class UpdateTicketStatus : OpenStringEnum<UpdateTicketStatus>
{
    private UpdateTicketStatus(string value) : base(value)
    {
    }

    public static readonly UpdateTicketStatus Closed = new("closed");

    public TResult Match<TResult>(Func<TResult> onClosed, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Closed => onClosed(),
            _ => otherwise(Value)
        };

    public void Match(Action onClosed, Action<string> otherwise)
    {
        if (this == Closed) onClosed();
        else otherwise(Value);
    }
}
