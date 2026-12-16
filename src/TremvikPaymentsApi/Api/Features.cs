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
using TremvikPaymentsApi.Requests.Features;

namespace TremvikPaymentsApi.Api;

public sealed class Features
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Features(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Disable feature
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DisableFeatureError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Disable a specific feature that an account has requested.
    /// <para>
    ///   Token scopes needed: <c>write:features</c>.
    /// </para>
    /// </remarks>
    public Task DisableFeature(DisableFeatureRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/features/{featureId}"),
            [new TemplateParam("featureId", request.FeatureId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            VoidResponse.Instance,
            DisableFeatureError.Response,
            _auth.OAuth2Auth.ForScopes("write:features"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Disable feature
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="VoidResponse"/> of <see cref="DisableFeatureError"/> instance.</returns>
    /// <remarks>
    /// Disable a specific feature that an account has requested.
    /// <para>
    ///   Token scopes needed: <c>write:features</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<VoidResponse, DisableFeatureError>> DisableFeatureAsResult(DisableFeatureRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/features/{featureId}"),
            [new TemplateParam("featureId", request.FeatureId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            VoidResponse.Instance,
            DisableFeatureError.Response,
            _auth.OAuth2Auth.ForScopes("write:features"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get feature
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Feature"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetFeatureError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieve a specific feature that an account has requested.
    /// <para>
    /// Token scopes needed: <c>read:features</c>.
    /// </para>
    /// </remarks>
    public Task<Feature> GetFeature(GetFeatureRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/features/{featureId}"),
            [new TemplateParam("featureId", request.FeatureId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Feature>(),
            GetFeatureError.Response,
            _auth.OAuth2Auth.ForScopes("read:features"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get feature
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="Feature"/> of <see cref="GetFeatureError"/> instance.</returns>
    /// <remarks>
    /// Retrieve a specific feature that an account has requested.
    /// <para>
    /// Token scopes needed: <c>read:features</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<Feature, GetFeatureError>> GetFeatureAsResult(GetFeatureRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/features/{featureId}"),
            [new TemplateParam("featureId", request.FeatureId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Feature>(),
            GetFeatureError.Response,
            _auth.OAuth2Auth.ForScopes("read:features"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List features
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Feature"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListFeaturesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieve all the features an account has requested.
    /// <para>
    ///
    /// </para>
    /// <para>
    /// Token scopes needed: <c>read:features</c>.
    /// </para>
    /// </remarks>
    public Task<IReadOnlyList<Feature>> ListFeatures(ListFeaturesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/features"),
            [],
            [],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Feature>>(),
            ListFeaturesError.Response,
            _auth.OAuth2Auth.ForScopes("read:features"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List features
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Feature"/> of <see cref="ListFeaturesError"/> instance.</returns>
    /// <remarks>
    /// Retrieve all the features an account has requested.
    /// <para>
    ///
    /// </para>
    /// <para>
    /// Token scopes needed: <c>read:features</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<Feature>, ListFeaturesError>> ListFeaturesAsResult(ListFeaturesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/features"),
            [],
            [],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Feature>>(),
            ListFeaturesError.Response,
            _auth.OAuth2Auth.ForScopes("read:features"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Request features
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Feature"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RequestFeaturesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Request features for a specific account.
    /// <para>
    /// Token scopes needed: <c>write:features</c>.
    /// </para>
    /// </remarks>
    public Task<IReadOnlyList<Feature>> RequestFeatures(RequestFeaturesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/features"),
            [],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyList<Feature>>(),
            RequestFeaturesError.Response,
            _auth.OAuth2Auth.ForScopes("write:features"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Request features
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Feature"/> of <see cref="RequestFeaturesError"/> instance.</returns>
    /// <remarks>
    /// Request features for a specific account.
    /// <para>
    /// Token scopes needed: <c>write:features</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<Feature>, RequestFeaturesError>> RequestFeaturesAsResult(RequestFeaturesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/features"),
            [],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyList<Feature>>(),
            RequestFeaturesError.Response,
            _auth.OAuth2Auth.ForScopes("write:features"),
            requestOptions,
            cancellationToken);
}
