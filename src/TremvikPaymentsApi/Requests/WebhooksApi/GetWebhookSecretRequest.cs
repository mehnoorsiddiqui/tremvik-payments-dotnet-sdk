namespace TremvikPaymentsApi.Requests.WebhooksApi;

/// <summary>
/// The inputs of the GetWebhookSecret operation.
/// </summary>
public sealed record GetWebhookSecretRequest
{
    public required string WebhookId { get; init; }
}
