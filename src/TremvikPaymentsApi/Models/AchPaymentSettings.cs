using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

public record AchPaymentSettings
{
    /// <summary>
    /// The description that shows up on ACH transactions. This will default to the account's display name on account creation.
    /// </summary>
    [JsonPropertyName("companyName")]
    [StringLength(16, MinimumLength = 1)]
    [RegularExpression("[a-zA-Z0-9- ]+")]
    public required string CompanyName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
