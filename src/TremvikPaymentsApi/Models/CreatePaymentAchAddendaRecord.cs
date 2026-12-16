using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// An addenda record to be added to an ACH payment
/// </summary>
public record CreatePaymentAchAddendaRecord
{
    /// <summary>
    /// The raw ACH addenda record. Must only contain valid NACHA characters. JSON is UTF-8. Tremvik originates each character as one byte in the Nacha file.
    /// </summary>
    [JsonPropertyName("record")]
    [MaxLength(80)]
    public required string Record
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
