using TremvikPaymentsApi.Models;

namespace TremvikPaymentsApi.Requests.Accounts;

/// <summary>
/// The inputs of the CreateAccount operation.
/// </summary>
public sealed record CreateAccountRequest
{
    public required CreateAccount Body { get; init; }
}
