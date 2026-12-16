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
using TremvikPaymentsApi.Requests.Institutions;

namespace TremvikPaymentsApi.Api;

public sealed class Institutions
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Institutions(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// List institutions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="FinancialInstitutions"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListInstitutionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// This endpoint has been deprecated and will be removed in a future release. Use /institutions.
    /// <para>
    /// Search for institutions by either their name or routing number.
    /// </para>
    /// <para>
    /// Token scopes needed: <c>read:fed</c>.
    /// </para>
    /// </remarks>
    public Task<FinancialInstitutions> ListInstitutions(ListInstitutionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/institutions/ach/search"),
            [],
            [
                new Param("name", request.Name),
                new Param("routingNumber", request.RoutingNumber),
                new Param("state", request.State),
                new Param("limit", request.Limit),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<FinancialInstitutions>(),
            ListInstitutionsError.Response,
            _auth.OAuth2Auth.ForScopes("read:fed"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List institutions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="FinancialInstitutions"/> of <see cref="ListInstitutionsError"/> instance.</returns>
    /// <remarks>
    /// This endpoint has been deprecated and will be removed in a future release. Use /institutions.
    /// <para>
    /// Search for institutions by either their name or routing number.
    /// </para>
    /// <para>
    /// Token scopes needed: <c>read:fed</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<FinancialInstitutions, ListInstitutionsError>> ListInstitutionsAsResult(ListInstitutionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/institutions/ach/search"),
            [],
            [
                new Param("name", request.Name),
                new Param("routingNumber", request.RoutingNumber),
                new Param("state", request.State),
                new Param("limit", request.Limit),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<FinancialInstitutions>(),
            ListInstitutionsError.Response,
            _auth.OAuth2Auth.ForScopes("read:fed"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Search institutions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="InstitutionsSearchResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SearchInstitutionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Search for financial institutions by name or routing number.
    /// <para>
    /// This endpoint returns metadata about each matched institution, including basic identifying details (such as name, routing number, and address) and information about which payment services they support (e.g., ACH, Realtime, and Wire).
    /// </para>
    /// <para>
    /// This can be used to validate a financial institution before initiating payment activity, or to check which payment networks are available for a given routing number.
    /// </para>
    /// <para>
    /// Token scopes needed: <c>read:institutions</c>.
    /// </para>
    /// </remarks>
    public Task<InstitutionsSearchResponse> SearchInstitutions(SearchInstitutionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/institutions"),
            [],
            [
                new Param("name", request.Name),
                new Param("routingNumber", request.RoutingNumber),
                new Param("limit", request.Limit),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<InstitutionsSearchResponse>(),
            SearchInstitutionsError.Response,
            _auth.OAuth2Auth.ForScopes("read:institutions"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Search institutions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="InstitutionsSearchResponse"/> of <see cref="SearchInstitutionsError"/> instance.</returns>
    /// <remarks>
    /// Search for financial institutions by name or routing number.
    /// <para>
    /// This endpoint returns metadata about each matched institution, including basic identifying details (such as name, routing number, and address) and information about which payment services they support (e.g., ACH, Realtime, and Wire).
    /// </para>
    /// <para>
    /// This can be used to validate a financial institution before initiating payment activity, or to check which payment networks are available for a given routing number.
    /// </para>
    /// <para>
    /// Token scopes needed: <c>read:institutions</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<InstitutionsSearchResponse, SearchInstitutionsError>> SearchInstitutionsAsResult(SearchInstitutionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/institutions"),
            [],
            [
                new Param("name", request.Name),
                new Param("routingNumber", request.RoutingNumber),
                new Param("limit", request.Limit),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<InstitutionsSearchResponse>(),
            SearchInstitutionsError.Response,
            _auth.OAuth2Auth.ForScopes("read:institutions"),
            requestOptions,
            cancellationToken);
}
