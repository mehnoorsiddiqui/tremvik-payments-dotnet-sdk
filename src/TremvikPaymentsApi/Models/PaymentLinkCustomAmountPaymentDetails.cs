using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Extensions;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// A custom amount payment link shares all the options of a <c>payment</c> link, but the payor chooses how much to
/// pay rather than the merchant fixing the amount. The amount may optionally be constrained to a range.
/// </summary>
public record PaymentLinkCustomAmountPaymentDetails
{
    /// <summary>
    /// A list of payment methods that should be supported for this payment link.
    /// </summary>
    [JsonPropertyName("allowedMethods")]
    [MinLength(1)]
    public required IReadOnlyList<CollectionPaymentMethodType> AllowedMethods
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Options for payment links used to collect a card payment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cardDetails")]
    public CardPaymentDetails? CardDetails { get; init; }

    /// <summary>
    /// Options for payment links used to collect an ACH payment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("achDetails")]
    public AchPaymentDetails? AchDetails { get; init; }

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
    /// The minimum and maximum amounts the payor can specify.
    /// <para>
    /// When omitted, the payor may enter any amount. Both bounds must use USD.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("amountRange")]
    public AmountDecimalRange? AmountRange { get; init; }

    /// <summary>
    /// Optional preset amounts displayed to the payor.
    /// <para>
    /// Each suggested amount must use USD and, when an <c>amountRange</c> is set, fall within it.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("suggestedAmounts")]
    public IReadOnlyList<AmountDecimal>? SuggestedAmounts { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PaymentLinkCustomAmountPaymentDetails? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AllowedMethods.ValueEquals(other.AllowedMethods)
            && CardDetails.ValueEquals(other.CardDetails)
            && AchDetails.ValueEquals(other.AchDetails)
            && Metadata.ValueEquals(other.Metadata)
            && AmountRange.ValueEquals(other.AmountRange)
            && SuggestedAmounts.ValueEquals(other.SuggestedAmounts)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AllowedMethods);
        hash.AddValue(CardDetails);
        hash.AddValue(AchDetails);
        hash.AddValue(Metadata);
        hash.AddValue(AmountRange);
        hash.AddValue(SuggestedAmounts);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
