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
using TremvikPaymentsApi.Requests.Adjustments;

namespace TremvikPaymentsApi.Api;

public sealed class Adjustments
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Adjustments(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get adjustment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Adjustment"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetAdjustmentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieve a specific adjustment associated with a Tremvik account.
    /// <para>
    /// Token scopes needed: <c>read:purses</c>.
    /// </para>
    /// </remarks>
    public Task<Adjustment> GetAdjustment(GetAdjustmentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/adjustments/{adjustmentId}"),
            [new TemplateParam("adjustmentId", request.AdjustmentId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Adjustment>(),
            GetAdjustmentError.Response,
            _auth.OAuth2Auth.ForScopes("read:purses"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get adjustment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="Adjustment"/> of <see cref="GetAdjustmentError"/> instance.</returns>
    /// <remarks>
    /// Retrieve a specific adjustment associated with a Tremvik account.
    /// <para>
    /// Token scopes needed: <c>read:purses</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<Adjustment, GetAdjustmentError>> GetAdjustmentAsResult(GetAdjustmentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/adjustments/{adjustmentId}"),
            [new TemplateParam("adjustmentId", request.AdjustmentId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Adjustment>(),
            GetAdjustmentError.Response,
            _auth.OAuth2Auth.ForScopes("read:purses"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List adjustments
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Adjustment"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListAdjustmentsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// List adjustments associated with a Tremvik account.
    /// <para>
    /// Token scopes needed: <c>read:purses</c>.
    /// </para>
    /// </remarks>
    public Task<IReadOnlyList<Adjustment>> ListAdjustments(ListAdjustmentsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/adjustments"),
            [],
            [new Param("purseId", request.PurseId)],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Adjustment>>(),
            ListAdjustmentsError.Response,
            _auth.OAuth2Auth.ForScopes("read:purses"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List adjustments
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Adjustment"/> of <see cref="ListAdjustmentsError"/> instance.</returns>
    /// <remarks>
    /// List adjustments associated with a Tremvik account.
    /// <para>
    /// Token scopes needed: <c>read:purses</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<Adjustment>, ListAdjustmentsError>> ListAdjustmentsAsResult(ListAdjustmentsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/adjustments"),
            [],
            [new Param("purseId", request.PurseId)],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Adjustment>>(),
            ListAdjustmentsError.Response,
            _auth.OAuth2Auth.ForScopes("read:purses"),
            requestOptions,
            cancellationToken);
}
