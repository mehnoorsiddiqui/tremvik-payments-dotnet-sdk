using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

/// <summary>
/// Status of the reader app.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ReaderAppStatus>))]
public sealed class ReaderAppStatus : OpenStringEnum<ReaderAppStatus>
{
    private ReaderAppStatus(string value) : base(value)
    {
    }

    public static readonly ReaderAppStatus Undefined = new("undefined");

    public static readonly ReaderAppStatus Pending = new("pending");

    public static readonly ReaderAppStatus Enabled = new("enabled");

    public static readonly ReaderAppStatus Disabled = new("disabled");

    public TResult Match<TResult>(Func<TResult> onUndefined,
        Func<TResult> onPending,
        Func<TResult> onEnabled,
        Func<TResult> onDisabled,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Undefined => onUndefined(),
            _ when this == Pending => onPending(),
            _ when this == Enabled => onEnabled(),
            _ when this == Disabled => onDisabled(),
            _ => otherwise(Value)
        };

    public void Match(Action onUndefined,
        Action onPending,
        Action onEnabled,
        Action onDisabled,
        Action<string> otherwise)
    {
        if (this == Undefined) onUndefined();
        else if (this == Pending) onPending();
        else if (this == Enabled) onEnabled();
        else if (this == Disabled) onDisabled();
        else otherwise(Value);
    }
}
