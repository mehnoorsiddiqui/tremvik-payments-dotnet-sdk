using System;
using System.Collections.Generic;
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
using TremvikPaymentsApi.Requests.Images;

namespace TremvikPaymentsApi.Api;

public sealed class Images
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Images(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Delete image
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteImageError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Disable an image by its ID.
    ///
    ///   Disabled images are still be accessible via their public URL, and cannot be assigned
    ///   to products or line-items.
    /// </remarks>
    public Task DeleteImage(DeleteImageRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/images/{imageId}"),
            [new TemplateParam("imageId", request.ImageId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            VoidResponse.Instance,
            DeleteImageError.Response,
            _auth.OAuth2Auth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete image
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="VoidResponse"/> of <see cref="DeleteImageError"/> instance.</returns>
    /// <remarks>
    /// Disable an image by its ID.
    ///
    ///   Disabled images are still be accessible via their public URL, and cannot be assigned
    ///   to products or line-items.
    /// </remarks>
    public Task<ApiResult<VoidResponse, DeleteImageError>> DeleteImageAsResult(DeleteImageRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/images/{imageId}"),
            [new TemplateParam("imageId", request.ImageId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            VoidResponse.Instance,
            DeleteImageError.Response,
            _auth.OAuth2Auth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get image metadata
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ImageMetadata"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetImageMetadataError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieve metadata for a specific image by its ID.
    /// </remarks>
    public Task<ImageMetadata> GetImageMetadata(GetImageMetadataRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/images/{imageId}"),
            [new TemplateParam("imageId", request.ImageId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ImageMetadata>(),
            GetImageMetadataError.Response,
            _auth.OAuth2Auth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get image metadata
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ImageMetadata"/> of <see cref="GetImageMetadataError"/> instance.</returns>
    /// <remarks>
    /// Retrieve metadata for a specific image by its ID.
    /// </remarks>
    public Task<ApiResult<ImageMetadata, GetImageMetadataError>> GetImageMetadataAsResult(GetImageMetadataRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/images/{imageId}"),
            [new TemplateParam("imageId", request.ImageId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ImageMetadata>(),
            GetImageMetadataError.Response,
            _auth.OAuth2Auth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get public image
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BinaryContent"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetPublicImageError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get an image by its public ID.
    /// </remarks>
    public Task<BinaryContent> GetPublicImage(GetPublicImageRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/images/public/{publicId}"),
            [new TemplateParam("publicId", request.PublicId)],
            [new Param("size", request.Size)],
            [new HeaderParam("if-none-match", request.IfNoneMatch)],
            HttpMethod.Get,
            EmptyBody.Instance,
            BinaryResponse.Instance,
            GetPublicImageError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get public image
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="BinaryContent"/> of <see cref="GetPublicImageError"/> instance.</returns>
    /// <remarks>
    /// Get an image by its public ID.
    /// </remarks>
    public Task<ApiResult<BinaryContent, GetPublicImageError>> GetPublicImageAsResult(GetPublicImageRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/images/public/{publicId}"),
            [new TemplateParam("publicId", request.PublicId)],
            [new Param("size", request.Size)],
            [new HeaderParam("if-none-match", request.IfNoneMatch)],
            HttpMethod.Get,
            EmptyBody.Instance,
            BinaryResponse.Instance,
            GetPublicImageError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List image metadata
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ImageMetadata"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListImageMetadataError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// List metadata for all images in the specified account.
    /// </remarks>
    public Task<IReadOnlyList<ImageMetadata>> ListImageMetadata(ListImageMetadataRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/images"),
            [],
            [new Param("skip", request.Skip), new Param("count", request.Count)],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ImageMetadata>>(),
            ListImageMetadataError.Response,
            _auth.OAuth2Auth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List image metadata
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ImageMetadata"/> of <see cref="ListImageMetadataError"/> instance.</returns>
    /// <remarks>
    /// List metadata for all images in the specified account.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<ImageMetadata>, ListImageMetadataError>> ListImageMetadataAsResult(ListImageMetadataRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/images"),
            [],
            [new Param("skip", request.Skip), new Param("count", request.Count)],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ImageMetadata>>(),
            ListImageMetadataError.Response,
            _auth.OAuth2Auth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update image
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ImageMetadata"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateImageError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Replace an existing image and, optionally, its metadata.
    /// <para>
    /// This endpoint replaces the existing image with the new PNG, JPEG, or WebP. Omit
    /// the metadata form section to keep existing metadata. Duplicate images, and requests larger than 16MB will be rejected.
    /// </para>
    /// </remarks>
    public Task<ImageMetadata> UpdateImage(UpdateImageRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/images/{imageId}"),
            [new TemplateParam("imageId", request.ImageId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            FormRequest.Create(
                new MultipartParam("image", request.Image),
                new MultipartParam("metadata", request.Metadata, "application/json")),
            JsonResponse.Create<ImageMetadata>(),
            UpdateImageError.Response,
            _auth.OAuth2Auth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update image
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ImageMetadata"/> of <see cref="UpdateImageError"/> instance.</returns>
    /// <remarks>
    /// Replace an existing image and, optionally, its metadata.
    /// <para>
    /// This endpoint replaces the existing image with the new PNG, JPEG, or WebP. Omit
    /// the metadata form section to keep existing metadata. Duplicate images, and requests larger than 16MB will be rejected.
    /// </para>
    /// </remarks>
    public Task<ApiResult<ImageMetadata, UpdateImageError>> UpdateImageAsResult(UpdateImageRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/images/{imageId}"),
            [new TemplateParam("imageId", request.ImageId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            FormRequest.Create(
                new MultipartParam("image", request.Image),
                new MultipartParam("metadata", request.Metadata, "application/json")),
            JsonResponse.Create<ImageMetadata>(),
            UpdateImageError.Response,
            _auth.OAuth2Auth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update image metadata
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ImageMetadata"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateImageMetadataError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Replace the metadata for an existing image.
    /// </remarks>
    public Task<ImageMetadata> UpdateImageMetadata(UpdateImageMetadataRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/images/{imageId}/metadata"),
            [new TemplateParam("imageId", request.ImageId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ImageMetadata>(),
            UpdateImageMetadataError.Response,
            _auth.OAuth2Auth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update image metadata
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ImageMetadata"/> of <see cref="UpdateImageMetadataError"/> instance.</returns>
    /// <remarks>
    /// Replace the metadata for an existing image.
    /// </remarks>
    public Task<ApiResult<ImageMetadata, UpdateImageMetadataError>> UpdateImageMetadataAsResult(UpdateImageMetadataRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/images/{imageId}/metadata"),
            [new TemplateParam("imageId", request.ImageId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ImageMetadata>(),
            UpdateImageMetadataError.Response,
            _auth.OAuth2Auth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Upload image
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ImageMetadata"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UploadImageError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Upload a new PNG, JPEG, or WebP image with optional metadata.
    ///   Duplicate images return the existing image's metadata with a 409 status. Requests larger than 16MB will be rejected.
    /// </remarks>
    public Task<ImageMetadata> UploadImage(UploadImageRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/images"),
            [],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormRequest.Create(
                new MultipartParam("image", request.Image),
                new MultipartParam("metadata", request.Metadata, "application/json")),
            JsonResponse.Create<ImageMetadata>(),
            UploadImageError.Response,
            _auth.OAuth2Auth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Upload image
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ImageMetadata"/> of <see cref="UploadImageError"/> instance.</returns>
    /// <remarks>
    /// Upload a new PNG, JPEG, or WebP image with optional metadata.
    ///   Duplicate images return the existing image's metadata with a 409 status. Requests larger than 16MB will be rejected.
    /// </remarks>
    public Task<ApiResult<ImageMetadata, UploadImageError>> UploadImageAsResult(UploadImageRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/images"),
            [],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormRequest.Create(
                new MultipartParam("image", request.Image),
                new MultipartParam("metadata", request.Metadata, "application/json")),
            JsonResponse.Create<ImageMetadata>(),
            UploadImageError.Response,
            _auth.OAuth2Auth,
            requestOptions,
            cancellationToken);
}
