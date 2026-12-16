namespace TremvikPaymentsApi.Requests.Institutions;

/// <summary>
/// The inputs of the ListInstitutions operation.
/// </summary>
public sealed record ListInstitutionsRequest
{
    /// <summary>
    /// Name of the financial institution. Either <c>name</c> or <c>routingNumber</c> is required.
    /// </summary>
    public string? Name { get; init; }

    /// <summary>
    /// Routing number for a financial institution. Either <c>routingNumber</c> or <c>name</c> is required.
    /// </summary>
    public string? RoutingNumber { get; init; }

    /// <summary>
    /// The state where a financial institution is based.
    /// </summary>
    public string? State { get; init; }

    /// <summary>
    /// Maximum results returned by a search.
    /// </summary>
    public int? Limit { get; init; }
}
