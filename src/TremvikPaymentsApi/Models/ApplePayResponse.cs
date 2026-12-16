using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// Describes an Apple Pay token on a Tremvik account.
/// </summary>
public record ApplePayResponse
{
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
    /// User-friendly name of the tokenized card returned by Apple.
    ///
    ///   It usually contains the brand and the last four digits of the underlying card.
    ///   There is no standard format.
    /// </summary>
    [JsonPropertyName("cardDisplayName")]
    public required string CardDisplayName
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
    /// The expiration date of the card or token.
    /// </summary>
    [JsonPropertyName("expiration")]
    public required CardExpiration Expiration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The last four digits of the Apple Pay token, which may differ from the tokenized card's last four digits.
    /// </summary>
    [JsonPropertyName("dynamicLastFour")]
    public required string DynamicLastFour
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Country where the underlying card was issued.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("issuerCountry")]
    public string? IssuerCountry { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
