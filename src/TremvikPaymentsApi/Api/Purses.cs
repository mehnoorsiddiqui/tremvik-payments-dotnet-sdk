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
using TremvikPaymentsApi.Requests.Purses;

namespace TremvikPaymentsApi.Api;

public sealed class Purses
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Purses(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create purse
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Purse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreatePurseError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Create a new purse for an account. You can specify optional attributes such as a display name and description to specify the intended use of the purse. This will generate a new Tremvik-purse payment method.
    /// <para>
    ///
    /// </para>
    /// <para>
    /// Token scopes needed: <c>write:purses</c>.
    /// </para>
    /// </remarks>
    public Task<Purse> CreatePurse(CreatePurseRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/purses"),
            [],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Purse>(),
            CreatePurseError.Response,
            _auth.OAuth2Auth.ForScopes("write:purses"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create purse
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="Purse"/> of <see cref="CreatePurseError"/> instance.</returns>
    /// <remarks>
    /// Create a new purse for an account. You can specify optional attributes such as a display name and description to specify the intended use of the purse. This will generate a new Tremvik-purse payment method.
    /// <para>
    ///
    /// </para>
    /// <para>
    /// Token scopes needed: <c>write:purses</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<Purse, CreatePurseError>> CreatePurseAsResult(CreatePurseRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/purses"),
            [],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Purse>(),
            CreatePurseError.Response,
            _auth.OAuth2Auth.ForScopes("write:purses"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get purse
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Purse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetPurseError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get information on a specific purse (e.g., the available balance).
    /// <para>
    ///
    /// </para>
    /// <para>
    /// Token scopes needed: <c>read:purses</c>.
    /// </para>
    /// </remarks>
    public Task<Purse> GetPurse(GetPurseRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/purses/{purseId}"),
            [new TemplateParam("purseId", request.PurseId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Purse>(),
            GetPurseError.Response,
            _auth.OAuth2Auth.ForScopes("read:purses"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get purse
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="Purse"/> of <see cref="GetPurseError"/> instance.</returns>
    /// <remarks>
    /// Get information on a specific purse (e.g., the available balance).
    /// <para>
    ///
    /// </para>
    /// <para>
    /// Token scopes needed: <c>read:purses</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<Purse, GetPurseError>> GetPurseAsResult(GetPurseRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/purses/{purseId}"),
            [new TemplateParam("purseId", request.PurseId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Purse>(),
            GetPurseError.Response,
            _auth.OAuth2Auth.ForScopes("read:purses"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List purses
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Purse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListPursesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// List the purses associated with a Tremvik account.
    /// <para>
    ///
    /// </para>
    /// <para>
    /// Token scopes needed: <c>read:purses</c>.
    /// </para>
    /// <para>
    /// Filter by <c>purseType=default</c> to find the purse card payments should go to.
    /// </para>
    /// </remarks>
    public Task<IReadOnlyList<Purse>> ListPurses(ListPursesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/purses"),
            [],
            [
                new Param("status", request.Status),
                new Param("purseType", request.PurseType),
                new Param("skip", request.Skip),
                new Param("count", request.Count),
            ],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Purse>>(),
            ListPursesError.Response,
            _auth.OAuth2Auth.ForScopes("read:purses"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List purses
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Purse"/> of <see cref="ListPursesError"/> instance.</returns>
    /// <remarks>
    /// List the purses associated with a Tremvik account.
    /// <para>
    ///
    /// </para>
    /// <para>
    /// Token scopes needed: <c>read:purses</c>.
    /// </para>
    /// <para>
    /// Filter by <c>purseType=default</c> to find the purse card payments should go to.
    /// </para>
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<Purse>, ListPursesError>> ListPursesAsResult(ListPursesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/purses"),
            [],
            [
                new Param("status", request.Status),
                new Param("purseType", request.PurseType),
                new Param("skip", request.Skip),
                new Param("count", request.Count),
            ],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Purse>>(),
            ListPursesError.Response,
            _auth.OAuth2Auth.ForScopes("read:purses"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update purse
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Purse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdatePurseError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Update properties of an existing purse such as name, description, status, or metadata.
    /// <para>
    ///
    /// </para>
    /// <para>
    /// Token scopes needed: <c>write:purses</c>.
    /// </para>
    /// </remarks>
    public Task<Purse> UpdatePurse(UpdatePurseRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/purses/{purseId}"),
            [new TemplateParam("purseId", request.PurseId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Purse>(),
            UpdatePurseError.Response,
            _auth.OAuth2Auth.ForScopes("write:purses"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update purse
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="Purse"/> of <see cref="UpdatePurseError"/> instance.</returns>
    /// <remarks>
    /// Update properties of an existing purse such as name, description, status, or metadata.
    /// <para>
    ///
    /// </para>
    /// <para>
    /// Token scopes needed: <c>write:purses</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<Purse, UpdatePurseError>> UpdatePurseAsResult(UpdatePurseRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/purses/{purseId}"),
            [new TemplateParam("purseId", request.PurseId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Purse>(),
            UpdatePurseError.Response,
            _auth.OAuth2Auth.ForScopes("write:purses"),
            requestOptions,
            cancellationToken);
}
