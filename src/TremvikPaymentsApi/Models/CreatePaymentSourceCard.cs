using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Models;

public record CreatePaymentSourceCard
{
    /// <summary>
    /// Text to show on the cardholder's statement for this charge, instead of the account's default.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dynamicDescriptor")]
    [StringLength(22, MinimumLength = 4)]
    public string? DynamicDescriptor { get; init; }

    /// <summary>
    /// Set for a recurring or merchant-initiated charge (<c>first-recurring</c>, <c>recurring</c>, <c>unscheduled</c>); leave it out for a one-off payment the cardholder makes at checkout.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("transactionSource")]
    public TransactionSource? TransactionSource { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
