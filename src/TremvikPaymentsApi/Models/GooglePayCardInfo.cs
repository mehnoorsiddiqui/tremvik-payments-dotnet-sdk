using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// Unencrypted card metadata from
///   <see href="https://developers.google.com/pay/api/web/reference/response-objects#CardInfo">CardInfo</see>.
/// </summary>
public record GooglePayCardInfo
{
    /// <summary>
    /// The card network. One of AMEX, DISCOVER, INTERAC, JCB, MASTERCARD, VISA, or OTHER.
    /// </summary>
    [JsonPropertyName("cardNetwork")]
    public required CardNetwork CardNetwork
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The last four digits of the card number.
    /// </summary>
    [JsonPropertyName("cardDetails")]
    public required string CardDetails
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The funding source of the card. One of CREDIT, DEBIT, PREPAID, or UNKNOWN.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cardFundingSource")]
    public CardFundingSource? CardFundingSource { get; init; }

    /// <summary>
    /// Billing address as returned by Google Pay.
    /// <para>
    ///   Refer to <see href="https://developers.google.com/pay/api/web/reference/response-objects#Address">Google's documentation</see>
    ///   for more information.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("billingAddress")]
    public GooglePayBillingAddress? BillingAddress { get; init; }

    /// <summary>
    /// 3-D Secure assurance details from Google Pay.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("assuranceDetails")]
    public GooglePayAssuranceDetails? AssuranceDetails { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
