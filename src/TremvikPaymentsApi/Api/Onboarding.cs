using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using TremvikPaymentsApi.Core;
using TremvikPaymentsApi.Core.Authentication;
using TremvikPaymentsApi.Core.ErrorResponse;
using TremvikPaymentsApi.Core.Exceptions;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Core.Request;
using TremvikPaymentsApi.Core.Response;
using TremvikPaymentsApi.Errors;
using TremvikPaymentsApi.Models;
using TremvikPaymentsApi.Requests.Onboarding;

namespace TremvikPaymentsApi.Api;

public sealed class Onboarding
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Onboarding(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create onboarding invite
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="OnboardingInvite"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateOnboardingInviteError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Create an invitation containing a unique link that allows the recipient to onboard their organization with Tremvik.
    /// <para>
    /// Token scopes needed: <c>write:accounts</c>.
    /// </para>
    /// </remarks>
    public Task<OnboardingInvite> CreateOnboardingInvite(CreateOnboardingInviteRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/onboarding-invites"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<OnboardingInvite>(),
            CreateOnboardingInviteError.Response,
            _auth.OAuth2Auth.ForScopes("write:accounts"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create onboarding invite
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="OnboardingInvite"/> of <see cref="CreateOnboardingInviteError"/> instance.</returns>
    /// <remarks>
    /// Create an invitation containing a unique link that allows the recipient to onboard their organization with Tremvik.
    /// <para>
    /// Token scopes needed: <c>write:accounts</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<OnboardingInvite, CreateOnboardingInviteError>> CreateOnboardingInviteAsResult(CreateOnboardingInviteRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/onboarding-invites"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<OnboardingInvite>(),
            CreateOnboardingInviteError.Response,
            _auth.OAuth2Auth.ForScopes("write:accounts"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get onboarding invite
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="OnboardingInvite"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetOnboardingInviteError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieve details about an onboarding invite.
    /// <para>
    /// Token scopes needed: <c>read:accounts</c>.
    /// </para>
    /// </remarks>
    public Task<OnboardingInvite> GetOnboardingInvite(GetOnboardingInviteRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/onboarding-invites/{code}"),
            [new TemplateParam("code", request.Code)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<OnboardingInvite>(),
            GetOnboardingInviteError.Response,
            _auth.OAuth2Auth.ForScopes("read:accounts"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get onboarding invite
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="OnboardingInvite"/> of <see cref="GetOnboardingInviteError"/> instance.</returns>
    /// <remarks>
    /// Retrieve details about an onboarding invite.
    /// <para>
    /// Token scopes needed: <c>read:accounts</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<OnboardingInvite, GetOnboardingInviteError>> GetOnboardingInviteAsResult(GetOnboardingInviteRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/onboarding-invites/{code}"),
            [new TemplateParam("code", request.Code)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<OnboardingInvite>(),
            GetOnboardingInviteError.Response,
            _auth.OAuth2Auth.ForScopes("read:accounts"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List onboarding invites
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="OnboardingInvite"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListOnboardingInvitesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// List all the onboarding invites created by the caller's account.
    /// <para>
    /// Token scopes needed: <c>read:accounts</c>.
    /// </para>
    /// </remarks>
    public Task<IReadOnlyList<OnboardingInvite>> ListOnboardingInvites(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/onboarding-invites"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<OnboardingInvite>>(),
            ListOnboardingInvitesError.Response,
            _auth.OAuth2Auth.ForScopes("read:accounts"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List onboarding invites
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="OnboardingInvite"/> of <see cref="ListOnboardingInvitesError"/> instance.</returns>
    /// <remarks>
    /// List all the onboarding invites created by the caller's account.
    /// <para>
    /// Token scopes needed: <c>read:accounts</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<OnboardingInvite>, ListOnboardingInvitesError>> ListOnboardingInvitesAsResult(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/onboarding-invites"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<OnboardingInvite>>(),
            ListOnboardingInvitesError.Response,
            _auth.OAuth2Auth.ForScopes("read:accounts"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Revoke onboarding invite
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Revoke an onboarding invite, rendering the invitation link unusable.
    /// <para>
    /// Token scopes needed: <c>write:accounts</c>.
    /// </para>
    /// </remarks>
    public Task RevokeOnboardingInvite(RevokeOnboardingInviteRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/onboarding-invites/{code}"),
            [new TemplateParam("code", request.Code)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            VoidResponse.Instance,
            RawErrorResponse.Instance,
            _auth.OAuth2Auth.ForScopes("write:accounts"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Revoke onboarding invite
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="VoidResponse"/> of <see cref="RawError"/> instance.</returns>
    /// <remarks>
    /// Revoke an onboarding invite, rendering the invitation link unusable.
    /// <para>
    /// Token scopes needed: <c>write:accounts</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<VoidResponse, RawError>> RevokeOnboardingInviteAsResult(RevokeOnboardingInviteRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/onboarding-invites/{code}"),
            [new TemplateParam("code", request.Code)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            VoidResponse.Instance,
            RawErrorResponse.Instance,
            _auth.OAuth2Auth.ForScopes("write:accounts"),
            requestOptions,
            cancellationToken);
}
