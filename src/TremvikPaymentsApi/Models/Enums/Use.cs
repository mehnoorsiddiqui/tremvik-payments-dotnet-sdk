using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

/// <summary>
/// The intended use of the key. 'sig' for signature, 'enc' for encryption.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Use>))]
public sealed class Use : OpenStringEnum<Use>
{
    private Use(string value) : base(value)
    {
    }

    public static readonly Use Sig = new("sig");

    public static readonly Use Enc = new("enc");

    public TResult Match<TResult>(Func<TResult> onSig, Func<TResult> onEnc, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Sig => onSig(),
            _ when this == Enc => onEnc(),
            _ => otherwise(Value)
        };

    public void Match(Action onSig, Action onEnc, Action<string> otherwise)
    {
        if (this == Sig) onSig();
        else if (this == Enc) onEnc();
        else otherwise(Value);
    }
}
