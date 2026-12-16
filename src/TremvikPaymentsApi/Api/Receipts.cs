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
using TremvikPaymentsApi.Requests.Receipts;

namespace TremvikPaymentsApi.Api;

public sealed class Receipts
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Receipts(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create receipts
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ReceiptResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateReceiptsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Create receipts for payments and scheduled payments.
    /// <para>
    ///  Token scopes needed: <c>write:payments</c>.
    /// </para>
    /// </remarks>
    public Task<IReadOnlyList<ReceiptResponse>> CreateReceipts(CreateReceiptsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/receipts"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyList<ReceiptResponse>>(),
            CreateReceiptsError.Response,
            _auth.OAuth2Auth.ForScopes("write:payments"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create receipts
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ReceiptResponse"/> of <see cref="CreateReceiptsError"/> instance.</returns>
    /// <remarks>
    /// Create receipts for payments and scheduled payments.
    /// <para>
    ///  Token scopes needed: <c>write:payments</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<ReceiptResponse>, CreateReceiptsError>> CreateReceiptsAsResult(CreateReceiptsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/receipts"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyList<ReceiptResponse>>(),
            CreateReceiptsError.Response,
            _auth.OAuth2Auth.ForScopes("write:payments"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List receipts
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ReceiptResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListReceiptsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// List receipts by paymentId, scheduleId, or occurrenceId.
    /// <para>
    /// Token scopes needed: <c>read:payments</c>.
    /// </para>
    /// </remarks>
    public Task<IReadOnlyList<ReceiptResponse>> ListReceipts(ListReceiptsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/receipts"),
            [],
            [new Param("id", request.Id)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ReceiptResponse>>(),
            ListReceiptsError.Response,
            _auth.OAuth2Auth.ForScopes("read:payments"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List receipts
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ReceiptResponse"/> of <see cref="ListReceiptsError"/> instance.</returns>
    /// <remarks>
    /// List receipts by paymentId, scheduleId, or occurrenceId.
    /// <para>
    /// Token scopes needed: <c>read:payments</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<ReceiptResponse>, ListReceiptsError>> ListReceiptsAsResult(ListReceiptsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/receipts"),
            [],
            [new Param("id", request.Id)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ReceiptResponse>>(),
            ListReceiptsError.Response,
            _auth.OAuth2Auth.ForScopes("read:payments"),
            requestOptions,
            cancellationToken);
}
