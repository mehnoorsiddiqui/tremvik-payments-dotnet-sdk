using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Extensions;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Core.Validation;
using TremvikPaymentsApi.Core.Validation.Attributes;
using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Models;

public record OnboardingInvite
{
    /// <summary>
    /// A unique code that identifies an onboarding invite.
    /// </summary>
    [JsonPropertyName("code")]
    public required string Code
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A unique URL, including the invite code, that the recipient can follow to redeem the invitation.
    /// </summary>
    [JsonPropertyName("link")]
    [Format(FormatKind.Uri)]
    public required string Link
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Optional URL to redirect the user to after they complete the onboarding process.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("returnURL")]
    public string? ReturnUrl { get; init; }

    /// <summary>
    /// The service agreement URL set by the inviter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("serviceAgreementURL")]
    public string? ServiceAgreementUrl { get; init; }

    /// <summary>
    /// List of scopes you request to use on this
    /// account. These values are used to determine what can be done with the account onboarded.
    /// </summary>
    [JsonPropertyName("scopes")]
    [MinLength(1)]
    public required IReadOnlyList<ApplicationScope> Scopes
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// List of scopes you grant to allow being used
    ///   by the new account on yourself. These values are used to determine what the account onboarded can do.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("grantScopes")]
    [MinLength(0)]
    public IReadOnlyList<ApplicationScope>? GrantScopes { get; init; }

    /// <summary>
    /// List of features you intend to request for this
    ///   account. These values are used to determine what information to collect from the user during onboarding.
    /// </summary>
    [JsonPropertyName("features")]
    [MinLength(1)]
    public required IReadOnlyList<FeatureId> Features
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// List of fee plan codes to assign the account created by the invitee.
    /// </summary>
    [JsonPropertyName("feePlanCodes")]
    [MinLength(1)]
    public required IReadOnlyList<string> FeePlanCodes
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The account ID of the account that redeemed the invite.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("redeemedAccountId")]
    public string? RedeemedAccountId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("prefill")]
    public CreateAccount? Prefill { get; init; }

    /// <summary>
    /// The account that created the onboarding invite.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("partner")]
    public OnboardingPartnerAccount? Partner { get; init; }

    [JsonPropertyName("createdOn")]
    public required DateTimeOffset CreatedOn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("revokedOn")]
    public DateTimeOffset? RevokedOn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("redeemedOn")]
    public DateTimeOffset? RedeemedOn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(OnboardingInvite? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Code.ValueEquals(other.Code)
            && Link.ValueEquals(other.Link)
            && ReturnUrl.ValueEquals(other.ReturnUrl)
            && ServiceAgreementUrl.ValueEquals(other.ServiceAgreementUrl)
            && Scopes.ValueEquals(other.Scopes)
            && GrantScopes.ValueEquals(other.GrantScopes)
            && Features.ValueEquals(other.Features)
            && FeePlanCodes.ValueEquals(other.FeePlanCodes)
            && RedeemedAccountId.ValueEquals(other.RedeemedAccountId)
            && Prefill.ValueEquals(other.Prefill)
            && Partner.ValueEquals(other.Partner)
            && CreatedOn.ValueEquals(other.CreatedOn)
            && RevokedOn.ValueEquals(other.RevokedOn)
            && RedeemedOn.ValueEquals(other.RedeemedOn)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Code);
        hash.AddValue(Link);
        hash.AddValue(ReturnUrl);
        hash.AddValue(ServiceAgreementUrl);
        hash.AddValue(Scopes);
        hash.AddValue(GrantScopes);
        hash.AddValue(Features);
        hash.AddValue(FeePlanCodes);
        hash.AddValue(RedeemedAccountId);
        hash.AddValue(Prefill);
        hash.AddValue(Partner);
        hash.AddValue(CreatedOn);
        hash.AddValue(RevokedOn);
        hash.AddValue(RedeemedOn);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
