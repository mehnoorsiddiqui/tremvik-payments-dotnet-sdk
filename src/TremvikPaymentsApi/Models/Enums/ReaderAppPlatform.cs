using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

/// <summary>
/// Platform of the reader app.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ReaderAppPlatform>))]
public sealed class ReaderAppPlatform : OpenStringEnum<ReaderAppPlatform>
{
    private ReaderAppPlatform(string value) : base(value)
    {
    }

    public static readonly ReaderAppPlatform Undefined = new("undefined");

    public static readonly ReaderAppPlatform Ios = new("ios");

    public static readonly ReaderAppPlatform Android = new("android");

    public TResult Match<TResult>(Func<TResult> onUndefined,
        Func<TResult> onIos,
        Func<TResult> onAndroid,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Undefined => onUndefined(),
            _ when this == Ios => onIos(),
            _ when this == Android => onAndroid(),
            _ => otherwise(Value)
        };

    public void Match(Action onUndefined, Action onIos, Action onAndroid, Action<string> otherwise)
    {
        if (this == Undefined) onUndefined();
        else if (this == Ios) onIos();
        else if (this == Android) onAndroid();
        else otherwise(Value);
    }
}
