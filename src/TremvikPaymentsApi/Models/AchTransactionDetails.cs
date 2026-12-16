using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Extensions;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// ACH specific details about the transaction.
/// </summary>
public record AchTransactionDetails
{
    /// <summary>
    /// Status of a transaction within the ACH lifecycle.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public AchTransactionStatus? Status { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("traceNumber")]
    [MaxLength(15)]
    public string? TraceNumber { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("return")]
    public AchException? Return { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("correction")]
    public AchException? Correction { get; init; }

    /// <summary>
    /// An optional override of the default NACHA company entry description for a payment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("companyEntryDescription")]
    [StringLength(10, MinimumLength = 4)]
    public string? CompanyEntryDescription { get; init; }

    /// <summary>
    /// An optional override of the default NACHA company name for a payment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("originatingCompanyName")]
    [StringLength(16, MinimumLength = 4)]
    public string? OriginatingCompanyName { get; init; }

    /// <summary>
    /// Code used to identify the ACH authorization method.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("secCode")]
    public SecCode? SecCode { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("canceledOn")]
    public DateTimeOffset? CanceledOn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("initiatedOn")]
    public DateTimeOffset? InitiatedOn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("originatedOn")]
    public DateTimeOffset? OriginatedOn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("correctedOn")]
    public DateTimeOffset? CorrectedOn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("returnedOn")]
    public DateTimeOffset? ReturnedOn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("failedOn")]
    public DateTimeOffset? FailedOn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("completedOn")]
    public DateTimeOffset? CompletedOn { get; init; }

    /// <summary>
    /// An optional override of your default ACH hold period in banking days. The hold period must be longer than or equal to your default setting.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("debitHoldPeriod")]
    public DebitHoldPeriod? DebitHoldPeriod { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("addenda")]
    public IReadOnlyList<PaymentAchAddendaRecord>? Addenda { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AchTransactionDetails? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Status.ValueEquals(other.Status)
            && TraceNumber.ValueEquals(other.TraceNumber)
            && Return.ValueEquals(other.Return)
            && Correction.ValueEquals(other.Correction)
            && CompanyEntryDescription.ValueEquals(other.CompanyEntryDescription)
            && OriginatingCompanyName.ValueEquals(other.OriginatingCompanyName)
            && SecCode.ValueEquals(other.SecCode)
            && CanceledOn.ValueEquals(other.CanceledOn)
            && InitiatedOn.ValueEquals(other.InitiatedOn)
            && OriginatedOn.ValueEquals(other.OriginatedOn)
            && CorrectedOn.ValueEquals(other.CorrectedOn)
            && ReturnedOn.ValueEquals(other.ReturnedOn)
            && FailedOn.ValueEquals(other.FailedOn)
            && CompletedOn.ValueEquals(other.CompletedOn)
            && DebitHoldPeriod.ValueEquals(other.DebitHoldPeriod)
            && Addenda.ValueEquals(other.Addenda)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Status);
        hash.AddValue(TraceNumber);
        hash.AddValue(Return);
        hash.AddValue(Correction);
        hash.AddValue(CompanyEntryDescription);
        hash.AddValue(OriginatingCompanyName);
        hash.AddValue(SecCode);
        hash.AddValue(CanceledOn);
        hash.AddValue(InitiatedOn);
        hash.AddValue(OriginatedOn);
        hash.AddValue(CorrectedOn);
        hash.AddValue(ReturnedOn);
        hash.AddValue(FailedOn);
        hash.AddValue(CompletedOn);
        hash.AddValue(DebitHoldPeriod);
        hash.AddValue(Addenda);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
