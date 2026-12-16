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
using TremvikPaymentsApi.Requests.Branding;

namespace TremvikPaymentsApi.Api;

public sealed class Branding
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Branding(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create brand
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BrandProperties"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateBrandError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Create brand properties for the specified account.
    /// <para>
    /// Token scopes needed: <c>write:branding</c>.
    /// </para>
    /// </remarks>
    public Task<BrandProperties> CreateBrand(CreateBrandRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/branding"),
            [],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BrandProperties>(),
            CreateBrandError.Response,
            _auth.OAuth2Auth.ForScopes("write:branding"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create brand
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="BrandProperties"/> of <see cref="CreateBrandError"/> instance.</returns>
    /// <remarks>
    /// Create brand properties for the specified account.
    /// <para>
    /// Token scopes needed: <c>write:branding</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<BrandProperties, CreateBrandError>> CreateBrandAsResult(CreateBrandRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/branding"),
            [],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BrandProperties>(),
            CreateBrandError.Response,
            _auth.OAuth2Auth.ForScopes("write:branding"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get brand
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BrandProperties"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetBrandError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get brand properties for the specified account.
    /// <para>
    /// Token scopes needed: <c>read:branding</c>.
    /// </para>
    /// </remarks>
    public Task<BrandProperties> GetBrand(GetBrandRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/branding"),
            [],
            [],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<BrandProperties>(),
            GetBrandError.Response,
            _auth.OAuth2Auth.ForScopes("read:branding"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get brand
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="BrandProperties"/> of <see cref="GetBrandError"/> instance.</returns>
    /// <remarks>
    /// Get brand properties for the specified account.
    /// <para>
    /// Token scopes needed: <c>read:branding</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<BrandProperties, GetBrandError>> GetBrandAsResult(GetBrandRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/branding"),
            [],
            [],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<BrandProperties>(),
            GetBrandError.Response,
            _auth.OAuth2Auth.ForScopes("read:branding"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Upsert brand
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BrandProperties"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpsertBrandError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Create or replace brand properties for the specified account.
    /// <para>
    /// Token scopes needed: <c>write:branding</c>.
    /// </para>
    /// </remarks>
    public Task<BrandProperties> UpsertBrand(UpsertBrandRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/branding"),
            [],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BrandProperties>(),
            UpsertBrandError.Response,
            _auth.OAuth2Auth.ForScopes("write:branding"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Upsert brand
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="BrandProperties"/> of <see cref="UpsertBrandError"/> instance.</returns>
    /// <remarks>
    /// Create or replace brand properties for the specified account.
    /// <para>
    /// Token scopes needed: <c>write:branding</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<BrandProperties, UpsertBrandError>> UpsertBrandAsResult(UpsertBrandRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/branding"),
            [],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BrandProperties>(),
            UpsertBrandError.Response,
            _auth.OAuth2Auth.ForScopes("write:branding"),
            requestOptions,
            cancellationToken);
}
