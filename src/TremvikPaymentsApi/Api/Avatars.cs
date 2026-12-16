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
using TremvikPaymentsApi.Requests.Avatars;

namespace TremvikPaymentsApi.Api;

public sealed class Avatars
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Avatars(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Delete avatar
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteAvatarError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Delete a user-uploaded avatar for an account.
    /// <para>
    /// After deletion, the avatar endpoint will fall back to the augmented avatar
    /// or an account-type-aware fallback icon.
    /// </para>
    /// <para>
    /// This endpoint only accepts accountId values for the uniqueId parameter.
    /// </para>
    /// <para>
    /// Token scopes needed: <c>write:accounts</c>.
    /// </para>
    /// </remarks>
    public Task DeleteAvatar(DeleteAvatarRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/avatars/{uniqueId}"),
            [new TemplateParam("uniqueId", request.UniqueId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            VoidResponse.Instance,
            DeleteAvatarError.Response,
            _auth.OAuth2Auth.ForScopes("write:accounts"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete avatar
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="VoidResponse"/> of <see cref="DeleteAvatarError"/> instance.</returns>
    /// <remarks>
    /// Delete a user-uploaded avatar for an account.
    /// <para>
    /// After deletion, the avatar endpoint will fall back to the augmented avatar
    /// or an account-type-aware fallback icon.
    /// </para>
    /// <para>
    /// This endpoint only accepts accountId values for the uniqueId parameter.
    /// </para>
    /// <para>
    /// Token scopes needed: <c>write:accounts</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<VoidResponse, DeleteAvatarError>> DeleteAvatarAsResult(DeleteAvatarRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/avatars/{uniqueId}"),
            [new TemplateParam("uniqueId", request.UniqueId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            VoidResponse.Instance,
            DeleteAvatarError.Response,
            _auth.OAuth2Auth.ForScopes("write:accounts"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get avatar
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BinaryContent"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetAvatarError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get avatar image for an account using a unique ID.
    /// <para>
    /// Token scopes needed: <c>read:profile-augmentation</c>.
    /// </para>
    /// </remarks>
    public Task<BinaryContent> GetAvatar(GetAvatarRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/avatars/{uniqueId}"),
            [new TemplateParam("uniqueId", request.UniqueId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            BinaryResponse.Instance,
            GetAvatarError.Response,
            _auth.OAuth2Auth.ForScopes("read:profile-augmentation"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get avatar
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="BinaryContent"/> of <see cref="GetAvatarError"/> instance.</returns>
    /// <remarks>
    /// Get avatar image for an account using a unique ID.
    /// <para>
    /// Token scopes needed: <c>read:profile-augmentation</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<BinaryContent, GetAvatarError>> GetAvatarAsResult(GetAvatarRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/avatars/{uniqueId}"),
            [new TemplateParam("uniqueId", request.UniqueId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            BinaryResponse.Instance,
            GetAvatarError.Response,
            _auth.OAuth2Auth.ForScopes("read:profile-augmentation"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Upload avatar
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UploadAvatarError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Upload a user avatar image for an account.
    /// <para>
    /// The image will be normalized to 512x512 PNG format and stored separately from
    /// automatically discovered logos. User-uploaded avatars take precedence over augmented avatars at read time.
    /// </para>
    /// <para>
    /// This endpoint only accepts accountId values for the uniqueId parameter.
    /// </para>
    /// <para>
    /// Token scopes needed: <c>write:accounts</c>.
    /// </para>
    /// </remarks>
    public Task UploadAvatar(UploadAvatarRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/avatars/{uniqueId}"),
            [new TemplateParam("uniqueId", request.UniqueId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            FormRequest.Create(new MultipartParam("file", request.File)),
            VoidResponse.Instance,
            UploadAvatarError.Response,
            _auth.OAuth2Auth.ForScopes("write:accounts"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Upload avatar
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="VoidResponse"/> of <see cref="UploadAvatarError"/> instance.</returns>
    /// <remarks>
    /// Upload a user avatar image for an account.
    /// <para>
    /// The image will be normalized to 512x512 PNG format and stored separately from
    /// automatically discovered logos. User-uploaded avatars take precedence over augmented avatars at read time.
    /// </para>
    /// <para>
    /// This endpoint only accepts accountId values for the uniqueId parameter.
    /// </para>
    /// <para>
    /// Token scopes needed: <c>write:accounts</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<VoidResponse, UploadAvatarError>> UploadAvatarAsResult(UploadAvatarRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/avatars/{uniqueId}"),
            [new TemplateParam("uniqueId", request.UniqueId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            FormRequest.Create(new MultipartParam("file", request.File)),
            VoidResponse.Instance,
            UploadAvatarError.Response,
            _auth.OAuth2Auth.ForScopes("write:accounts"),
            requestOptions,
            cancellationToken);
}
