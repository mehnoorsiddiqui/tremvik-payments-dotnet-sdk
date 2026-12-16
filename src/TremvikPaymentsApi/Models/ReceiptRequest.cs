using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Core.Validation;
using TremvikPaymentsApi.Core.Validation.Attributes;
using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// A receipt request for a specific payment, schedule, or schedule occurrence.
/// </summary>
public record ReceiptRequest
{
    [JsonPropertyName("kind")]
    public required ReceiptKind Kind
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The email address to send the receipt to.
    /// Either email or emailAccountId must be provided, but not both.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("email")]
    [MaxLength(255)]
    [Format(FormatKind.Email)]
    public string? Email { get; init; }

    /// <summary>
    /// The accountId to send the receipt to.
    /// Either email or emailAccountId must be provided, but not both.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("emailAccountId")]
    public string? EmailAccountId { get; init; }

    /// <summary>
    /// The ID of the payment associated with this receipt.
    /// Exactly one of forPaymentId, forScheduleId, or forOccurrenceId must be provided.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("forPaymentId")]
    public string? ForPaymentId { get; init; }

    /// <summary>
    /// The ID of the schedule associated with this receipt.
    /// Exactly one of forPaymentId, forScheduleId, or forOccurrenceId must be provided.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("forScheduleId")]
    public string? ForScheduleId { get; init; }

    /// <summary>
    /// The ID of the schedule occurrence associated with this receipt.
    /// Exactly one of forPaymentId, forScheduleId, or forOccurrenceId must be provided.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("forOccurrenceId")]
    public string? ForOccurrenceId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
