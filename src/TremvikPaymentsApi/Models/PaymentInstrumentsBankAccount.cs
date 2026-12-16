using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// A bank account as contained within a payment method.
/// </summary>
public record PaymentInstrumentsBankAccount
{
    [JsonPropertyName("bankAccountId")]
    public required string BankAccountId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Once the bank account is linked, we don't reveal the full bank account number.
    /// <para>
    /// The fingerprint acts as a way to identify whether two linked bank accounts are the same.
    /// </para>
    /// </summary>
    [JsonPropertyName("fingerprint")]
    [MaxLength(100)]
    public required string Fingerprint
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("status")]
    public required BankAccountStatus Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("holderName")]
    public required string HolderName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of holder on a funding source.
    /// </summary>
    [JsonPropertyName("holderType")]
    public required BankAccountHolderType HolderType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("bankName")]
    public required string BankName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The bank account type.
    /// </summary>
    [JsonPropertyName("bankAccountType")]
    public required BankAccountType BankAccountType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("routingNumber")]
    public required string RoutingNumber
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("lastFourAccountNumber")]
    public required string LastFourAccountNumber
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("updatedOn")]
    public required DateTimeOffset UpdatedOn { get; init; }

    /// <summary>
    /// The outcome of a requested risk-verification attempt. <c>notAttempted</c> when
    /// <c>requestRiskVerification</c> was not set, or the calling account was not allowlisted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("riskVerificationOutcome")]
    public RiskVerificationOutcome? RiskVerificationOutcome { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
