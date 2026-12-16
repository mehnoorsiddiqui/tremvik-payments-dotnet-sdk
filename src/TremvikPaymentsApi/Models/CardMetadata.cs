using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Core.Validation;
using TremvikPaymentsApi.Core.Validation.Attributes;
using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// Metadata describing a card.
/// </summary>
public record CardMetadata
{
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
    /// The card brand.
    /// </summary>
    [JsonPropertyName("brand")]
    public required CardBrand Brand
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The category or level of the card defined by the issuer.
    /// Examples include, but not limited to, "REWARDS", "TRADITIONAL REWARDS", "CLASSIC", and "CORPORATE PURCHASING".
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cardCategory")]
    public string? CardCategory { get; init; }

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
    /// If true, the card is for commercial use, or associated with a business.
    /// If false, the card is associated with a general consumer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("commercial")]
    public bool? Commercial { get; init; }

    /// <summary>
    /// If true, the card program bank is regulated, and the scheme fees for debit transactions will be limited based on the Durbin Amendment.
    /// If false, the card program bank is not regulated, and the scheme fees will not be limited.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("regulated")]
    public bool? Regulated { get; init; }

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
    /// Phone number of the issuer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("issuerPhone")]
    public string? IssuerPhone { get; init; }

    /// <summary>
    /// URL of the issuer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("issuerURL")]
    [Format(FormatKind.Uri)]
    public string? IssuerUrl { get; init; }

    /// <summary>
    /// Indicates if the card supports domestic card-debit payment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("domesticCardDebit")]
    public DomesticCardDebit? DomesticCardDebit { get; init; }

    /// <summary>
    /// Indicates which level of domestic card-credit payment is supported by the card, if any.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("domesticCardCredit")]
    public DomesticCardCredit? DomesticCardCredit { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
