using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// Describes the distribution of card transactions by payment method.
/// </summary>
public record CardAcceptanceMethods
{
    /// <summary>
    /// Percentage of card transactions that are in-person payments. Minimum value is 0, maximum is 100.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("inPersonPercentage")]
    public int? InPersonPercentage { get; init; }

    /// <summary>
    /// Percentage of card transactions that are mail or phone payments. Minimum value is 0, maximum is 100.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mailOrPhonePercentage")]
    public int? MailOrPhonePercentage { get; init; }

    /// <summary>
    /// Percentage of card transactions that are online payments. Minimum value is 0, maximum is 100.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("onlinePercentage")]
    public int? OnlinePercentage { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
