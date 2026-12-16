using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

/// <summary>
/// When funds for a <c>card-payment</c> payment are captured.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CaptureMethod>))]
public sealed class CaptureMethod : OpenStringEnum<CaptureMethod>
{
    private CaptureMethod(string value) : base(value)
    {
    }

    public static readonly CaptureMethod Automatic = new("automatic");

    public static readonly CaptureMethod Manual = new("manual");

    public TResult Match<TResult>(Func<TResult> onAutomatic, Func<TResult> onManual, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Automatic => onAutomatic(),
            _ when this == Manual => onManual(),
            _ => otherwise(Value)
        };

    public void Match(Action onAutomatic, Action onManual, Action<string> otherwise)
    {
        if (this == Automatic) onAutomatic();
        else if (this == Manual) onManual();
        else otherwise(Value);
    }
}
