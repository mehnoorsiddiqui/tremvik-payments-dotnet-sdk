using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// Describes payment card details captured with tap or in-person payment.
/// </summary>
public record PaymentTerminalCard
{
    /// <summary>
    /// How the card information was entered into the point of sale terminal.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("entryMode")]
    public PaymentEntryMode? EntryMode { get; init; }

    /// <summary>
    /// The card brand.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("brand")]
    public CardBrand? Brand { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("bin")]
    [StringLength(8, MinimumLength = 6)]
    public string? Bin { get; init; }

    /// <summary>
    /// The type of the card.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cardType")]
    public CardType? CardType { get; init; }

    /// <summary>
    /// The expiration date of the card or token.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("expiration")]
    public CardExpiration? Expiration { get; init; }

    /// <summary>
    /// Uniquely identifies a linked payment card or token.
    /// For Apple Pay, the fingerprint is based on the tokenized card number and may vary based on the user's device.
    /// This field can be used to identify specific payment methods across multiple accounts on your platform.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fingerprint")]
    [MaxLength(100)]
    public string? Fingerprint { get; init; }

    /// <summary>
    /// The name of the cardholder as it appears on the card.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("holderName")]
    public string? HolderName { get; init; }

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
    /// Last four digits of the card number
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastFourCardNumber")]
    [StringLength(4, MinimumLength = 4)]
    public string? LastFourCardNumber { get; init; }

    /// <summary>
    /// Identifier for the point of sale reader app.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("applicationId")]
    public string? ApplicationId { get; init; }

    /// <summary>
    /// Name label for the point of sale reader app.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("applicationName")]
    public string? ApplicationName { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
