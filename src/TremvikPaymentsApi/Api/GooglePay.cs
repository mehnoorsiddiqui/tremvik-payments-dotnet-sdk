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
using TremvikPaymentsApi.Requests.GooglePay;

namespace TremvikPaymentsApi.Api;

public sealed class GooglePay
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal GooglePay(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Link google pay token
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="LinkedGooglePayPaymentMethod"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="LinkGooglePayTokenError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Connect a Google Pay token to the specified account.
    /// <para>
    /// The <c>paymentMethodData</c> field should contain the <c>paymentMethodData</c> property from Google Pay's
    /// <see href="https://developers.google.com/pay/api/web/reference/response-objects#PaymentData">PaymentData</see> response,
    /// passed through unmodified.
    /// </para>
    /// <para>
    /// Token scopes needed: <c>write:cards</c>.
    /// </para>
    /// </remarks>
    public Task<IReadOnlyList<LinkedGooglePayPaymentMethod>> LinkGooglePayToken(LinkGooglePayTokenRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/google-pay/tokens"),
            [],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyList<LinkedGooglePayPaymentMethod>>(),
            LinkGooglePayTokenError.Response,
            _auth.OAuth2Auth.ForScopes("write:cards"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Link google pay token
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="LinkedGooglePayPaymentMethod"/> of <see cref="LinkGooglePayTokenError"/> instance.</returns>
    /// <remarks>
    /// Connect a Google Pay token to the specified account.
    /// <para>
    /// The <c>paymentMethodData</c> field should contain the <c>paymentMethodData</c> property from Google Pay's
    /// <see href="https://developers.google.com/pay/api/web/reference/response-objects#PaymentData">PaymentData</see> response,
    /// passed through unmodified.
    /// </para>
    /// <para>
    /// Token scopes needed: <c>write:cards</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<LinkedGooglePayPaymentMethod>, LinkGooglePayTokenError>> LinkGooglePayTokenAsResult(LinkGooglePayTokenRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/google-pay/tokens"),
            [],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyList<LinkedGooglePayPaymentMethod>>(),
            LinkGooglePayTokenError.Response,
            _auth.OAuth2Auth.ForScopes("write:cards"),
            requestOptions,
            cancellationToken);
}
