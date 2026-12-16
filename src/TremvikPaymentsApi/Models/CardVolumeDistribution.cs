using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

public record CardVolumeDistribution
{
    [JsonPropertyName("ecommercePercentage")]
    public required int EcommercePercentage { get; init; }

    [JsonPropertyName("cardPresentPercentage")]
    public required int CardPresentPercentage { get; init; }

    [JsonPropertyName("mailOrPhonePercentage")]
    public required int MailOrPhonePercentage { get; init; }

    [JsonPropertyName("debtRepaymentPercentage")]
    public required int DebtRepaymentPercentage { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
