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

/// <summary>
/// Request to create an onboarding invite.
/// </summary>
public record OnboardingInviteRequest
{
    /// <summary>
    /// Optional URL to redirect the user to after they complete the onboarding process.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("returnURL")]
    [Format(FormatKind.Uri)]
    public string? ReturnUrl { get; init; }

    /// <summary>
    /// Optional URL to your organization's service agreement.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("serviceAgreementURL")]
    [Format(FormatKind.Uri)]
    public string? ServiceAgreementUrl { get; init; }

    /// <summary>
    /// List of scopes you request to use on this
    ///   account. These values are used to determine what can be done with the account onboarded.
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

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("prefill")]
    public CreateAccount? Prefill { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(OnboardingInviteRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ReturnUrl.ValueEquals(other.ReturnUrl)
            && ServiceAgreementUrl.ValueEquals(other.ServiceAgreementUrl)
            && Scopes.ValueEquals(other.Scopes)
            && GrantScopes.ValueEquals(other.GrantScopes)
            && Features.ValueEquals(other.Features)
            && FeePlanCodes.ValueEquals(other.FeePlanCodes)
            && Prefill.ValueEquals(other.Prefill)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ReturnUrl);
        hash.AddValue(ServiceAgreementUrl);
        hash.AddValue(Scopes);
        hash.AddValue(GrantScopes);
        hash.AddValue(Features);
        hash.AddValue(FeePlanCodes);
        hash.AddValue(Prefill);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
