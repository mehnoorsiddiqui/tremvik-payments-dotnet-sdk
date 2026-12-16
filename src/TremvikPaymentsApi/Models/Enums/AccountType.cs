using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

/// <summary>
/// The type of entity represented by this account.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AccountType>))]
public sealed class AccountType : OpenStringEnum<AccountType>
{
    private AccountType(string value) : base(value)
    {
    }

    public static readonly AccountType Individual = new("individual");

    public static readonly AccountType Business = new("business");

    public static readonly AccountType Guest = new("guest");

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
