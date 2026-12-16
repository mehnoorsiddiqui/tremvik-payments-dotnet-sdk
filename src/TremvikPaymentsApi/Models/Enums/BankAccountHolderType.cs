using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

/// <summary>
/// The type of holder on a funding source.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<BankAccountHolderType>))]
public sealed class BankAccountHolderType : OpenStringEnum<BankAccountHolderType>
{
    private BankAccountHolderType(string value) : base(value)
    {
    }

    public static readonly BankAccountHolderType Individual = new("individual");

    public static readonly BankAccountHolderType Business = new("business");

    public static readonly BankAccountHolderType Guest = new("guest");

    public TResult Match<TResult>(Func<TResult> onIndividual,
        Func<TResult> onBusiness,
        Func<TResult> onGuest,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Individual => onIndividual(),
            _ when this == Business => onBusiness(),
            _ when this == Guest => onGuest(),
            _ => otherwise(Value)
        };

    public void Match(Action onIndividual, Action onBusiness, Action onGuest, Action<string> otherwise)
    {
        if (this == Individual) onIndividual();
        else if (this == Business) onBusiness();
        else if (this == Guest) onGuest();
        else otherwise(Value);
    }
}
