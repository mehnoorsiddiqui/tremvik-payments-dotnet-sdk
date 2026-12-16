using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Models;

public record CardPaymentOptions
{
    /// <summary>
    /// An optional override of the default card statement descriptor for a payment. Accounts must be enabled by Tremvik to set this field.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dynamicDescriptor")]
    [StringLength(22, MinimumLength = 4)]
    public string? DynamicDescriptor { get; init; }

    /// <summary>
    /// Specifies the nature and initiator of a transaction.
    /// <para>
    /// Crucial for recurring and merchant-initiated transactions as per card scheme rules.
    /// Omit for customer-initiated e-commerce transactions.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("transactionSource")]
    public TransactionSource? TransactionSource { get; init; }

    /// <summary>
    /// When funds for a <c>card-payment</c> payment are captured.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("captureMethod")]
    public CaptureMethod? CaptureMethod { get; init; }

    /// <summary>
    /// Whether an extended authorization hold was requested.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isExtendedAuthorizationRequested")]
    public bool? IsExtendedAuthorizationRequested { get; init; }

    /// <summary>
    /// Whether the authorization was flagged as an estimate.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isEstimatedAuthorization")]
    public bool? IsEstimatedAuthorization { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
