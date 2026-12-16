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

namespace TremvikPaymentsApi.Api;

public sealed class Ping
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Ping(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Ping
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PingError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// A simple endpoint to check auth.
    /// <para>
    /// Token scopes needed: <c>read:ping</c>.
    /// </para>
    /// </remarks>
    public Task PingInvoke(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ping"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            VoidResponse.Instance,
            PingError.Response,
            _auth.OAuth2Auth.ForScopes("read:ping"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Ping
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="VoidResponse"/> of <see cref="PingError"/> instance.</returns>
    /// <remarks>
    /// A simple endpoint to check auth.
    /// <para>
    /// Token scopes needed: <c>read:ping</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<VoidResponse, PingError>> PingInvokeAsResult(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/ping"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            VoidResponse.Instance,
            PingError.Response,
            _auth.OAuth2Auth.ForScopes("read:ping"),
            requestOptions,
            cancellationToken);
}
