using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

public record RealtimeServices
{
    /// <summary>
    /// Can the institution receive payments
    /// </summary>
    [JsonPropertyName("receivePayments")]
    public required bool ReceivePayments { get; init; }

    /// <summary>
    /// Can the institution receive request for payment messages
    /// </summary>
    [JsonPropertyName("receiveRequestForPayment")]
    public required bool ReceiveRequestForPayment { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
