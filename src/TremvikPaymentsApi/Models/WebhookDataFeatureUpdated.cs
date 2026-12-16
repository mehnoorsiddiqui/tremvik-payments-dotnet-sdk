using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Models;

public record WebhookDataFeatureUpdated
{
    [JsonPropertyName("accountId")]
    public required string AccountId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("foreignId")]
    public string? ForeignId { get; init; }

    /// <summary>
    /// Tremvik account features.
    /// <para>
    /// <b>Deprecated features</b>
    /// </para>
    /// <para>
    /// The <c>disburse</c>, <c>receive</c>, and <c>purse</c> feature IDs are deprecated. Request granular features instead (for example, <c>disburse:ach</c>, <c>receive:card</c>, or <c>purse:balance</c>). Deprecated values will be removed in a future API version.
    /// </para>
    /// <para>
    ///
    /// </para>
    /// <para>
    /// The <c>live-app</c>, <c>platform:live-app</c>, and / or <c>platform:purse-payments</c> features might appear in the list for your Partner account. These are read-only features that Tremvik requests. These features remain active with your account and require no additional action.
    /// </para>
    /// <para>
    /// The <c>platform:stored-funds</c> feature might appear in the list for accounts enrolled in Stored funds. This is a read-only feature that Tremvik requests. It requires no additional action.
    /// </para>
    /// </summary>
    [JsonPropertyName("featureId")]
    public required FeatureId FeatureId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The status of the feature requested for an account.
    /// </summary>
    [JsonPropertyName("status")]
    public required FeatureStatus Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
