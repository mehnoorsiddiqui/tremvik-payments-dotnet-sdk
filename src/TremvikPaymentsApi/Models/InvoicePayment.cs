using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// Payment made towards an invoice, will be either a payment or an external payment.
/// </summary>
public record InvoicePayment
{
    /// <summary>
    /// A unique identifier for a Tremvik resource. Supports UUID format (xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx) or typed format with base32-encoded UUID and type suffix (e.g., kuoaydiojf7uszaokc2ggnaaaa_xfer).
    /// </summary>
    [JsonPropertyName("invoicePaymentId")]
    [MaxLength(36)]
    public required string InvoicePaymentId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("invoicePaymentType")]
    public required InvoicePaymentType InvoicePaymentType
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

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("paymentDetails")]
    public InvoicePaymentPayment? PaymentDetails { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("external")]
    public InvoiceExternalPayment? External { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
