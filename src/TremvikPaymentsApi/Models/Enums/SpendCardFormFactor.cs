using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

/// <summary>
/// Specifies the type of spend card to be issued. Presently supports virtual only, providing a digital number without a physical card.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SpendCardFormFactor>))]
public sealed class SpendCardFormFactor : OpenStringEnum<SpendCardFormFactor>
{
    private SpendCardFormFactor(string value) : base(value)
    {
    }

    public static readonly SpendCardFormFactor Virtual = new("virtual");

    public TResult Match<TResult>(Func<TResult> onVirtual, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Virtual => onVirtual(),
            _ => otherwise(Value)
        };

    public void Match(Action onVirtual, Action<string> otherwise)
    {
        if (this == Virtual) onVirtual();
        else otherwise(Value);
    }
}
