using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Extensions;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

public record OnboardingInviteErrorError
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("returnURL")]
    public string? ReturnUrl { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("serviceAgreementURL")]
    public string? ServiceAgreementUrl { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scopes")]
    public IReadOnlyDictionary<string, string>? Scopes
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("features")]
    public IReadOnlyDictionary<string, string>? Features
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("feePlanCodes")]
    public IReadOnlyDictionary<string, string>? FeePlanCodes
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(OnboardingInviteErrorError? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ReturnUrl.ValueEquals(other.ReturnUrl)
            && ServiceAgreementUrl.ValueEquals(other.ServiceAgreementUrl)
            && Scopes.ValueEquals(other.Scopes)
            && Features.ValueEquals(other.Features)
            && FeePlanCodes.ValueEquals(other.FeePlanCodes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ReturnUrl);
        hash.AddValue(ServiceAgreementUrl);
        hash.AddValue(Scopes);
        hash.AddValue(Features);
        hash.AddValue(FeePlanCodes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
