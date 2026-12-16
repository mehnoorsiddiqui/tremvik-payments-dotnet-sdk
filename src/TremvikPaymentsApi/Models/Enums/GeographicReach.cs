using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<GeographicReach>))]
public sealed class GeographicReach : OpenStringEnum<GeographicReach>
{
    private GeographicReach(string value) : base(value)
    {
    }

    public static readonly GeographicReach InternationalOnly = new("international-only");

    public static readonly GeographicReach UsAndInternational = new("us-and-international");

    public static readonly GeographicReach UsOnly = new("us-only");

    public TResult Match<TResult>(Func<TResult> onInternationalOnly,
        Func<TResult> onUsAndInternational,
        Func<TResult> onUsOnly,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InternationalOnly => onInternationalOnly(),
            _ when this == UsAndInternational => onUsAndInternational(),
            _ when this == UsOnly => onUsOnly(),
            _ => otherwise(Value)
        };

    public void Match(Action onInternationalOnly,
        Action onUsAndInternational,
        Action onUsOnly,
        Action<string> otherwise)
    {
        if (this == InternationalOnly) onInternationalOnly();
        else if (this == UsAndInternational) onUsAndInternational();
        else if (this == UsOnly) onUsOnly();
        else otherwise(Value);
    }
}
