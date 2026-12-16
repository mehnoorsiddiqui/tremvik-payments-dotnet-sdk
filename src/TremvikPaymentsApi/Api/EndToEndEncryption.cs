using System;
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
using TremvikPaymentsApi.Requests.EndToEndEncryption;

namespace TremvikPaymentsApi.Api;

public sealed class EndToEndEncryption
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal EndToEndEncryption(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Generate end to end key
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="JsonWebKey"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GenerateEndToEndKeyError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Generates a public key used to create a JWE token for passing secure authentication data through non-PCI compliant intermediaries.
    /// </remarks>
    public Task<JsonWebKey> GenerateEndToEndKey(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/end-to-end-keys"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<JsonWebKey>(),
            GenerateEndToEndKeyError.Response,
            _auth.OAuth2Auth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Generate end to end key
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="JsonWebKey"/> of <see cref="GenerateEndToEndKeyError"/> instance.</returns>
    /// <remarks>
    /// Generates a public key used to create a JWE token for passing secure authentication data through non-PCI compliant intermediaries.
    /// </remarks>
    public Task<ApiResult<JsonWebKey, GenerateEndToEndKeyError>> GenerateEndToEndKeyAsResult(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/end-to-end-keys"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<JsonWebKey>(),
            GenerateEndToEndKeyError.Response,
            _auth.OAuth2Auth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Test end to end token
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="TestEndToEndTokenError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Allows for testing a JWE token to ensure it's acceptable by Tremvik.
    /// <para>
    /// Token scopes needed: <c>read:ping</c>.
    /// </para>
    /// </remarks>
    public Task TestEndToEndToken(TestEndToEndTokenRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/debug/end-to-end-token"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            VoidResponse.Instance,
            TestEndToEndTokenError.Response,
            _auth.OAuth2Auth.ForScopes("read:ping"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Test end to end token
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="VoidResponse"/> of <see cref="TestEndToEndTokenError"/> instance.</returns>
    /// <remarks>
    /// Allows for testing a JWE token to ensure it's acceptable by Tremvik.
    /// <para>
    /// Token scopes needed: <c>read:ping</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<VoidResponse, TestEndToEndTokenError>> TestEndToEndTokenAsResult(TestEndToEndTokenRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/debug/end-to-end-token"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            VoidResponse.Instance,
            TestEndToEndTokenError.Response,
            _auth.OAuth2Auth.ForScopes("read:ping"),
            requestOptions,
            cancellationToken);
}
