using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Extensions;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// A new payment: funds taken from <c>source</c> and paid to <c>destination</c>. Optionally carries the platform's fee and your own reference data.
/// </summary>
public record CreatePayment
{
    /// <summary>
    /// Where the funds come from. For a card charge, give the <c>paymentMethodId</c> of the card's <c>card-payment</c> payment method.
    /// </summary>
    [JsonPropertyName("source")]
    public required CreatePaymentSource Source
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Where the funds go, for example the <c>paymentMethodId</c> of the merchant's <c>tremvik-purse</c> payment method.
    /// </summary>
    [JsonPropertyName("destination")]
    public required CreatePaymentDestination Destination
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Network-specific options. For a card charge set <c>cardPayment</c>, for example to send a statement descriptor or to mark a recurring charge.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("options")]
    public CreatePaymentNetworkOptions? Options { get; init; }

    /// <summary>
    /// How much to charge, as a decimal string in <c>valueDecimal</c> (for example "12.50"). Include any tax, tip or surcharge given in <c>amountDetails</c>.
    /// <para>
    /// At most 2 decimal places (for example <c>12.50</c>): an amount with more is refused with a validation error.
    /// </para>
    /// </summary>
    [JsonPropertyName("amount")]
    public required AmountDecimal Amount
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The platform's fee, taken from this payment. Give either a whole fee (<c>total</c>) or a markup on the processing costs (<c>markup</c>); only one of the two may be set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("platformFee")]
    public CreatePaymentPlatformFee? PlatformFee { get; init; }

    /// <summary>
    /// An optional description of the payment that is used on receipts and for your own internal use.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    [MaxLength(256)]
    public string? Description { get; init; }

    /// <summary>
    /// Your own key-value data, stored with the payment and returned with it.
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
    public string? ForeignId { get; init; }

    /// <summary>
    /// An optional collection of line items for a payment.
    /// When line items are provided, their total plus tax must equal the payment amount.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lineItems")]
    public CreatePaymentLineItems? LineItems { get; init; }

    /// <summary>
    /// The parts of <c>amount</c> that are tax, tip or surcharge. They are included in <c>amount</c>, not added to it; use <c>tax</c> for the sales tax in the charge.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("amountDetails")]
    public CreatePaymentAmountDetails? AmountDetails { get; init; }

    /// <summary>
    /// Indicates which party bears fees for a payment, keyed by fee type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("feePaidBy")]
    public PaymentFeePaidBy? FeePaidBy { get; init; }

    /// <summary>
    /// Optional. Text for the payer's card statement where the card network supports it (up to 22 characters).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("statementNote")]
    [MaxLength(22)]
    public string? StatementNote { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreatePayment? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Source.ValueEquals(other.Source)
            && Destination.ValueEquals(other.Destination)
            && Options.ValueEquals(other.Options)
            && Amount.ValueEquals(other.Amount)
            && PlatformFee.ValueEquals(other.PlatformFee)
            && Description.ValueEquals(other.Description)
            && Metadata.ValueEquals(other.Metadata)
            && ForeignId.ValueEquals(other.ForeignId)
            && LineItems.ValueEquals(other.LineItems)
            && AmountDetails.ValueEquals(other.AmountDetails)
            && FeePaidBy.ValueEquals(other.FeePaidBy)
            && StatementNote.ValueEquals(other.StatementNote)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Source);
        hash.AddValue(Destination);
        hash.AddValue(Options);
        hash.AddValue(Amount);
        hash.AddValue(PlatformFee);
        hash.AddValue(Description);
        hash.AddValue(Metadata);
        hash.AddValue(ForeignId);
        hash.AddValue(LineItems);
        hash.AddValue(AmountDetails);
        hash.AddValue(FeePaidBy);
        hash.AddValue(StatementNote);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
