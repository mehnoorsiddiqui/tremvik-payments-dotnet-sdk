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
using TremvikPaymentsApi.Requests.ApplePay;

namespace TremvikPaymentsApi.Api;

public sealed class ApplePay
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal ApplePay(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create apple pay session
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateApplePaySessionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Create a session with Apple Pay to facilitate a payment.
    /// <para>
    ///
    /// A successful response from this endpoint should be passed through to Apple Pay unchanged.
    /// </para>
    /// <para>
    /// Token scopes needed: <c>write:apple-pay</c>.
    /// </para>
    /// </remarks>
    public Task<string> CreateApplePaySession(CreateApplePaySessionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/apple-pay/sessions"),
            [],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            CreateApplePaySessionError.Response,
            _auth.OAuth2Auth.ForScopes("write:apple-pay"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create apple pay session
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="string"/> of <see cref="CreateApplePaySessionError"/> instance.</returns>
    /// <remarks>
    /// Create a session with Apple Pay to facilitate a payment.
    /// <para>
    ///
    /// A successful response from this endpoint should be passed through to Apple Pay unchanged.
    /// </para>
    /// <para>
    /// Token scopes needed: <c>write:apple-pay</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<string, CreateApplePaySessionError>> CreateApplePaySessionAsResult(CreateApplePaySessionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/apple-pay/sessions"),
            [],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            CreateApplePaySessionError.Response,
            _auth.OAuth2Auth.ForScopes("write:apple-pay"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get apple pay merchant domains
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApplePayMerchantDomains"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetApplePayMerchantDomainsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get domains registered with Apple Pay.
    /// <para>
    ///
    /// </para>
    /// <para>
    /// Token scopes needed: <c>read:apple-pay</c>.
    /// </para>
    /// </remarks>
    public Task<ApplePayMerchantDomains> GetApplePayMerchantDomains(GetApplePayMerchantDomainsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/apple-pay/domains"),
            [],
            [],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApplePayMerchantDomains>(),
            GetApplePayMerchantDomainsError.Response,
            _auth.OAuth2Auth.ForScopes("read:apple-pay"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get apple pay merchant domains
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ApplePayMerchantDomains"/> of <see cref="GetApplePayMerchantDomainsError"/> instance.</returns>
    /// <remarks>
    /// Get domains registered with Apple Pay.
    /// <para>
    ///
    /// </para>
    /// <para>
    /// Token scopes needed: <c>read:apple-pay</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<ApplePayMerchantDomains, GetApplePayMerchantDomainsError>> GetApplePayMerchantDomainsAsResult(GetApplePayMerchantDomainsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/apple-pay/domains"),
            [],
            [],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApplePayMerchantDomains>(),
            GetApplePayMerchantDomainsError.Response,
            _auth.OAuth2Auth.ForScopes("read:apple-pay"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Link apple pay token
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="LinkedApplePayPaymentMethod"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="LinkApplePayTokenError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Connect an Apple Pay token to the specified account.
    /// <para>
    ///
    /// The <c>token</c> data is defined by Apple Pay and should be passed through from Apple Pay's response unmodified.
    /// </para>
    /// <para>
    /// Token scopes needed: <c>write:cards</c>.
    /// </para>
    /// </remarks>
    public Task<IReadOnlyList<LinkedApplePayPaymentMethod>> LinkApplePayToken(LinkApplePayTokenRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/apple-pay/tokens"),
            [],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyList<LinkedApplePayPaymentMethod>>(),
            LinkApplePayTokenError.Response,
            _auth.OAuth2Auth.ForScopes("write:cards"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Link apple pay token
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="LinkedApplePayPaymentMethod"/> of <see cref="LinkApplePayTokenError"/> instance.</returns>
    /// <remarks>
    /// Connect an Apple Pay token to the specified account.
    /// <para>
    ///
    /// The <c>token</c> data is defined by Apple Pay and should be passed through from Apple Pay's response unmodified.
    /// </para>
    /// <para>
    /// Token scopes needed: <c>write:cards</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<LinkedApplePayPaymentMethod>, LinkApplePayTokenError>> LinkApplePayTokenAsResult(LinkApplePayTokenRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/apple-pay/tokens"),
            [],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyList<LinkedApplePayPaymentMethod>>(),
            LinkApplePayTokenError.Response,
            _auth.OAuth2Auth.ForScopes("write:cards"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Register apple pay merchant domains
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApplePayMerchantDomains"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RegisterApplePayMerchantDomainsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Add domains to be registered with Apple Pay.
    /// <para>
    /// Any domains that will be used to accept payments must first be verified
    /// with Apple.
    /// </para>
    /// <para>
    /// Token scopes needed: <c>write:apple-pay</c>.
    /// </para>
    /// </remarks>
    public Task<ApplePayMerchantDomains> RegisterApplePayMerchantDomains(RegisterApplePayMerchantDomainsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/apple-pay/domains"),
            [],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ApplePayMerchantDomains>(),
            RegisterApplePayMerchantDomainsError.Response,
            _auth.OAuth2Auth.ForScopes("write:apple-pay"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Register apple pay merchant domains
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ApplePayMerchantDomains"/> of <see cref="RegisterApplePayMerchantDomainsError"/> instance.</returns>
    /// <remarks>
    /// Add domains to be registered with Apple Pay.
    /// <para>
    /// Any domains that will be used to accept payments must first be verified
    /// with Apple.
    /// </para>
    /// <para>
    /// Token scopes needed: <c>write:apple-pay</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<ApplePayMerchantDomains, RegisterApplePayMerchantDomainsError>> RegisterApplePayMerchantDomainsAsResult(RegisterApplePayMerchantDomainsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/apple-pay/domains"),
            [],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ApplePayMerchantDomains>(),
            RegisterApplePayMerchantDomainsError.Response,
            _auth.OAuth2Auth.ForScopes("write:apple-pay"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update apple pay merchant domains
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateApplePayMerchantDomainsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Add or remove domains to be registered with Apple Pay.
    /// <para>
    /// Any domains that will be used to accept payments must first be verified
    /// with Apple.
    /// </para>
    /// <para>
    /// Token scopes needed: <c>write:apple-pay</c>.
    /// </para>
    /// </remarks>
    public Task UpdateApplePayMerchantDomains(UpdateApplePayMerchantDomainsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/apple-pay/domains"),
            [],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            VoidResponse.Instance,
            UpdateApplePayMerchantDomainsError.Response,
            _auth.OAuth2Auth.ForScopes("write:apple-pay"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update apple pay merchant domains
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="VoidResponse"/> of <see cref="UpdateApplePayMerchantDomainsError"/> instance.</returns>
    /// <remarks>
    /// Add or remove domains to be registered with Apple Pay.
    /// <para>
    /// Any domains that will be used to accept payments must first be verified
    /// with Apple.
    /// </para>
    /// <para>
    /// Token scopes needed: <c>write:apple-pay</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<VoidResponse, UpdateApplePayMerchantDomainsError>> UpdateApplePayMerchantDomainsAsResult(UpdateApplePayMerchantDomainsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/apple-pay/domains"),
            [],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            VoidResponse.Instance,
            UpdateApplePayMerchantDomainsError.Response,
            _auth.OAuth2Auth.ForScopes("write:apple-pay"),
            requestOptions,
            cancellationToken);
}
