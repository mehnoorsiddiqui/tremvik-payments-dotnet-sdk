using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Extensions;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// Describes identity verification status and relevant identity verification documents.
/// </summary>
public record Verification
{
    /// <summary>
    /// Possible states an account verification can be in.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("verificationStatus")]
    public AccountVerificationStatus? VerificationStatus { get; init; }

    /// <summary>
    /// Possible states an account verification can be in.
    /// </summary>
    [JsonPropertyName("status")]
    public required VerificationStatus Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Additional detail for a verification status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("details")]
    public VerificationStatusDetail? Details { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("documents")]
    public IReadOnlyList<Document>? Documents { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Verification? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return VerificationStatus.ValueEquals(other.VerificationStatus)
            && Status.ValueEquals(other.Status)
            && Details.ValueEquals(other.Details)
            && Documents.ValueEquals(other.Documents)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(VerificationStatus);
        hash.AddValue(Status);
        hash.AddValue(Details);
        hash.AddValue(Documents);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
