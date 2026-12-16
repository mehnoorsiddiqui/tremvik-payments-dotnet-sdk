using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// A fee incurred by a user.
/// </summary>
public record IncurredFee
{
    /// <summary>
    /// A unique identifier for a Tremvik resource. Supports UUID format (xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx) or typed format with base32-encoded UUID and type suffix (e.g., kuoaydiojf7uszaokc2ggnaaaa_xfer).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("feeId")]
    [MaxLength(36)]
    public string? FeeId { get; init; }

    /// <summary>
    /// Account ID the fee belongs to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("accountId")]
    [MaxLength(36)]
    public string? AccountId { get; init; }

    /// <summary>
    /// Purse ID associated with the fee.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("purseId")]
    [MaxLength(36)]
    public string? PurseId { get; init; }

    /// <summary>
    /// Timestamp when the fee was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdOn")]
    public DateTimeOffset? CreatedOn { get; init; }

    /// <summary>
    /// Name of the fee.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("feeName")]
    public string? FeeName { get; init; }

    /// <summary>
    /// The fee amount.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("amount")]
    public AmountDecimal? Amount { get; init; }

    /// <summary>
    /// Object indicating what generated the fee (PaymentId, CardId, DisputeId, AccountId, or BankAccountId).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("generatedBy")]
    public GeneratedBy? GeneratedBy { get; init; }

    /// <summary>
    /// Describes the source of the fee, such as a Tremvik-set processing fee, a network pass-through fee, or an interchange or discount fee.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("feeGroup")]
    public string? FeeGroup { get; init; }

    /// <summary>
    /// The program assigned by the card network that determines the interchange rate for the fee. Present only for interchange or discount fees.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("feeProgram")]
    public string? FeeProgram { get; init; }

    /// <summary>
    /// Unique identifier for this residual payment calculation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("residualId")]
    [MaxLength(36)]
    public string? ResidualId { get; init; }

    /// <summary>
    /// Indicates which party to the payments bore this fee.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("feePaidBy")]
    public FeePaidBy? FeePaidBy { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
