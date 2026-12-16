namespace TremvikPaymentsApi.Requests.WebhooksApi;

/// <summary>
/// The inputs of the DisableWebhook operation.
/// </summary>
public sealed record DisableWebhookRequest
{
    public required string WebhookId { get; init; }
}
