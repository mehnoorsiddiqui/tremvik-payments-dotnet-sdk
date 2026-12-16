using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

/// <summary>
/// Defines which amount should be used when calculating the final payment total. This calculation applies for percentage tip values.
/// - <c>pre-tax</c>: Tip amounts are calculated using the subtotal amount before taxes
/// - <c>post-tax</c>: Tip amounts are calculated using the subtotal amount + taxes
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TipCalculationBasis>))]
public sealed class TipCalculationBasis : OpenStringEnum<TipCalculationBasis>
{
    private TipCalculationBasis(string value) : base(value)
    {
    }

    public static readonly TipCalculationBasis PreTax = new("pre-tax");

    public static readonly TipCalculationBasis PostTax = new("post-tax");

    public TResult Match<TResult>(Func<TResult> onPreTax, Func<TResult> onPostTax, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == PreTax => onPreTax(),
            _ when this == PostTax => onPostTax(),
            _ => otherwise(Value)
        };

    public void Match(Action onPreTax, Action onPostTax, Action<string> otherwise)
    {
        if (this == PreTax) onPreTax();
        else if (this == PostTax) onPostTax();
        else otherwise(Value);
    }
}
