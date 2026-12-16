using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

/// <summary>
/// Possible states an account verification can be in.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AccountVerificationStatus>))]
public sealed class AccountVerificationStatus : OpenStringEnum<AccountVerificationStatus>
{
    private AccountVerificationStatus(string value) : base(value)
    {
    }

    public static readonly AccountVerificationStatus Unverified = new("unverified");

    public static readonly AccountVerificationStatus Pending = new("pending");

    public static readonly AccountVerificationStatus Resubmit = new("resubmit");

    public static readonly AccountVerificationStatus Review = new("review");

    public static readonly AccountVerificationStatus Verified = new("verified");

    public static readonly AccountVerificationStatus Failed = new("failed");

    public TResult Match<TResult>(Func<TResult> onUnverified,
        Func<TResult> onPending,
        Func<TResult> onResubmit,
        Func<TResult> onReview,
        Func<TResult> onVerified,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Unverified => onUnverified(),
            _ when this == Pending => onPending(),
            _ when this == Resubmit => onResubmit(),
            _ when this == Review => onReview(),
            _ when this == Verified => onVerified(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onUnverified,
        Action onPending,
        Action onResubmit,
        Action onReview,
        Action onVerified,
        Action onFailed,
        Action<string> otherwise)
    {
        if (this == Unverified) onUnverified();
        else if (this == Pending) onPending();
        else if (this == Resubmit) onResubmit();
        else if (this == Review) onReview();
        else if (this == Verified) onVerified();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
