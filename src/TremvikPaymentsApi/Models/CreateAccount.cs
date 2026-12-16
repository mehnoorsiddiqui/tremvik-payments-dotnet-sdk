using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Extensions;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Models;

public record CreateAccount
{
    /// <summary>
    /// <c>individual</c> for a person, <c>business</c> for a company.
    /// </summary>
    [JsonPropertyName("accountType")]
    public required CreateAccountType AccountType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Details of the person or the business. Fill <c>individual</c> or <c>business</c> to match <c>accountType</c>.
    /// </summary>
    [JsonPropertyName("profile")]
    public required CreateProfile Profile
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Your own key-value data, stored with the account and returned with it.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("metadata")]
    public IReadOnlyDictionary<string, string>? Metadata
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("serviceAgreement")]
    public ServiceAgreementPayload? ServiceAgreement { get; init; }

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

    /// <summary>
    /// Features to request when the account is created. Request granular feature IDs that match your use case.
    /// <para>
    ///
    /// </para>
    /// <para>
    /// The <c>disburse</c>, <c>receive</c>, and <c>purse</c> feature IDs are deprecated. Use granular values such as <c>disburse:ach</c>, <c>receive:card</c>, or <c>purse:balance</c> instead.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("features")]
    public IReadOnlyList<FeatureId>? Features { get; init; }

    /// <summary>
    /// The operating mode for an account.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mode")]
    public Mode? Mode { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateAccount? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AccountType.ValueEquals(other.AccountType)
            && Profile.ValueEquals(other.Profile)
            && Metadata.ValueEquals(other.Metadata)
            && ServiceAgreement.ValueEquals(other.ServiceAgreement)
            && ForeignId.ValueEquals(other.ForeignId)
            && CustomerSupport.ValueEquals(other.CustomerSupport)
            && Settings.ValueEquals(other.Settings)
            && Features.ValueEquals(other.Features)
            && Mode.ValueEquals(other.Mode)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AccountType);
        hash.AddValue(Profile);
        hash.AddValue(Metadata);
        hash.AddValue(ServiceAgreement);
        hash.AddValue(ForeignId);
        hash.AddValue(CustomerSupport);
        hash.AddValue(Settings);
        hash.AddValue(Features);
        hash.AddValue(Mode);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
