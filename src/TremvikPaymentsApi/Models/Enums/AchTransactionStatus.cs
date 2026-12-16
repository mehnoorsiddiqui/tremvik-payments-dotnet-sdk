using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

/// <summary>
/// Status of a transaction within the ACH lifecycle.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AchTransactionStatus>))]
public sealed class AchTransactionStatus : OpenStringEnum<AchTransactionStatus>
{
    private AchTransactionStatus(string value) : base(value)
    {
    }

    public static readonly AchTransactionStatus Unspecified = new("unspecified");

    public static readonly AchTransactionStatus Initiated = new("initiated");

    public static readonly AchTransactionStatus Originated = new("originated");

    public static readonly AchTransactionStatus Corrected = new("corrected");

    public static readonly AchTransactionStatus Returned = new("returned");

    public static readonly AchTransactionStatus Completed = new("completed");

    public static readonly AchTransactionStatus Canceled = new("canceled");

    public TResult Match<TResult>(Func<TResult> onUnspecified,
        Func<TResult> onInitiated,
        Func<TResult> onOriginated,
        Func<TResult> onCorrected,
        Func<TResult> onReturned,
        Func<TResult> onCompleted,
        Func<TResult> onCanceled,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Unspecified => onUnspecified(),
            _ when this == Initiated => onInitiated(),
            _ when this == Originated => onOriginated(),
            _ when this == Corrected => onCorrected(),
            _ when this == Returned => onReturned(),
            _ when this == Completed => onCompleted(),
            _ when this == Canceled => onCanceled(),
            _ => otherwise(Value)
        };

    public void Match(Action onUnspecified,
        Action onInitiated,
        Action onOriginated,
        Action onCorrected,
        Action onReturned,
        Action onCompleted,
        Action onCanceled,
        Action<string> otherwise)
    {
        if (this == Unspecified) onUnspecified();
        else if (this == Initiated) onInitiated();
        else if (this == Originated) onOriginated();
        else if (this == Corrected) onCorrected();
        else if (this == Returned) onReturned();
        else if (this == Completed) onCompleted();
        else if (this == Canceled) onCanceled();
        else otherwise(Value);
    }
}
