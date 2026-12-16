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
using TremvikPaymentsApi.Requests.PaymentLinks;

namespace TremvikPaymentsApi.Api;

public sealed class PaymentLinks
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal PaymentLinks(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create payment link
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PaymentLink"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreatePaymentLinkApiError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Create a payment link that allows an end user to make a payment on Tremvik's hosted payment link page.
    /// <para>
    /// Token scopes needed: <c>write:payments</c>.
    /// </para>
    /// </remarks>
    public Task<PaymentLink> CreatePaymentLink(CreatePaymentLinkRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/payment-links"),
            [],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<PaymentLink>(),
            CreatePaymentLinkApiError.Response,
            _auth.OAuth2Auth.ForScopes("write:payments"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create payment link
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="PaymentLink"/> of <see cref="CreatePaymentLinkApiError"/> instance.</returns>
    /// <remarks>
    /// Create a payment link that allows an end user to make a payment on Tremvik's hosted payment link page.
    /// <para>
    /// Token scopes needed: <c>write:payments</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<PaymentLink, CreatePaymentLinkApiError>> CreatePaymentLinkAsResult(CreatePaymentLinkRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/payment-links"),
            [],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<PaymentLink>(),
            CreatePaymentLinkApiError.Response,
            _auth.OAuth2Auth.ForScopes("write:payments"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Disable payment link
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DisablePaymentLinkError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Disable a payment link.
    /// <para>
    /// Token scopes needed: <c>write:payments</c>.
    /// </para>
    /// </remarks>
    public Task DisablePaymentLink(DisablePaymentLinkRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/payment-links/{paymentLinkCode}"),
            [new TemplateParam("paymentLinkCode", request.PaymentLinkCode)],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            VoidResponse.Instance,
            DisablePaymentLinkError.Response,
            _auth.OAuth2Auth.ForScopes("write:payments"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Disable payment link
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="VoidResponse"/> of <see cref="DisablePaymentLinkError"/> instance.</returns>
    /// <remarks>
    /// Disable a payment link.
    /// <para>
    /// Token scopes needed: <c>write:payments</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<VoidResponse, DisablePaymentLinkError>> DisablePaymentLinkAsResult(DisablePaymentLinkRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/payment-links/{paymentLinkCode}"),
            [new TemplateParam("paymentLinkCode", request.PaymentLinkCode)],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            VoidResponse.Instance,
            DisablePaymentLinkError.Response,
            _auth.OAuth2Auth.ForScopes("write:payments"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get payment link
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PaymentLink"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetPaymentLinkError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieve a payment link by code.
    /// <para>
    /// Token scopes needed: <c>read:payments</c>.
    /// </para>
    /// </remarks>
    public Task<PaymentLink> GetPaymentLink(GetPaymentLinkRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/payment-links/{paymentLinkCode}"),
            [new TemplateParam("paymentLinkCode", request.PaymentLinkCode)],
            [],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PaymentLink>(),
            GetPaymentLinkError.Response,
            _auth.OAuth2Auth.ForScopes("read:payments"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get payment link
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="PaymentLink"/> of <see cref="GetPaymentLinkError"/> instance.</returns>
    /// <remarks>
    /// Retrieve a payment link by code.
    /// <para>
    /// Token scopes needed: <c>read:payments</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<PaymentLink, GetPaymentLinkError>> GetPaymentLinkAsResult(GetPaymentLinkRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/payment-links/{paymentLinkCode}"),
            [new TemplateParam("paymentLinkCode", request.PaymentLinkCode)],
            [],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PaymentLink>(),
            GetPaymentLinkError.Response,
            _auth.OAuth2Auth.ForScopes("read:payments"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get payment link qr code
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="QrCode"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetPaymentLinkQrCodeError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieve the payment link encoded in a QR code.
    /// <para>
    /// Use the <c>Accept</c> header to specify the format of the response. Supported formats are <c>application/json</c> and <c>image/png</c>.
    /// </para>
    /// <para>
    /// Token scopes needed: <c>write:payments</c>.
    /// </para>
    /// </remarks>
    public Task<QrCode> GetPaymentLinkQrCode(GetPaymentLinkQrCodeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/payment-links/{paymentLinkCode}/qrcode"),
            [new TemplateParam("paymentLinkCode", request.PaymentLinkCode)],
            [],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<QrCode>(),
            GetPaymentLinkQrCodeError.Response,
            _auth.OAuth2Auth.ForScopes("write:payments"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get payment link qr code
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="QrCode"/> of <see cref="GetPaymentLinkQrCodeError"/> instance.</returns>
    /// <remarks>
    /// Retrieve the payment link encoded in a QR code.
    /// <para>
    /// Use the <c>Accept</c> header to specify the format of the response. Supported formats are <c>application/json</c> and <c>image/png</c>.
    /// </para>
    /// <para>
    /// Token scopes needed: <c>write:payments</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<QrCode, GetPaymentLinkQrCodeError>> GetPaymentLinkQrCodeAsResult(GetPaymentLinkQrCodeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/payment-links/{paymentLinkCode}/qrcode"),
            [new TemplateParam("paymentLinkCode", request.PaymentLinkCode)],
            [],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<QrCode>(),
            GetPaymentLinkQrCodeError.Response,
            _auth.OAuth2Auth.ForScopes("write:payments"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List payment links
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PaymentLink"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListPaymentLinksError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// List all the payment links created under a Tremvik account.
    /// <para>
    /// Token scopes needed: <c>read:payments</c>.
    /// </para>
    /// </remarks>
    public Task<IReadOnlyList<PaymentLink>> ListPaymentLinks(ListPaymentLinksRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/payment-links"),
            [],
            [
                new Param("skip", request.Skip),
                new Param("count", request.Count),
                new Param("types", request.Types, SerializationFormat.Csv),
            ],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PaymentLink>>(),
            ListPaymentLinksError.Response,
            _auth.OAuth2Auth.ForScopes("read:payments"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List payment links
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PaymentLink"/> of <see cref="ListPaymentLinksError"/> instance.</returns>
    /// <remarks>
    /// List all the payment links created under a Tremvik account.
    /// <para>
    /// Token scopes needed: <c>read:payments</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<PaymentLink>, ListPaymentLinksError>> ListPaymentLinksAsResult(ListPaymentLinksRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/payment-links"),
            [],
            [
                new Param("skip", request.Skip),
                new Param("count", request.Count),
                new Param("types", request.Types, SerializationFormat.Csv),
            ],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PaymentLink>>(),
            ListPaymentLinksError.Response,
            _auth.OAuth2Auth.ForScopes("read:payments"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update payment link
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PaymentLink"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdatePaymentLinkApiError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Update a payment link.
    /// <para>
    /// Token scopes needed: <c>write:payments</c>.
    /// </para>
    /// </remarks>
    public Task<PaymentLink> UpdatePaymentLink(UpdatePaymentLinkRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/payment-links/{paymentLinkCode}"),
            [new TemplateParam("paymentLinkCode", request.PaymentLinkCode)],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<PaymentLink>(),
            UpdatePaymentLinkApiError.Response,
            _auth.OAuth2Auth.ForScopes("write:payments"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update payment link
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="PaymentLink"/> of <see cref="UpdatePaymentLinkApiError"/> instance.</returns>
    /// <remarks>
    /// Update a payment link.
    /// <para>
    /// Token scopes needed: <c>write:payments</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<PaymentLink, UpdatePaymentLinkApiError>> UpdatePaymentLinkAsResult(UpdatePaymentLinkRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/payment-links/{paymentLinkCode}"),
            [new TemplateParam("paymentLinkCode", request.PaymentLinkCode)],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<PaymentLink>(),
            UpdatePaymentLinkApiError.Response,
            _auth.OAuth2Auth.ForScopes("write:payments"),
            requestOptions,
            cancellationToken);
}
