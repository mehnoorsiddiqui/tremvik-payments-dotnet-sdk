using TremvikPaymentsApi.Models;

namespace TremvikPaymentsApi.Requests.EndToEndEncryption;

/// <summary>
/// The inputs of the TestEndToEndToken operation.
/// </summary>
public sealed record TestEndToEndTokenRequest
{
    public required E2EeToken Body { get; init; }
}
