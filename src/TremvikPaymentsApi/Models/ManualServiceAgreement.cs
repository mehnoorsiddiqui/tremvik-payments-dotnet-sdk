using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Core.Validation;
using TremvikPaymentsApi.Core.Validation.Attributes;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// Describes the acceptance of the Service agreement. All data is required, and must be from the user.
/// </summary>
public record ManualServiceAgreement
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

    /// <summary>
    /// The user-agent of the user making the request.
    /// </summary>
    [JsonPropertyName("acceptedUserAgent")]
    [MaxLength(255)]
    public required string AcceptedUserAgent
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("acceptedDomain")]
    [Format(FormatKind.Uri)]
    public required string AcceptedDomain
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
