using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<WebhookDataPaymentStatus>))]
public sealed class WebhookDataPaymentStatus : OpenStringEnum<WebhookDataPaymentStatus>
{
    private WebhookDataPaymentStatus(string value) : base(value)
    {
    }

    public static readonly WebhookDataPaymentStatus Created = new("created");

    public static readonly WebhookDataPaymentStatus Pending = new("pending");

    public static readonly WebhookDataPaymentStatus Completed = new("completed");

    public static readonly WebhookDataPaymentStatus Failed = new("failed");

    public static readonly WebhookDataPaymentStatus Reversed = new("reversed");

    public static readonly WebhookDataPaymentStatus Queued = new("queued");

    public static readonly WebhookDataPaymentStatus AwaitingCapture = new("awaiting-capture");

    public static readonly WebhookDataPaymentStatus Canceled = new("canceled");

    public static readonly WebhookDataPaymentStatus SourceCompleted = new("source.completed");

    public static readonly WebhookDataPaymentStatus SourceCorrected = new("source.corrected");

    public static readonly WebhookDataPaymentStatus SourceInitiated = new("source.initiated");

    public static readonly WebhookDataPaymentStatus SourceReturned = new("source.returned");

    public static readonly WebhookDataPaymentStatus SourceOriginated = new("source.originated");

    public static readonly WebhookDataPaymentStatus SourceConfirmed = new("source.confirmed");

    public static readonly WebhookDataPaymentStatus SourceSettled = new("source.settled");

    public static readonly WebhookDataPaymentStatus SourceFailed = new("source.failed");

    public static readonly WebhookDataPaymentStatus SourceCanceled = new("source.canceled");

    public static readonly WebhookDataPaymentStatus SourceClearedExternally = new("source.cleared-externally");

    public static readonly WebhookDataPaymentStatus DestinationCompleted = new("destination.completed");

    public static readonly WebhookDataPaymentStatus DestinationCorrected = new("destination.corrected");

    public static readonly WebhookDataPaymentStatus DestinationInitiated = new("destination.initiated");

    public static readonly WebhookDataPaymentStatus DestinationReturned = new("destination.returned");

    public static readonly WebhookDataPaymentStatus DestinationOriginated = new("destination.originated");

    public static readonly WebhookDataPaymentStatus DestinationConfirmed = new("destination.confirmed");

    public static readonly WebhookDataPaymentStatus DestinationSettled = new("destination.settled");

    public static readonly WebhookDataPaymentStatus DestinationFailed = new("destination.failed");

    public static readonly WebhookDataPaymentStatus DestinationCanceled = new("destination.canceled");

    public static readonly WebhookDataPaymentStatus DestinationAcceptedWithoutPosting = new(
        "destination.accepted-without-posting");

    public static readonly WebhookDataPaymentStatus DestinationDeferred = new("destination.deferred");

