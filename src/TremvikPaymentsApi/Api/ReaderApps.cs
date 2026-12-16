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
using TremvikPaymentsApi.Requests.ReaderApps;

namespace TremvikPaymentsApi.Api;

public sealed class ReaderApps
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal ReaderApps(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create reader app
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ReaderApp"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateReaderAppError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Create a new reader app.
    /// <para>
    /// Token scopes needed: <c>write:reader-apps</c>.
    /// </para>
    /// </remarks>
    public Task<ReaderApp> CreateReaderApp(CreateReaderAppRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/reader-apps"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ReaderApp>(),
            CreateReaderAppError.Response,
            _auth.OAuth2Auth.ForScopes("write:reader-apps"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create reader app
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ReaderApp"/> of <see cref="CreateReaderAppError"/> instance.</returns>
    /// <remarks>
    /// Create a new reader app.
    /// <para>
    /// Token scopes needed: <c>write:reader-apps</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<ReaderApp, CreateReaderAppError>> CreateReaderAppAsResult(CreateReaderAppRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/reader-apps"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ReaderApp>(),
            CreateReaderAppError.Response,
            _auth.OAuth2Auth.ForScopes("write:reader-apps"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create reader app version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ReaderAppVersion"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateReaderAppVersionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Register a new version of a reader app. For Android applications, this is used to register a new version code of the application.
    /// <para>
    /// Token scopes needed: <c>write:reader-apps</c>.
    /// </para>
    /// </remarks>
    public Task<ReaderAppVersion> CreateReaderAppVersion(CreateReaderAppVersionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/reader-apps/{readerAppId}/versions"),
            [new TemplateParam("readerAppId", request.ReaderAppId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ReaderAppVersion>(),
            CreateReaderAppVersionError.Response,
            _auth.OAuth2Auth.ForScopes("write:reader-apps"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create reader app version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ReaderAppVersion"/> of <see cref="CreateReaderAppVersionError"/> instance.</returns>
    /// <remarks>
    /// Register a new version of a reader app. For Android applications, this is used to register a new version code of the application.
    /// <para>
    /// Token scopes needed: <c>write:reader-apps</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<ReaderAppVersion, CreateReaderAppVersionError>> CreateReaderAppVersionAsResult(CreateReaderAppVersionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/reader-apps/{readerAppId}/versions"),
            [new TemplateParam("readerAppId", request.ReaderAppId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ReaderAppVersion>(),
            CreateReaderAppVersionError.Response,
            _auth.OAuth2Auth.ForScopes("write:reader-apps"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete reader app
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteReaderAppError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Delete a specific reader app.
    /// <para>
    /// Token scopes needed: <c>write:reader-apps</c>.
    /// </para>
    /// </remarks>
    public Task DeleteReaderApp(DeleteReaderAppRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/reader-apps/{readerAppId}"),
            [new TemplateParam("readerAppId", request.ReaderAppId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            VoidResponse.Instance,
            DeleteReaderAppError.Response,
            _auth.OAuth2Auth.ForScopes("write:reader-apps"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete reader app
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="VoidResponse"/> of <see cref="DeleteReaderAppError"/> instance.</returns>
    /// <remarks>
    /// Delete a specific reader app.
    /// <para>
    /// Token scopes needed: <c>write:reader-apps</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<VoidResponse, DeleteReaderAppError>> DeleteReaderAppAsResult(DeleteReaderAppRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/reader-apps/{readerAppId}"),
            [new TemplateParam("readerAppId", request.ReaderAppId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            VoidResponse.Instance,
            DeleteReaderAppError.Response,
            _auth.OAuth2Auth.ForScopes("write:reader-apps"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get reader app
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ReaderApp"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetReaderAppError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Fetch a specific reader app.
    /// <para>
    /// Token scopes needed: <c>read:reader-apps</c>.
    /// </para>
    /// </remarks>
    public Task<ReaderApp> GetReaderApp(GetReaderAppRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/reader-apps/{readerAppId}"),
            [new TemplateParam("readerAppId", request.ReaderAppId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ReaderApp>(),
            GetReaderAppError.Response,
            _auth.OAuth2Auth.ForScopes("read:reader-apps"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get reader app
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ReaderApp"/> of <see cref="GetReaderAppError"/> instance.</returns>
    /// <remarks>
    /// Fetch a specific reader app.
    /// <para>
    /// Token scopes needed: <c>read:reader-apps</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<ReaderApp, GetReaderAppError>> GetReaderAppAsResult(GetReaderAppRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/reader-apps/{readerAppId}"),
            [new TemplateParam("readerAppId", request.ReaderAppId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ReaderApp>(),
            GetReaderAppError.Response,
            _auth.OAuth2Auth.ForScopes("read:reader-apps"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List reader apps
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ReaderApp"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListReaderAppsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// List all the reader apps for a Tremvik Account.
    /// <para>
    /// Token scopes needed: <c>read:reader-apps</c>.
    /// </para>
    /// </remarks>
    public Task<IReadOnlyList<ReaderApp>> ListReaderApps(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/reader-apps"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ReaderApp>>(),
            ListReaderAppsError.Response,
            _auth.OAuth2Auth.ForScopes("read:reader-apps"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List reader apps
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ReaderApp"/> of <see cref="ListReaderAppsError"/> instance.</returns>
    /// <remarks>
    /// List all the reader apps for a Tremvik Account.
    /// <para>
    /// Token scopes needed: <c>read:reader-apps</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<ReaderApp>, ListReaderAppsError>> ListReaderAppsAsResult(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/reader-apps"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ReaderApp>>(),
            ListReaderAppsError.Response,
            _auth.OAuth2Auth.ForScopes("read:reader-apps"),
            requestOptions,
            cancellationToken);
}
