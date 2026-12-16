using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// Describes a Google Pay token on a Tremvik account.
/// </summary>
public record GooglePayResponse
{
    /// <summary>
    /// The unique identifier of the Google Pay token.
    /// </summary>
    [JsonPropertyName("tokenId")]
    public required string TokenId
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
    /// User-friendly name of the tokenized card returned by Google Pay.
    /// <para>
    ///   It usually contains the last four digits of the underlying card.
    ///   There is no standard format.
    /// </para>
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
    /// The last four digits of the Google Pay token, which may differ from the tokenized card's last four digits.
    /// </summary>
    [JsonPropertyName("dynamicLastFour")]
    [StringLength(4, MinimumLength = 4)]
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

    /// <summary>
    /// The authentication method used for the Google Pay token.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("authMethod")]
    public AuthMethod? AuthMethod { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
