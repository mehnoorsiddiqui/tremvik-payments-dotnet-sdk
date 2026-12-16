using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// An amount of money as a decimal string, for example "12.50" (twelve dollars and fifty cents).
/// </summary>
public record AmountDecimal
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
    /// A decimal-formatted numerical string that represents up to 9 decimal place precision.
    /// <para>
    /// For example, $12.987654321 is '12.987654321'.
    /// </para>
    /// <para>
    /// When you send an amount to create a payment, refund, capture or reversal, at most 2 decimal places are accepted; an amount with more is refused with a validation error. Amounts the API reports, such as fees, can carry more.
    /// </para>
    /// </summary>
    [JsonPropertyName("valueDecimal")]
    [RegularExpression("^\\d+\\.\\d{1,9}$")]
    public required string ValueDecimal
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
