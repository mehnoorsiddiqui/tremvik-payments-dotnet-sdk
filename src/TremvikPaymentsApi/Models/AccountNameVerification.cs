using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// The results of submitting cardholder name to a card network for verification.
/// </summary>
public record AccountNameVerification
{
    /// <summary>
    /// Verification result of the cardholder's first name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("firstName")]
    public CardVerificationResult? FirstName { get; init; }

    /// <summary>
    /// Verification result of the cardholder's last name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastName")]
    public CardVerificationResult? LastName { get; init; }

    /// <summary>
    /// Verification result of the cardholder's middle name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("middleName")]
    public CardVerificationResult? MiddleName { get; init; }

    /// <summary>
    /// Verification result of the cardholder's full name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fullName")]
    public CardVerificationResult? FullName { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
