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
using TremvikPaymentsApi.Requests.DepositView;

namespace TremvikPaymentsApi.Api;

public sealed class DepositView
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal DepositView(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create deposit account
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DepositAccountIngestedResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateDepositAccountError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Ingest a deposit account into the deposit view from a core banking source system.
    /// <para>
    /// The request body is a raw byte payload whose format depends on the core banking
    /// system that produced it. Set the <c>X-Source-System</c> header to identify that system
    /// so the payload can be parsed correctly.
    /// </para>
    /// <para>
    /// Token scopes needed: <c>write:profile</c>.
    /// </para>
    /// </remarks>
    public Task<DepositAccountIngestedResponse> CreateDepositAccount(CreateDepositAccountRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/vetting/{accountId}/deposit-accounts"),
            [new TemplateParam("accountId", request.AccountId)],
            [],
            [
                new HeaderParam("X-Source-System", request.XSourceSystem),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            BinaryRequest.Create(request.Body),
            JsonResponse.Create<DepositAccountIngestedResponse>(),
            CreateDepositAccountError.Response,
            _auth.OAuth2Auth.ForScopes("write:profile"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create deposit account
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DepositAccountIngestedResponse"/> of <see cref="CreateDepositAccountError"/> instance.</returns>
    /// <remarks>
    /// Ingest a deposit account into the deposit view from a core banking source system.
    /// <para>
    /// The request body is a raw byte payload whose format depends on the core banking
    /// system that produced it. Set the <c>X-Source-System</c> header to identify that system
    /// so the payload can be parsed correctly.
    /// </para>
    /// <para>
    /// Token scopes needed: <c>write:profile</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<DepositAccountIngestedResponse, CreateDepositAccountError>> CreateDepositAccountAsResult(CreateDepositAccountRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/vetting/{accountId}/deposit-accounts"),
            [new TemplateParam("accountId", request.AccountId)],
            [],
            [
                new HeaderParam("X-Source-System", request.XSourceSystem),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            BinaryRequest.Create(request.Body),
            JsonResponse.Create<DepositAccountIngestedResponse>(),
            CreateDepositAccountError.Response,
            _auth.OAuth2Auth.ForScopes("write:profile"),
            requestOptions,
            cancellationToken);
}
