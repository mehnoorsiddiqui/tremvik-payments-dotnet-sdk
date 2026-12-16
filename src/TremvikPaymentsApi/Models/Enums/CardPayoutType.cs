using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

/// <summary>
/// Specifies the type of card payout for card-credit payments, used to determine the business application identifier (BAI) sent to the card network.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CardPayoutType>))]
public sealed class CardPayoutType : OpenStringEnum<CardPayoutType>
{
    private CardPayoutType(string value) : base(value)
    {
    }

    public static readonly CardPayoutType Loyalty = new("loyalty");

    public TResult Match<TResult>(Func<TResult> onLoyalty, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Loyalty => onLoyalty(),
            _ => otherwise(Value)
        };

    public void Match(Action onLoyalty, Action<string> otherwise)
    {
        if (this == Loyalty) onLoyalty();
        else otherwise(Value);
    }
}
