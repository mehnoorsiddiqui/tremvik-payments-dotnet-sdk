using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using TremvikPaymentsApi.Core;
using TremvikPaymentsApi.Core.Authentication;
using TremvikPaymentsApi.Core.Exceptions;
using TremvikPaymentsApi.Core.Extensions;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Core.Request;
using TremvikPaymentsApi.Core.Response;
using TremvikPaymentsApi.Errors;
using TremvikPaymentsApi.Models;
using TremvikPaymentsApi.Requests.SpendTransactions;

namespace TremvikPaymentsApi.Api;

public sealed class SpendTransactions
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal SpendTransactions(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get spend card activity
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SpendCardActivity"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetSpendCardActivityError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieve a single spend card activity associated with a Tremvik account.
    /// <para>
    /// Token scopes needed: <c>read:spend-cards</c>.
    /// </para>
    /// </remarks>
    public Task<SpendCardActivity> GetSpendCardActivity(GetSpendCardActivityRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/spend/{accountId}/activity/{id}"),
            [new TemplateParam("accountId", request.AccountId), new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<SpendCardActivity>(),
            GetSpendCardActivityError.Response,
            _auth.OAuth2Auth.ForScopes("read:spend-cards"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get spend card activity
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="SpendCardActivity"/> of <see cref="GetSpendCardActivityError"/> instance.</returns>
    /// <remarks>
    /// Retrieve a single spend card activity associated with a Tremvik account.
    /// <para>
    /// Token scopes needed: <c>read:spend-cards</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<SpendCardActivity, GetSpendCardActivityError>> GetSpendCardActivityAsResult(GetSpendCardActivityRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/spend/{accountId}/activity/{id}"),
            [new TemplateParam("accountId", request.AccountId), new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<SpendCardActivity>(),
            GetSpendCardActivityError.Response,
            _auth.OAuth2Auth.ForScopes("read:spend-cards"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get spend card authorization
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SpendCardAuthorization"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetSpendCardAuthorizationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves details of an authorization associated with a specific Tremvik account.
    /// <para>
    /// Token scopes needed: <c>read:spend-cards</c>.
    /// </para>
    /// </remarks>
    public Task<SpendCardAuthorization> GetSpendCardAuthorization(GetSpendCardAuthorizationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/spend/{accountId}/authorizations/{authorizationId}"),
            [
                new TemplateParam("accountId", request.AccountId),
                new TemplateParam("authorizationId", request.AuthorizationId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<SpendCardAuthorization>(),
            GetSpendCardAuthorizationError.Response,
            _auth.OAuth2Auth.ForScopes("read:spend-cards"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get spend card authorization
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="SpendCardAuthorization"/> of <see cref="GetSpendCardAuthorizationError"/> instance.</returns>
    /// <remarks>
    /// Retrieves details of an authorization associated with a specific Tremvik account.
    /// <para>
    /// Token scopes needed: <c>read:spend-cards</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<SpendCardAuthorization, GetSpendCardAuthorizationError>> GetSpendCardAuthorizationAsResult(GetSpendCardAuthorizationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/spend/{accountId}/authorizations/{authorizationId}"),
            [
                new TemplateParam("accountId", request.AccountId),
                new TemplateParam("authorizationId", request.AuthorizationId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<SpendCardAuthorization>(),
            GetSpendCardAuthorizationError.Response,
            _auth.OAuth2Auth.ForScopes("read:spend-cards"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get spend card transaction
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SpendCardTransaction"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetSpendCardTransactionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves details of an spend card transaction associated with a specific Tremvik account.
    /// <para>
    /// Token scopes needed: <c>read:spend-cards</c>.
    /// </para>
    /// </remarks>
    public Task<SpendCardTransaction> GetSpendCardTransaction(GetSpendCardTransactionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/spend/{accountId}/card-transactions/{cardTransactionId}"),
            [
                new TemplateParam("accountId", request.AccountId),
                new TemplateParam("cardTransactionId", request.CardTransactionId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<SpendCardTransaction>(),
            GetSpendCardTransactionError.Response,
            _auth.OAuth2Auth.ForScopes("read:spend-cards"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get spend card transaction
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="SpendCardTransaction"/> of <see cref="GetSpendCardTransactionError"/> instance.</returns>
    /// <remarks>
    /// Retrieves details of an spend card transaction associated with a specific Tremvik account.
    /// <para>
    /// Token scopes needed: <c>read:spend-cards</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<SpendCardTransaction, GetSpendCardTransactionError>> GetSpendCardTransactionAsResult(GetSpendCardTransactionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/spend/{accountId}/card-transactions/{cardTransactionId}"),
            [
                new TemplateParam("accountId", request.AccountId),
                new TemplateParam("cardTransactionId", request.CardTransactionId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<SpendCardTransaction>(),
            GetSpendCardTransactionError.Response,
            _auth.OAuth2Auth.ForScopes("read:spend-cards"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List spend card activity
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="SpendCardActivity"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListSpendCardActivityError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// List spend card activity associated with a Tremvik account.
    /// <para>
    /// Activity includes authorizations and settlements in a single list.
    /// </para>
    /// <para>
    /// Token scopes needed: <c>read:spend-cards</c>.
    /// </para>
    /// </remarks>
    public Task<IReadOnlyList<SpendCardActivity>> ListSpendCardActivity(ListSpendCardActivityRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/spend/{accountId}/activity"),
            [new TemplateParam("accountId", request.AccountId)],
            [
                new Param("skip", request.Skip),
                new Param("count", request.Count),
                new Param("spendCardId", request.SpendCardId),
                new Param("authorizedUserAccountId", request.AuthorizedUserAccountId),
                new Param("statuses", request.Statuses, SerializationFormat.Csv),
                new Param("startDateTime", request.StartDateTime?.ToIso8601()),
                new Param("endDateTime", request.EndDateTime?.ToIso8601()),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<SpendCardActivity>>(),
            ListSpendCardActivityError.Response,
            _auth.OAuth2Auth.ForScopes("read:spend-cards"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List spend card activity
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="SpendCardActivity"/> of <see cref="ListSpendCardActivityError"/> instance.</returns>
    /// <remarks>
    /// List spend card activity associated with a Tremvik account.
    /// <para>
    /// Activity includes authorizations and settlements in a single list.
    /// </para>
    /// <para>
    /// Token scopes needed: <c>read:spend-cards</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<SpendCardActivity>, ListSpendCardActivityError>> ListSpendCardActivityAsResult(ListSpendCardActivityRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/spend/{accountId}/activity"),
            [new TemplateParam("accountId", request.AccountId)],
            [
                new Param("skip", request.Skip),
                new Param("count", request.Count),
                new Param("spendCardId", request.SpendCardId),
                new Param("authorizedUserAccountId", request.AuthorizedUserAccountId),
                new Param("statuses", request.Statuses, SerializationFormat.Csv),
                new Param("startDateTime", request.StartDateTime?.ToIso8601()),
                new Param("endDateTime", request.EndDateTime?.ToIso8601()),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<SpendCardActivity>>(),
            ListSpendCardActivityError.Response,
            _auth.OAuth2Auth.ForScopes("read:spend-cards"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List spend card authorization events
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="SpendCardAuthorizationEvent"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListSpendCardAuthorizationEventsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// List card network and Tremvik platform events that affect the authorization and its hold on a purse balance.
    /// <para>
    /// Token scopes needed: <c>read:spend-cards</c>.
    /// </para>
    /// </remarks>
    public Task<IReadOnlyList<SpendCardAuthorizationEvent>> ListSpendCardAuthorizationEvents(ListSpendCardAuthorizationEventsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/spend/{accountId}/authorizations/{authorizationId}/events"),
            [
                new TemplateParam("accountId", request.AccountId),
                new TemplateParam("authorizationId", request.AuthorizationId),
            ],
            [new Param("skip", request.Skip), new Param("count", request.Count)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<SpendCardAuthorizationEvent>>(),
            ListSpendCardAuthorizationEventsError.Response,
            _auth.OAuth2Auth.ForScopes("read:spend-cards"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List spend card authorization events
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="SpendCardAuthorizationEvent"/> of <see cref="ListSpendCardAuthorizationEventsError"/> instance.</returns>
    /// <remarks>
    /// List card network and Tremvik platform events that affect the authorization and its hold on a purse balance.
    /// <para>
    /// Token scopes needed: <c>read:spend-cards</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<SpendCardAuthorizationEvent>, ListSpendCardAuthorizationEventsError>> ListSpendCardAuthorizationEventsAsResult(ListSpendCardAuthorizationEventsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/spend/{accountId}/authorizations/{authorizationId}/events"),
            [
                new TemplateParam("accountId", request.AccountId),
                new TemplateParam("authorizationId", request.AuthorizationId),
            ],
            [new Param("skip", request.Skip), new Param("count", request.Count)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<SpendCardAuthorizationEvent>>(),
            ListSpendCardAuthorizationEventsError.Response,
            _auth.OAuth2Auth.ForScopes("read:spend-cards"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List spend card authorizations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="SpendCardAuthorization"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListSpendCardAuthorizationsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// List spend card authorizations associated with a Tremvik account.
    /// <para>
    /// Token scopes needed: <c>read:spend-cards</c>.
    /// </para>
    /// </remarks>
    public Task<IReadOnlyList<SpendCardAuthorization>> ListSpendCardAuthorizations(ListSpendCardAuthorizationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/spend/{accountId}/authorizations"),
            [new TemplateParam("accountId", request.AccountId)],
            [
                new Param("skip", request.Skip),
                new Param("count", request.Count),
                new Param("spendCardId", request.SpendCardId),
                new Param("authorizedUserAccountId", request.AuthorizedUserAccountId),
                new Param("startDateTime", request.StartDateTime?.ToIso8601()),
                new Param("endDateTime", request.EndDateTime?.ToIso8601()),
                new Param("statuses", request.Statuses, SerializationFormat.Csv),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<SpendCardAuthorization>>(),
            ListSpendCardAuthorizationsError.Response,
            _auth.OAuth2Auth.ForScopes("read:spend-cards"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List spend card authorizations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="SpendCardAuthorization"/> of <see cref="ListSpendCardAuthorizationsError"/> instance.</returns>
    /// <remarks>
    /// List spend card authorizations associated with a Tremvik account.
    /// <para>
    /// Token scopes needed: <c>read:spend-cards</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<SpendCardAuthorization>, ListSpendCardAuthorizationsError>> ListSpendCardAuthorizationsAsResult(ListSpendCardAuthorizationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/spend/{accountId}/authorizations"),
            [new TemplateParam("accountId", request.AccountId)],
            [
                new Param("skip", request.Skip),
                new Param("count", request.Count),
                new Param("spendCardId", request.SpendCardId),
                new Param("authorizedUserAccountId", request.AuthorizedUserAccountId),
                new Param("startDateTime", request.StartDateTime?.ToIso8601()),
                new Param("endDateTime", request.EndDateTime?.ToIso8601()),
                new Param("statuses", request.Statuses, SerializationFormat.Csv),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<SpendCardAuthorization>>(),
            ListSpendCardAuthorizationsError.Response,
            _auth.OAuth2Auth.ForScopes("read:spend-cards"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List spend card transactions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="SpendCardTransaction"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListSpendCardTransactionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// List spend card transactions associated with a Tremvik account.
    /// <para>
    /// Token scopes needed: <c>read:spend-cards</c>.
    /// </para>
    /// </remarks>
    public Task<IReadOnlyList<SpendCardTransaction>> ListSpendCardTransactions(ListSpendCardTransactionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/spend/{accountId}/card-transactions"),
            [new TemplateParam("accountId", request.AccountId)],
            [
                new Param("skip", request.Skip),
                new Param("count", request.Count),
                new Param("spendCardId", request.SpendCardId),
                new Param("authorizedUserAccountId", request.AuthorizedUserAccountId),
                new Param("merchantName", request.MerchantName),
                new Param("startDateTime", request.StartDateTime?.ToIso8601()),
                new Param("endDateTime", request.EndDateTime?.ToIso8601()),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<SpendCardTransaction>>(),
            ListSpendCardTransactionsError.Response,
            _auth.OAuth2Auth.ForScopes("read:spend-cards"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List spend card transactions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="SpendCardTransaction"/> of <see cref="ListSpendCardTransactionsError"/> instance.</returns>
    /// <remarks>
    /// List spend card transactions associated with a Tremvik account.
    /// <para>
    /// Token scopes needed: <c>read:spend-cards</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<SpendCardTransaction>, ListSpendCardTransactionsError>> ListSpendCardTransactionsAsResult(ListSpendCardTransactionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/spend/{accountId}/card-transactions"),
            [new TemplateParam("accountId", request.AccountId)],
            [
                new Param("skip", request.Skip),
                new Param("count", request.Count),
                new Param("spendCardId", request.SpendCardId),
                new Param("authorizedUserAccountId", request.AuthorizedUserAccountId),
                new Param("merchantName", request.MerchantName),
                new Param("startDateTime", request.StartDateTime?.ToIso8601()),
                new Param("endDateTime", request.EndDateTime?.ToIso8601()),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<SpendCardTransaction>>(),
            ListSpendCardTransactionsError.Response,
            _auth.OAuth2Auth.ForScopes("read:spend-cards"),
            requestOptions,
            cancellationToken);
}
