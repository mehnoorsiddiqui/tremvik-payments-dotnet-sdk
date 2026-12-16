using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Extensions;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// Options for payout links used to send a payout.
/// </summary>
public record PaymentLinkPayoutDetails
{
    /// <summary>
    /// A list of payment methods that should be supported for this payment link.
    /// </summary>
    [JsonPropertyName("allowedMethods")]
    [MinLength(1)]
    public required IReadOnlyList<DisbursementPaymentMethodType> AllowedMethods
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Specify the intended recipient of the payout.
    /// Either <c>email</c> or <c>phone</c> must be specified, but not both.
    /// <para>
    /// This information will be used to authenticate the end user when they follow the payment link.
    /// </para>
    /// </summary>
    [JsonPropertyName("recipient")]
    public required PayoutRecipient Recipient
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Optional free-form metadata for the payment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("metadata")]
    public IReadOnlyDictionary<string, string>? Metadata
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Delivery options for <c>card-credit</c> and <c>apple-pay-credit</c> payouts.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pushOptions")]
    public PushOptions? PushOptions { get; init; }

    /// <summary>
    /// Indicates which party pays the fee, keyed by <c>PayoutFeePaidByKey</c>. If keys are not set,
    /// the default is <c>source</c>.
    /// <para>
    /// Possible <c>PayoutFeePaidByKey</c> keys: <c>instant-card-credit</c>, <c>deferred-card-credit</c>, <c>instant-apple-pay-credit</c>, <c>deferred-apple-pay-credit</c>, <c>express-bank-credit</c>, <c>Realtime-credit</c>, <c>ach-credit-same-day</c>, <c>ach-credit-regular</c>, <c>google-pay-credit</c>
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("feePaidBy")]
    public IReadOnlyDictionary<string, FeePaidBy>? FeePaidBy
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PaymentLinkPayoutDetails? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AllowedMethods.ValueEquals(other.AllowedMethods)
            && Recipient.ValueEquals(other.Recipient)
            && Metadata.ValueEquals(other.Metadata)
            && PushOptions.ValueEquals(other.PushOptions)
            && FeePaidBy.ValueEquals(other.FeePaidBy)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AllowedMethods);
        hash.AddValue(Recipient);
        hash.AddValue(Metadata);
        hash.AddValue(PushOptions);
        hash.AddValue(FeePaidBy);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
