using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

/// <summary>
/// The status of the feature requested for an account.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FeatureStatus>))]
public sealed class FeatureStatus : OpenStringEnum<FeatureStatus>
{
    private FeatureStatus(string value) : base(value)
    {
    }

    public static readonly FeatureStatus Enabled = new("enabled");

    public static readonly FeatureStatus Disabled = new("disabled");

    public static readonly FeatureStatus Pending = new("pending");

    public static readonly FeatureStatus InReview = new("in-review");

    public TResult Match<TResult>(Func<TResult> onEnabled,
        Func<TResult> onDisabled,
        Func<TResult> onPending,
        Func<TResult> onInReview,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Enabled => onEnabled(),
            _ when this == Disabled => onDisabled(),
            _ when this == Pending => onPending(),
            _ when this == InReview => onInReview(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnabled,
        Action onDisabled,
        Action onPending,
        Action onInReview,
        Action<string> otherwise)
    {
        if (this == Enabled) onEnabled();
        else if (this == Disabled) onDisabled();
        else if (this == Pending) onPending();
        else if (this == InReview) onInReview();
        else otherwise(Value);
    }
}
