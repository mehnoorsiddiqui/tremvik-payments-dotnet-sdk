using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<CreateAccountType>))]
public sealed class CreateAccountType : OpenStringEnum<CreateAccountType>
{
    private CreateAccountType(string value) : base(value)
    {
    }

    public static readonly CreateAccountType Individual = new("individual");

    public static readonly CreateAccountType Business = new("business");

    public TResult Match<TResult>(Func<TResult> onIndividual,
        Func<TResult> onBusiness,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Individual => onIndividual(),
            _ when this == Business => onBusiness(),
            _ => otherwise(Value)
        };

    public void Match(Action onIndividual, Action onBusiness, Action<string> otherwise)
    {
        if (this == Individual) onIndividual();
        else if (this == Business) onBusiness();
        else otherwise(Value);
    }
}
