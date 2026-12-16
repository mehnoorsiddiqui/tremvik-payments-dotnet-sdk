using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Models;

public record UpsertVetting
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("geographicReach")]
    public GeographicReach? GeographicReach { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("businessPresence")]
    public BusinessPresence? BusinessPresence { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pendingLitigation")]
    public PendingLitigation? PendingLitigation { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("volumeShareByCustomerType")]
    public VolumeShareByCustomerType? VolumeShareByCustomerType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("receive")]
    public Receive? Receive { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fundsDelivery")]
    public FundsDelivery? FundsDelivery { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("disburse")]
    public Disburse? Disburse { get; init; }

    /// <summary>
    /// Vetting data for the <c>card-program</c> feature.
    /// <para>
    /// Spend cards are funded from the account's card-program purse before they can be spent, so estimated activity is the only data collected.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cardProgram")]
    public CardProgram? CardProgram { get; init; }

    /// <summary>
    /// For most use cases, you can omit <c>submissionIntent</c>. Set it to <c>wait</c> to pause the account's vetting approval process until you send a subsequent request with <c>submissionIntent</c> set to <c>submit</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("submissionIntent")]
    public SubmissionIntent? SubmissionIntent { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
