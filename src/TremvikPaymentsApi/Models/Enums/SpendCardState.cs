using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

/// <summary>
/// The <c>state</c> represents the operational status of an spend card.
/// <para>
/// Authorizations can only be approved while the card is <c>active</c>:
/// </para>
/// <list type="bullet">
///   <item><description><c>active</c>: The card is operational and authorizations can be approved.</description></item>
///   <item><description><c>frozen</c>: The card is temporarily suspended and authorizations cannot be approved. Set the state back to <c>active</c> to reactivate it. A card can move between <c>frozen</c> and <c>active</c> as often as needed.</description></item>
///   <item><description><c>closed</c>: The card is permanently deactivated. A card is closed by request or when it expires, and cannot be reopened.</description></item>
/// </list>
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SpendCardState>))]
public sealed class SpendCardState : OpenStringEnum<SpendCardState>
{
    private SpendCardState(string value) : base(value)
    {
    }

    public static readonly SpendCardState Active = new("active");

    public static readonly SpendCardState Frozen = new("frozen");

    public static readonly SpendCardState Closed = new("closed");

    public TResult Match<TResult>(Func<TResult> onActive,
        Func<TResult> onFrozen,
        Func<TResult> onClosed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Frozen => onFrozen(),
            _ when this == Closed => onClosed(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive, Action onFrozen, Action onClosed, Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Frozen) onFrozen();
        else if (this == Closed) onClosed();
        else otherwise(Value);
    }
}
