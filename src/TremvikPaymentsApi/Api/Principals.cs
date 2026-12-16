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
using TremvikPaymentsApi.Requests.Principals;

namespace TremvikPaymentsApi.Api;

public sealed class Principals
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Principals(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create principal
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Principal"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreatePrincipalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Tremvik accounts associated with businesses require information regarding individuals who represent the business.
    /// You can provide this information by creating a principal. Each account is allowed a maximum of 7 principals.
    /// <para>
    ///
    /// Token scopes needed: <c>write:principals</c>.
    /// </para>
    /// </remarks>
    public Task<Principal> CreatePrincipal(CreatePrincipalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/principals"),
            [],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Principal>(),
            CreatePrincipalError.Response,
            _auth.OAuth2Auth.ForScopes("write:principals"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create principal
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="Principal"/> of <see cref="CreatePrincipalError"/> instance.</returns>
    /// <remarks>
    /// Tremvik accounts associated with businesses require information regarding individuals who represent the business.
    /// You can provide this information by creating a principal. Each account is allowed a maximum of 7 principals.
    /// <para>
    ///
    /// Token scopes needed: <c>write:principals</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<Principal, CreatePrincipalError>> CreatePrincipalAsResult(CreatePrincipalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/principals"),
            [],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Principal>(),
            CreatePrincipalError.Response,
            _auth.OAuth2Auth.ForScopes("write:principals"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete principal
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeletePrincipalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a business principal associated with a Tremvik account.
    /// <para>
    /// Token scopes needed: <c>write:principals</c>.
    /// </para>
    /// </remarks>
    public Task DeletePrincipal(DeletePrincipalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/principals/{principalId}"),
            [new TemplateParam("principalId", request.PrincipalId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            VoidResponse.Instance,
            DeletePrincipalError.Response,
            _auth.OAuth2Auth.ForScopes("write:principals"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete principal
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="VoidResponse"/> of <see cref="DeletePrincipalError"/> instance.</returns>
    /// <remarks>
    /// Deletes a business principal associated with a Tremvik account.
    /// <para>
    /// Token scopes needed: <c>write:principals</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<VoidResponse, DeletePrincipalError>> DeletePrincipalAsResult(DeletePrincipalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/principals/{principalId}"),
            [new TemplateParam("principalId", request.PrincipalId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            VoidResponse.Instance,
            DeletePrincipalError.Response,
            _auth.OAuth2Auth.ForScopes("write:principals"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get principal
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Principal"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetPrincipalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieve a specific principal associated with a given Tremvik account.
    /// <para>
    /// Token scopes needed: <c>read:principals</c>.
    /// </para>
    /// </remarks>
    public Task<Principal> GetPrincipal(GetPrincipalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/principals/{principalId}"),
            [new TemplateParam("principalId", request.PrincipalId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Principal>(),
            GetPrincipalError.Response,
            _auth.OAuth2Auth.ForScopes("read:principals"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get principal
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="Principal"/> of <see cref="GetPrincipalError"/> instance.</returns>
    /// <remarks>
    /// Retrieve a specific principal associated with a given Tremvik account.
    /// <para>
    /// Token scopes needed: <c>read:principals</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<Principal, GetPrincipalError>> GetPrincipalAsResult(GetPrincipalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/principals/{principalId}"),
            [new TemplateParam("principalId", request.PrincipalId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Principal>(),
            GetPrincipalError.Response,
            _auth.OAuth2Auth.ForScopes("read:principals"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List principals
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Principal"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListPrincipalsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// A Tremvik account may have multiple principals depending on the associated business's ownership and management structure.
    /// You can use this method to list all the principals for a given Tremvik account.
    /// Note that Tremvik accounts associated with an individual do not have principals.
    /// <para>
    ///
    /// Token scopes needed: <c>read:principals</c>.
    /// </para>
    /// </remarks>
    public Task<IReadOnlyList<Principal>> ListPrincipals(ListPrincipalsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/principals"),
            [],
            [],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Principal>>(),
            ListPrincipalsError.Response,
            _auth.OAuth2Auth.ForScopes("read:principals"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List principals
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Principal"/> of <see cref="ListPrincipalsError"/> instance.</returns>
    /// <remarks>
    /// A Tremvik account may have multiple principals depending on the associated business's ownership and management structure.
    /// You can use this method to list all the principals for a given Tremvik account.
    /// Note that Tremvik accounts associated with an individual do not have principals.
    /// <para>
    ///
    /// Token scopes needed: <c>read:principals</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<Principal>, ListPrincipalsError>> ListPrincipalsAsResult(ListPrincipalsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/principals"),
            [],
            [],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Principal>>(),
            ListPrincipalsError.Response,
            _auth.OAuth2Auth.ForScopes("read:principals"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update principal
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Principal"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdatePrincipalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// If a principal's information has changed you can patch the information associated with a specific principal ID.
    /// <para>
    ///
    /// When <b>can</b> profile data be updated:
    /// </para>
    /// <list type="bullet">
    ///   <item><description>For unverified principals, all profile data can be edited.</description></item>
    ///   <item><description>During the verification process, missing or incomplete profile data can be edited.</description></item>
    ///   <item><description>Verified principals can only add missing profile data.</description></item>
    /// </list>
    /// <para>
    /// When <b>can't</b> profile data be updated:
    /// </para>
    /// <list type="bullet">
    ///   <item><description>Verified principals cannot change any existing profile data.</description></item>
    /// </list>
    /// <para>
    /// If you need to update information in a locked state, please contact Tremvik support.
    /// </para>
    /// <para>
    /// Token scopes needed: <c>write:principals</c>.
    /// </para>
    /// </remarks>
    public Task<Principal> UpdatePrincipal(UpdatePrincipalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/principals/{principalId}"),
            [new TemplateParam("principalId", request.PrincipalId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Principal>(),
            UpdatePrincipalError.Response,
            _auth.OAuth2Auth.ForScopes("write:principals"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update principal
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="Principal"/> of <see cref="UpdatePrincipalError"/> instance.</returns>
    /// <remarks>
    /// If a principal's information has changed you can patch the information associated with a specific principal ID.
    /// <para>
    ///
    /// When <b>can</b> profile data be updated:
    /// </para>
    /// <list type="bullet">
    ///   <item><description>For unverified principals, all profile data can be edited.</description></item>
    ///   <item><description>During the verification process, missing or incomplete profile data can be edited.</description></item>
    ///   <item><description>Verified principals can only add missing profile data.</description></item>
    /// </list>
    /// <para>
    /// When <b>can't</b> profile data be updated:
    /// </para>
    /// <list type="bullet">
    ///   <item><description>Verified principals cannot change any existing profile data.</description></item>
    /// </list>
    /// <para>
    /// If you need to update information in a locked state, please contact Tremvik support.
    /// </para>
    /// <para>
    /// Token scopes needed: <c>write:principals</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<Principal, UpdatePrincipalError>> UpdatePrincipalAsResult(UpdatePrincipalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/principals/{principalId}"),
            [new TemplateParam("principalId", request.PrincipalId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Principal>(),
            UpdatePrincipalError.Response,
            _auth.OAuth2Auth.ForScopes("write:principals"),
            requestOptions,
            cancellationToken);
}
