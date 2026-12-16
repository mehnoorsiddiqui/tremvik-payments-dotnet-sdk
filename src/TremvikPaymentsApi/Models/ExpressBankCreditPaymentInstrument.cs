using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// Instantly disburse to a bank account.
/// </summary>
public record ExpressBankCreditPaymentInstrument
{
    /// <summary>
    /// ID of the payment method.
    /// </summary>
    [JsonPropertyName("paymentMethodId")]
    public required Guid PaymentMethodId { get; init; }

    [JsonInclude]
    [JsonPropertyName("paymentMethodType")]
    public string PaymentMethodType { get; private init; } = "express-bank-credit";

    /// <summary>
    /// A bank account as contained within a payment method.
    /// </summary>
    [JsonPropertyName("bankAccount")]
    public required PaymentInstrumentsBankAccount BankAccount
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
