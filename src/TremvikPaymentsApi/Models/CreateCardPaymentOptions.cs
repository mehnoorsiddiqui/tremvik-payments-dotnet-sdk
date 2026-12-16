using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// Options for a new <c>card-payment</c> payment.
/// </summary>
public record CreateCardPaymentOptions
{
    /// <summary>
    /// Text to show on the cardholder's statement for this charge, instead of the account's default.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dynamicDescriptor")]
    [StringLength(22, MinimumLength = 4)]
    public string? DynamicDescriptor { get; init; }

    /// <summary>
    /// Set for a recurring or merchant-initiated charge (<c>first-recurring</c>, <c>recurring</c>, <c>unscheduled</c>); leave it out for a one-off payment the cardholder makes at checkout.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("transactionSource")]
    public TransactionSource? TransactionSource { get; init; }

    /// <summary>
    /// How funds are captured. <c>automatic</c> (default) authorizes and captures the full amount right away.
    /// <c>manual</c> authorizes only; capture later with the capture endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("captureMethod")]
    public CaptureMethod? CaptureMethod { get; init; } = CaptureMethod.Automatic;

    /// <summary>
    /// Requests an extended authorization hold, which keeps the funds reserved longer than the standard window.
    /// The card network may not grant it; check <c>isExtendedAuthorizationGranted</c> in the response.
    /// Requires <c>captureMethod: manual</c>; setting it to <c>true</c> with <c>captureMethod: automatic</c> returns a <c>400</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isExtendedAuthorizationRequested")]
    public bool? IsExtendedAuthorizationRequested { get; init; }

    /// <summary>
    /// Marks the authorized amount as an estimate, for cases where the final amount may differ at capture.
    /// Requires <c>captureMethod: manual</c>; setting it to <c>true</c> with <c>captureMethod: automatic</c> returns a <c>400</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isEstimatedAuthorization")]
    public bool? IsEstimatedAuthorization { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
