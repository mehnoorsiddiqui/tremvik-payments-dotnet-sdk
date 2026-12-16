using TremvikPaymentsApi.Models;

namespace TremvikPaymentsApi.Requests.WebhooksApi;

/// <summary>
/// The inputs of the UpdateWebhook operation.
/// </summary>
public sealed record UpdateWebhookRequest
{
    public required string WebhookId { get; init; }

    public required UpdateWebhook Body { get; init; }
}
