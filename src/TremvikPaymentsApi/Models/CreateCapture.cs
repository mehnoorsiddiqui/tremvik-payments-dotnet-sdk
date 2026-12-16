using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Extensions;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// Request to capture funds against an authorization.
/// </summary>
public record CreateCapture
{
    /// <summary>
    /// Amount to capture.
    /// If omitted, the remaining capturable amount is captured.
    /// <para>
    /// At most 2 decimal places (for example <c>12.50</c>): an amount with more is refused with a validation error.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("amount")]
    public AmountDecimal? Amount { get; init; }

    /// <summary>
    /// Indicates whether this is intended to be the final capture.
    /// When <c>true</c>, any remaining capturable amount is voided.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isFinal")]
    public bool? IsFinal { get; init; }

    /// <summary>
    /// An optional description of the capture that is used on receipts and for your own internal use.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    [MaxLength(256)]
    public string? Description { get; init; }

    /// <summary>
    /// Free-form key-value pair list. Useful for storing information that is not captured elsewhere.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("metadata")]
    public IReadOnlyDictionary<string, string>? Metadata
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Optional alias from a foreign/external system which can be used to reference this resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("foreignId")]
    [MaxLength(128)]
    public string? ForeignId { get; init; }

    /// <summary>
    /// An optional collection of line items for a payment.
    /// When line items are provided, their total plus tax must equal the payment amount.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lineItems")]
    public CreatePaymentLineItems? LineItems { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("amountDetails")]
    public CreatePaymentAmountDetails? AmountDetails { get; init; }

    /// <summary>
    /// The platform fee applied to this capture.
    /// The payment's platform fee is the sum of its capture fees.
    /// <para>
    /// At most 2 decimal places (for example <c>12.50</c>): an amount with more is refused with a validation error.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("platformFeeAmount")]
    public AmountDecimal? PlatformFeeAmount { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateCapture? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Amount.ValueEquals(other.Amount)
            && IsFinal.ValueEquals(other.IsFinal)
            && Description.ValueEquals(other.Description)
            && Metadata.ValueEquals(other.Metadata)
            && ForeignId.ValueEquals(other.ForeignId)
            && LineItems.ValueEquals(other.LineItems)
            && AmountDetails.ValueEquals(other.AmountDetails)
            && PlatformFeeAmount.ValueEquals(other.PlatformFeeAmount)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Amount);
        hash.AddValue(IsFinal);
        hash.AddValue(Description);
        hash.AddValue(Metadata);
        hash.AddValue(ForeignId);
        hash.AddValue(LineItems);
        hash.AddValue(AmountDetails);
        hash.AddValue(PlatformFeeAmount);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
