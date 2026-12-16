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
using TremvikPaymentsApi.Requests.AccountReaderApps;

namespace TremvikPaymentsApi.Api;

public sealed class AccountReaderApps
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal AccountReaderApps(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get account reader app
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AccountReaderApp"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetAccountReaderAppError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Verifies if a specific Reader App is linked to an Account. This endpoint acts as a validation check for the link's existence.
    /// <para>
    /// Token scopes needed: <c>read:reader-apps</c>.
    /// </para>
    /// </remarks>
    public Task<AccountReaderApp> GetAccountReaderApp(GetAccountReaderAppRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/accounts/{accountId}/reader-apps/{readerAppId}"),
            [new TemplateParam("accountId", request.AccountId), new TemplateParam("readerAppId", request.ReaderAppId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AccountReaderApp>(),
            GetAccountReaderAppError.Response,
            _auth.OAuth2Auth.ForScopes("read:reader-apps"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get account reader app
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="AccountReaderApp"/> of <see cref="GetAccountReaderAppError"/> instance.</returns>
    /// <remarks>
    /// Verifies if a specific Reader App is linked to an Account. This endpoint acts as a validation check for the link's existence.
    /// <para>
    /// Token scopes needed: <c>read:reader-apps</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<AccountReaderApp, GetAccountReaderAppError>> GetAccountReaderAppAsResult(GetAccountReaderAppRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/accounts/{accountId}/reader-apps/{readerAppId}"),
            [new TemplateParam("accountId", request.AccountId), new TemplateParam("readerAppId", request.ReaderAppId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AccountReaderApp>(),
            GetAccountReaderAppError.Response,
            _auth.OAuth2Auth.ForScopes("read:reader-apps"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get terminal configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="TerminalConfiguration"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetTerminalConfigurationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Fetch the configuration for a given Reader App linked to a specific Account.
    /// <para>
    /// Token scopes needed: <c>read:terminal-configuration</c>.
    /// </para>
    /// </remarks>
    public Task<TerminalConfiguration> GetTerminalConfiguration(GetTerminalConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/reader-apps/{readerAppId}/configuration"),
            [new TemplateParam("readerAppId", request.ReaderAppId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<TerminalConfiguration>(),
            GetTerminalConfigurationError.Response,
            _auth.OAuth2Auth.ForScopes("read:terminal-configuration"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get terminal configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="TerminalConfiguration"/> of <see cref="GetTerminalConfigurationError"/> instance.</returns>
    /// <remarks>
    /// Fetch the configuration for a given Reader App linked to a specific Account.
    /// <para>
    /// Token scopes needed: <c>read:terminal-configuration</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<TerminalConfiguration, GetTerminalConfigurationError>> GetTerminalConfigurationAsResult(GetTerminalConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/reader-apps/{readerAppId}/configuration"),
            [new TemplateParam("readerAppId", request.ReaderAppId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<TerminalConfiguration>(),
            GetTerminalConfigurationError.Response,
            _auth.OAuth2Auth.ForScopes("read:terminal-configuration"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Link account reader app
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AccountReaderApp"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="LinkAccountReaderAppError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Link an account with a reader app.
    /// <para>
    /// Token scopes needed: <c>write:reader-apps</c>.
    /// </para>
    /// </remarks>
    public Task<AccountReaderApp> LinkAccountReaderApp(LinkAccountReaderAppRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/accounts/{accountId}/reader-apps"),
            [new TemplateParam("accountId", request.AccountId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AccountReaderApp>(),
            LinkAccountReaderAppError.Response,
            _auth.OAuth2Auth.ForScopes("write:reader-apps"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Link account reader app
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="AccountReaderApp"/> of <see cref="LinkAccountReaderAppError"/> instance.</returns>
    /// <remarks>
    /// Link an account with a reader app.
    /// <para>
    /// Token scopes needed: <c>write:reader-apps</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<AccountReaderApp, LinkAccountReaderAppError>> LinkAccountReaderAppAsResult(LinkAccountReaderAppRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/accounts/{accountId}/reader-apps"),
            [new TemplateParam("accountId", request.AccountId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AccountReaderApp>(),
            LinkAccountReaderAppError.Response,
            _auth.OAuth2Auth.ForScopes("write:reader-apps"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List account reader apps
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="AccountReaderApp"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListAccountReaderAppsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieve all reader apps linked to a specific account.
    /// <para>
    /// Token scopes needed: <c>read:reader-apps</c>.
    /// </para>
    /// </remarks>
    public Task<IReadOnlyList<AccountReaderApp>> ListAccountReaderApps(ListAccountReaderAppsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/accounts/{accountId}/reader-apps"),
            [new TemplateParam("accountId", request.AccountId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<AccountReaderApp>>(),
            ListAccountReaderAppsError.Response,
            _auth.OAuth2Auth.ForScopes("read:reader-apps"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List account reader apps
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="AccountReaderApp"/> of <see cref="ListAccountReaderAppsError"/> instance.</returns>
    /// <remarks>
    /// Retrieve all reader apps linked to a specific account.
    /// <para>
    /// Token scopes needed: <c>read:reader-apps</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<AccountReaderApp>, ListAccountReaderAppsError>> ListAccountReaderAppsAsResult(ListAccountReaderAppsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/accounts/{accountId}/reader-apps"),
            [new TemplateParam("accountId", request.AccountId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<AccountReaderApp>>(),
            ListAccountReaderAppsError.Response,
            _auth.OAuth2Auth.ForScopes("read:reader-apps"),
            requestOptions,
            cancellationToken);
}
