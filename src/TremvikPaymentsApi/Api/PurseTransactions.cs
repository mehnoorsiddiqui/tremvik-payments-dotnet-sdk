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
using TremvikPaymentsApi.Requests.PurseTransactions;

namespace TremvikPaymentsApi.Api;

public sealed class PurseTransactions
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal PurseTransactions(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get purse transaction
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PurseTransaction"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetPurseTransactionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get details on a specific purse transaction.
    /// <para>
    ///
    /// </para>
    /// <para>
    /// Token scopes needed: <c>read:purses</c>.
    /// </para>
    /// </remarks>
    public Task<PurseTransaction> GetPurseTransaction(GetPurseTransactionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/purses/{purseId}/transactions/{transactionId}"),
            [new TemplateParam("purseId", request.PurseId), new TemplateParam("transactionId", request.TransactionId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PurseTransaction>(),
            GetPurseTransactionError.Response,
            _auth.OAuth2Auth.ForScopes("read:purses"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get purse transaction
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="PurseTransaction"/> of <see cref="GetPurseTransactionError"/> instance.</returns>
    /// <remarks>
    /// Get details on a specific purse transaction.
    /// <para>
    ///
    /// </para>
    /// <para>
    /// Token scopes needed: <c>read:purses</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<PurseTransaction, GetPurseTransactionError>> GetPurseTransactionAsResult(GetPurseTransactionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/purses/{purseId}/transactions/{transactionId}"),
            [new TemplateParam("purseId", request.PurseId), new TemplateParam("transactionId", request.TransactionId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PurseTransaction>(),
            GetPurseTransactionError.Response,
            _auth.OAuth2Auth.ForScopes("read:purses"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List purse transactions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PurseTransaction"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListPurseTransactionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// List all the transactions associated with a particular Tremvik purse.
    /// <para>
    ///
    /// </para>
    /// <para>
    /// Token scopes needed: <c>read:purses</c>.
    /// </para>
    /// </remarks>
    public Task<IReadOnlyList<PurseTransaction>> ListPurseTransactions(ListPurseTransactionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/purses/{purseId}/transactions"),
            [new TemplateParam("purseId", request.PurseId)],
            [
                new Param("skip", request.Skip),
                new Param("count", request.Count),
                new Param("transactionType", request.TransactionType),
                new Param("transactionTypes", request.TransactionTypes, SerializationFormat.Csv),
                new Param("sourceType", request.SourceType),
                new Param("sourceId", request.SourceId),
                new Param("status", request.Status),
                new Param("createdStartDateTime", request.CreatedStartDateTime?.ToIso8601()),
                new Param("createdEndDateTime", request.CreatedEndDateTime?.ToIso8601()),
                new Param("completedStartDateTime", request.CompletedStartDateTime?.ToIso8601()),
                new Param("completedEndDateTime", request.CompletedEndDateTime?.ToIso8601()),
                new Param("remitId", request.RemitId),
            ],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PurseTransaction>>(),
            ListPurseTransactionsError.Response,
            _auth.OAuth2Auth.ForScopes("read:purses"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List purse transactions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PurseTransaction"/> of <see cref="ListPurseTransactionsError"/> instance.</returns>
    /// <remarks>
    /// List all the transactions associated with a particular Tremvik purse.
    /// <para>
    ///
    /// </para>
    /// <para>
    /// Token scopes needed: <c>read:purses</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<PurseTransaction>, ListPurseTransactionsError>> ListPurseTransactionsAsResult(ListPurseTransactionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/purses/{purseId}/transactions"),
            [new TemplateParam("purseId", request.PurseId)],
            [
                new Param("skip", request.Skip),
                new Param("count", request.Count),
                new Param("transactionType", request.TransactionType),
                new Param("transactionTypes", request.TransactionTypes, SerializationFormat.Csv),
                new Param("sourceType", request.SourceType),
                new Param("sourceId", request.SourceId),
                new Param("status", request.Status),
                new Param("createdStartDateTime", request.CreatedStartDateTime?.ToIso8601()),
                new Param("createdEndDateTime", request.CreatedEndDateTime?.ToIso8601()),
                new Param("completedStartDateTime", request.CompletedStartDateTime?.ToIso8601()),
                new Param("completedEndDateTime", request.CompletedEndDateTime?.ToIso8601()),
                new Param("remitId", request.RemitId),
            ],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PurseTransaction>>(),
            ListPurseTransactionsError.Response,
            _auth.OAuth2Auth.ForScopes("read:purses"),
            requestOptions,
            cancellationToken);
}
