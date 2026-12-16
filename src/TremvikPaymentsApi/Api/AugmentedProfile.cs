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
using TremvikPaymentsApi.Requests.AugmentedProfile;

namespace TremvikPaymentsApi.Api;

public sealed class AugmentedProfile
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal AugmentedProfile(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get augmentation profile
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AugmentedBusinessResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetAugmentationProfileError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Fetch augmented profile data. Requires a valid email address. This service uses an external data partner.
    /// <para>
    /// Token scopes needed: <c>read:profile-augmentation</c>.
    /// </para>
    /// </remarks>
    public Task<AugmentedBusinessResponse> GetAugmentationProfile(GetAugmentationProfileRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/augmentation/profile"),
            [],
            [new Param("email", request.Email)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AugmentedBusinessResponse>(),
            GetAugmentationProfileError.Response,
            _auth.OAuth2Auth.ForScopes("read:profile-augmentation"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get augmentation profile
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="AugmentedBusinessResponse"/> of <see cref="GetAugmentationProfileError"/> instance.</returns>
    /// <remarks>
    /// Fetch augmented profile data. Requires a valid email address. This service uses an external data partner.
    /// <para>
    /// Token scopes needed: <c>read:profile-augmentation</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<AugmentedBusinessResponse, GetAugmentationProfileError>> GetAugmentationProfileAsResult(GetAugmentationProfileRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/augmentation/profile"),
            [],
            [new Param("email", request.Email)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AugmentedBusinessResponse>(),
            GetAugmentationProfileError.Response,
            _auth.OAuth2Auth.ForScopes("read:profile-augmentation"),
            requestOptions,
            cancellationToken);
}
