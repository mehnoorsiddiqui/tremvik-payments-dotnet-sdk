using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// Body of a void request. Send an empty object to void the whole payment; set <c>amount</c> only for a partial void of a card payment created with manual capture.
/// </summary>
public record CreateVoid
{
    /// <summary>
    /// How much of the authorization to release, as a decimal amount. Only for a card payment created with manual capture, and at most its <c>authorization.capturableAmount</c>. Leave it out to void everything still capturable.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("amount")]
    public AmountDecimal? Amount { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
