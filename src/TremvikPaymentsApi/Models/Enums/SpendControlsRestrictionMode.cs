using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

/// <summary>
/// Whether the listed items should be allowed (<c>allow</c>) or blocked (<c>block</c>).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SpendControlsRestrictionMode>))]
public sealed class SpendControlsRestrictionMode : OpenStringEnum<SpendControlsRestrictionMode>
{
    private SpendControlsRestrictionMode(string value) : base(value)
    {
    }

    public static readonly SpendControlsRestrictionMode Allow = new("allow");

    public static readonly SpendControlsRestrictionMode Block = new("block");

    public TResult Match<TResult>(Func<TResult> onAllow, Func<TResult> onBlock, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Allow => onAllow(),
            _ when this == Block => onBlock(),
            _ => otherwise(Value)
        };

    public void Match(Action onAllow, Action onBlock, Action<string> otherwise)
    {
        if (this == Allow) onAllow();
        else if (this == Block) onBlock();
        else otherwise(Value);
    }
}
