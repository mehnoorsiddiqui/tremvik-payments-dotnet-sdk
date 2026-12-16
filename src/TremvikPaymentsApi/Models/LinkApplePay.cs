using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// The JSON structure returned from Apple Pay when authorizing a payment session.
/// <para>
///   Refer to <see href="https://developer.apple.com/documentation/apple_pay_on_the_web/applepaypayment">Apple's documentation</see>
///   for more information.
/// </para>
/// </summary>
public record LinkApplePay
{
    /// <summary>
    /// Contains the user's payment information as returned from Apple Pay.
    /// <para>
    ///   Refer to <see href="https://developer.apple.com/documentation/apple_pay_on_the_web/applepaypaymenttoken">Apple's documentation</see>
    ///   for more information.
    /// </para>
    /// </summary>
    [JsonPropertyName("token")]
    public required LinkApplePayToken Token
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Billing contact information as returned from Apple Pay.
    ///
    ///   Refer to <see href="https://developer.apple.com/documentation/apple_pay_on_the_web/applepaypaymentcontact">Apple's documentation</see>
    ///   for more information.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("billingContact")]
    public AppleBillingContact? BillingContact { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
