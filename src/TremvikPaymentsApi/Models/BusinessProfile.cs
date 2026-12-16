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

/// <summary>
/// Describes a business.
/// </summary>
public record BusinessProfile
{
    /// <summary>
    /// The legal name under which the entity is registered.
    /// </summary>
    [JsonPropertyName("legalBusinessName")]
    [MaxLength(64)]
    [RegularExpression("[À-ÖØ-öø-ÿ\"'(),.0-9A-Za-z~ &!+:/-]*")]
    public required string LegalBusinessName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A registered trade name under which the business operates, if different from its legal name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("doingBusinessAs")]
    [MaxLength(64)]
    [RegularExpression("[À-ÖØ-öø-ÿ\"'(),.0-9A-Za-z~ &!+:/-]*")]
    public string? DoingBusinessAs { get; init; }

    /// <summary>
    /// The type of entity represented by this business.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("businessType")]
    public BusinessType? BusinessType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("address")]
    public Address? Address { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("phone")]
    public PhoneNumber? Phone { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("email")]
    [MaxLength(255)]
    [Format(FormatKind.Email)]
    public string? Email { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("website")]
    [MaxLength(100)]
    [Format(FormatKind.Uri)]
    public string? Website { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    [StringLength(100, MinimumLength = 10)]
    [RegularExpression("[a-zA-Z0-9,.\\/?:'\"|~!@#$%^&*()+_= -]+")]
    public string? Description { get; init; }

    /// <summary>
    /// Indicates whether a tax ID has been provided for this business.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("taxIdProvided")]
    public bool? TaxIdProvided { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("principals")]
    public IReadOnlyList<Principal>? Principals { get; init; }

    [JsonPropertyName("ownersProvided")]
    public required bool OwnersProvided { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("industryCodes")]
    public IndustryCodes? IndustryCodes { get; init; }

    /// <summary>
    /// Classification identifier for the industry. Use the GET industries endpoint to retrieve an array of valid industry details for a merchant, inducing all industry field values.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("industry")]
    public string? Industry { get; init; }

    /// <summary>
    /// If the business is a financial institution, this field describes its bank supervisor.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("bankSupervisor")]
    public BankSupervisor? BankSupervisor { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BusinessProfile? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return LegalBusinessName.ValueEquals(other.LegalBusinessName)
            && DoingBusinessAs.ValueEquals(other.DoingBusinessAs)
            && BusinessType.ValueEquals(other.BusinessType)
            && Address.ValueEquals(other.Address)
            && Phone.ValueEquals(other.Phone)
            && Email.ValueEquals(other.Email)
            && Website.ValueEquals(other.Website)
            && Description.ValueEquals(other.Description)
            && TaxIdProvided.ValueEquals(other.TaxIdProvided)
            && Principals.ValueEquals(other.Principals)
            && OwnersProvided.ValueEquals(other.OwnersProvided)
            && IndustryCodes.ValueEquals(other.IndustryCodes)
            && Industry.ValueEquals(other.Industry)
            && BankSupervisor.ValueEquals(other.BankSupervisor)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(LegalBusinessName);
        hash.AddValue(DoingBusinessAs);
        hash.AddValue(BusinessType);
        hash.AddValue(Address);
        hash.AddValue(Phone);
        hash.AddValue(Email);
        hash.AddValue(Website);
        hash.AddValue(Description);
        hash.AddValue(TaxIdProvided);
        hash.AddValue(Principals);
        hash.AddValue(OwnersProvided);
        hash.AddValue(IndustryCodes);
        hash.AddValue(Industry);
        hash.AddValue(BankSupervisor);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
