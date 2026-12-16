using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Extensions;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Core.Validation;
using TremvikPaymentsApi.Core.Validation.Attributes;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// An RFC 9457 problem details error response.
/// For application logic, match the <c>type</c> URI fragment, such as <c>invalid-request</c>,
/// rather than the full URI. For <c>about:blank</c>, use <c>status</c>.
/// Problem types:
/// - <c>about:blank</c> - The HTTP status describes the problem.
/// - <c>https://docs.tremvik.example/errors#invalid-syntax</c> - The request body could not be parsed.
/// - <c>https://docs.tremvik.example/errors#invalid-request</c> - The request failed validation.
/// - <c>https://docs.tremvik.example/errors#state-conflict</c> - The request conflicts with the resource's state.
/// - <c>https://docs.tremvik.example/errors#not-unique</c> - The resource already exists.
/// - <c>https://docs.tremvik.example/errors#rate-limited</c> - The rate limit was exceeded.
/// </summary>
public record ProblemDetails
{
    /// <summary>
    /// Identifies the problem type. Use it to distinguish errors that share an HTTP status, such as <c>state-conflict</c> and <c>not-unique</c> (409).
    /// </summary>
    [JsonPropertyName("type")]
    [Format(FormatKind.Uri)]
    public required string Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A short, human-readable summary of the problem type.
    /// </summary>
    [JsonPropertyName("title")]
    public required string Title
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The HTTP status code for this response.
    /// </summary>
    [JsonPropertyName("status")]
    public required int Status { get; init; }

    /// <summary>
    /// An explanation specific to this occurrence.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("detail")]
    public string? Detail { get; init; }

    /// <summary>
    /// An identifier for this occurrence.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("instance")]
    public string? Instance { get; init; }

    /// <summary>
    /// Field-level validation failures, when applicable.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("errors")]
    public IReadOnlyList<ProblemFieldError>? Errors { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ProblemDetails? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Type.ValueEquals(other.Type)
            && Title.ValueEquals(other.Title)
            && Status.ValueEquals(other.Status)
            && Detail.ValueEquals(other.Detail)
            && Instance.ValueEquals(other.Instance)
            && Errors.ValueEquals(other.Errors)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Type);
        hash.AddValue(Title);
        hash.AddValue(Status);
        hash.AddValue(Detail);
        hash.AddValue(Instance);
        hash.AddValue(Errors);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
