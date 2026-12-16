using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// An addenda record which was added to an ACH payment
/// </summary>
public record PaymentAchAddendaRecord
{
    /// <summary>
    /// The ACH addenda record, which may have masked PII
    /// </summary>
    [JsonPropertyName("record")]
    [MaxLength(80)]
    public required string Record
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Flag indicating whether or not this record has been masked
    /// </summary>
    [JsonPropertyName("isMasked")]
    public required bool IsMasked { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
