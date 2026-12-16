using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// The <c>paymentMethodData</c> object from Google Pay's
///   <see href="https://developers.google.com/pay/api/web/reference/response-objects#PaymentData">PaymentData</see> response.
/// </summary>
public record GooglePayPaymentMethodData
{
    /// <summary>
    /// The type of payment method. Always <c>CARD</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("type")]
    public TypeGooglePayPaymentMethodData? Type { get; init; }

    /// <summary>
    /// A user-facing description of the payment method.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// Unencrypted card metadata from
    ///   <see href="https://developers.google.com/pay/api/web/reference/response-objects#CardInfo">CardInfo</see>.
    /// </summary>
    [JsonPropertyName("info")]
    public required GooglePayCardInfo Info
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Contains the encrypted payment token from Google Pay.
    /// <para>
    ///   The <c>token</c> field is a JSON-encoded string containing the ECv2 encrypted payment token.
    /// </para>
    /// </summary>
    [JsonPropertyName("tokenizationData")]
    public required GooglePayTokenizationData TokenizationData
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
