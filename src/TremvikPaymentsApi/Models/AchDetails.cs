using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

public record AchDetails
{
    /// <summary>
    /// An optional override of the default NACHA company entry description for a payment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("companyEntryDescription")]
    [StringLength(10, MinimumLength = 4)]
    public string? CompanyEntryDescription { get; init; }

    /// <summary>
    /// An optional override of the default NACHA company name for a payment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("originatingCompanyName")]
    [StringLength(16, MinimumLength = 4)]
    public string? OriginatingCompanyName { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
