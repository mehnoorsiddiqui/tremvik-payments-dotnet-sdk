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
public record ManualServiceAgreementUpdate
{
    /// <summary>
    /// The date and time the service agreement were accepted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("acceptedDate")]
    public DateTimeOffset? AcceptedDate { get; init; }

    /// <summary>
    /// The IP address (IPv4 or IPv6) from which the service agreement were accepted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("acceptedIP")]
    public string? AcceptedIp { get; init; }

    /// <summary>
    /// The user-agent of the user making the request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("acceptedUserAgent")]
    [MaxLength(255)]
    public string? AcceptedUserAgent { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("acceptedDomain")]
    [Format(FormatKind.Uri)]
    public string? AcceptedDomain { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
