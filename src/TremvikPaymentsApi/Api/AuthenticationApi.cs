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
using TremvikPaymentsApi.Requests.AuthenticationApi;

namespace TremvikPaymentsApi.Api;

public sealed class AuthenticationApi
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal AuthenticationApi(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create access token
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AuthToken"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateAccessTokenError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Create or refresh an access token.
    /// <para>
    /// Uses the client credentials grant: send your client id, client secret and the scopes you need; the token carries those scopes.
    /// </para>
    /// </remarks>
    public Task<AuthToken> CreateAccessToken(CreateAccessTokenRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/auth/token"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(
                new Param("grant_type", request.GrantType),
                new Param("client_id", request.ClientId),
                new Param("client_secret", request.ClientSecret),
                new Param("scope", request.Scope),
                new Param("refresh_token", request.RefreshToken),
                new Param("client_type", request.ClientType)),
            JsonResponse.Create<AuthToken>(),
            CreateAccessTokenError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create access token
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="AuthToken"/> of <see cref="CreateAccessTokenError"/> instance.</returns>
    /// <remarks>
    /// Create or refresh an access token.
    /// <para>
    /// Uses the client credentials grant: send your client id, client secret and the scopes you need; the token carries those scopes.
    /// </para>
    /// </remarks>
    public Task<ApiResult<AuthToken, CreateAccessTokenError>> CreateAccessTokenAsResult(CreateAccessTokenRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/auth/token"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(
                new Param("grant_type", request.GrantType),
                new Param("client_id", request.ClientId),
                new Param("client_secret", request.ClientSecret),
                new Param("scope", request.Scope),
                new Param("refresh_token", request.RefreshToken),
                new Param("client_type", request.ClientType)),
            JsonResponse.Create<AuthToken>(),
            CreateAccessTokenError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Revoke access token
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RevokeAccessTokenError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Revoke an auth token.
    /// <para>
    /// Allows clients to notify the authorization server that a previously obtained refresh or access token is no longer needed.
    /// </para>
    /// </remarks>
    public Task RevokeAccessToken(RevokeAccessTokenRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/oauth2/revoke"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(
                new Param("token", request.Token),
                new Param("token_type_hint", request.TokenTypeHint),
                new Param("client_id", request.ClientId),
                new Param("client_secret", request.ClientSecret)),
            VoidResponse.Instance,
            RevokeAccessTokenError.Response,
            _auth.OAuth2Auth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Revoke access token
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="VoidResponse"/> of <see cref="RevokeAccessTokenError"/> instance.</returns>
    /// <remarks>
    /// Revoke an auth token.
    /// <para>
    /// Allows clients to notify the authorization server that a previously obtained refresh or access token is no longer needed.
    /// </para>
    /// </remarks>
    public Task<ApiResult<VoidResponse, RevokeAccessTokenError>> RevokeAccessTokenAsResult(RevokeAccessTokenRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/oauth2/revoke"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(
                new Param("token", request.Token),
                new Param("token_type_hint", request.TokenTypeHint),
                new Param("client_id", request.ClientId),
                new Param("client_secret", request.ClientSecret)),
            VoidResponse.Instance,
            RevokeAccessTokenError.Response,
            _auth.OAuth2Auth,
            requestOptions,
            cancellationToken);
}
