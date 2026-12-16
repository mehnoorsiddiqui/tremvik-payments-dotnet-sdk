using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// User provided settings to manage card payments. This data is only allowed on a business account.
/// </summary>
public record CardPaymentSettings
{
    /// <summary>
    /// The description that shows up on credit card transactions. This will default to the accounts display name on account creation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("statementDescriptor")]
    [StringLength(22, MinimumLength = 4)]
    [RegularExpression("[a-zA-Z0-9.!*-+_ ]+")]
    public string? StatementDescriptor { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
