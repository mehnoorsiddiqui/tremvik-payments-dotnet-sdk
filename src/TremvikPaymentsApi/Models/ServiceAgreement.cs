using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// Describes the acceptance of the Service agreement.
/// </summary>
public record ServiceAgreement
{
    /// <summary>
    /// The date and time the service agreement were accepted.
    /// </summary>
    [JsonPropertyName("acceptedDate")]
    public required DateTimeOffset AcceptedDate { get; init; }

    /// <summary>
    /// The IP address (IPv4 or IPv6) from which the service agreement were accepted.
    /// </summary>
    [JsonPropertyName("acceptedIP")]
    public required string AcceptedIp
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
