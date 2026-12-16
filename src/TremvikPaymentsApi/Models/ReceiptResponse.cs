using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Extensions;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Core.Validation;
using TremvikPaymentsApi.Core.Validation.Attributes;
using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Models;

public record ReceiptResponse
{
    /// <summary>
    /// Unique identifier for the receipt request.
    /// </summary>
    [JsonPropertyName("receiptId")]
    public required string ReceiptId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// AccountId for which the receipt request was created.
    /// </summary>
    [JsonPropertyName("createdBy")]
    public required string CreatedBy
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The date and time the receipt was disabled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("disabledOn")]
    public DateTimeOffset? DisabledOn { get; init; }

    /// <summary>
    /// The type of receipt.
    /// </summary>
    [JsonPropertyName("kind")]
    public required ReceiptKind Kind
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The email address the receipt is sent to.
    /// Either email or emailAccountId will be in the response, but not both.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("email")]
    [MaxLength(255)]
    [Format(FormatKind.Email)]
    public string? Email { get; init; }

    /// <summary>
    /// The accountId the receipt is sent to.
    /// Either email or emailAccountId will be in the response, but not both.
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

    /// <summary>
    /// The list of receipts that have been sent.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sentFor")]
    public IReadOnlyList<SentReceipt>? SentFor { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ReceiptResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ReceiptId.ValueEquals(other.ReceiptId)
            && CreatedBy.ValueEquals(other.CreatedBy)
            && DisabledOn.ValueEquals(other.DisabledOn)
            && Kind.ValueEquals(other.Kind)
            && Email.ValueEquals(other.Email)
            && EmailAccountId.ValueEquals(other.EmailAccountId)
            && ForPaymentId.ValueEquals(other.ForPaymentId)
            && ForScheduleId.ValueEquals(other.ForScheduleId)
            && ForOccurrenceId.ValueEquals(other.ForOccurrenceId)
            && SentFor.ValueEquals(other.SentFor)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ReceiptId);
        hash.AddValue(CreatedBy);
        hash.AddValue(DisabledOn);
        hash.AddValue(Kind);
        hash.AddValue(Email);
        hash.AddValue(EmailAccountId);
        hash.AddValue(ForPaymentId);
        hash.AddValue(ForScheduleId);
        hash.AddValue(ForOccurrenceId);
        hash.AddValue(SentFor);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
