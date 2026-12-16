using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

/// <summary>
/// Specifies the pricing model used for the calculation of the final fee.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FeeModel>))]
public sealed class FeeModel : OpenStringEnum<FeeModel>
{
    private FeeModel(string value) : base(value)
    {
    }

    public static readonly FeeModel Fixed = new("fixed");

    public static readonly FeeModel Blended = new("blended");

    public static readonly FeeModel Variable = new("variable");

    public TResult Match<TResult>(Func<TResult> onFixed,
        Func<TResult> onBlended,
        Func<TResult> onVariable,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Fixed => onFixed(),
            _ when this == Blended => onBlended(),
            _ when this == Variable => onVariable(),
            _ => otherwise(Value)
        };

    public void Match(Action onFixed, Action onBlended, Action onVariable, Action<string> otherwise)
    {
        if (this == Fixed) onFixed();
        else if (this == Blended) onBlended();
        else if (this == Variable) onVariable();
        else otherwise(Value);
    }
}
