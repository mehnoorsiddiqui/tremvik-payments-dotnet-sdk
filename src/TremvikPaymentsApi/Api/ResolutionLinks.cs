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
using TremvikPaymentsApi.Requests.ResolutionLinks;

namespace TremvikPaymentsApi.Api;

public sealed class ResolutionLinks
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal ResolutionLinks(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create resolution link
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ResolutionLink"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateResolutionLinkApiError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Create a resolution link for the specified account. Resolution links are temporary, secure links
    /// sent to merchants to resolve account requirements such as KYC verification or document uploads.  Only one active resolution link
    /// is allowed per connected account.
    /// <para>
    /// Token scopes needed: <c>write:profile</c>, <c>write:principals</c> and <c>write:files</c>.
    /// </para>
    /// </remarks>
    public Task<ResolutionLink> CreateResolutionLink(CreateResolutionLinkRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/resolution-links"),
            [],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ResolutionLink>(),
            CreateResolutionLinkApiError.Response,
            _auth.OAuth2Auth.ForScopes("write:profile", "write:principals", "write:files"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create resolution link
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ResolutionLink"/> of <see cref="CreateResolutionLinkApiError"/> instance.</returns>
    /// <remarks>
    /// Create a resolution link for the specified account. Resolution links are temporary, secure links
    /// sent to merchants to resolve account requirements such as KYC verification or document uploads.  Only one active resolution link
    /// is allowed per connected account.
    /// <para>
    /// Token scopes needed: <c>write:profile</c>, <c>write:principals</c> and <c>write:files</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<ResolutionLink, CreateResolutionLinkApiError>> CreateResolutionLinkAsResult(CreateResolutionLinkRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/resolution-links"),
            [],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ResolutionLink>(),
            CreateResolutionLinkApiError.Response,
            _auth.OAuth2Auth.ForScopes("write:profile", "write:principals", "write:files"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Disable resolution link
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DisableResolutionLinkError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Disable a resolution link. Disabled resolution links can no longer be used by merchants.
    /// <para>
    /// Token scopes needed: <c>write:profile</c>.
    /// </para>
    /// </remarks>
    public Task DisableResolutionLink(DisableResolutionLinkRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/resolution-links/{resolutionLinkCode}"),
            [new TemplateParam("resolutionLinkCode", request.ResolutionLinkCode)],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            VoidResponse.Instance,
            DisableResolutionLinkError.Response,
            _auth.OAuth2Auth.ForScopes("write:profile"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Disable resolution link
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="VoidResponse"/> of <see cref="DisableResolutionLinkError"/> instance.</returns>
    /// <remarks>
    /// Disable a resolution link. Disabled resolution links can no longer be used by merchants.
    /// <para>
    /// Token scopes needed: <c>write:profile</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<VoidResponse, DisableResolutionLinkError>> DisableResolutionLinkAsResult(DisableResolutionLinkRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/resolution-links/{resolutionLinkCode}"),
            [new TemplateParam("resolutionLinkCode", request.ResolutionLinkCode)],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            VoidResponse.Instance,
            DisableResolutionLinkError.Response,
            _auth.OAuth2Auth.ForScopes("write:profile"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get resolution link
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ResolutionLink"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetResolutionLinkError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get a resolution link by code.
    /// <para>
    /// Token scopes needed: <c>read:profile</c>.
    /// </para>
    /// </remarks>
    public Task<ResolutionLink> GetResolutionLink(GetResolutionLinkRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/resolution-links/{resolutionLinkCode}"),
            [new TemplateParam("resolutionLinkCode", request.ResolutionLinkCode)],
            [],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ResolutionLink>(),
            GetResolutionLinkError.Response,
            _auth.OAuth2Auth.ForScopes("read:profile"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get resolution link
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ResolutionLink"/> of <see cref="GetResolutionLinkError"/> instance.</returns>
    /// <remarks>
    /// Get a resolution link by code.
    /// <para>
    /// Token scopes needed: <c>read:profile</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<ResolutionLink, GetResolutionLinkError>> GetResolutionLinkAsResult(GetResolutionLinkRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/resolution-links/{resolutionLinkCode}"),
            [new TemplateParam("resolutionLinkCode", request.ResolutionLinkCode)],
            [],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ResolutionLink>(),
            GetResolutionLinkError.Response,
            _auth.OAuth2Auth.ForScopes("read:profile"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List resolution links
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ResolutionLink"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListResolutionLinksError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// List resolution links for the specified account.
    /// <para>
    /// Token scopes needed: <c>read:profile</c>.
    /// </para>
    /// </remarks>
    public Task<IReadOnlyList<ResolutionLink>> ListResolutionLinks(ListResolutionLinksRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/resolution-links"),
            [],
            [],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ResolutionLink>>(),
            ListResolutionLinksError.Response,
            _auth.OAuth2Auth.ForScopes("read:profile"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List resolution links
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ResolutionLink"/> of <see cref="ListResolutionLinksError"/> instance.</returns>
    /// <remarks>
    /// List resolution links for the specified account.
    /// <para>
    /// Token scopes needed: <c>read:profile</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<ResolutionLink>, ListResolutionLinksError>> ListResolutionLinksAsResult(ListResolutionLinksRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/resolution-links"),
            [],
            [],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ResolutionLink>>(),
            ListResolutionLinksError.Response,
            _auth.OAuth2Auth.ForScopes("read:profile"),
            requestOptions,
            cancellationToken);
}
