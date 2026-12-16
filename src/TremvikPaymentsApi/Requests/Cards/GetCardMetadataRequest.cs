using TremvikPaymentsApi.Models;

namespace TremvikPaymentsApi.Requests.Cards;

/// <summary>
/// The inputs of the GetCardMetadata operation.
/// </summary>
public sealed record GetCardMetadataRequest
{
    public required CardMetadataRequest Body { get; init; }
}