    public TResult Match<TResult>(Func<TResult> onCreated,
        Func<TResult> onPending,
        Func<TResult> onCompleted,
        Func<TResult> onFailed,
        Func<TResult> onReversed,
        Func<TResult> onQueued,
        Func<TResult> onAwaitingCapture,
        Func<TResult> onCanceled,
        Func<TResult> onSourceCompleted,
        Func<TResult> onSourceCorrected,
        Func<TResult> onSourceInitiated,
        Func<TResult> onSourceReturned,
        Func<TResult> onSourceOriginated,
        Func<TResult> onSourceConfirmed,
        Func<TResult> onSourceSettled,
        Func<TResult> onSourceFailed,
        Func<TResult> onSourceCanceled,
        Func<TResult> onSourceClearedExternally,
        Func<TResult> onDestinationCompleted,
        Func<TResult> onDestinationCorrected,
        Func<TResult> onDestinationInitiated,
        Func<TResult> onDestinationReturned,
        Func<TResult> onDestinationOriginated,
        Func<TResult> onDestinationConfirmed,
        Func<TResult> onDestinationSettled,
        Func<TResult> onDestinationFailed,
        Func<TResult> onDestinationCanceled,
        Func<TResult> onDestinationAcceptedWithoutPosting,
        Func<TResult> onDestinationDeferred,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Created => onCreated(),
            _ when this == Pending => onPending(),
            _ when this == Completed => onCompleted(),
            _ when this == Failed => onFailed(),
            _ when this == Reversed => onReversed(),
            _ when this == Queued => onQueued(),
            _ when this == AwaitingCapture => onAwaitingCapture(),
            _ when this == Canceled => onCanceled(),
            _ when this == SourceCompleted => onSourceCompleted(),
            _ when this == SourceCorrected => onSourceCorrected(),
            _ when this == SourceInitiated => onSourceInitiated(),
            _ when this == SourceReturned => onSourceReturned(),
            _ when this == SourceOriginated => onSourceOriginated(),
            _ when this == SourceConfirmed => onSourceConfirmed(),
            _ when this == SourceSettled => onSourceSettled(),
            _ when this == SourceFailed => onSourceFailed(),
            _ when this == SourceCanceled => onSourceCanceled(),
            _ when this == SourceClearedExternally => onSourceClearedExternally(),
            _ when this == DestinationCompleted => onDestinationCompleted(),
            _ when this == DestinationCorrected => onDestinationCorrected(),
            _ when this == DestinationInitiated => onDestinationInitiated(),
            _ when this == DestinationReturned => onDestinationReturned(),
            _ when this == DestinationOriginated => onDestinationOriginated(),
            _ when this == DestinationConfirmed => onDestinationConfirmed(),
            _ when this == DestinationSettled => onDestinationSettled(),
            _ when this == DestinationFailed => onDestinationFailed(),
            _ when this == DestinationCanceled => onDestinationCanceled(),
            _ when this == DestinationAcceptedWithoutPosting => onDestinationAcceptedWithoutPosting(),
            _ when this == DestinationDeferred => onDestinationDeferred(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreated,
        Action onPending,
        Action onCompleted,
        Action onFailed,
        Action onReversed,
        Action onQueued,
        Action onAwaitingCapture,
        Action onCanceled,
        Action onSourceCompleted,
        Action onSourceCorrected,
        Action onSourceInitiated,
        Action onSourceReturned,
        Action onSourceOriginated,
        Action onSourceConfirmed,
        Action onSourceSettled,
        Action onSourceFailed,
        Action onSourceCanceled,
        Action onSourceClearedExternally,
        Action onDestinationCompleted,
        Action onDestinationCorrected,
        Action onDestinationInitiated,
        Action onDestinationReturned,
        Action onDestinationOriginated,
        Action onDestinationConfirmed,
        Action onDestinationSettled,
        Action onDestinationFailed,
        Action onDestinationCanceled,
        Action onDestinationAcceptedWithoutPosting,
        Action onDestinationDeferred,
        Action<string> otherwise)
    {
        if (this == Created) onCreated();
        else if (this == Pending) onPending();
        else if (this == Completed) onCompleted();
        else if (this == Failed) onFailed();
        else if (this == Reversed) onReversed();
        else if (this == Queued) onQueued();
        else if (this == AwaitingCapture) onAwaitingCapture();
        else if (this == Canceled) onCanceled();
        else if (this == SourceCompleted) onSourceCompleted();
        else if (this == SourceCorrected) onSourceCorrected();
        else if (this == SourceInitiated) onSourceInitiated();
        else if (this == SourceReturned) onSourceReturned();
        else if (this == SourceOriginated) onSourceOriginated();
        else if (this == SourceConfirmed) onSourceConfirmed();
        else if (this == SourceSettled) onSourceSettled();
        else if (this == SourceFailed) onSourceFailed();
        else if (this == SourceCanceled) onSourceCanceled();
        else if (this == SourceClearedExternally) onSourceClearedExternally();
        else if (this == DestinationCompleted) onDestinationCompleted();
        else if (this == DestinationCorrected) onDestinationCorrected();
        else if (this == DestinationInitiated) onDestinationInitiated();
        else if (this == DestinationReturned) onDestinationReturned();
        else if (this == DestinationOriginated) onDestinationOriginated();
        else if (this == DestinationConfirmed) onDestinationConfirmed();
        else if (this == DestinationSettled) onDestinationSettled();
        else if (this == DestinationFailed) onDestinationFailed();
        else if (this == DestinationCanceled) onDestinationCanceled();
        else if (this == DestinationAcceptedWithoutPosting) onDestinationAcceptedWithoutPosting();
        else if (this == DestinationDeferred) onDestinationDeferred();
        else otherwise(Value);
    }
}
