namespace TremvikPaymentsApi.Requests.Accounts;

/// <summary>
/// The inputs of the GetServiceAgreementToken operation.
/// </summary>
public sealed record GetServiceAgreementTokenRequest
{
    /// <summary>
    /// Indicates the domain from which the request originated. Required if referer header is not present.
    /// </summary>
    public string? Origin { get; init; }

    /// <summary>
    /// Specifies the URL of the resource from which the request originated. Required if origin header is not present.
    /// </summary>
    public string? Referer { get; init; }
}
