using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

/// <summary>
/// The name of the network a card transaction is routed through.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CardProgramNetwork>))]
public sealed class CardProgramNetwork : OpenStringEnum<CardProgramNetwork>
{
    private CardProgramNetwork(string value) : base(value)
    {
    }

    public static readonly CardProgramNetwork Discover = new("discover");

    public static readonly CardProgramNetwork Regional = new("regional");

    public static readonly CardProgramNetwork Visa = new("visa");

    public TResult Match<TResult>(Func<TResult> onDiscover,
        Func<TResult> onRegional,
        Func<TResult> onVisa,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Discover => onDiscover(),
            _ when this == Regional => onRegional(),
            _ when this == Visa => onVisa(),
            _ => otherwise(Value)
        };

    public void Match(Action onDiscover, Action onRegional, Action onVisa, Action<string> otherwise)
    {
        if (this == Discover) onDiscover();
        else if (this == Regional) onRegional();
        else if (this == Visa) onVisa();
        else otherwise(Value);
    }
}
