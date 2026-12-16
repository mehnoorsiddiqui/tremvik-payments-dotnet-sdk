using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// Details of a card transaction dispute.
/// </summary>
public record Dispute
{
    /// <summary>
    /// ID of the dispute.
    /// </summary>
    [JsonPropertyName("disputeId")]
    public required string DisputeId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("merchantAccountId")]
    public required string MerchantAccountId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The amount the cardholder disputes.
    /// </summary>
    [JsonPropertyName("amount")]
    public required Amount Amount
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Indicates the card network's category for the dispute.
    /// <para>
    /// These codes may differ between card brands. You can find more information on the code from the networkReasonDescription field.
    /// </para>
    /// </summary>
    [JsonPropertyName("networkReasonCode")]
    public required string NetworkReasonCode
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Provides detail on the card network's categorization of the dispute.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("networkReasonDescription")]
    public string? NetworkReasonDescription { get; init; }

    [JsonPropertyName("paymentDetails")]
    public required DisputePaymentDetails PaymentDetails
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Deadline for responding to the dispute.
    /// </summary>
    [JsonPropertyName("respondBy")]
    public required DateTimeOffset RespondBy { get; init; }

    /// <summary>
    /// Where the dispute stands: <c>response-needed</c> until you answer it (by <c>respondBy</c>), <c>under-review</c> while it is decided, then an outcome such as <c>won</c>, <c>lost</c>, <c>accepted</c>, <c>expired</c> or <c>closed</c>.
    /// </summary>
    [JsonPropertyName("status")]
    public required DisputeStatus Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Stage of the dispute: <c>pre-dispute</c>, <c>inquiry</c> or <c>chargeback</c>.
    /// </summary>
    [JsonPropertyName("phase")]
    public required DisputePhase Phase
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("createdOn")]
    public required DateTimeOffset CreatedOn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("submittedOn")]
    public DateTimeOffset? SubmittedOn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
