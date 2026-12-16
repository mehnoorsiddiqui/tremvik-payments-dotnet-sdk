using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// Controls for payments created through a given partner
/// </summary>
public record PaymentControls
{
    /// <summary>
    /// ID of the merchant account.
    /// </summary>
    [JsonPropertyName("accountId")]
    [MaxLength(36)]
    public required string AccountId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// ID of the partner account.
    /// </summary>
    [JsonPropertyName("partnerAccountId")]
    [MaxLength(36)]
    public required string PartnerAccountId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Indicates if the account is configured for debt repayment.
    /// </summary>
    [JsonPropertyName("debtRepayment")]
    public required bool DebtRepayment { get; init; }

    /// <summary>
    /// Indicates if the account is allowed to set dynamic descriptors on payments.
    /// </summary>
    [JsonPropertyName("allowDynamicDescriptor")]
    public required bool AllowDynamicDescriptor { get; init; }

    /// <summary>
    /// Indicates if the account is allowed to apply surcharges to payments.
    /// </summary>
    [JsonPropertyName("allowSurcharge")]
    public required bool AllowSurcharge { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
