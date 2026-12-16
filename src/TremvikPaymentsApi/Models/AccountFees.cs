using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// A detailed breakdown of account fees.
/// </summary>
public record AccountFees
{
    /// <summary>
    /// Fees associated with purse services.
    /// </summary>
    [JsonPropertyName("purseFee")]
    public required AmountDecimal PurseFee
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Fees for PCI compliance.
    /// </summary>
    [JsonPropertyName("merchantPCIFee")]
    public required AmountDecimal MerchantPciFee
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Fees for invoice payments.
    /// </summary>
    [JsonPropertyName("invoicePaymentFee")]
    public required AmountDecimal InvoicePaymentFee
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Fees for business verification.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("kybFee")]
    public AmountDecimal? KybFee { get; init; }

    /// <summary>
    /// Fees for customer verification.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("kycFee")]
    public AmountDecimal? KycFee { get; init; }

    /// <summary>
    /// Fees for transaction risk monitoring.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("transactionMonitoringFee")]
    public AmountDecimal? TransactionMonitoringFee { get; init; }

    /// <summary>
    /// Total platform fees.
    /// </summary>
    [JsonPropertyName("total")]
    public required AmountDecimal Total
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
