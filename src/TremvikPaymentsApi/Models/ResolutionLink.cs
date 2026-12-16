using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// A temporary, secure link sent to a merchant to resolve account requirements such as KYC verification or document uploads.
/// </summary>
public record ResolutionLink
{
    /// <summary>
    /// A unique nanoid identifier for the resolution link.
    /// </summary>
    [JsonPropertyName("code")]
    public required string Code
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the merchant account this resolution link is associated with.
    /// </summary>
    [JsonPropertyName("accountId")]
    [MaxLength(36)]
    public required string AccountId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the partner account this resolution link is associated with.
    /// </summary>
    [JsonPropertyName("partnerAccountId")]
    [MaxLength(36)]
    public required string PartnerAccountId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The recipient contact information for the resolution link.
    /// </summary>
    [JsonPropertyName("recipient")]
    public required string Recipient
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The URL of the resolution link.
    /// </summary>
    [JsonPropertyName("url")]
    public required string Url
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The current status of the resolution link.
    /// </summary>
    [JsonPropertyName("status")]
    public required ResolutionLinkStatus Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The date and time the resolution link was created.
    /// </summary>
    [JsonPropertyName("createdOn")]
    public required DateTimeOffset CreatedOn { get; init; }

    /// <summary>
    /// The date and time the resolution link was last updated.
    /// </summary>
    [JsonPropertyName("updatedOn")]
    public required DateTimeOffset UpdatedOn { get; init; }

    /// <summary>
    /// The date and time the resolution link was disabled, if applicable.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("disabledOn")]
    public DateTimeOffset? DisabledOn { get; init; }

    /// <summary>
    /// The date and time the resolution link expires.
    /// </summary>
    [JsonPropertyName("expiresOn")]
    public required DateTimeOffset ExpiresOn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
