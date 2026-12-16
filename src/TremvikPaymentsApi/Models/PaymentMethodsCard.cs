using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// A card as contained within a payment method.
/// </summary>
public record PaymentMethodsCard
{
    /// <summary>
    /// ID of the card.
    /// </summary>
    [JsonPropertyName("cardId")]
    public required string CardId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Uniquely identifies a linked payment card or token.
    /// For Apple Pay, the fingerprint is based on the tokenized card number and may vary based on the user's device.
    /// This field can be used to identify specific payment methods across multiple accounts on your platform.
    /// </summary>
    [JsonPropertyName("fingerprint")]
    [MaxLength(100)]
    public required string Fingerprint
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The card brand.
    /// </summary>
    [JsonPropertyName("brand")]
    public required CardBrand Brand
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of the card.
    /// </summary>
    [JsonPropertyName("cardType")]
    public required CardType CardType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Last four digits of the card number
    /// </summary>
    [JsonPropertyName("lastFourCardNumber")]
    [StringLength(4, MinimumLength = 4)]
    public required string LastFourCardNumber
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The first six to eight digits of the card number, which identifies the financial institution that issued the card.
    /// </summary>
    [JsonPropertyName("bin")]
    [StringLength(8, MinimumLength = 6)]
    public required string Bin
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
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("holderName")]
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
    /// The results of submitting cardholder data to a card network for verification.
    /// </summary>
    [JsonPropertyName("cardVerification")]
    public required CardVerification CardVerification
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Financial institution that issued the card.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("issuer")]
    public string? Issuer { get; init; }

    /// <summary>
    /// Country where the card was issued.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("issuerCountry")]
    public string? IssuerCountry { get; init; }

    /// <summary>
    /// Indicates cardholder has authorized card to be stored for future payments.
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
    /// The results of the most recent card update request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cardRefresh")]
    public CardRefresh? CardRefresh { get; init; }

    /// <summary>
    /// Indicates which level of domestic card-credit payment is supported by the card, if any.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("domesticCardCredit")]
    public DomesticCardCredit? DomesticCardCredit { get; init; }

    /// <summary>
    /// Indicates if the card supports domestic card-debit payment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("domesticCardDebit")]
    public DomesticCardDebit? DomesticCardDebit { get; init; }

    /// <summary>
    /// The category or level of the card defined by the issuer.
    /// Examples include, but not limited to, "REWARDS", "TRADITIONAL REWARDS", "CLASSIC", and "CORPORATE PURCHASING".
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cardCategory")]
    public string? CardCategory { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
