using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// Authorization and capture amounts for an auth-capture <c>card-payment</c> payment.
/// </summary>
public record PaymentAuthorization
{
    /// <summary>
    /// Identifier for the authorization.
    /// </summary>
    [JsonPropertyName("authorizationId")]
    public required string AuthorizationId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Amount submitted for authorization.
    /// </summary>
    [JsonPropertyName("requestedAmount")]
    public required AmountDecimal RequestedAmount
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Hold approved by the issuer.
    /// </summary>
    [JsonPropertyName("authorizedAmount")]
    public required AmountDecimal AuthorizedAmount
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Cumulative amount of captures that have not failed or been canceled.
    /// </summary>
    [JsonPropertyName("capturedAmount")]
    public required AmountDecimal CapturedAmount
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Amount of the authorization still available after captures and authorization voids.
    /// </summary>
    [JsonPropertyName("capturableAmount")]
    public required AmountDecimal CapturableAmount
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The tip, tax, and surcharge authorized by the card network.
    /// <para>
    /// These describe the authorized amount and are fixed.
    /// They can differ from the payment's <c>amountDetails</c>, which is the aggregate of all captures' <c>amountDetails</c>.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("amountDetails")]
    public PaymentAmountDetails? AmountDetails { get; init; }

    /// <summary>
    /// Expiration time for the approved authorization, when available.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("expiresOn")]
    public DateTimeOffset? ExpiresOn { get; init; }

    /// <summary>
    /// Whether the card network granted the extended authorization hold. Returned only when <c>options.cardPayment.isExtendedAuthorizationRequested</c> is <c>true</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isExtendedAuthorizationGranted")]
    public bool? IsExtendedAuthorizationGranted { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
