using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

/// <summary>
/// Specifies the card processing pricing model
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CardAcquiringModel>))]
public sealed class CardAcquiringModel : OpenStringEnum<CardAcquiringModel>
{
    private CardAcquiringModel(string value) : base(value)
    {
    }

    public static readonly CardAcquiringModel CostPlus = new("cost-plus");

    public static readonly CardAcquiringModel FlatRate = new("flat-rate");

    public TResult Match<TResult>(Func<TResult> onCostPlus,
        Func<TResult> onFlatRate,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CostPlus => onCostPlus(),
            _ when this == FlatRate => onFlatRate(),
            _ => otherwise(Value)
        };

    public void Match(Action onCostPlus, Action onFlatRate, Action<string> otherwise)
    {
        if (this == CostPlus) onCostPlus();
        else if (this == FlatRate) onFlatRate();
        else otherwise(Value);
    }
}
