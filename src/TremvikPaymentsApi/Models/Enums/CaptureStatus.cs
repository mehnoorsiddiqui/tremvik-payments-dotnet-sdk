using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<CaptureStatus>))]
public sealed class CaptureStatus : OpenStringEnum<CaptureStatus>
{
    private CaptureStatus(string value) : base(value)
    {
    }

    public static readonly CaptureStatus Created = new("created");

    public static readonly CaptureStatus Pending = new("pending");

    public static readonly CaptureStatus Completed = new("completed");

    public static readonly CaptureStatus Failed = new("failed");

    public static readonly CaptureStatus Canceled = new("canceled");

    public TResult Match<TResult>(Func<TResult> onCreated,
        Func<TResult> onPending,
        Func<TResult> onCompleted,
        Func<TResult> onFailed,
        Func<TResult> onCanceled,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Created => onCreated(),
            _ when this == Pending => onPending(),
            _ when this == Completed => onCompleted(),
            _ when this == Failed => onFailed(),
            _ when this == Canceled => onCanceled(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreated,
        Action onPending,
        Action onCompleted,
        Action onFailed,
        Action onCanceled,
        Action<string> otherwise)
    {
        if (this == Created) onCreated();
        else if (this == Pending) onPending();
        else if (this == Completed) onCompleted();
        else if (this == Failed) onFailed();
        else if (this == Canceled) onCanceled();
        else otherwise(Value);
    }
}
