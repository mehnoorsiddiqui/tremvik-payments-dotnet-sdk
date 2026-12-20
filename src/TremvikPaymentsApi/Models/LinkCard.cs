using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

public record LinkCard
{
    /// <summary>
    /// The full card number (PAN).
    /// </summary>
    [JsonPropertyName("cardNumber")]
    public required string CardNumber
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The card's 3- or 4-digit card verification value.
    /// </summary>
    [JsonPropertyName("cardCvv")]
    public required string CardCvv
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The expiration date of the card or token.
    /// </summary>
    [JsonPropertyName("expiration")]
    public required CardExpiration Expiration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the cardholder as it appears on the card.
    /// <para>
    /// Name of the cardholder as it appears on the card, at most 26 characters.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("holderName")]
    [MaxLength(26)]
    public string? HolderName { get; init; }

    /// <summary>
    /// The billing address associated with the card.
    /// </summary>
    [JsonPropertyName("billingAddress")]
    public required CardAddress BillingAddress
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Indicates cardholder has authorized card to be stored for future payments. (e.g., recurring payments).
    /// If true and no <c>merchantAccountId</c> is provided, the partner account's ID is used as the merchant account for verification.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cardOnFile")]
    public bool? CardOnFile { get; init; }

    /// <summary>
    /// Merchant account whose details (statement descriptor, address, etc.) are used for the card verification authorization.
    /// If omitted, the partner account's details are used instead.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("merchantAccountId")]
    public string? MerchantAccountId { get; init; }

    /// <summary>
    /// If true, submits the cardholder's name to the card network for verification as part of the $0 authorization.
    /// Only supported for Visa and Mastercard; requesting name verification for American Express or Discover will return an error.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("verifyName")]
    public bool? VerifyName { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
