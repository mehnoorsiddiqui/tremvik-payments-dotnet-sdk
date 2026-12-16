using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// Contains the encrypted payment data.
/// <para>
///   Refer to <see href="https://developer.apple.com/documentation/apple_pay_on_the_web/applepaypaymenttoken/1916115-paymentdata">Apple's documentation</see>
///   for more information.
/// </para>
/// </summary>
public record LinkApplePaymentData
{
    /// <summary>
    /// Specifies the encryption used for the payment token ("EC_v1" or "RSA_v1").
    /// </summary>
    [JsonPropertyName("version")]
    public required string Version
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The encrypted, base64-encoded payment data.
    /// </summary>
    [JsonPropertyName("data")]
    public required string Data
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A base64 encoded signature of the payment and header data.
    /// </summary>
    [JsonPropertyName("signature")]
    public required string Signature
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Information needed to decrypt Apple Pay payment data.
    /// <para>
    /// Refer to <see href="https://developer.apple.com/documentation/passkit/payment-token-format-reference#Header-keys-and-values">Apple's documentation</see>
    /// for more information.
    /// </para>
    /// </summary>
    [JsonPropertyName("header")]
    public required ApplePayHeader Header
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
