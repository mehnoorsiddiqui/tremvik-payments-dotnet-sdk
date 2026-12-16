using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

/// <summary>
/// Code used to identify the ACH authorization method.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SecCode>))]
public sealed class SecCode : OpenStringEnum<SecCode>
{
    private SecCode(string value) : base(value)
    {
    }

    public static readonly SecCode Web = new("WEB");

    public static readonly SecCode Ppd = new("PPD");

    public static readonly SecCode Ccd = new("CCD");

    public static readonly SecCode Tel = new("TEL");

    public TResult Match<TResult>(Func<TResult> onWeb,
        Func<TResult> onPpd,
        Func<TResult> onCcd,
        Func<TResult> onTel,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Web => onWeb(),
            _ when this == Ppd => onPpd(),
            _ when this == Ccd => onCcd(),
            _ when this == Tel => onTel(),
            _ => otherwise(Value)
        };

    public void Match(Action onWeb, Action onPpd, Action onCcd, Action onTel, Action<string> otherwise)
    {
        if (this == Web) onWeb();
        else if (this == Ppd) onPpd();
        else if (this == Ccd) onCcd();
        else if (this == Tel) onTel();
        else otherwise(Value);
    }
}
