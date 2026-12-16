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
using TremvikPaymentsApi.Requests.Statements;

namespace TremvikPaymentsApi.Api;

public sealed class Statements
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Statements(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get statement
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Statement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetStatementError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieve a statement by its ID.
    /// <para>
    /// Use the <c>Accept</c> header to specify the format of the response. Supported formats are <c>application/json</c> and <c>application/pdf</c>.
    /// </para>
    /// <para>
    /// Token scopes needed: <c>read:profile</c>.
    /// </para>
    /// </remarks>
    public Task<Statement> GetStatement(GetStatementRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/statements/{statementId}"),
            [new TemplateParam("statementId", request.StatementId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Statement>(),
            GetStatementError.Response,
            _auth.OAuth2Auth.ForScopes("read:profile"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get statement
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="Statement"/> of <see cref="GetStatementError"/> instance.</returns>
    /// <remarks>
    /// Retrieve a statement by its ID.
    /// <para>
    /// Use the <c>Accept</c> header to specify the format of the response. Supported formats are <c>application/json</c> and <c>application/pdf</c>.
    /// </para>
    /// <para>
    /// Token scopes needed: <c>read:profile</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<Statement, GetStatementError>> GetStatementAsResult(GetStatementRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/statements/{statementId}"),
            [new TemplateParam("statementId", request.StatementId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Statement>(),
            GetStatementError.Response,
            _auth.OAuth2Auth.ForScopes("read:profile"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List statements
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Statement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListStatementsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieve all statements associated with an account.
    /// <para>
    /// Token scopes needed: <c>read:profile</c>.
    /// </para>
    /// </remarks>
    public Task<IReadOnlyList<Statement>> ListStatements(ListStatementsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/statements"),
            [],
            [
                new Param("billingPeriodStartDateTime", request.BillingPeriodStartDateTime?.ToIso8601()),
                new Param("billingPeriodEndDateTime", request.BillingPeriodEndDateTime?.ToIso8601()),
                new Param("skip", request.Skip),
                new Param("count", request.Count),
            ],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Statement>>(),
            ListStatementsError.Response,
            _auth.OAuth2Auth.ForScopes("read:profile"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List statements
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Statement"/> of <see cref="ListStatementsError"/> instance.</returns>
    /// <remarks>
    /// Retrieve all statements associated with an account.
    /// <para>
    /// Token scopes needed: <c>read:profile</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<Statement>, ListStatementsError>> ListStatementsAsResult(ListStatementsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/statements"),
            [],
            [
                new Param("billingPeriodStartDateTime", request.BillingPeriodStartDateTime?.ToIso8601()),
                new Param("billingPeriodEndDateTime", request.BillingPeriodEndDateTime?.ToIso8601()),
                new Param("skip", request.Skip),
                new Param("count", request.Count),
            ],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Statement>>(),
            ListStatementsError.Response,
            _auth.OAuth2Auth.ForScopes("read:profile"),
            requestOptions,
            cancellationToken);
}
