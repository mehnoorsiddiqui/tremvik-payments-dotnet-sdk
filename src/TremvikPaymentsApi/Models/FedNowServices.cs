using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

public record FedNowServices
{
    /// <summary>
    /// Indicates if the institution can receive instant payments.
    /// </summary>
    [JsonPropertyName("receivePayments")]
    public required bool ReceivePayments { get; init; }

    /// <summary>
    /// Indicates if the institution can send instant payments.
    /// </summary>
    [JsonPropertyName("sendPayments")]
    public required bool SendPayments { get; init; }

    /// <summary>
    /// Indicates if the institution can process request for payment messages.
    /// </summary>
    [JsonPropertyName("requestForPayment")]
    public required bool RequestForPayment { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
