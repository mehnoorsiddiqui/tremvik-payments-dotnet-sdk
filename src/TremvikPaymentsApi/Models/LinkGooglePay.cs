using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// Links a Google Pay token to a Tremvik account.
/// <para>
///   The <c>paymentMethodData</c> field should contain the <c>paymentMethodData</c> property from the
///   <see href="https://developers.google.com/pay/api/web/reference/response-objects#PaymentData">PaymentData</see> response
///   returned by Google Pay's client SDK. Pass it through unmodified.
/// </para>
/// </summary>
public record LinkGooglePay
{
    /// <summary>
    /// The merchant accountId this token was minted for. Must match the <c>gatewayMerchantId</c>
    ///   value passed to Google Pay when constructing the PaymentDataRequest. card-gateway validates
    ///   that the decrypted <c>gatewayMerchantId</c> matches this value.
    /// </summary>
    [JsonPropertyName("merchantAccountId")]
    public required string MerchantAccountId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The <c>paymentMethodData</c> object from Google Pay's
    ///   <see href="https://developers.google.com/pay/api/web/reference/response-objects#PaymentData">PaymentData</see> response.
    /// </summary>
    [JsonPropertyName("paymentMethodData")]
    public required GooglePayPaymentMethodData PaymentMethodData
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
