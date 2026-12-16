using System;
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
using TremvikPaymentsApi.Requests.VettingApi;

namespace TremvikPaymentsApi.Api;

public sealed class VettingApi
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal VettingApi(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get vetting
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Vetting"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetVettingError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieve vetting associated with a given Tremvik account.
    /// <para>
    ///
    /// </para>
    /// <para>
    /// Token scopes needed: <c>read:profile</c>.
    /// </para>
    /// </remarks>
    public Task<Vetting> GetVetting(GetVettingRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/vetting"),
            [],
            [],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Vetting>(),
            GetVettingError.Response,
            _auth.OAuth2Auth.ForScopes("read:profile"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get vetting
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="Vetting"/> of <see cref="GetVettingError"/> instance.</returns>
    /// <remarks>
    /// Retrieve vetting associated with a given Tremvik account.
    /// <para>
    ///
    /// </para>
    /// <para>
    /// Token scopes needed: <c>read:profile</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<Vetting, GetVettingError>> GetVettingAsResult(GetVettingRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/vetting"),
            [],
            [],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Vetting>(),
            GetVettingError.Response,
            _auth.OAuth2Auth.ForScopes("read:profile"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Save vetting
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Vetting"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SaveVettingError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Create or update the account's vetting.
    /// <para>
    ///
    /// </para>
    /// <para>
    /// Token scopes needed: <c>write:profile</c>.
    /// </para>
    /// </remarks>
    public Task<Vetting> SaveVetting(SaveVettingRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/vetting"),
            [],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Vetting>(),
            SaveVettingError.Response,
            _auth.OAuth2Auth.ForScopes("write:profile"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Save vetting
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="Vetting"/> of <see cref="SaveVettingError"/> instance.</returns>
    /// <remarks>
    /// Create or update the account's vetting.
    /// <para>
    ///
    /// </para>
    /// <para>
    /// Token scopes needed: <c>write:profile</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<Vetting, SaveVettingError>> SaveVettingAsResult(SaveVettingRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/vetting"),
            [],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Vetting>(),
            SaveVettingError.Response,
            _auth.OAuth2Auth.ForScopes("write:profile"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Upsert vetting
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Vetting"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpsertVettingApiError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Create or update the account's vetting.
    /// <para>
    ///
    /// </para>
    /// <para>
    /// Token scopes needed: <c>write:profile</c>.
    /// </para>
    /// </remarks>
    public Task<Vetting> UpsertVetting(UpsertVettingRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/vetting"),
            [],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Vetting>(),
            UpsertVettingApiError.Response,
            _auth.OAuth2Auth.ForScopes("write:profile"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Upsert vetting
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="Vetting"/> of <see cref="UpsertVettingApiError"/> instance.</returns>
    /// <remarks>
    /// Create or update the account's vetting.
    /// <para>
    ///
    /// </para>
    /// <para>
    /// Token scopes needed: <c>write:profile</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<Vetting, UpsertVettingApiError>> UpsertVettingAsResult(UpsertVettingRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/vetting"),
            [],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Vetting>(),
            UpsertVettingApiError.Response,
            _auth.OAuth2Auth.ForScopes("write:profile"),
            requestOptions,
            cancellationToken);
}
