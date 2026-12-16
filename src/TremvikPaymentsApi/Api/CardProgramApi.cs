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
using TremvikPaymentsApi.Requests.CardProgramApi;

namespace TremvikPaymentsApi.Api;

public sealed class CardProgramApi
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal CardProgramApi(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create authorization simulation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SpendCardAuthorization"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateAuthorizationSimulationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Create a simulated authorization for an spend card in test mode.
    /// <para>
    /// Token scopes needed: <c>write:spend-cards</c>.
    /// </para>
    /// </remarks>
    public Task<SpendCardAuthorization> CreateAuthorizationSimulation(CreateAuthorizationSimulationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/spend/simulations/{accountId}/authorizations"),
            [new TemplateParam("accountId", request.AccountId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<SpendCardAuthorization>(),
            CreateAuthorizationSimulationError.Response,
            _auth.OAuth2Auth.ForScopes("write:spend-cards"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create authorization simulation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="SpendCardAuthorization"/> of <see cref="CreateAuthorizationSimulationError"/> instance.</returns>
    /// <remarks>
    /// Create a simulated authorization for an spend card in test mode.
    /// <para>
    /// Token scopes needed: <c>write:spend-cards</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<SpendCardAuthorization, CreateAuthorizationSimulationError>> CreateAuthorizationSimulationAsResult(CreateAuthorizationSimulationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/spend/simulations/{accountId}/authorizations"),
            [new TemplateParam("accountId", request.AccountId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<SpendCardAuthorization>(),
            CreateAuthorizationSimulationError.Response,
            _auth.OAuth2Auth.ForScopes("write:spend-cards"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create clearing simulation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SpendCardAuthorization"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateClearingSimulationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Create a simulated clearing for an authorization on an spend card in test mode.
    /// <para>
    /// Token scopes needed: <c>write:spend-cards</c>.
    /// </para>
    /// </remarks>
    public Task<SpendCardAuthorization> CreateClearingSimulation(CreateClearingSimulationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/spend/simulations/{accountId}/authorizations/{authorizationId}/clearings"),
            [
                new TemplateParam("accountId", request.AccountId),
                new TemplateParam("authorizationId", request.AuthorizationId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<SpendCardAuthorization>(),
            CreateClearingSimulationError.Response,
            _auth.OAuth2Auth.ForScopes("write:spend-cards"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create clearing simulation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="SpendCardAuthorization"/> of <see cref="CreateClearingSimulationError"/> instance.</returns>
    /// <remarks>
    /// Create a simulated clearing for an authorization on an spend card in test mode.
    /// <para>
    /// Token scopes needed: <c>write:spend-cards</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<SpendCardAuthorization, CreateClearingSimulationError>> CreateClearingSimulationAsResult(CreateClearingSimulationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/spend/simulations/{accountId}/authorizations/{authorizationId}/clearings"),
            [
                new TemplateParam("accountId", request.AccountId),
                new TemplateParam("authorizationId", request.AuthorizationId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<SpendCardAuthorization>(),
            CreateClearingSimulationError.Response,
            _auth.OAuth2Auth.ForScopes("write:spend-cards"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create reversal simulation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SpendCardAuthorization"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateReversalSimulationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Create a simulated reversal for an authorization on an spend card in test mode.
    /// <para>
    /// Token scopes needed: <c>write:spend-cards</c>.
    /// </para>
    /// </remarks>
    public Task<SpendCardAuthorization> CreateReversalSimulation(CreateReversalSimulationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/spend/simulations/{accountId}/authorizations/{authorizationId}/reversals"),
            [
                new TemplateParam("accountId", request.AccountId),
                new TemplateParam("authorizationId", request.AuthorizationId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<SpendCardAuthorization>(),
            CreateReversalSimulationError.Response,
            _auth.OAuth2Auth.ForScopes("write:spend-cards"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create reversal simulation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="SpendCardAuthorization"/> of <see cref="CreateReversalSimulationError"/> instance.</returns>
    /// <remarks>
    /// Create a simulated reversal for an authorization on an spend card in test mode.
    /// <para>
    /// Token scopes needed: <c>write:spend-cards</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<SpendCardAuthorization, CreateReversalSimulationError>> CreateReversalSimulationAsResult(CreateReversalSimulationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/spend/simulations/{accountId}/authorizations/{authorizationId}/reversals"),
            [
                new TemplateParam("accountId", request.AccountId),
                new TemplateParam("authorizationId", request.AuthorizationId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<SpendCardAuthorization>(),
            CreateReversalSimulationError.Response,
            _auth.OAuth2Auth.ForScopes("write:spend-cards"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get full spend card
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="FullSpendCard"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetFullSpendCardError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get spend card with PAN, CVV, and expiration.
    /// <para>
    /// Only use this endpoint if you have provided Tremvik with a copy of your PCI attestation of compliance.
    /// </para>
    /// <para>
    /// Token scopes needed: <c>read-private:spend-cards</c>.
    /// </para>
    /// </remarks>
    public Task<FullSpendCard> GetFullSpendCard(GetFullSpendCardRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/spend/{accountId}/cards/{spendCardId}/details"),
            [new TemplateParam("accountId", request.AccountId), new TemplateParam("spendCardId", request.SpendCardId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<FullSpendCard>(),
            GetFullSpendCardError.Response,
            _auth.OAuth2Auth.ForScopes("read-private:spend-cards"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get full spend card
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="FullSpendCard"/> of <see cref="GetFullSpendCardError"/> instance.</returns>
    /// <remarks>
    /// Get spend card with PAN, CVV, and expiration.
    /// <para>
    /// Only use this endpoint if you have provided Tremvik with a copy of your PCI attestation of compliance.
    /// </para>
    /// <para>
    /// Token scopes needed: <c>read-private:spend-cards</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<FullSpendCard, GetFullSpendCardError>> GetFullSpendCardAsResult(GetFullSpendCardRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/spend/{accountId}/cards/{spendCardId}/details"),
            [new TemplateParam("accountId", request.AccountId), new TemplateParam("spendCardId", request.SpendCardId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<FullSpendCard>(),
            GetFullSpendCardError.Response,
            _auth.OAuth2Auth.ForScopes("read-private:spend-cards"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get spend card
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SpendCard"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetSpendCardError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieve a single spend card associated with a Tremvik account.
    /// <para>
    /// Token scopes needed: <c>read:spend-cards</c>.
    /// </para>
    /// </remarks>
    public Task<SpendCard> GetSpendCard(GetSpendCardRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/spend/{accountId}/cards/{spendCardId}"),
            [new TemplateParam("accountId", request.AccountId), new TemplateParam("spendCardId", request.SpendCardId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<SpendCard>(),
            GetSpendCardError.Response,
            _auth.OAuth2Auth.ForScopes("read:spend-cards"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get spend card
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="SpendCard"/> of <see cref="GetSpendCardError"/> instance.</returns>
    /// <remarks>
    /// Retrieve a single spend card associated with a Tremvik account.
    /// <para>
    /// Token scopes needed: <c>read:spend-cards</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<SpendCard, GetSpendCardError>> GetSpendCardAsResult(GetSpendCardRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/spend/{accountId}/cards/{spendCardId}"),
            [new TemplateParam("accountId", request.AccountId), new TemplateParam("spendCardId", request.SpendCardId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<SpendCard>(),
            GetSpendCardError.Response,
            _auth.OAuth2Auth.ForScopes("read:spend-cards"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List spend cards
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="SpendCard"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListSpendCardsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// List Tremvik spend cards existing for the account.
    /// <para>
    /// Token scopes needed: <c>read:spend-cards</c>.
    /// </para>
    /// </remarks>
    public Task<IReadOnlyList<SpendCard>> ListSpendCards(ListSpendCardsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/spend/{accountId}/cards"),
            [new TemplateParam("accountId", request.AccountId)],
            [
                new Param("skip", request.Skip),
                new Param("count", request.Count),
                new Param("states", request.States, SerializationFormat.Csv),
                new Param("authorizedUserAccountId", request.AuthorizedUserAccountId),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<SpendCard>>(),
            ListSpendCardsError.Response,
            _auth.OAuth2Auth.ForScopes("read:spend-cards"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List spend cards
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="SpendCard"/> of <see cref="ListSpendCardsError"/> instance.</returns>
    /// <remarks>
    /// List Tremvik spend cards existing for the account.
    /// <para>
    /// Token scopes needed: <c>read:spend-cards</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<SpendCard>, ListSpendCardsError>> ListSpendCardsAsResult(ListSpendCardsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/spend/{accountId}/cards"),
            [new TemplateParam("accountId", request.AccountId)],
            [
                new Param("skip", request.Skip),
                new Param("count", request.Count),
                new Param("states", request.States, SerializationFormat.Csv),
                new Param("authorizedUserAccountId", request.AuthorizedUserAccountId),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<SpendCard>>(),
            ListSpendCardsError.Response,
            _auth.OAuth2Auth.ForScopes("read:spend-cards"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List spend merchant categories
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="MerchantCategories"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListSpendMerchantCategoriesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// List the predefined merchant category groups available for spend card spend controls, along with
    /// the merchant category codes (MCCs) each group covers. Use these category names in an spend card's
    /// <c>merchantCategoryRestrictions</c>.
    /// <para>
    /// Token scopes needed: <c>read:spend-cards</c>.
    /// </para>
    /// </remarks>
    public Task<MerchantCategories> ListSpendMerchantCategories(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/spend/merchant-categories"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<MerchantCategories>(),
            ListSpendMerchantCategoriesError.Response,
            _auth.OAuth2Auth.ForScopes("read:spend-cards"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List spend merchant categories
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="MerchantCategories"/> of <see cref="ListSpendMerchantCategoriesError"/> instance.</returns>
    /// <remarks>
    /// List the predefined merchant category groups available for spend card spend controls, along with
    /// the merchant category codes (MCCs) each group covers. Use these category names in an spend card's
    /// <c>merchantCategoryRestrictions</c>.
    /// <para>
    /// Token scopes needed: <c>read:spend-cards</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<MerchantCategories, ListSpendMerchantCategoriesError>> ListSpendMerchantCategoriesAsResult(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/spend/merchant-categories"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<MerchantCategories>(),
            ListSpendMerchantCategoriesError.Response,
            _auth.OAuth2Auth.ForScopes("read:spend-cards"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Request card
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SpendCard"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RequestCardApiError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Request a virtual card be issued.
    /// <para>
    /// Token scopes needed: <c>write:spend-cards</c>.
    /// </para>
    /// </remarks>
    public Task<SpendCard> RequestCard(RequestCardRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/spend/{accountId}/cards"),
            [new TemplateParam("accountId", request.AccountId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<SpendCard>(),
            RequestCardApiError.Response,
            _auth.OAuth2Auth.ForScopes("write:spend-cards"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Request card
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="SpendCard"/> of <see cref="RequestCardApiError"/> instance.</returns>
    /// <remarks>
    /// Request a virtual card be issued.
    /// <para>
    /// Token scopes needed: <c>write:spend-cards</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<SpendCard, RequestCardApiError>> RequestCardAsResult(RequestCardRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/spend/{accountId}/cards"),
            [new TemplateParam("accountId", request.AccountId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<SpendCard>(),
            RequestCardApiError.Response,
            _auth.OAuth2Auth.ForScopes("write:spend-cards"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update spend card
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SpendCard"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateSpendCardApiError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Update a Tremvik spend card.
    /// <para>
    /// Token scopes needed: <c>write:spend-cards</c>.
    /// </para>
    /// </remarks>
    public Task<SpendCard> UpdateSpendCard(UpdateSpendCardRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/spend/{accountId}/cards/{spendCardId}"),
            [new TemplateParam("accountId", request.AccountId), new TemplateParam("spendCardId", request.SpendCardId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<SpendCard>(),
            UpdateSpendCardApiError.Response,
            _auth.OAuth2Auth.ForScopes("write:spend-cards"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update spend card
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="SpendCard"/> of <see cref="UpdateSpendCardApiError"/> instance.</returns>
    /// <remarks>
    /// Update a Tremvik spend card.
    /// <para>
    /// Token scopes needed: <c>write:spend-cards</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<SpendCard, UpdateSpendCardApiError>> UpdateSpendCardAsResult(UpdateSpendCardRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/spend/{accountId}/cards/{spendCardId}"),
            [new TemplateParam("accountId", request.AccountId), new TemplateParam("spendCardId", request.SpendCardId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<SpendCard>(),
            UpdateSpendCardApiError.Response,
            _auth.OAuth2Auth.ForScopes("write:spend-cards"),
            requestOptions,
            cancellationToken);
}
