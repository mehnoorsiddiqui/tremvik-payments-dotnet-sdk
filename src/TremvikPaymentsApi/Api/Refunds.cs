using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using TremvikPaymentsApi.Core;
using TremvikPaymentsApi.Core.Authentication;
using TremvikPaymentsApi.Core.Exceptions;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Core.Pagination;
using TremvikPaymentsApi.Core.Pagination.States;
using TremvikPaymentsApi.Core.Request;
using TremvikPaymentsApi.Core.Response;
using TremvikPaymentsApi.Errors;
using TremvikPaymentsApi.Models;
using TremvikPaymentsApi.Models.AnyOf;
using TremvikPaymentsApi.Requests.Refunds;

namespace TremvikPaymentsApi.Api;

/// <summary>
/// Refund a card payment in full or in part, and read its refunds. Refunds have their own client, separate from Payments.
/// </summary>
public sealed class Refunds
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Refunds(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get refund
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CardAcquiringRefund"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetRefundError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get details of a refund for a card payment.
    /// <para>
    /// Token scopes needed: <c>read:payments</c>.
    /// </para>
    /// <para>
    /// Part of the Refunds client.
    /// </para>
    /// <para>
    /// Errors (400, 404, 409, 422) come back as <c>ErrorDetails</c>.
    /// </para>
    /// </remarks>
    public Task<CardAcquiringRefund> GetRefund(GetRefundRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/payments/{paymentId}/refunds/{refundId}"),
            [new TemplateParam("paymentId", request.PaymentId), new TemplateParam("refundId", request.RefundId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<CardAcquiringRefund>(),
            GetRefundError.Response,
            _auth.OAuth2Auth.ForScopes("read:payments"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get refund
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CardAcquiringRefund"/> of <see cref="GetRefundError"/> instance.</returns>
    /// <remarks>
    /// Get details of a refund for a card payment.
    /// <para>
    /// Token scopes needed: <c>read:payments</c>.
    /// </para>
    /// <para>
    /// Part of the Refunds client.
    /// </para>
    /// <para>
    /// Errors (400, 404, 409, 422) come back as <c>ErrorDetails</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<CardAcquiringRefund, GetRefundError>> GetRefundAsResult(GetRefundRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/payments/{paymentId}/refunds/{refundId}"),
            [new TemplateParam("paymentId", request.PaymentId), new TemplateParam("refundId", request.RefundId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<CardAcquiringRefund>(),
            GetRefundError.Response,
            _auth.OAuth2Auth.ForScopes("read:payments"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Initiate refund
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateRefundResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="InitiateRefundError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Refunds all or part of a card payment. Several partial refunds may be made, as long as together they do not exceed the payment amount. Send an empty object to refund the whole payment. <c>Account-Id</c> must be the partner account the payment was made under.
    /// <para>
    /// To have the call wait until the card network answers, send <c>x-response-mode: network-response</c>; without it the call returns as soon as the refund is accepted, with its ID.
    /// </para>
    /// <para>
    /// There is no reversal operation. To give a whole card payment back, read it first. While its card result (<c>processingDetails.cardPayment.status</c>) is <c>authorized</c> it has not settled: void it (POST /payments/{paymentId}/voids). Once it is <c>settled</c> or <c>completed</c>, refund it (POST /payments/{paymentId}/refunds). A settled payment can no longer be voided (<c>409</c>). Do not refund a payment that has not settled: a void releases the charge before the customer is ever billed.
    /// </para>
    /// <para>
    /// Token scopes needed: <c>write:payments</c>.
    /// </para>
    /// <para>
    /// Part of the Refunds client.
    /// </para>
    /// <para>
    /// Errors (400, 404, 409, 422) come back as <c>ErrorDetails</c>.
    /// </para>
    /// <para>
    /// The body is form-encoded (<c>Content-Type: application/x-www-form-urlencoded</c>), with an object's fields as bracketed keys: <c>amount[currency]=USD&amp;amount[valueDecimal]=5.00</c>. To refund the whole payment, send no fields. A JSON body is refused with a <c>415</c>.
    /// </para>
    /// </remarks>
    public Task<CreateRefundResponse> InitiateRefund(InitiateRefundRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/payments/{paymentId}/refunds"),
            [new TemplateParam("paymentId", request.PaymentId)],
            [],
            [
                new HeaderParam("x-idempotency-key", request.XIdempotencyKey),
                new HeaderParam("Account-Id", request.AccountId),
                new HeaderParam("x-response-mode", request.XResponseMode),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(
                new Param("amount", request.Amount),
                new Param("captureId", request.CaptureId),
                new Param("amountDetails", request.AmountDetails)),
            JsonResponse.Create<CreateRefundResponse>(),
            InitiateRefundError.Response,
            _auth.OAuth2Auth.ForScopes("write:payments"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Initiate refund
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateRefundResponse"/> of <see cref="InitiateRefundError"/> instance.</returns>
    /// <remarks>
    /// Refunds all or part of a card payment. Several partial refunds may be made, as long as together they do not exceed the payment amount. Send an empty object to refund the whole payment. <c>Account-Id</c> must be the partner account the payment was made under.
    /// <para>
    /// To have the call wait until the card network answers, send <c>x-response-mode: network-response</c>; without it the call returns as soon as the refund is accepted, with its ID.
    /// </para>
    /// <para>
    /// There is no reversal operation. To give a whole card payment back, read it first. While its card result (<c>processingDetails.cardPayment.status</c>) is <c>authorized</c> it has not settled: void it (POST /payments/{paymentId}/voids). Once it is <c>settled</c> or <c>completed</c>, refund it (POST /payments/{paymentId}/refunds). A settled payment can no longer be voided (<c>409</c>). Do not refund a payment that has not settled: a void releases the charge before the customer is ever billed.
    /// </para>
    /// <para>
    /// Token scopes needed: <c>write:payments</c>.
    /// </para>
    /// <para>
    /// Part of the Refunds client.
    /// </para>
    /// <para>
    /// Errors (400, 404, 409, 422) come back as <c>ErrorDetails</c>.
    /// </para>
    /// <para>
    /// The body is form-encoded (<c>Content-Type: application/x-www-form-urlencoded</c>), with an object's fields as bracketed keys: <c>amount[currency]=USD&amp;amount[valueDecimal]=5.00</c>. To refund the whole payment, send no fields. A JSON body is refused with a <c>415</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<CreateRefundResponse, InitiateRefundError>> InitiateRefundAsResult(InitiateRefundRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/payments/{paymentId}/refunds"),
            [new TemplateParam("paymentId", request.PaymentId)],
            [],
            [
                new HeaderParam("x-idempotency-key", request.XIdempotencyKey),
                new HeaderParam("Account-Id", request.AccountId),
                new HeaderParam("x-response-mode", request.XResponseMode),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(
                new Param("amount", request.Amount),
                new Param("captureId", request.CaptureId),
                new Param("amountDetails", request.AmountDetails)),
            JsonResponse.Create<CreateRefundResponse>(),
            InitiateRefundError.Response,
            _auth.OAuth2Auth.ForScopes("write:payments"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List refunds
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Pageable{T1, T2}"/> of <see cref="RefundPage"/> of <see cref="CardAcquiringRefund"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListRefundsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get a list of refunds for a card payment.
    /// <para>
    /// Token scopes needed: <c>read:payments</c>.
    /// </para>
    /// <para>
    /// Part of the Refunds client.
    /// </para>
    /// <para>
    /// Returns one page at a time: pass the page's <c>nextCursor</c> as <c>cursor</c> to get the next one.
    /// </para>
    /// <para>
    /// Errors (400, 404, 409, 422) come back as <c>ErrorDetails</c>.
    /// </para>
    /// <para>
    /// Items come back oldest first, by creation time: the latest is the last.
    /// </para>
    /// </remarks>
    public Pageable<RefundPage, CardAcquiringRefund> ListRefunds(ListRefundsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecutePaged(
            CursorState.Create<RefundPage>(request.Cursor, (response, _) => response.NextCursor),
            state => new ApiRequest(
                _server.Default("/payments/{paymentId}/refunds"),
                [new TemplateParam("paymentId", request.PaymentId)],
                [new Param("cursor", state.Cursor), new Param("limit", request.Limit)],
                [new HeaderParam("Account-Id", request.AccountId)],
                HttpMethod.Get,
                EmptyBody.Instance,
                _auth.OAuth2Auth.ForScopes("read:payments")),
            response => response.Items,
            ResponseMappers.Create(JsonResponse.Create<RefundPage>(), ListRefundsError.Response),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List refunds
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Pageable{T1, T2}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="RefundPage"/> of <see cref="ListRefundsError"/> of <see cref="CardAcquiringRefund"/> instance.</returns>
    /// <remarks>
    /// Get a list of refunds for a card payment.
    /// <para>
    /// Token scopes needed: <c>read:payments</c>.
    /// </para>
    /// <para>
    /// Part of the Refunds client.
    /// </para>
    /// <para>
    /// Returns one page at a time: pass the page's <c>nextCursor</c> as <c>cursor</c> to get the next one.
    /// </para>
    /// <para>
    /// Errors (400, 404, 409, 422) come back as <c>ErrorDetails</c>.
    /// </para>
    /// <para>
    /// Items come back oldest first, by creation time: the latest is the last.
    /// </para>
    /// </remarks>
    public Pageable<ApiResult<RefundPage, ListRefundsError>, CardAcquiringRefund> ListRefundsAsResult(ListRefundsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecutePagedResult(
            CursorState.Create<RefundPage>(request.Cursor, (response, _) => response.NextCursor),
            state => new ApiRequest(
                _server.Default("/payments/{paymentId}/refunds"),
                [new TemplateParam("paymentId", request.PaymentId)],
                [new Param("cursor", state.Cursor), new Param("limit", request.Limit)],
                [new HeaderParam("Account-Id", request.AccountId)],
                HttpMethod.Get,
                EmptyBody.Instance,
                _auth.OAuth2Auth.ForScopes("read:payments")),
            response => response.Items,
            ResponseMappers.Create(JsonResponse.Create<RefundPage>(), ListRefundsError.Response),
            requestOptions,
            cancellationToken);
}
