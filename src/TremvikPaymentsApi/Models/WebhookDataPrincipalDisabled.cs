using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

public record WebhookDataPrincipalDisabled
{
    [JsonPropertyName("accountId")]
    public required string AccountId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("principalId")]
    public required string PrincipalId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
