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
using TremvikPaymentsApi.Core.Request;
using TremvikPaymentsApi.Core.Response;
using TremvikPaymentsApi.Errors;
using TremvikPaymentsApi.Models;
using TremvikPaymentsApi.Requests.Invoices;

namespace TremvikPaymentsApi.Api;

public sealed class Invoices
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Invoices(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create invoice
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Invoice"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateInvoiceApiError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Create an invoice for a Tremvik account.
    /// <para>
    /// Token scopes needed: <c>write:invoices</c>.
    /// </para>
    /// </remarks>
    public Task<Invoice> CreateInvoice(CreateInvoiceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/invoices"),
            [],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Invoice>(),
            CreateInvoiceApiError.Response,
            _auth.OAuth2Auth.ForScopes("write:invoices"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create invoice
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="Invoice"/> of <see cref="CreateInvoiceApiError"/> instance.</returns>
    /// <remarks>
    /// Create an invoice for a Tremvik account.
    /// <para>
    /// Token scopes needed: <c>write:invoices</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<Invoice, CreateInvoiceApiError>> CreateInvoiceAsResult(CreateInvoiceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/invoices"),
            [],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Invoice>(),
            CreateInvoiceApiError.Response,
            _auth.OAuth2Auth.ForScopes("write:invoices"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create invoice notification
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateInvoiceNotificationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Create a notification for an invoice, which resends the invoice email to the customer. The required
    /// <c>channels</c> body lists the channels to notify on; today only <c>email</c> is supported. Returns a 409
    /// if the invoice is not in <c>unpaid</c> or <c>overdue</c> status, or if the merchant or customer account has no
    /// email set.
    /// <para>
    /// The request is all-or-nothing: if any requested channel is rate limited, nothing is sent. Each channel
    /// can be sent at most once every 24 hours, and not within 24 hours of the invoice being sent. A 429
    /// response lists the limited channels with <c>availableOn</c> and lists the <c>availableChannels</c> that can be
    /// sent in a new request.
    /// </para>
    /// <para>
    /// Token scopes needed: <c>write:invoices</c>.
    /// </para>
    /// </remarks>
    public Task CreateInvoiceNotification(CreateInvoiceNotificationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/invoices/{invoiceId}/notifications"),
            [new TemplateParam("invoiceId", request.InvoiceId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            VoidResponse.Instance,
            CreateInvoiceNotificationError.Response,
            _auth.OAuth2Auth.ForScopes("write:invoices"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create invoice notification
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="VoidResponse"/> of <see cref="CreateInvoiceNotificationError"/> instance.</returns>
    /// <remarks>
    /// Create a notification for an invoice, which resends the invoice email to the customer. The required
    /// <c>channels</c> body lists the channels to notify on; today only <c>email</c> is supported. Returns a 409
    /// if the invoice is not in <c>unpaid</c> or <c>overdue</c> status, or if the merchant or customer account has no
    /// email set.
    /// <para>
    /// The request is all-or-nothing: if any requested channel is rate limited, nothing is sent. Each channel
    /// can be sent at most once every 24 hours, and not within 24 hours of the invoice being sent. A 429
    /// response lists the limited channels with <c>availableOn</c> and lists the <c>availableChannels</c> that can be
    /// sent in a new request.
    /// </para>
    /// <para>
    /// Token scopes needed: <c>write:invoices</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<VoidResponse, CreateInvoiceNotificationError>> CreateInvoiceNotificationAsResult(CreateInvoiceNotificationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/invoices/{invoiceId}/notifications"),
            [new TemplateParam("invoiceId", request.InvoiceId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            VoidResponse.Instance,
            CreateInvoiceNotificationError.Response,
            _auth.OAuth2Auth.ForScopes("write:invoices"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create invoice payment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="InvoicePayment"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateInvoicePaymentApiError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a payment resource to represent that an invoice was paid outside of the Tremvik platform.
    /// If a payment link was created for the invoice, the corresponding payment link is canceled, but a receipt is still sent.
    /// <para>
    /// Token scopes needed: <c>write:invoices</c>.
    /// </para>
    /// </remarks>
    public Task<InvoicePayment> CreateInvoicePayment(CreateInvoicePaymentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/invoices/{invoiceId}/payments"),
            [new TemplateParam("invoiceId", request.InvoiceId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<InvoicePayment>(),
            CreateInvoicePaymentApiError.Response,
            _auth.OAuth2Auth.ForScopes("write:invoices"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create invoice payment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="InvoicePayment"/> of <see cref="CreateInvoicePaymentApiError"/> instance.</returns>
    /// <remarks>
    /// Creates a payment resource to represent that an invoice was paid outside of the Tremvik platform.
    /// If a payment link was created for the invoice, the corresponding payment link is canceled, but a receipt is still sent.
    /// <para>
    /// Token scopes needed: <c>write:invoices</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<InvoicePayment, CreateInvoicePaymentApiError>> CreateInvoicePaymentAsResult(CreateInvoicePaymentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/invoices/{invoiceId}/payments"),
            [new TemplateParam("invoiceId", request.InvoiceId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<InvoicePayment>(),
            CreateInvoicePaymentApiError.Response,
            _auth.OAuth2Auth.ForScopes("write:invoices"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete invoice
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteInvoiceError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Delete an invoice. Only invoices in <c>draft</c> status can be deleted.
    /// <para>
    /// Deleting an invoice indicates it was created by mistake and should be completely disregarded.
    /// Deleted invoices are hidden from list results by default, but can still be retrieved
    /// individually through the get invoice endpoint. If you need to void an invoice that was
    /// already sent or is otherwise part of the invoice history, cancel it instead by updating
    /// its status to <c>canceled</c>.
    /// </para>
    /// <para>
    /// Token scopes needed: <c>write:invoices</c>.
    /// </para>
    /// </remarks>
    public Task DeleteInvoice(DeleteInvoiceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/invoices/{invoiceId}"),
            [new TemplateParam("invoiceId", request.InvoiceId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            VoidResponse.Instance,
            DeleteInvoiceError.Response,
            _auth.OAuth2Auth.ForScopes("write:invoices"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete invoice
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="VoidResponse"/> of <see cref="DeleteInvoiceError"/> instance.</returns>
    /// <remarks>
    /// Delete an invoice. Only invoices in <c>draft</c> status can be deleted.
    /// <para>
    /// Deleting an invoice indicates it was created by mistake and should be completely disregarded.
    /// Deleted invoices are hidden from list results by default, but can still be retrieved
    /// individually through the get invoice endpoint. If you need to void an invoice that was
    /// already sent or is otherwise part of the invoice history, cancel it instead by updating
    /// its status to <c>canceled</c>.
    /// </para>
    /// <para>
    /// Token scopes needed: <c>write:invoices</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<VoidResponse, DeleteInvoiceError>> DeleteInvoiceAsResult(DeleteInvoiceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/invoices/{invoiceId}"),
            [new TemplateParam("invoiceId", request.InvoiceId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            VoidResponse.Instance,
            DeleteInvoiceError.Response,
            _auth.OAuth2Auth.ForScopes("write:invoices"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get invoice
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Invoice"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetInvoiceError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieve an invoice by ID.
    /// <para>
    /// Use the <c>Accept</c> header to specify the format of the response. Supported formats are <c>application/json</c> and <c>application/pdf</c>. The PDF does not include the payment link or QR code.
    /// </para>
    /// <para>
    /// Token scopes needed: <c>read:invoices</c>.
    /// </para>
    /// </remarks>
    public Task<Invoice> GetInvoice(GetInvoiceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/invoices/{invoiceId}"),
            [new TemplateParam("invoiceId", request.InvoiceId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Invoice>(),
            GetInvoiceError.Response,
            _auth.OAuth2Auth.ForScopes("read:invoices"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get invoice
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="Invoice"/> of <see cref="GetInvoiceError"/> instance.</returns>
    /// <remarks>
    /// Retrieve an invoice by ID.
    /// <para>
    /// Use the <c>Accept</c> header to specify the format of the response. Supported formats are <c>application/json</c> and <c>application/pdf</c>. The PDF does not include the payment link or QR code.
    /// </para>
    /// <para>
    /// Token scopes needed: <c>read:invoices</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<Invoice, GetInvoiceError>> GetInvoiceAsResult(GetInvoiceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/invoices/{invoiceId}"),
            [new TemplateParam("invoiceId", request.InvoiceId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Invoice>(),
            GetInvoiceError.Response,
            _auth.OAuth2Auth.ForScopes("read:invoices"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List invoice payments
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="InvoicePayment"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListInvoicePaymentsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// List all the payments made towards an invoice.
    /// <para>
    /// Token scopes needed: <c>read:invoices</c>.
    /// </para>
    /// </remarks>
    public Task<IReadOnlyList<InvoicePayment>> ListInvoicePayments(ListInvoicePaymentsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/invoices/{invoiceId}/payments"),
            [new TemplateParam("invoiceId", request.InvoiceId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<InvoicePayment>>(),
            ListInvoicePaymentsError.Response,
            _auth.OAuth2Auth.ForScopes("read:invoices"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List invoice payments
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="InvoicePayment"/> of <see cref="ListInvoicePaymentsError"/> instance.</returns>
    /// <remarks>
    /// List all the payments made towards an invoice.
    /// <para>
    /// Token scopes needed: <c>read:invoices</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<InvoicePayment>, ListInvoicePaymentsError>> ListInvoicePaymentsAsResult(ListInvoicePaymentsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/invoices/{invoiceId}/payments"),
            [new TemplateParam("invoiceId", request.InvoiceId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<InvoicePayment>>(),
            ListInvoicePaymentsError.Response,
            _auth.OAuth2Auth.ForScopes("read:invoices"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List invoices
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Invoice"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListInvoicesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// List all the invoices created under a Tremvik account.
    /// <para>
    /// Token scopes needed: <c>read:invoices</c>.
    /// </para>
    /// </remarks>
    public Task<IReadOnlyList<Invoice>> ListInvoices(ListInvoicesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/invoices"),
            [],
            [
                new Param("skip", request.Skip),
                new Param("count", request.Count),
                new Param("status", request.Status),
                new Param("customerAccountId", request.CustomerAccountId),
                new Param("createdStartDateTime", request.CreatedStartDateTime?.ToIso8601()),
                new Param("createdEndDateTime", request.CreatedEndDateTime?.ToIso8601()),
                new Param("dueStartDateTime", request.DueStartDateTime?.ToIso8601()),
                new Param("dueEndDateTime", request.DueEndDateTime?.ToIso8601()),
            ],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Invoice>>(),
            ListInvoicesError.Response,
            _auth.OAuth2Auth.ForScopes("read:invoices"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List invoices
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Invoice"/> of <see cref="ListInvoicesError"/> instance.</returns>
    /// <remarks>
    /// List all the invoices created under a Tremvik account.
    /// <para>
    /// Token scopes needed: <c>read:invoices</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<Invoice>, ListInvoicesError>> ListInvoicesAsResult(ListInvoicesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/invoices"),
            [],
            [
                new Param("skip", request.Skip),
                new Param("count", request.Count),
                new Param("status", request.Status),
                new Param("customerAccountId", request.CustomerAccountId),
                new Param("createdStartDateTime", request.CreatedStartDateTime?.ToIso8601()),
                new Param("createdEndDateTime", request.CreatedEndDateTime?.ToIso8601()),
                new Param("dueStartDateTime", request.DueStartDateTime?.ToIso8601()),
                new Param("dueEndDateTime", request.DueEndDateTime?.ToIso8601()),
            ],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Invoice>>(),
            ListInvoicesError.Response,
            _auth.OAuth2Auth.ForScopes("read:invoices"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update invoice
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Invoice"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateInvoiceApiError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates an invoice.
    /// <para>
    /// Token scopes needed: <c>write:invoices</c>.
    /// </para>
    /// </remarks>
    public Task<Invoice> UpdateInvoice(UpdateInvoiceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/invoices/{invoiceId}"),
            [new TemplateParam("invoiceId", request.InvoiceId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Invoice>(),
            UpdateInvoiceApiError.Response,
            _auth.OAuth2Auth.ForScopes("write:invoices"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update invoice
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="Invoice"/> of <see cref="UpdateInvoiceApiError"/> instance.</returns>
    /// <remarks>
    /// Updates an invoice.
    /// <para>
    /// Token scopes needed: <c>write:invoices</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<Invoice, UpdateInvoiceApiError>> UpdateInvoiceAsResult(UpdateInvoiceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/invoices/{invoiceId}"),
            [new TemplateParam("invoiceId", request.InvoiceId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Invoice>(),
            UpdateInvoiceApiError.Response,
            _auth.OAuth2Auth.ForScopes("write:invoices"),
            requestOptions,
            cancellationToken);
}
