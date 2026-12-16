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
using TremvikPaymentsApi.Requests.AugmentedAddress;

namespace TremvikPaymentsApi.Api;

public sealed class AugmentedAddress
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal AugmentedAddress(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get augmentation address
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AugmentedAddressResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetAugmentationAddressError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Fetch augmented address suggestions. Requires a partial address.
    ///
    /// Token scopes needed: <c>read:profile-augmentation</c>.
    /// </remarks>
    public Task<AugmentedAddressResponse> GetAugmentationAddress(GetAugmentationAddressRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/augmentation/address"),
            [],
            [
                new Param("search", request.Search),
                new Param("maxResults", request.MaxResults),
                new Param("includeCities", request.IncludeCities),
                new Param("includeStates", request.IncludeStates),
                new Param("includeZipcodes", request.IncludeZipcodes),
                new Param("excludeStates", request.ExcludeStates),
                new Param("preferCities", request.PreferCities),
                new Param("preferStates", request.PreferStates),
                new Param("preferZipcodes", request.PreferZipcodes),
                new Param("preferRatio", request.PreferRatio),
                new Param("preferGeolocation", request.PreferGeolocation),
                new Param("selected", request.Selected),
                new Param("source", request.Source),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AugmentedAddressResponse>(),
            GetAugmentationAddressError.Response,
            _auth.OAuth2Auth.ForScopes("read:profile-augmentation"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get augmentation address
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="AugmentedAddressResponse"/> of <see cref="GetAugmentationAddressError"/> instance.</returns>
    /// <remarks>
    /// Fetch augmented address suggestions. Requires a partial address.
    ///
    /// Token scopes needed: <c>read:profile-augmentation</c>.
    /// </remarks>
    public Task<ApiResult<AugmentedAddressResponse, GetAugmentationAddressError>> GetAugmentationAddressAsResult(GetAugmentationAddressRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/augmentation/address"),
            [],
            [
                new Param("search", request.Search),
                new Param("maxResults", request.MaxResults),
                new Param("includeCities", request.IncludeCities),
                new Param("includeStates", request.IncludeStates),
                new Param("includeZipcodes", request.IncludeZipcodes),
                new Param("excludeStates", request.ExcludeStates),
                new Param("preferCities", request.PreferCities),
                new Param("preferStates", request.PreferStates),
                new Param("preferZipcodes", request.PreferZipcodes),
                new Param("preferRatio", request.PreferRatio),
                new Param("preferGeolocation", request.PreferGeolocation),
                new Param("selected", request.Selected),
                new Param("source", request.Source),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AugmentedAddressResponse>(),
            GetAugmentationAddressError.Response,
            _auth.OAuth2Auth.ForScopes("read:profile-augmentation"),
            requestOptions,
            cancellationToken);
}
