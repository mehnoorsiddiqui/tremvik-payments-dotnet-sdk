using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using TremvikPaymentsApi.Core;
using TremvikPaymentsApi.Core.Authentication;
using TremvikPaymentsApi.Core.Exceptions;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Core.Request;
using TremvikPaymentsApi.Core.Response;
using TremvikPaymentsApi.Errors;
using TremvikPaymentsApi.Models;
using TremvikPaymentsApi.Requests.Remits;

namespace TremvikPaymentsApi.Api;

public sealed class Remits
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Remits(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create remit config
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="RemitConfig"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateRemitConfigApiError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Create a remit config for a purse.
    /// <para>
    /// Token scopes needed: <c>write:purses</c>.
    /// </para>
    /// </remarks>
    public Task<RemitConfig> CreateRemitConfig(CreateRemitConfigRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/remit-configs"),
            [],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<RemitConfig>(),
            CreateRemitConfigApiError.Response,
            _auth.OAuth2Auth.ForScopes("write:purses"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create remit config
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="RemitConfig"/> of <see cref="CreateRemitConfigApiError"/> instance.</returns>
    /// <remarks>
    /// Create a remit config for a purse.
    /// <para>
    /// Token scopes needed: <c>write:purses</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<RemitConfig, CreateRemitConfigApiError>> CreateRemitConfigAsResult(CreateRemitConfigRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/remit-configs"),
            [],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<RemitConfig>(),
            CreateRemitConfigApiError.Response,
            _auth.OAuth2Auth.ForScopes("write:purses"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get remit
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Remit"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetRemitError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get details on a specific remit.
    /// <para>
    /// Token scopes needed: <c>read:purses</c>.
    /// </para>
    /// </remarks>
    public Task<Remit> GetRemit(GetRemitRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/purses/{purseId}/remits/{remitId}"),
            [new TemplateParam("purseId", request.PurseId), new TemplateParam("remitId", request.RemitId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Remit>(),
            GetRemitError.Response,
            _auth.OAuth2Auth.ForScopes("read:purses"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get remit
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="Remit"/> of <see cref="GetRemitError"/> instance.</returns>
    /// <remarks>
    /// Get details on a specific remit.
    /// <para>
    /// Token scopes needed: <c>read:purses</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<Remit, GetRemitError>> GetRemitAsResult(GetRemitRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/purses/{purseId}/remits/{remitId}"),
            [new TemplateParam("purseId", request.PurseId), new TemplateParam("remitId", request.RemitId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Remit>(),
            GetRemitError.Response,
            _auth.OAuth2Auth.ForScopes("read:purses"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get remit config
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="RemitConfig"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetRemitConfigError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get a remit config associated with a purse.
    /// <para>
    /// Token scopes needed: <c>read:purses</c>.
    /// </para>
    /// </remarks>
    public Task<RemitConfig> GetRemitConfig(GetRemitConfigRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/remit-configs/{remitConfigId}"),
            [new TemplateParam("remitConfigId", request.RemitConfigId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<RemitConfig>(),
            GetRemitConfigError.Response,
            _auth.OAuth2Auth.ForScopes("read:purses"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get remit config
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="RemitConfig"/> of <see cref="GetRemitConfigError"/> instance.</returns>
    /// <remarks>
    /// Get a remit config associated with a purse.
    /// <para>
    /// Token scopes needed: <c>read:purses</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<RemitConfig, GetRemitConfigError>> GetRemitConfigAsResult(GetRemitConfigRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/remit-configs/{remitConfigId}"),
            [new TemplateParam("remitConfigId", request.RemitConfigId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<RemitConfig>(),
            GetRemitConfigError.Response,
            _auth.OAuth2Auth.ForScopes("read:purses"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List remit configs
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="RemitConfig"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListRemitConfigsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// List remit configs associated with an account.
    /// <para>
    /// Token scopes needed: <c>read:purses</c>.
    /// </para>
    /// </remarks>
    public Task<IReadOnlyList<RemitConfig>> ListRemitConfigs(ListRemitConfigsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/remit-configs"),
            [],
            [],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<RemitConfig>>(),
            ListRemitConfigsError.Response,
            _auth.OAuth2Auth.ForScopes("read:purses"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List remit configs
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="RemitConfig"/> of <see cref="ListRemitConfigsError"/> instance.</returns>
    /// <remarks>
    /// List remit configs associated with an account.
    /// <para>
    /// Token scopes needed: <c>read:purses</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<RemitConfig>, ListRemitConfigsError>> ListRemitConfigsAsResult(ListRemitConfigsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/remit-configs"),
            [],
            [],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<RemitConfig>>(),
            ListRemitConfigsError.Response,
            _auth.OAuth2Auth.ForScopes("read:purses"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List remits
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Remit"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListRemitsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// List remits associated with a purse.
    /// <para>
    /// Token scopes needed: <c>read:purses</c>.
    /// </para>
    /// </remarks>
    public Task<IReadOnlyList<Remit>> ListRemits(ListRemitsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/purses/{purseId}/remits"),
            [new TemplateParam("purseId", request.PurseId)],
            [
                new Param("skip", request.Skip),
                new Param("count", request.Count),
                new Param("status", request.Status),
                new Param("statementDescriptor", request.StatementDescriptor),
            ],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Remit>>(),
            ListRemitsError.Response,
            _auth.OAuth2Auth.ForScopes("read:purses"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List remits
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Remit"/> of <see cref="ListRemitsError"/> instance.</returns>
    /// <remarks>
    /// List remits associated with a purse.
    /// <para>
    /// Token scopes needed: <c>read:purses</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<Remit>, ListRemitsError>> ListRemitsAsResult(ListRemitsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/purses/{purseId}/remits"),
            [new TemplateParam("purseId", request.PurseId)],
            [
                new Param("skip", request.Skip),
                new Param("count", request.Count),
                new Param("status", request.Status),
                new Param("statementDescriptor", request.StatementDescriptor),
            ],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Remit>>(),
            ListRemitsError.Response,
            _auth.OAuth2Auth.ForScopes("read:purses"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update remit config
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="RemitConfig"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateRemitConfigError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Update settings on a remit config.
    /// <para>
    /// Token scopes needed: <c>write:purses</c>.
    /// </para>
    /// </remarks>
    public Task<RemitConfig> UpdateRemitConfig(UpdateRemitConfigRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/remit-configs/{remitConfigId}"),
            [new TemplateParam("remitConfigId", request.RemitConfigId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<RemitConfig>(),
            UpdateRemitConfigError.Response,
            _auth.OAuth2Auth.ForScopes("write:purses"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update remit config
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="RemitConfig"/> of <see cref="UpdateRemitConfigError"/> instance.</returns>
    /// <remarks>
    /// Update settings on a remit config.
    /// <para>
    /// Token scopes needed: <c>write:purses</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<RemitConfig, UpdateRemitConfigError>> UpdateRemitConfigAsResult(UpdateRemitConfigRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/remit-configs/{remitConfigId}"),
            [new TemplateParam("remitConfigId", request.RemitConfigId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<RemitConfig>(),
            UpdateRemitConfigError.Response,
            _auth.OAuth2Auth.ForScopes("write:purses"),
            requestOptions,
            cancellationToken);
}
