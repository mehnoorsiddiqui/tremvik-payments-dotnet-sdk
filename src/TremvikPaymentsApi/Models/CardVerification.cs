using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// The results of submitting cardholder data to a card network for verification.
/// </summary>
public record CardVerification
{
    /// <summary>
    /// Verification result of the card's CVV.
    /// </summary>
    [JsonPropertyName("cvv")]
    public required CardVerificationResult Cvv
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Verification result of the billing address line 1.
    /// Derived from the same AVS code as <c>postalCode</c>; the card network returns a single code covering both address fields.
    /// </summary>
    [JsonPropertyName("addressLine1")]
    public required CardVerificationResult AddressLine1
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Verification result of the billing address postal code.
    /// Derived from the same AVS code as <c>addressLine1</c>; the card network returns a single code covering both address fields.
    /// </summary>
    [JsonPropertyName("postalCode")]
    public required CardVerificationResult PostalCode
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Verification results of the cardholder's name, broken down by name component.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("accountName")]
    public AccountNameVerification? AccountName { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
