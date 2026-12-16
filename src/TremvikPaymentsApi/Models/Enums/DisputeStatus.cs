using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

/// <summary>
/// The status of a particular dispute.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DisputeStatus>))]
public sealed class DisputeStatus : OpenStringEnum<DisputeStatus>
{
    private DisputeStatus(string value) : base(value)
    {
    }

    public static readonly DisputeStatus ResponseNeeded = new("response-needed");

    public static readonly DisputeStatus Resolved = new("resolved");

    public static readonly DisputeStatus UnderReview = new("under-review");

    public static readonly DisputeStatus Closed = new("closed");

    public static readonly DisputeStatus Accepted = new("accepted");

    public static readonly DisputeStatus Expired = new("expired");

    public static readonly DisputeStatus Won = new("won");

    public static readonly DisputeStatus Lost = new("lost");

    public TResult Match<TResult>(Func<TResult> onResponseNeeded,
        Func<TResult> onResolved,
        Func<TResult> onUnderReview,
        Func<TResult> onClosed,
        Func<TResult> onAccepted,
        Func<TResult> onExpired,
        Func<TResult> onWon,
        Func<TResult> onLost,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ResponseNeeded => onResponseNeeded(),
            _ when this == Resolved => onResolved(),
            _ when this == UnderReview => onUnderReview(),
            _ when this == Closed => onClosed(),
            _ when this == Accepted => onAccepted(),
            _ when this == Expired => onExpired(),
            _ when this == Won => onWon(),
            _ when this == Lost => onLost(),
            _ => otherwise(Value)
        };

    public void Match(Action onResponseNeeded,
        Action onResolved,
        Action onUnderReview,
        Action onClosed,
        Action onAccepted,
        Action onExpired,
        Action onWon,
        Action onLost,
        Action<string> otherwise)
    {
        if (this == ResponseNeeded) onResponseNeeded();
        else if (this == Resolved) onResolved();
        else if (this == UnderReview) onUnderReview();
        else if (this == Closed) onClosed();
        else if (this == Accepted) onAccepted();
        else if (this == Expired) onExpired();
        else if (this == Won) onWon();
        else if (this == Lost) onLost();
        else otherwise(Value);
    }
}
