using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Hydrate>))]
public sealed class Hydrate : OpenStringEnum<Hydrate>
{
    private Hydrate(string value) : base(value)
    {
    }

    public static readonly Hydrate Accounts = new("accounts");

    public TResult Match<TResult>(Func<TResult> onAccounts, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Accounts => onAccounts(),
            _ => otherwise(Value)
        };

    public void Match(Action onAccounts, Action<string> otherwise)
    {
        if (this == Accounts) onAccounts();
        else otherwise(Value);
    }
}
