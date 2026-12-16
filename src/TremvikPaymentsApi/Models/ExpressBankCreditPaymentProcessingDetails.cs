using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Models;

public record ExpressBankCreditPaymentProcessingDetails
{
    /// <summary>
    /// Status of a transaction within the express-bank lifecycle.
    /// </summary>
    [JsonPropertyName("status")]
    public required ExpressBankTransactionStatus Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The network that the transaction was processed on.
    /// </summary>
    [JsonPropertyName("network")]
    public required ExpressBankNetwork Network
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("networkResponseCode")]
    public string? NetworkResponseCode { get; init; }

    /// <summary>
    /// Status codes for express-bank failures.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("failureCode")]
    public ExpressBankFailureCode? FailureCode { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("endToEndId")]
    public string? EndToEndId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
