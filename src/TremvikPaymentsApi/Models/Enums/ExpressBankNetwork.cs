using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

/// <summary>
/// The network that the transaction was processed on.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ExpressBankNetwork>))]
public sealed class ExpressBankNetwork : OpenStringEnum<ExpressBankNetwork>
{
    private ExpressBankNetwork(string value) : base(value)
    {
    }

    public static readonly ExpressBankNetwork Fednow = new("fednow");

    public static readonly ExpressBankNetwork Realtime = new("realtime");

    public TResult Match<TResult>(Func<TResult> onFednow, Func<TResult> onRealtime, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Fednow => onFednow(),
            _ when this == Realtime => onRealtime(),
            _ => otherwise(Value)
        };

    public void Match(Action onFednow, Action onRealtime, Action<string> otherwise)
    {
        if (this == Fednow) onFednow();
        else if (this == Realtime) onRealtime();
        else otherwise(Value);
    }
}
