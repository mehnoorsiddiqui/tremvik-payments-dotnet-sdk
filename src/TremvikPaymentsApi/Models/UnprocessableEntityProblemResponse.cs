using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// The request was well-formed, but the contents failed validation. Check the request for missing or invalid fields.
/// </summary>
public record UnprocessableEntityProblemResponse
{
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
    [JsonPropertyName("body")]
    public required ProblemDetails Body
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
