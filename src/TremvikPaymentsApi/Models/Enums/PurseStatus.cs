using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

/// <summary>
/// Status of a purse.
///   - <c>active</c>: The purse is available for use and has an enabled payment method.
///   - <c>closed</c>: The purse is no longer active and the corresponding payment method has been disabled.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PurseStatus>))]
public sealed class PurseStatus : OpenStringEnum<PurseStatus>
{
    private PurseStatus(string value) : base(value)
    {
    }

    public static readonly PurseStatus Active = new("active");

    public static readonly PurseStatus Closed = new("closed");

    public TResult Match<TResult>(Func<TResult> onActive, Func<TResult> onClosed, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Closed => onClosed(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive, Action onClosed, Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Closed) onClosed();
        else otherwise(Value);
    }
}
