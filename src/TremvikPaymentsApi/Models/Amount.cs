using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// An amount of money as a whole number of the currency's smallest unit (cents for USD).
/// </summary>
public record Amount
{
    /// <summary>
    /// Three-letter ISO 4217 currency code, for example <c>USD</c>.
    /// </summary>
    [JsonPropertyName("currency")]
    [RegularExpression("^[A-Za-z]{3}$")]
    public required string Currency
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Quantity in the smallest unit of the specified currency.
    /// <para>
    /// In USD this is cents, for example, $12.04 is 1204 and $0.99 is 99.
    /// </para>
    /// </summary>
    [JsonPropertyName("value")]
    public required long Value { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
