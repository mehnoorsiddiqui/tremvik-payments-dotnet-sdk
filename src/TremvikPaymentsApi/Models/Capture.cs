using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Extensions;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// Details of a capture against an authorization.
/// </summary>
public record Capture
{
    /// <summary>
    /// Identifier for the capture.
    /// </summary>
    [JsonPropertyName("captureId")]
    [MaxLength(36)]
    public required string CaptureId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// An amount of money as a decimal string, for example "12.50" (twelve dollars and fifty cents).
    /// </summary>
    [JsonPropertyName("amount")]
    public required AmountDecimal Amount
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Indicates whether this is intended to be the final capture.
    /// </summary>
    [JsonPropertyName("isFinal")]
    public required bool IsFinal { get; init; }

    [JsonPropertyName("status")]
    public required CaptureStatus Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("createdOn")]
    public required DateTimeOffset CreatedOn { get; init; }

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
    public PaymentLineItems? LineItems { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("amountDetails")]
    public PaymentAmountDetails? AmountDetails { get; init; }

    /// <summary>
    /// The platform fee applied to this capture.
    /// The payment's platform fee is the sum of its capture fees.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("platformFeeAmount")]
    public AmountDecimal? PlatformFeeAmount { get; init; }

    /// <summary>
    /// Reason a card transaction was declined or failed, as reported by the card network or the card's issuer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("failureCode")]
    public CardTransactionFailureCode? FailureCode { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Capture? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CaptureId.ValueEquals(other.CaptureId)
            && Amount.ValueEquals(other.Amount)
            && IsFinal.ValueEquals(other.IsFinal)
            && Status.ValueEquals(other.Status)
            && CreatedOn.ValueEquals(other.CreatedOn)
            && Description.ValueEquals(other.Description)
            && Metadata.ValueEquals(other.Metadata)
            && ForeignId.ValueEquals(other.ForeignId)
            && LineItems.ValueEquals(other.LineItems)
            && AmountDetails.ValueEquals(other.AmountDetails)
            && PlatformFeeAmount.ValueEquals(other.PlatformFeeAmount)
            && FailureCode.ValueEquals(other.FailureCode)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CaptureId);
        hash.AddValue(Amount);
        hash.AddValue(IsFinal);
        hash.AddValue(Status);
        hash.AddValue(CreatedOn);
        hash.AddValue(Description);
        hash.AddValue(Metadata);
        hash.AddValue(ForeignId);
        hash.AddValue(LineItems);
        hash.AddValue(AmountDetails);
        hash.AddValue(PlatformFeeAmount);
        hash.AddValue(FailureCode);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
