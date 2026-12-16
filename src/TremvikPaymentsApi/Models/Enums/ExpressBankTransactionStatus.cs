using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

/// <summary>
/// Status of a transaction within the express-bank lifecycle.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ExpressBankTransactionStatus>))]
public sealed class ExpressBankTransactionStatus : OpenStringEnum<ExpressBankTransactionStatus>
{
    private ExpressBankTransactionStatus(string value) : base(value)
    {
    }

    public static readonly ExpressBankTransactionStatus Initiated = new("initiated");

    public static readonly ExpressBankTransactionStatus Completed = new("completed");

    public static readonly ExpressBankTransactionStatus Failed = new("failed");

    public static readonly ExpressBankTransactionStatus AcceptedWithoutPosting = new("accepted-without-posting");

    public TResult Match<TResult>(Func<TResult> onInitiated,
        Func<TResult> onCompleted,
        Func<TResult> onFailed,
        Func<TResult> onAcceptedWithoutPosting,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Initiated => onInitiated(),
            _ when this == Completed => onCompleted(),
            _ when this == Failed => onFailed(),
            _ when this == AcceptedWithoutPosting => onAcceptedWithoutPosting(),
            _ => otherwise(Value)
        };

    public void Match(Action onInitiated,
        Action onCompleted,
        Action onFailed,
        Action onAcceptedWithoutPosting,
        Action<string> otherwise)
    {
        if (this == Initiated) onInitiated();
        else if (this == Completed) onCompleted();
        else if (this == Failed) onFailed();
        else if (this == AcceptedWithoutPosting) onAcceptedWithoutPosting();
        else otherwise(Value);
    }
}
