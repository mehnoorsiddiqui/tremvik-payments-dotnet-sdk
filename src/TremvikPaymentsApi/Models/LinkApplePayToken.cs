using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// Contains the user's payment information as returned from Apple Pay.
/// <para>
///   Refer to <see href="https://developer.apple.com/documentation/apple_pay_on_the_web/applepaypaymenttoken">Apple's documentation</see>
///   for more information.
/// </para>
/// </summary>
public record LinkApplePayToken
{
    /// <summary>
    /// Contains the encrypted payment data.
    /// <para>
    ///   Refer to <see href="https://developer.apple.com/documentation/apple_pay_on_the_web/applepaypaymenttoken/1916115-paymentdata">Apple's documentation</see>
    ///   for more information.
    /// </para>
    /// </summary>
    [JsonPropertyName("paymentData")]
    public required LinkApplePaymentData PaymentData
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Provides information about the underlying card.
    /// <para>
    ///   Refer to <see href="https://developer.apple.com/documentation/apple_pay_on_the_web/applepaypaymenttoken/1916113-paymentmethod">Apple's documentation</see>
    ///   for more information.
    /// </para>
    /// </summary>
    [JsonPropertyName("paymentMethod")]
    public required LinkApplePaymentMethod PaymentMethod
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A unique identifier provided by Apple Pay for this payment.
    /// </summary>
    [JsonPropertyName("transactionIdentifier")]
    public required string TransactionIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
