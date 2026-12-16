using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

/// <summary>
/// Possible states an account verification can be in.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<VerificationStatus>))]
public sealed class VerificationStatus : OpenStringEnum<VerificationStatus>
{
    private VerificationStatus(string value) : base(value)
    {
    }

    public static readonly VerificationStatus Unverified = new("unverified");

    public static readonly VerificationStatus Pending = new("pending");

    public static readonly VerificationStatus Verified = new("verified");

    public static readonly VerificationStatus Errored = new("errored");

    public TResult Match<TResult>(Func<TResult> onUnverified,
        Func<TResult> onPending,
        Func<TResult> onVerified,
        Func<TResult> onErrored,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Unverified => onUnverified(),
            _ when this == Pending => onPending(),
            _ when this == Verified => onVerified(),
            _ when this == Errored => onErrored(),
            _ => otherwise(Value)
        };

    public void Match(Action onUnverified,
        Action onPending,
        Action onVerified,
        Action onErrored,
        Action<string> otherwise)
    {
        if (this == Unverified) onUnverified();
        else if (this == Pending) onPending();
        else if (this == Verified) onVerified();
        else if (this == Errored) onErrored();
        else otherwise(Value);
    }
}
