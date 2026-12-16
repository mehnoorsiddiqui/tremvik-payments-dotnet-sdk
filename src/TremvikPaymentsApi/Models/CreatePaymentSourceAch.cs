using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Extensions;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Models;

public record CreatePaymentSourceAch
{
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
    /// An optional override of your default ACH hold period in banking days. The hold period must be longer than or equal to your default setting.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("debitHoldPeriod")]
    public DebitHoldPeriod? DebitHoldPeriod { get; init; }

    /// <summary>
    /// Code used to identify the ACH authorization method.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("secCode")]
    public SecCode? SecCode { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("addenda")]
    public IReadOnlyList<CreatePaymentAchAddendaRecord>? Addenda { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreatePaymentSourceAch? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CompanyEntryDescription.ValueEquals(other.CompanyEntryDescription)
            && OriginatingCompanyName.ValueEquals(other.OriginatingCompanyName)
            && DebitHoldPeriod.ValueEquals(other.DebitHoldPeriod)
            && SecCode.ValueEquals(other.SecCode)
            && Addenda.ValueEquals(other.Addenda)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CompanyEntryDescription);
        hash.AddValue(OriginatingCompanyName);
        hash.AddValue(DebitHoldPeriod);
        hash.AddValue(SecCode);
        hash.AddValue(Addenda);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
