using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Extensions;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// Billing contact information as returned from Apple Pay.
///
///   Refer to <see href="https://developer.apple.com/documentation/apple_pay_on_the_web/applepaypaymentcontact">Apple's documentation</see>
///   for more information.
/// </summary>
public record AppleBillingContact
{
    /// <summary>
    /// Address lines 1 and 2 for the contact.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("addressLines")]
    public IReadOnlyList<string>? AddressLines { get; init; }

    /// <summary>
    /// The contact's city.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("locality")]
    public string? Locality { get; init; }

    /// <summary>
    /// The contact's postal code.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("postalCode")]
    public string? PostalCode { get; init; }

    /// <summary>
    /// The contact's two-letter state code.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("administrativeArea")]
    public string? AdministrativeArea { get; init; }

    /// <summary>
    /// The contact's two-letter ISO 3166
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("countryCode")]
    public string? CountryCode { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AppleBillingContact? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AddressLines.ValueEquals(other.AddressLines)
            && Locality.ValueEquals(other.Locality)
            && PostalCode.ValueEquals(other.PostalCode)
            && AdministrativeArea.ValueEquals(other.AdministrativeArea)
            && CountryCode.ValueEquals(other.CountryCode)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AddressLines);
        hash.AddValue(Locality);
        hash.AddValue(PostalCode);
        hash.AddValue(AdministrativeArea);
        hash.AddValue(CountryCode);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
