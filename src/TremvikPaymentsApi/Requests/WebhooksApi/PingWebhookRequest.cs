namespace TremvikPaymentsApi.Requests.WebhooksApi;

/// <summary>
/// The inputs of the PingWebhook operation.
/// </summary>
public sealed record PingWebhookRequest
{
    public required string WebhookId { get; init; }
}
