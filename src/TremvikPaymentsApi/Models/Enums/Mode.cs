using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

/// <summary>
/// The operating mode for an account.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Mode>))]
public sealed class Mode : OpenStringEnum<Mode>
{
    private Mode(string value) : base(value)
    {
    }

    public static readonly Mode Sandbox = new("sandbox");

    public static readonly Mode Production = new("production");

    public TResult Match<TResult>(Func<TResult> onSandbox,
        Func<TResult> onProduction,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Sandbox => onSandbox(),
            _ when this == Production => onProduction(),
            _ => otherwise(Value)
        };

    public void Match(Action onSandbox, Action onProduction, Action<string> otherwise)
    {
        if (this == Sandbox) onSandbox();
        else if (this == Production) onProduction();
        else otherwise(Value);
    }
}
