using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

/// <summary>
/// The authentication method used for the Google Pay token.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AuthMethod>))]
public sealed class AuthMethod : OpenStringEnum<AuthMethod>
{
    private AuthMethod(string value) : base(value)
    {
    }

    public static readonly AuthMethod PanOnly = new("PAN_ONLY");

    public static readonly AuthMethod Cryptogram3Ds = new("CRYPTOGRAM_3DS");

    public TResult Match<TResult>(Func<TResult> onPanOnly,
        Func<TResult> onCryptogram3Ds,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == PanOnly => onPanOnly(),
            _ when this == Cryptogram3Ds => onCryptogram3Ds(),
            _ => otherwise(Value)
        };

    public void Match(Action onPanOnly, Action onCryptogram3Ds, Action<string> otherwise)
    {
        if (this == PanOnly) onPanOnly();
        else if (this == Cryptogram3Ds) onCryptogram3Ds();
        else otherwise(Value);
    }
}
