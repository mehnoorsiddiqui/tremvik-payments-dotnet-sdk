using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<FeePaidBy>))]
public sealed class FeePaidBy : OpenStringEnum<FeePaidBy>
{
    private FeePaidBy(string value) : base(value)
    {
    }

    public static readonly FeePaidBy Source = new("source");

    public static readonly FeePaidBy Destination = new("destination");

    public TResult Match<TResult>(Func<TResult> onSource,
        Func<TResult> onDestination,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Source => onSource(),
            _ when this == Destination => onDestination(),
            _ => otherwise(Value)
        };

    public void Match(Action onSource, Action onDestination, Action<string> otherwise)
    {
        if (this == Source) onSource();
        else if (this == Destination) onDestination();
        else otherwise(Value);
    }
}
