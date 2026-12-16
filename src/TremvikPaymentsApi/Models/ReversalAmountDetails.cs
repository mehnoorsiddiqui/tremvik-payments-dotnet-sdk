using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

public record ReversalAmountDetails
{
    /// <summary>
    /// The amount of surcharge to refund.
    /// It should be proportional to the surcharge on the original payment.
    /// This field applies only when the reversal results in a refund.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("surcharge")]
    public AmountDecimal? Surcharge { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
