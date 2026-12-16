using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// The authorization code of a Datafeed account which allows a processor to retrieve a linked payment account.
/// <para>
/// <c>sandbox</c> - When linking a bank account to a <c>sandbox</c> account using a Datafeed authorization code it will utilize Datafeed's sandbox environment.
/// The Datafeed authorization code provided must be generated from Datafeed's sandbox environment.
/// </para>
/// </summary>
public record DatafeedAuthorizationCode
{
    [JsonPropertyName("authorizationCode")]
    public required string AuthorizationCode
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
