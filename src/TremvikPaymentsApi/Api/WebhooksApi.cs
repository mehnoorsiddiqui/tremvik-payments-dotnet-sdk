using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using TremvikPaymentsApi.Core;
using TremvikPaymentsApi.Core.Exceptions;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Core.Request;
using TremvikPaymentsApi.Core.Response;
using TremvikPaymentsApi.Errors;
using TremvikPaymentsApi.Models;
using TremvikPaymentsApi.Requests.WebhooksApi;

namespace TremvikPaymentsApi.Api;

public sealed class WebhooksApi
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal WebhooksApi(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create webhook
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Webhook"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateWebhookError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Create a new webhook for the account.
    /// </remarks>
    public Task<Webhook> CreateWebhook(CreateWebhookRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/webhooks"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Webhook>(),
            CreateWebhookError.Response,
            _auth.OAuth2Auth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create webhook
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="Webhook"/> of <see cref="CreateWebhookError"/> instance.</returns>
    /// <remarks>
    /// Create a new webhook for the account.
    /// </remarks>
    public Task<ApiResult<Webhook, CreateWebhookError>> CreateWebhookAsResult(CreateWebhookRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/webhooks"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Webhook>(),
            CreateWebhookError.Response,
            _auth.OAuth2Auth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Disable webhook
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DisableWebhookError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Disable a webhook. Disabled webhooks will no longer receive events.
    /// </remarks>
    public Task DisableWebhook(DisableWebhookRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/webhooks/{webhookId}"),
            [new TemplateParam("webhookId", request.WebhookId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            VoidResponse.Instance,
            DisableWebhookError.Response,
            _auth.OAuth2Auth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Disable webhook
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="VoidResponse"/> of <see cref="DisableWebhookError"/> instance.</returns>
    /// <remarks>
    /// Disable a webhook. Disabled webhooks will no longer receive events.
    /// </remarks>
    public Task<ApiResult<VoidResponse, DisableWebhookError>> DisableWebhookAsResult(DisableWebhookRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/webhooks/{webhookId}"),
            [new TemplateParam("webhookId", request.WebhookId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            VoidResponse.Instance,
            DisableWebhookError.Response,
            _auth.OAuth2Auth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get webhook
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Webhook"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetWebhookError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get details of a specific webhook.
    /// </remarks>
    public Task<Webhook> GetWebhook(GetWebhookRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/webhooks/{webhookId}"),
            [new TemplateParam("webhookId", request.WebhookId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Webhook>(),
            GetWebhookError.Response,
            _auth.OAuth2Auth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get webhook
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="Webhook"/> of <see cref="GetWebhookError"/> instance.</returns>
    /// <remarks>
    /// Get details of a specific webhook.
    /// </remarks>
    public Task<ApiResult<Webhook, GetWebhookError>> GetWebhookAsResult(GetWebhookRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/webhooks/{webhookId}"),
            [new TemplateParam("webhookId", request.WebhookId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Webhook>(),
            GetWebhookError.Response,
            _auth.OAuth2Auth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get webhook secret
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="WebhookSecret"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetWebhookSecretError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get the secret key for verifying webhook payloads.
    /// </remarks>
    public Task<WebhookSecret> GetWebhookSecret(GetWebhookSecretRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/webhooks/{webhookId}/secret"),
            [new TemplateParam("webhookId", request.WebhookId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<WebhookSecret>(),
            GetWebhookSecretError.Response,
            _auth.OAuth2Auth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get webhook secret
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="WebhookSecret"/> of <see cref="GetWebhookSecretError"/> instance.</returns>
    /// <remarks>
    /// Get the secret key for verifying webhook payloads.
    /// </remarks>
    public Task<ApiResult<WebhookSecret, GetWebhookSecretError>> GetWebhookSecretAsResult(GetWebhookSecretRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/webhooks/{webhookId}/secret"),
            [new TemplateParam("webhookId", request.WebhookId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<WebhookSecret>(),
            GetWebhookSecretError.Response,
            _auth.OAuth2Auth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List event types
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="EventType"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListEventTypesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// List all available event types that can be subscribed to.
    /// </remarks>
    public Task<IReadOnlyList<EventType>> ListEventTypes(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/event-types"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<EventType>>(),
            ListEventTypesError.Response,
            _auth.OAuth2Auth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List event types
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="EventType"/> of <see cref="ListEventTypesError"/> instance.</returns>
    /// <remarks>
    /// List all available event types that can be subscribed to.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<EventType>, ListEventTypesError>> ListEventTypesAsResult(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/event-types"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<EventType>>(),
            ListEventTypesError.Response,
            _auth.OAuth2Auth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List webhooks
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Webhook"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListWebhooksError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// List all webhooks configured for the account.
    /// </remarks>
    public Task<IReadOnlyList<Webhook>> ListWebhooks(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/webhooks"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Webhook>>(),
            ListWebhooksError.Response,
            _auth.OAuth2Auth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List webhooks
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Webhook"/> of <see cref="ListWebhooksError"/> instance.</returns>
    /// <remarks>
    /// List all webhooks configured for the account.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<Webhook>, ListWebhooksError>> ListWebhooksAsResult(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/webhooks"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Webhook>>(),
            ListWebhooksError.Response,
            _auth.OAuth2Auth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Ping webhook
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PingResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PingWebhookError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Send a test ping to a webhook to verify it is configured correctly.
    /// </remarks>
    public Task<PingResponse> PingWebhook(PingWebhookRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/webhooks/{webhookId}/ping"),
            [new TemplateParam("webhookId", request.WebhookId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<PingResponse>(),
            PingWebhookError.Response,
            _auth.OAuth2Auth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Ping webhook
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="PingResponse"/> of <see cref="PingWebhookError"/> instance.</returns>
    /// <remarks>
    /// Send a test ping to a webhook to verify it is configured correctly.
    /// </remarks>
    public Task<ApiResult<PingResponse, PingWebhookError>> PingWebhookAsResult(PingWebhookRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/webhooks/{webhookId}/ping"),
            [new TemplateParam("webhookId", request.WebhookId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<PingResponse>(),
            PingWebhookError.Response,
            _auth.OAuth2Auth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update webhook
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Webhook"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateWebhookError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Update an existing webhook.
    /// </remarks>
    public Task<Webhook> UpdateWebhook(UpdateWebhookRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/webhooks/{webhookId}"),
            [new TemplateParam("webhookId", request.WebhookId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Webhook>(),
            UpdateWebhookError.Response,
            _auth.OAuth2Auth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update webhook
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="Webhook"/> of <see cref="UpdateWebhookError"/> instance.</returns>
    /// <remarks>
    /// Update an existing webhook.
    /// </remarks>
    public Task<ApiResult<Webhook, UpdateWebhookError>> UpdateWebhookAsResult(UpdateWebhookRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/webhooks/{webhookId}"),
            [new TemplateParam("webhookId", request.WebhookId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Webhook>(),
            UpdateWebhookError.Response,
            _auth.OAuth2Auth,
            requestOptions,
            cancellationToken);
}
