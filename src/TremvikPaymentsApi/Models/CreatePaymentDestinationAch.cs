using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Extensions;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

public record CreatePaymentDestinationAch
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

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("addenda")]
    public IReadOnlyList<CreatePaymentAchAddendaRecord>? Addenda { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreatePaymentDestinationAch? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CompanyEntryDescription.ValueEquals(other.CompanyEntryDescription)
            && OriginatingCompanyName.ValueEquals(other.OriginatingCompanyName)
            && Addenda.ValueEquals(other.Addenda)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CompanyEntryDescription);
        hash.AddValue(OriginatingCompanyName);
        hash.AddValue(Addenda);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
