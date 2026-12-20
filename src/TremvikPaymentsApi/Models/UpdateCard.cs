using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

public record UpdateCard
{
    /// <summary>
    /// Updated billing address to store on file for the card.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("billingAddress")]
    public UpdateCardAddress? BillingAddress { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("expiration")]
    public UpdateCardExpiration? Expiration { get; init; }

    /// <summary>
    /// The card's 3- or 4-digit card verification value. Providing this triggers a new $0 verification authorization, which performs both CVV and address verification.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cardCvv")]
    public string? CardCvv { get; init; }

    /// <summary>
    /// Indicates cardholder has authorized card to be stored for future payments (e.g., recurring payments).
    /// If true and no <c>merchantAccountId</c> is provided, the partner account's ID is automatically used as the merchant account for verification.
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

    /// <summary>
    /// Updated name of the cardholder as it appears on the card.
    /// <para>
    /// Name of the cardholder as it appears on the card, at most 26 characters.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("holderName")]
    [MaxLength(26)]
    public string? HolderName { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
