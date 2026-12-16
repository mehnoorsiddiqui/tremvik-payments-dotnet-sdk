using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

/// <summary>
/// The type of client requesting an OAuth2 token. Short codes are accepted as aliases for the corresponding client types.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<OAuth2ClientType>))]
public sealed class OAuth2ClientType : OpenStringEnum<OAuth2ClientType>
{
    private OAuth2ClientType(string value) : base(value)
    {
    }

    public static readonly OAuth2ClientType Web = new("web");

    public static readonly OAuth2ClientType Device = new("device");

    public static readonly OAuth2ClientType Service = new("service");

    public static readonly OAuth2ClientType W = new("w");

    public static readonly OAuth2ClientType D = new("d");

    public static readonly OAuth2ClientType S = new("s");

    public TResult Match<TResult>(Func<TResult> onWeb,
        Func<TResult> onDevice,
        Func<TResult> onService,
        Func<TResult> onW,
        Func<TResult> onD,
        Func<TResult> onS,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Web => onWeb(),
            _ when this == Device => onDevice(),
            _ when this == Service => onService(),
            _ when this == W => onW(),
            _ when this == D => onD(),
            _ when this == S => onS(),
            _ => otherwise(Value)
        };

    public void Match(Action onWeb,
        Action onDevice,
        Action onService,
        Action onW,
        Action onD,
        Action onS,
        Action<string> otherwise)
    {
        if (this == Web) onWeb();
        else if (this == Device) onDevice();
        else if (this == Service) onService();
        else if (this == W) onW();
        else if (this == D) onD();
        else if (this == S) onS();
        else otherwise(Value);
    }
}
