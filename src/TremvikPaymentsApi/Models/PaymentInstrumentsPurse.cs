using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Models;

public record PaymentInstrumentsPurse
{
    [JsonPropertyName("purseId")]
    public required string PurseId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("partnerAccountId")]
    public required Guid PartnerAccountId { get; init; }

    /// <summary>
    /// Type of a purse.
    ///   - <c>default</c>: The system-generated purse automatically created when an account is granted the purse feature.
    ///   - <c>general</c>: An additional, user-defined purse created via API or Dashboard.
    ///   - <c>card-program</c>: The system-generated purse automatically created when an account is granted the card-program feature.
    /// </summary>
    [JsonPropertyName("purseType")]
    public required PurseType PurseType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
