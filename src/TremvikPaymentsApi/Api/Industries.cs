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

namespace TremvikPaymentsApi.Api;

public sealed class Industries
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Industries(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// List industries
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AugmentedIndustries"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListIndustriesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a list of industries relevant to merchant profile augmentation.  Results are ordered by industry name.
    /// <para>
    /// Token scopes needed: <c>read:profile-augmentation</c>.
    /// </para>
    /// </remarks>
    public Task<AugmentedIndustries> ListIndustries(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/industries"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AugmentedIndustries>(),
            ListIndustriesError.Response,
            _auth.OAuth2Auth.ForScopes("read:profile-augmentation"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List industries
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="AugmentedIndustries"/> of <see cref="ListIndustriesError"/> instance.</returns>
    /// <remarks>
    /// Returns a list of industries relevant to merchant profile augmentation.  Results are ordered by industry name.
    /// <para>
    /// Token scopes needed: <c>read:profile-augmentation</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<AugmentedIndustries, ListIndustriesError>> ListIndustriesAsResult(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/industries"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AugmentedIndustries>(),
            ListIndustriesError.Response,
            _auth.OAuth2Auth.ForScopes("read:profile-augmentation"),
            requestOptions,
            cancellationToken);
}
