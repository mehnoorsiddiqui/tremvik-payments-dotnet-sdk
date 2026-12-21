using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Extensions;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// Renamed in this version: <c>displayName</c> is <c>accountName</c>, and the timestamps end in <c>At</c> (<c>createdAt</c>, <c>updatedAt</c>, <c>disconnectedAt</c>).
/// </summary>
public record Account
{
    /// <summary>
    /// Unique identifier for this account.
    /// </summary>
    [JsonPropertyName("accountId")]
    public required string AccountId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The operating mode for an account.
    /// </summary>
    [JsonPropertyName("mode")]
    public required Mode Mode
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of entity represented by this account.
    /// </summary>
    [JsonPropertyName("accountType")]
    public required AccountType AccountType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name shown for the account: a business's trading name or a person's full name.
    /// </summary>
    [JsonPropertyName("accountName")]
    [MaxLength(64)]
    public required string AccountName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Describes a Tremvik account profile. A profile will have a business, individual, or guest depending on the account's type.
    /// </summary>
    [JsonPropertyName("profile")]
    public required Profile Profile
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Free-form key-value pair list. Useful for storing information that is not captured elsewhere.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("metadata")]
    public IReadOnlyDictionary<string, string>? Metadata
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Describes the acceptance of the Service agreement.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("serviceAgreement")]
    public ServiceAgreement? ServiceAgreement { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("features")]
    public IReadOnlyList<AccountFeature>? Features { get; init; }

    /// <summary>
    /// Describes identity verification status and relevant identity verification documents.
    /// </summary>
    [JsonPropertyName("verification")]
    public required Verification Verification
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Optional alias from a foreign/external system which can be used to reference this resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("foreignId")]
    [MaxLength(64)]
    [RegularExpression("[a-zA-Z0-9,.\\/?:'\"|~!@#$%^&*()+_= -]+")]
    public string? ForeignId { get; init; }

    /// <summary>
    /// User-provided information that can be displayed on credit card transactions for customers to use when
    /// contacting a customer support team. This data is only allowed on a business account.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("customerSupport")]
    public CustomerSupport? CustomerSupport { get; init; }

    /// <summary>
    /// User provided settings to manage an account.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("settings")]
    public Settings? Settings { get; init; }

    [JsonPropertyName("createdAt")]
    public required DateTimeOffset CreatedAt { get; init; }

    [JsonPropertyName("updatedAt")]
    public required DateTimeOffset UpdatedAt { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("disconnectedAt")]
    public DateTimeOffset? DisconnectedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Account? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AccountId.ValueEquals(other.AccountId)
            && Mode.ValueEquals(other.Mode)
            && AccountType.ValueEquals(other.AccountType)
            && AccountName.ValueEquals(other.AccountName)
            && Profile.ValueEquals(other.Profile)
            && Metadata.ValueEquals(other.Metadata)
            && ServiceAgreement.ValueEquals(other.ServiceAgreement)
            && Features.ValueEquals(other.Features)
            && Verification.ValueEquals(other.Verification)
            && ForeignId.ValueEquals(other.ForeignId)
            && CustomerSupport.ValueEquals(other.CustomerSupport)
            && Settings.ValueEquals(other.Settings)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && DisconnectedAt.ValueEquals(other.DisconnectedAt)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AccountId);
        hash.AddValue(Mode);
        hash.AddValue(AccountType);
        hash.AddValue(AccountName);
        hash.AddValue(Profile);
        hash.AddValue(Metadata);
        hash.AddValue(ServiceAgreement);
        hash.AddValue(Features);
        hash.AddValue(Verification);
        hash.AddValue(ForeignId);
        hash.AddValue(CustomerSupport);
        hash.AddValue(Settings);
        hash.AddValue(CreatedAt);
        hash.AddValue(UpdatedAt);
        hash.AddValue(DisconnectedAt);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
