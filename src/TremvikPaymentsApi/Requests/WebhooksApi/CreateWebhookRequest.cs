using TremvikPaymentsApi.Models;

namespace TremvikPaymentsApi.Requests.WebhooksApi;

/// <summary>
/// The inputs of the CreateWebhook operation.
/// </summary>
public sealed record CreateWebhookRequest
{
    public required CreateWebhook Body { get; init; }
}
