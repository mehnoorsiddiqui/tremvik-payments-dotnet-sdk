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
using TremvikPaymentsApi.Models.OneOf;
using TremvikPaymentsApi.Requests.PaymentMethods;

namespace TremvikPaymentsApi.Api;

public sealed class PaymentMethods
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal PaymentMethods(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get payment method
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PaymentMethod"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetPaymentMethodError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get the specified payment method associated with a Tremvik account.
    /// <para>
    /// Token scopes needed: <c>read:payment-methods</c>.
    /// </para>
    /// </remarks>
    public Task<PaymentMethod> GetPaymentMethod(GetPaymentMethodRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/payment-methods/{paymentMethodId}"),
            [new TemplateParam("paymentMethodId", request.PaymentMethodId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PaymentMethod>(),
            GetPaymentMethodError.Response,
            _auth.OAuth2Auth.ForScopes("read:payment-methods"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get payment method
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="PaymentMethod"/> of <see cref="GetPaymentMethodError"/> instance.</returns>
    /// <remarks>
    /// Get the specified payment method associated with a Tremvik account.
    /// <para>
    /// Token scopes needed: <c>read:payment-methods</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<PaymentMethod, GetPaymentMethodError>> GetPaymentMethodAsResult(GetPaymentMethodRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/payment-methods/{paymentMethodId}"),
            [new TemplateParam("paymentMethodId", request.PaymentMethodId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PaymentMethod>(),
            GetPaymentMethodError.Response,
            _auth.OAuth2Auth.ForScopes("read:payment-methods"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List payment methods
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PaymentMethod"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListPaymentMethodsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieve a list of payment methods associated with a Tremvik account.
    /// <para>
    /// Token scopes needed: <c>read:payment-methods</c>.
    /// </para>
    /// <para>
    /// Listed purse payment methods are summaries: their <c>purse</c> gives the purse ID but not its <c>purseType</c>. To find the account's default purse, list purses with <c>purseType=default</c> (GET /purses) and take the payment method whose <c>purse.purseId</c> matches, or read the payment method (GET /payment-methods/{paymentMethodId}).
    /// </para>
    /// </remarks>
    public Task<IReadOnlyList<PaymentMethod>> ListPaymentMethods(ListPaymentMethodsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/payment-methods"),
            [],
            [new Param("sourceId", request.SourceId), new Param("paymentMethodType", request.PaymentMethodType)],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PaymentMethod>>(),
            ListPaymentMethodsError.Response,
            _auth.OAuth2Auth.ForScopes("read:payment-methods"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List payment methods
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PaymentMethod"/> of <see cref="ListPaymentMethodsError"/> instance.</returns>
    /// <remarks>
    /// Retrieve a list of payment methods associated with a Tremvik account.
    /// <para>
    /// Token scopes needed: <c>read:payment-methods</c>.
    /// </para>
    /// <para>
    /// Listed purse payment methods are summaries: their <c>purse</c> gives the purse ID but not its <c>purseType</c>. To find the account's default purse, list purses with <c>purseType=default</c> (GET /purses) and take the payment method whose <c>purse.purseId</c> matches, or read the payment method (GET /payment-methods/{paymentMethodId}).
    /// </para>
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<PaymentMethod>, ListPaymentMethodsError>> ListPaymentMethodsAsResult(ListPaymentMethodsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/payment-methods"),
            [],
            [new Param("sourceId", request.SourceId), new Param("paymentMethodType", request.PaymentMethodType)],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PaymentMethod>>(),
            ListPaymentMethodsError.Response,
            _auth.OAuth2Auth.ForScopes("read:payment-methods"),
            requestOptions,
            cancellationToken);
}
