using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

public record SimulationSpendMerchantData
{
    /// <summary>
    /// External identifier used to identify the merchant with the card brand.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("networkId")]
    [StringLength(15, MinimumLength = 1)]
    public string? NetworkId { get; init; }

    /// <summary>
    /// Name of the merchant.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    [StringLength(25, MinimumLength = 1)]
    public string? Name { get; init; }

    /// <summary>
    /// The merchant's location.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("city")]
    [StringLength(13, MinimumLength = 1)]
    public string? City { get; init; }

    /// <summary>
    /// Two-letter country code.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("country")]
    [StringLength(2, MinimumLength = 2)]
    public string? Country { get; init; }

    /// <summary>
    /// The merchant's five-digit postal code.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("postalCode")]
    [StringLength(5, MinimumLength = 5)]
    public string? PostalCode { get; init; }

    /// <summary>
    /// The merchant's two-letter state abbreviation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("state")]
    [StringLength(2, MinimumLength = 2)]
    public string? State { get; init; }

    /// <summary>
    /// The Merchant Category Code.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mcc")]
    [StringLength(4, MinimumLength = 4)]
    public string? Mcc { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
