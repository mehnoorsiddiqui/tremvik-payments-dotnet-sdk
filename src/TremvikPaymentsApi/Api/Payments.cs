using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using TremvikPaymentsApi.Core;
using TremvikPaymentsApi.Core.Authentication;
using TremvikPaymentsApi.Core.Exceptions;
using TremvikPaymentsApi.Core.Extensions;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Core.Pagination;
using TremvikPaymentsApi.Core.Pagination.States;
using TremvikPaymentsApi.Core.Request;
using TremvikPaymentsApi.Core.Response;
using TremvikPaymentsApi.Errors;
using TremvikPaymentsApi.Models;
using TremvikPaymentsApi.Models.AnyOf;
using TremvikPaymentsApi.Requests.Payments;

namespace TremvikPaymentsApi.Api;

public sealed class Payments
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Payments(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Batch get payments
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="Payment"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="BatchGetPaymentsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieve payment details for multiple payments in one request. The response is a map from each
    /// requested payment ID to its full payment details when available; IDs that are not found or not
    /// accessible under this account are omitted from the map.
    /// <para>
    ///
    /// </para>
    /// <para>
    /// Token scopes needed: <c>read:payments</c>.
    /// </para>
    /// </remarks>
    public Task<IReadOnlyDictionary<string, Payment>> BatchGetPayments(BatchGetPaymentsOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/payments/search"),
            [],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, Payment>>(),
            BatchGetPaymentsError.Response,
            _auth.OAuth2Auth.ForScopes("read:payments"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Batch get payments
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="Payment"/> of <see cref="BatchGetPaymentsError"/> instance.</returns>
    /// <remarks>
    /// Retrieve payment details for multiple payments in one request. The response is a map from each
    /// requested payment ID to its full payment details when available; IDs that are not found or not
    /// accessible under this account are omitted from the map.
    /// <para>
    ///
    /// </para>
    /// <para>
    /// Token scopes needed: <c>read:payments</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, Payment>, BatchGetPaymentsError>> BatchGetPaymentsAsResult(BatchGetPaymentsOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/payments/search"),
            [],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, Payment>>(),
            BatchGetPaymentsError.Response,
            _auth.OAuth2Auth.ForScopes("read:payments"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create capture
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Capture"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateCaptureError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Create a capture against an auth-capture <c>card-payment</c> payment.
    /// The <c>accountId</c> must identify the partner account for the payment.
    /// <para>
    /// Token scopes needed: <c>write:payments</c>.
    /// </para>
    /// </remarks>
    public Task<Capture> CreateCapture(CreateCaptureRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/payments/{paymentId}/captures"),
            [new TemplateParam("paymentId", request.PaymentId)],
            [],
            [
                new HeaderParam("x-idempotency-key", request.XIdempotencyKey),
                new HeaderParam("Account-Id", request.AccountId),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Capture>(),
            CreateCaptureError.Response,
            _auth.OAuth2Auth.ForScopes("write:payments"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create capture
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="Capture"/> of <see cref="CreateCaptureError"/> instance.</returns>
    /// <remarks>
    /// Create a capture against an auth-capture <c>card-payment</c> payment.
    /// The <c>accountId</c> must identify the partner account for the payment.
    /// <para>
    /// Token scopes needed: <c>write:payments</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<Capture, CreateCaptureError>> CreateCaptureAsResult(CreateCaptureRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/payments/{paymentId}/captures"),
            [new TemplateParam("paymentId", request.PaymentId)],
            [],
            [
                new HeaderParam("x-idempotency-key", request.XIdempotencyKey),
                new HeaderParam("Account-Id", request.AccountId),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Capture>(),
            CreateCaptureError.Response,
            _auth.OAuth2Auth.ForScopes("write:payments"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create payment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreatePaymentResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreatePaymentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Send money by providing the source, destination, and amount in the request body.
    /// <para>
    ///
    /// </para>
    /// <para>
    /// Token scopes needed: <c>write:payments</c>.
    /// </para>
    /// <para>
    /// A declined card is not an error: the payment comes back here with status <c>failed</c>, and its card result says why.
    /// </para>
    /// </remarks>
    public Task<CreatePaymentResponse> CreatePayment(CreatePaymentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/payments"),
            [],
            [],
            [
                new HeaderParam("x-idempotency-key", request.XIdempotencyKey),
                new HeaderParam("Account-Id", request.AccountId),
                new HeaderParam("x-response-mode", request.XResponseMode),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreatePaymentResponse>(),
            CreatePaymentError.Response,
            _auth.OAuth2Auth.ForScopes("write:payments"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create payment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreatePaymentResponse"/> of <see cref="CreatePaymentError"/> instance.</returns>
    /// <remarks>
    /// Send money by providing the source, destination, and amount in the request body.
    /// <para>
    ///
    /// </para>
    /// <para>
    /// Token scopes needed: <c>write:payments</c>.
    /// </para>
    /// <para>
    /// A declined card is not an error: the payment comes back here with status <c>failed</c>, and its card result says why.
    /// </para>
    /// </remarks>
    public Task<ApiResult<CreatePaymentResponse, CreatePaymentError>> CreatePaymentAsResult(CreatePaymentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/payments"),
            [],
            [],
            [
                new HeaderParam("x-idempotency-key", request.XIdempotencyKey),
                new HeaderParam("Account-Id", request.AccountId),
                new HeaderParam("x-response-mode", request.XResponseMode),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreatePaymentResponse>(),
            CreatePaymentError.Response,
            _auth.OAuth2Auth.ForScopes("write:payments"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create payment routes
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PaymentRoutes"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreatePaymentRoutesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Checks how a proposed payment could be made: given a source, a destination and an amount, it lists which payment methods could fund it and which could receive it. Use it before charging, for example to confirm that a card can pay into the merchant's account. Identify each side by <c>paymentMethodId</c> or by <c>accountId</c>. <c>Account-Id</c> is the partner account the payment would be made under.
    /// <para>
    /// Token scopes needed: <c>write:payments</c>.
    /// </para>
    /// </remarks>
    public Task<PaymentRoutes> CreatePaymentRoutes(CreatePaymentRoutesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/payment-routes"),
            [],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<PaymentRoutes>(),
            CreatePaymentRoutesError.Response,
            _auth.OAuth2Auth.ForScopes("write:payments"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create payment routes
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="PaymentRoutes"/> of <see cref="CreatePaymentRoutesError"/> instance.</returns>
    /// <remarks>
    /// Checks how a proposed payment could be made: given a source, a destination and an amount, it lists which payment methods could fund it and which could receive it. Use it before charging, for example to confirm that a card can pay into the merchant's account. Identify each side by <c>paymentMethodId</c> or by <c>accountId</c>. <c>Account-Id</c> is the partner account the payment would be made under.
    /// <para>
    /// Token scopes needed: <c>write:payments</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<PaymentRoutes, CreatePaymentRoutesError>> CreatePaymentRoutesAsResult(CreatePaymentRoutesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/payment-routes"),
            [],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<PaymentRoutes>(),
            CreatePaymentRoutesError.Response,
            _auth.OAuth2Auth.ForScopes("write:payments"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create reversal
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Reversal"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateReversalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Reverses a card payment by initiating a void or refund depending on the transaction status.
    /// Reversing an auth-capture <c>card-payment</c> payment with no captures cancels the entire <c>capturableAmount</c>.
    /// An auth-capture <c>card-payment</c> payment with one final capture is canceled or refunded depending on its processing state.
    /// Auth-capture <c>card-payment</c> payments with a non-final capture or multiple captures are not supported.
    /// <para>
    ///
    /// Token scopes needed: <c>write:payments</c>.
    /// </para>
    /// </remarks>
    public Task<Reversal> CreateReversal(CreateReversalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/payments/{paymentId}/reversals"),
            [new TemplateParam("paymentId", request.PaymentId)],
            [],
            [
                new HeaderParam("x-idempotency-key", request.XIdempotencyKey),
                new HeaderParam("Account-Id", request.AccountId),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Reversal>(),
            CreateReversalError.Response,
            _auth.OAuth2Auth.ForScopes("write:payments"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create reversal
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="Reversal"/> of <see cref="CreateReversalError"/> instance.</returns>
    /// <remarks>
    /// Reverses a card payment by initiating a void or refund depending on the transaction status.
    /// Reversing an auth-capture <c>card-payment</c> payment with no captures cancels the entire <c>capturableAmount</c>.
    /// An auth-capture <c>card-payment</c> payment with one final capture is canceled or refunded depending on its processing state.
    /// Auth-capture <c>card-payment</c> payments with a non-final capture or multiple captures are not supported.
    /// <para>
    ///
    /// Token scopes needed: <c>write:payments</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<Reversal, CreateReversalError>> CreateReversalAsResult(CreateReversalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/payments/{paymentId}/reversals"),
            [new TemplateParam("paymentId", request.PaymentId)],
            [],
            [
                new HeaderParam("x-idempotency-key", request.XIdempotencyKey),
                new HeaderParam("Account-Id", request.AccountId),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Reversal>(),
            CreateReversalError.Response,
            _auth.OAuth2Auth.ForScopes("write:payments"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create void
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="VoidModel"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateVoidError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Voids a payment that has not settled yet, so no funds are taken from the source. Once a card payment has settled it can no longer be voided; refund it instead, or use the reversal endpoint, which picks a void or a refund for you. The void may still be <c>pending</c> when this call returns.
    /// <para>
    /// For a card payment created with manual capture, a void can also release all or part of the authorization before it is captured: set <c>amount</c> in the body for a partial void. Send an empty object to void everything that can still be voided. The <c>x-idempotency-key</c> header is required.
    /// </para>
    /// <para>
    /// Token scopes needed: <c>write:payments</c>.
    /// </para>
    /// <para>
    /// Errors (400, 404, 409, 422) come back as <c>ErrorDetails</c>.
    /// </para>
    /// </remarks>
    public Task<VoidModel> CreateVoid(CreateVoidRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/payments/{paymentId}/voids"),
            [new TemplateParam("paymentId", request.PaymentId)],
            [],
            [
                new HeaderParam("x-idempotency-key", request.XIdempotencyKey),
                new HeaderParam("Account-Id", request.AccountId),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<VoidModel>(),
            CreateVoidError.Response,
            _auth.OAuth2Auth.ForScopes("write:payments"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create void
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="VoidModel"/> of <see cref="CreateVoidError"/> instance.</returns>
    /// <remarks>
    /// Voids a payment that has not settled yet, so no funds are taken from the source. Once a card payment has settled it can no longer be voided; refund it instead, or use the reversal endpoint, which picks a void or a refund for you. The void may still be <c>pending</c> when this call returns.
    /// <para>
    /// For a card payment created with manual capture, a void can also release all or part of the authorization before it is captured: set <c>amount</c> in the body for a partial void. Send an empty object to void everything that can still be voided. The <c>x-idempotency-key</c> header is required.
    /// </para>
    /// <para>
    /// Token scopes needed: <c>write:payments</c>.
    /// </para>
    /// <para>
    /// Errors (400, 404, 409, 422) come back as <c>ErrorDetails</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<VoidModel, CreateVoidError>> CreateVoidAsResult(CreateVoidRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/payments/{paymentId}/voids"),
            [new TemplateParam("paymentId", request.PaymentId)],
            [],
            [
                new HeaderParam("x-idempotency-key", request.XIdempotencyKey),
                new HeaderParam("Account-Id", request.AccountId),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<VoidModel>(),
            CreateVoidError.Response,
            _auth.OAuth2Auth.ForScopes("write:payments"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get capture
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Capture"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetCaptureError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get details of a capture for an auth-capture <c>card-payment</c> payment.
    /// <para>
    /// Token scopes needed: <c>read:payments</c>.
    /// </para>
    /// </remarks>
    public Task<Capture> GetCapture(GetCaptureRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/payments/{paymentId}/captures/{captureId}"),
            [new TemplateParam("paymentId", request.PaymentId), new TemplateParam("captureId", request.CaptureId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Capture>(),
            GetCaptureError.Response,
            _auth.OAuth2Auth.ForScopes("read:payments"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get capture
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="Capture"/> of <see cref="GetCaptureError"/> instance.</returns>
    /// <remarks>
    /// Get details of a capture for an auth-capture <c>card-payment</c> payment.
    /// <para>
    /// Token scopes needed: <c>read:payments</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<Capture, GetCaptureError>> GetCaptureAsResult(GetCaptureRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/payments/{paymentId}/captures/{captureId}"),
            [new TemplateParam("paymentId", request.PaymentId), new TemplateParam("captureId", request.CaptureId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Capture>(),
            GetCaptureError.Response,
            _auth.OAuth2Auth.ForScopes("read:payments"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get payment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Payment"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetPaymentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieve full payment details for an individual payment of a particular Tremvik account.
    /// <para>
    /// Payment network-specific details are included in the source and destination.
    /// </para>
    /// <para>
    /// Token scopes needed: <c>read:payments</c>.
    /// </para>
    /// </remarks>
    public Task<Payment> GetPayment(GetPaymentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/payments/{paymentId}"),
            [new TemplateParam("paymentId", request.PaymentId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Payment>(),
            GetPaymentError.Response,
            _auth.OAuth2Auth.ForScopes("read:payments"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get payment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="Payment"/> of <see cref="GetPaymentError"/> instance.</returns>
    /// <remarks>
    /// Retrieve full payment details for an individual payment of a particular Tremvik account.
    /// <para>
    /// Payment network-specific details are included in the source and destination.
    /// </para>
    /// <para>
    /// Token scopes needed: <c>read:payments</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<Payment, GetPaymentError>> GetPaymentAsResult(GetPaymentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/payments/{paymentId}"),
            [new TemplateParam("paymentId", request.PaymentId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Payment>(),
            GetPaymentError.Response,
            _auth.OAuth2Auth.ForScopes("read:payments"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get payment risk outcomes
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PartnerRiskOutcomesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetPaymentRiskOutcomesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieve the risk rules that contributed to a payment's risk decision.
    /// <para>
    /// This endpoint has limited availability and must be enabled for your account by Tremvik.
    /// </para>
    /// <para>
    /// Token scopes needed: <c>read:payments</c>.
    /// </para>
    /// </remarks>
    public Task<PartnerRiskOutcomesResponse> GetPaymentRiskOutcomes(GetPaymentRiskOutcomesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/payments/{paymentId}/risk-outcomes"),
            [new TemplateParam("paymentId", request.PaymentId)],
            [],
            [new HeaderParam("X-Account-ID", request.XAccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PartnerRiskOutcomesResponse>(),
            GetPaymentRiskOutcomesError.Response,
            _auth.OAuth2Auth.ForScopes("read:payments"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get payment risk outcomes
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="PartnerRiskOutcomesResponse"/> of <see cref="GetPaymentRiskOutcomesError"/> instance.</returns>
    /// <remarks>
    /// Retrieve the risk rules that contributed to a payment's risk decision.
    /// <para>
    /// This endpoint has limited availability and must be enabled for your account by Tremvik.
    /// </para>
    /// <para>
    /// Token scopes needed: <c>read:payments</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<PartnerRiskOutcomesResponse, GetPaymentRiskOutcomesError>> GetPaymentRiskOutcomesAsResult(GetPaymentRiskOutcomesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/payments/{paymentId}/risk-outcomes"),
            [new TemplateParam("paymentId", request.PaymentId)],
            [],
            [new HeaderParam("X-Account-ID", request.XAccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PartnerRiskOutcomesResponse>(),
            GetPaymentRiskOutcomesError.Response,
            _auth.OAuth2Auth.ForScopes("read:payments"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get void
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="VoidModel"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetVoidError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get details of a void for a payment.
    ///
    ///   Token scopes needed: <c>read:payments</c>.
    /// <para>
    /// Errors (400, 404, 409, 422) come back as <c>ErrorDetails</c>.
    /// </para>
    /// </remarks>
    public Task<VoidModel> GetVoid(GetVoidRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/payments/{paymentId}/voids/{voidId}"),
            [new TemplateParam("paymentId", request.PaymentId), new TemplateParam("voidId", request.VoidId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<VoidModel>(),
            GetVoidError.Response,
            _auth.OAuth2Auth.ForScopes("read:payments"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get void
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="VoidModel"/> of <see cref="GetVoidError"/> instance.</returns>
    /// <remarks>
    /// Get details of a void for a payment.
    ///
    ///   Token scopes needed: <c>read:payments</c>.
    /// <para>
    /// Errors (400, 404, 409, 422) come back as <c>ErrorDetails</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<VoidModel, GetVoidError>> GetVoidAsResult(GetVoidRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/payments/{paymentId}/voids/{voidId}"),
            [new TemplateParam("paymentId", request.PaymentId), new TemplateParam("voidId", request.VoidId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<VoidModel>(),
            GetVoidError.Response,
            _auth.OAuth2Auth.ForScopes("read:payments"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List captures
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Capture"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListCapturesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get a list of captures for an auth-capture <c>card-payment</c> payment.
    /// <para>
    /// Token scopes needed: <c>read:payments</c>.
    /// </para>
    /// </remarks>
    public Task<IReadOnlyList<Capture>> ListCaptures(ListCapturesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/payments/{paymentId}/captures"),
            [new TemplateParam("paymentId", request.PaymentId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Capture>>(),
            ListCapturesError.Response,
            _auth.OAuth2Auth.ForScopes("read:payments"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List captures
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Capture"/> of <see cref="ListCapturesError"/> instance.</returns>
    /// <remarks>
    /// Get a list of captures for an auth-capture <c>card-payment</c> payment.
    /// <para>
    /// Token scopes needed: <c>read:payments</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<Capture>, ListCapturesError>> ListCapturesAsResult(ListCapturesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/payments/{paymentId}/captures"),
            [new TemplateParam("paymentId", request.PaymentId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Capture>>(),
            ListCapturesError.Response,
            _auth.OAuth2Auth.ForScopes("read:payments"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List payment events
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PaymentEvent"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListPaymentEventsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieve the complete ordered event timeline for a Payment.
    /// <para>
    /// Events are returned oldest to newest by occurrence time, with deterministic ordering when multiple events have the same occurrence time. An existing Payment with no stored events returns an empty list.
    /// </para>
    /// <para>
    /// Token scopes needed: <c>read:payments</c>.
    /// </para>
    /// </remarks>
    public Task<IReadOnlyList<PaymentEvent>> ListPaymentEvents(ListPaymentEventsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/payments/{paymentId}/events"),
            [new TemplateParam("paymentId", request.PaymentId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PaymentEvent>>(),
            ListPaymentEventsError.Response,
            _auth.OAuth2Auth.ForScopes("read:payments"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List payment events
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PaymentEvent"/> of <see cref="ListPaymentEventsError"/> instance.</returns>
    /// <remarks>
    /// Retrieve the complete ordered event timeline for a Payment.
    /// <para>
    /// Events are returned oldest to newest by occurrence time, with deterministic ordering when multiple events have the same occurrence time. An existing Payment with no stored events returns an empty list.
    /// </para>
    /// <para>
    /// Token scopes needed: <c>read:payments</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<PaymentEvent>, ListPaymentEventsError>> ListPaymentEventsAsResult(ListPaymentEventsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/payments/{paymentId}/events"),
            [new TemplateParam("paymentId", request.PaymentId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PaymentEvent>>(),
            ListPaymentEventsError.Response,
            _auth.OAuth2Auth.ForScopes("read:payments"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List payments
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Payment"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListPaymentsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// List all the payments associated with a particular Tremvik account.
    /// <para>
    ///
    /// </para>
    /// <para>
    /// When you run this request, you retrieve 200 payments at a time. You can advance past a results set of 200 payments by using the <c>skip</c> parameter (for example,
    /// if you set <c>skip</c>= 10, you will see a results set of 200 payments after the first 10). If you are searching a high volume of payments, the request will likely
    /// process very slowly. To achieve faster performance, restrict the data as much as you can by using the <c>StartDateTime</c> and <c>EndDateTime</c> parameters for a limited
    /// period of time. You can run multiple requests in smaller time window increments until you've retrieved all the payments you need. The maximum allowed value for
    /// <c>skip</c> is <c>200 000</c>.
    /// </para>
    /// <para>
    /// For large result sets, use cursor pagination instead of <c>skip</c>. When more payments are available, the response includes an
    /// <c>X-Next-Cursor</c> header. Pass its value as the <c>cursor</c> query parameter, with the same filters and <c>count</c>, to retrieve the next page.
    /// <c>cursor</c> cannot be combined with a nonzero <c>skip</c>.
    /// </para>
    /// <para>
    /// Token scopes needed: <c>read:payments</c>.
    /// </para>
    /// </remarks>
    public Task<IReadOnlyList<Payment>> ListPayments(ListPaymentsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/payments"),
            [],
            [
                new Param("accountIds", request.AccountIds, SerializationFormat.Csv),
                new Param("status", request.Status),
                new Param("startDateTime", request.StartDateTime?.ToIso8601()),
                new Param("endDateTime", request.EndDateTime?.ToIso8601()),
                new Param("groupId", request.GroupId),
                new Param("scheduleId", request.ScheduleId),
                new Param("paymentLinkCode", request.PaymentLinkCode),
                new Param("refunded", request.Refunded),
                new Param("disputed", request.Disputed),
                new Param("foreignId", request.ForeignId),
                new Param("authorizationIds", request.AuthorizationIds, SerializationFormat.Csv),
                new Param("invoiceIds", request.InvoiceIds, SerializationFormat.Csv),
                new Param("paymentTypes", request.PaymentTypes, SerializationFormat.Csv),
                new Param("skip", request.Skip),
                new Param("count", request.Count),
                new Param("cursor", request.Cursor),
            ],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Payment>>(),
            ListPaymentsError.Response,
            _auth.OAuth2Auth.ForScopes("read:payments"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List payments
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Payment"/> of <see cref="ListPaymentsError"/> instance.</returns>
    /// <remarks>
    /// List all the payments associated with a particular Tremvik account.
    /// <para>
    ///
    /// </para>
    /// <para>
    /// When you run this request, you retrieve 200 payments at a time. You can advance past a results set of 200 payments by using the <c>skip</c> parameter (for example,
    /// if you set <c>skip</c>= 10, you will see a results set of 200 payments after the first 10). If you are searching a high volume of payments, the request will likely
    /// process very slowly. To achieve faster performance, restrict the data as much as you can by using the <c>StartDateTime</c> and <c>EndDateTime</c> parameters for a limited
    /// period of time. You can run multiple requests in smaller time window increments until you've retrieved all the payments you need. The maximum allowed value for
    /// <c>skip</c> is <c>200 000</c>.
    /// </para>
    /// <para>
    /// For large result sets, use cursor pagination instead of <c>skip</c>. When more payments are available, the response includes an
    /// <c>X-Next-Cursor</c> header. Pass its value as the <c>cursor</c> query parameter, with the same filters and <c>count</c>, to retrieve the next page.
    /// <c>cursor</c> cannot be combined with a nonzero <c>skip</c>.
    /// </para>
    /// <para>
    /// Token scopes needed: <c>read:payments</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<Payment>, ListPaymentsError>> ListPaymentsAsResult(ListPaymentsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/payments"),
            [],
            [
                new Param("accountIds", request.AccountIds, SerializationFormat.Csv),
                new Param("status", request.Status),
                new Param("startDateTime", request.StartDateTime?.ToIso8601()),
                new Param("endDateTime", request.EndDateTime?.ToIso8601()),
                new Param("groupId", request.GroupId),
                new Param("scheduleId", request.ScheduleId),
                new Param("paymentLinkCode", request.PaymentLinkCode),
                new Param("refunded", request.Refunded),
                new Param("disputed", request.Disputed),
                new Param("foreignId", request.ForeignId),
                new Param("authorizationIds", request.AuthorizationIds, SerializationFormat.Csv),
                new Param("invoiceIds", request.InvoiceIds, SerializationFormat.Csv),
                new Param("paymentTypes", request.PaymentTypes, SerializationFormat.Csv),
                new Param("skip", request.Skip),
                new Param("count", request.Count),
                new Param("cursor", request.Cursor),
            ],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Payment>>(),
            ListPaymentsError.Response,
            _auth.OAuth2Auth.ForScopes("read:payments"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List voids
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Pageable{T1, T2}"/> of <see cref="VoidPage"/> of <see cref="VoidModel"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListVoidsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get a list of voids for a payment.
    /// <para>
    ///   Token scopes needed: <c>read:payments</c>.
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
    public Pageable<VoidPage, VoidModel> ListVoids(ListVoidsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecutePaged(
            CursorState.Create<VoidPage>(request.Cursor, (response, _) => response.NextCursor),
            state => new ApiRequest(
                _server.Default("/payments/{paymentId}/voids"),
                [new TemplateParam("paymentId", request.PaymentId)],
                [new Param("cursor", state.Cursor), new Param("limit", request.Limit)],
                [new HeaderParam("Account-Id", request.AccountId)],
                HttpMethod.Get,
                EmptyBody.Instance,
                _auth.OAuth2Auth.ForScopes("read:payments")),
            response => response.Items,
            ResponseMappers.Create(JsonResponse.Create<VoidPage>(), ListVoidsError.Response),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List voids
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Pageable{T1, T2}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="VoidPage"/> of <see cref="ListVoidsError"/> of <see cref="VoidModel"/> instance.</returns>
    /// <remarks>
    /// Get a list of voids for a payment.
    /// <para>
    ///   Token scopes needed: <c>read:payments</c>.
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
    public Pageable<ApiResult<VoidPage, ListVoidsError>, VoidModel> ListVoidsAsResult(ListVoidsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecutePagedResult(
            CursorState.Create<VoidPage>(request.Cursor, (response, _) => response.NextCursor),
            state => new ApiRequest(
                _server.Default("/payments/{paymentId}/voids"),
                [new TemplateParam("paymentId", request.PaymentId)],
                [new Param("cursor", state.Cursor), new Param("limit", request.Limit)],
                [new HeaderParam("Account-Id", request.AccountId)],
                HttpMethod.Get,
                EmptyBody.Instance,
                _auth.OAuth2Auth.ForScopes("read:payments")),
            response => response.Items,
            ResponseMappers.Create(JsonResponse.Create<VoidPage>(), ListVoidsError.Response),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update payment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Payment"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdatePaymentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Update the metadata contained on a payment.
    /// <para>
    ///
    /// </para>
    /// <para>
    /// Token scopes needed: <c>write:payments</c>.
    /// </para>
    /// </remarks>
    public Task<Payment> UpdatePayment(UpdatePaymentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/payments/{paymentId}"),
            [new TemplateParam("paymentId", request.PaymentId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Payment>(),
            UpdatePaymentError.Response,
            _auth.OAuth2Auth.ForScopes("write:payments"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update payment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="Payment"/> of <see cref="UpdatePaymentError"/> instance.</returns>
    /// <remarks>
    /// Update the metadata contained on a payment.
    /// <para>
    ///
    /// </para>
    /// <para>
    /// Token scopes needed: <c>write:payments</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<Payment, UpdatePaymentError>> UpdatePaymentAsResult(UpdatePaymentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/payments/{paymentId}"),
            [new TemplateParam("paymentId", request.PaymentId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Payment>(),
            UpdatePaymentError.Response,
            _auth.OAuth2Auth.ForScopes("write:payments"),
            requestOptions,
            cancellationToken);
}
