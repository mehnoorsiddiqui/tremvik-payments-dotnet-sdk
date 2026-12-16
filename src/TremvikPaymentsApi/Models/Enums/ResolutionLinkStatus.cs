using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

/// <summary>
/// The status of a resolution link.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ResolutionLinkStatus>))]
public sealed class ResolutionLinkStatus : OpenStringEnum<ResolutionLinkStatus>
{
    private ResolutionLinkStatus(string value) : base(value)
    {
    }

    public static readonly ResolutionLinkStatus Active = new("active");

    public static readonly ResolutionLinkStatus Submitted = new("submitted");

    public static readonly ResolutionLinkStatus Completed = new("completed");

    public static readonly ResolutionLinkStatus Disabled = new("disabled");

    public static readonly ResolutionLinkStatus Expired = new("expired");

    public TResult Match<TResult>(Func<TResult> onActive,
        Func<TResult> onSubmitted,
        Func<TResult> onCompleted,
        Func<TResult> onDisabled,
        Func<TResult> onExpired,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Submitted => onSubmitted(),
            _ when this == Completed => onCompleted(),
            _ when this == Disabled => onDisabled(),
            _ when this == Expired => onExpired(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive,
        Action onSubmitted,
        Action onCompleted,
        Action onDisabled,
        Action onExpired,
        Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Submitted) onSubmitted();
        else if (this == Completed) onCompleted();
        else if (this == Disabled) onDisabled();
        else if (this == Expired) onExpired();
        else otherwise(Value);
    }
}
