using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<VettingStatus>))]
public sealed class VettingStatus : OpenStringEnum<VettingStatus>
{
    private VettingStatus(string value) : base(value)
    {
    }

    public static readonly VettingStatus Approved = new("approved");

    public static readonly VettingStatus Rejected = new("rejected");

    public static readonly VettingStatus PendingReview = new("pendingReview");

    public static readonly VettingStatus Pending = new("pending");

    public static readonly VettingStatus NotRequested = new("notRequested");

    public TResult Match<TResult>(Func<TResult> onApproved,
        Func<TResult> onRejected,
        Func<TResult> onPendingReview,
        Func<TResult> onPending,
        Func<TResult> onNotRequested,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Approved => onApproved(),
            _ when this == Rejected => onRejected(),
            _ when this == PendingReview => onPendingReview(),
            _ when this == Pending => onPending(),
            _ when this == NotRequested => onNotRequested(),
            _ => otherwise(Value)
        };

    public void Match(Action onApproved,
        Action onRejected,
        Action onPendingReview,
        Action onPending,
        Action onNotRequested,
        Action<string> otherwise)
    {
        if (this == Approved) onApproved();
        else if (this == Rejected) onRejected();
        else if (this == PendingReview) onPendingReview();
        else if (this == Pending) onPending();
        else if (this == NotRequested) onNotRequested();
        else otherwise(Value);
    }
}
