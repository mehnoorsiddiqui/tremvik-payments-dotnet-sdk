using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// The expiration date of the card or token.
/// </summary>
public record CardExpiration
{
    /// <summary>
    /// Two-digit month the card expires.
    /// </summary>
    [JsonPropertyName("month")]
    [StringLength(2, MinimumLength = 2)]
    public required string Month
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Two-digit year the card expires.
    /// </summary>
    [JsonPropertyName("year")]
    [StringLength(2, MinimumLength = 2)]
    public required string Year
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
