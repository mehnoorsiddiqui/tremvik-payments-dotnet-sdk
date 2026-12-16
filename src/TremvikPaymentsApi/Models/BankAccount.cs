using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Extensions;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// Describes a bank account linked to a Tremvik account.
/// </summary>
public record BankAccount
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
    /// The reason the bank account status changed to the current value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("statusReason")]
    public BankAccountStatusReason? StatusReason { get; init; }

    /// <summary>
    /// Reason for, and details related to, an <c>errored</c> or <c>verificationFailed</c> bank account status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("exceptionDetails")]
    public BankAccountException? ExceptionDetails { get; init; }

    /// <summary>
    /// Includes any payment methods generated for a newly created bank account, removing the need to
    /// call the List Payment Methods endpoint following a successful Create BankAccount request.
    /// <para>
    /// <b>NOTE: This field is only populated for Create BankAccount requests made with the <c>X-Response-Mode</c> header.</b>
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("paymentMethods")]
    public IReadOnlyList<BasicPaymentMethod>? PaymentMethods { get; init; }

    /// <summary>
    /// The outcome of a requested risk-verification attempt. <c>notAttempted</c> when
    /// <c>requestRiskVerification</c> was not set, or the calling account was not allowlisted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("riskVerificationOutcome")]
    public RiskVerificationOutcome? RiskVerificationOutcome { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BankAccount? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return BankAccountId.ValueEquals(other.BankAccountId)
            && Fingerprint.ValueEquals(other.Fingerprint)
            && Status.ValueEquals(other.Status)
            && HolderName.ValueEquals(other.HolderName)
            && HolderType.ValueEquals(other.HolderType)
            && BankName.ValueEquals(other.BankName)
            && BankAccountType.ValueEquals(other.BankAccountType)
            && RoutingNumber.ValueEquals(other.RoutingNumber)
            && LastFourAccountNumber.ValueEquals(other.LastFourAccountNumber)
            && UpdatedOn.ValueEquals(other.UpdatedOn)
            && StatusReason.ValueEquals(other.StatusReason)
            && ExceptionDetails.ValueEquals(other.ExceptionDetails)
            && PaymentMethods.ValueEquals(other.PaymentMethods)
            && RiskVerificationOutcome.ValueEquals(other.RiskVerificationOutcome)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(BankAccountId);
        hash.AddValue(Fingerprint);
        hash.AddValue(Status);
        hash.AddValue(HolderName);
        hash.AddValue(HolderType);
        hash.AddValue(BankName);
        hash.AddValue(BankAccountType);
        hash.AddValue(RoutingNumber);
        hash.AddValue(LastFourAccountNumber);
        hash.AddValue(UpdatedOn);
        hash.AddValue(StatusReason);
        hash.AddValue(ExceptionDetails);
        hash.AddValue(PaymentMethods);
        hash.AddValue(RiskVerificationOutcome);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
