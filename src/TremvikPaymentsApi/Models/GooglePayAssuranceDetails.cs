using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// 3-D Secure assurance details from Google Pay.
/// </summary>
public record GooglePayAssuranceDetails
{
    /// <summary>
    /// Whether the card is verified via 3-D Secure authentication.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cardHolderAuthenticated")]
    public bool? CardHolderAuthenticated { get; init; }

    /// <summary>
    /// Whether the returned payment credential can be used for a transaction.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("accountVerified")]
    public bool? AccountVerified { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
