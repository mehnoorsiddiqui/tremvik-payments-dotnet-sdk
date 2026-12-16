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
using TremvikPaymentsApi.Requests.Files;

namespace TremvikPaymentsApi.Api;

public sealed class Files
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Files(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Download file
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BinaryContent"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DownloadFileError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Download the contents of a file associated with a specific Tremvik account. Files reserved for
    /// internal Tremvik use are not available through this endpoint.
    /// <para>
    /// Token scopes needed: <c>download:files</c>.
    /// </para>
    /// </remarks>
    public Task<BinaryContent> DownloadFile(DownloadFileRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/files/{fileId}/contents"),
            [new TemplateParam("fileId", request.FileId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            BinaryResponse.Instance,
            DownloadFileError.Response,
            _auth.OAuth2Auth.ForScopes("download:files"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Download file
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="BinaryContent"/> of <see cref="DownloadFileError"/> instance.</returns>
    /// <remarks>
    /// Download the contents of a file associated with a specific Tremvik account. Files reserved for
    /// internal Tremvik use are not available through this endpoint.
    /// <para>
    /// Token scopes needed: <c>download:files</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<BinaryContent, DownloadFileError>> DownloadFileAsResult(DownloadFileRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/files/{fileId}/contents"),
            [new TemplateParam("fileId", request.FileId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            BinaryResponse.Instance,
            DownloadFileError.Response,
            _auth.OAuth2Auth.ForScopes("download:files"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get file details
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="FileDetails"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetFileDetailsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieve file details associated with a specific Tremvik account.
    /// <para>
    /// Token scopes needed: <c>read:files</c>.
    /// </para>
    /// </remarks>
    public Task<FileDetails> GetFileDetails(GetFileDetailsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/files/{fileId}"),
            [new TemplateParam("fileId", request.FileId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<FileDetails>(),
            GetFileDetailsError.Response,
            _auth.OAuth2Auth.ForScopes("read:files"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get file details
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="FileDetails"/> of <see cref="GetFileDetailsError"/> instance.</returns>
    /// <remarks>
    /// Retrieve file details associated with a specific Tremvik account.
    /// <para>
    /// Token scopes needed: <c>read:files</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<FileDetails, GetFileDetailsError>> GetFileDetailsAsResult(GetFileDetailsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/files/{fileId}"),
            [new TemplateParam("fileId", request.FileId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<FileDetails>(),
            GetFileDetailsError.Response,
            _auth.OAuth2Auth.ForScopes("read:files"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List files
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="FileDetails"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListFilesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// List all the files associated with a particular Tremvik account.
    /// <para>
    /// Token scopes needed: <c>read:files</c>.
    /// </para>
    /// </remarks>
    public Task<IReadOnlyList<FileDetails>> ListFiles(ListFilesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/files"),
            [],
            [],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<FileDetails>>(),
            ListFilesError.Response,
            _auth.OAuth2Auth.ForScopes("read:files"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List files
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="FileDetails"/> of <see cref="ListFilesError"/> instance.</returns>
    /// <remarks>
    /// List all the files associated with a particular Tremvik account.
    /// <para>
    /// Token scopes needed: <c>read:files</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<FileDetails>, ListFilesError>> ListFilesAsResult(ListFilesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/files"),
            [],
            [],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<FileDetails>>(),
            ListFilesError.Response,
            _auth.OAuth2Auth.ForScopes("read:files"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Upload file
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="FileDetails"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UploadFileError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Upload a file and link it to the specified Tremvik account.
    /// <para>
    /// The maximum file size is 20MB. Each account is allowed a maximum of 50 files. Acceptable file types include csv, jpg, pdf,
    /// and png.
    /// </para>
    /// <para>
    /// Token scopes needed: <c>write:files</c>.
    /// </para>
    /// </remarks>
    public Task<FileDetails> UploadFile(UploadFileRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/files"),
            [],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormRequest.Create(
                new MultipartParam("file", request.File),
                new MultipartParam("filePurpose", request.FilePurpose, "text/plain"),
                new MultipartParam("metadata", request.Metadata, "application/json")),
            JsonResponse.Create<FileDetails>(),
            UploadFileError.Response,
            _auth.OAuth2Auth.ForScopes("write:files"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Upload file
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="FileDetails"/> of <see cref="UploadFileError"/> instance.</returns>
    /// <remarks>
    /// Upload a file and link it to the specified Tremvik account.
    /// <para>
    /// The maximum file size is 20MB. Each account is allowed a maximum of 50 files. Acceptable file types include csv, jpg, pdf,
    /// and png.
    /// </para>
    /// <para>
    /// Token scopes needed: <c>write:files</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<FileDetails, UploadFileError>> UploadFileAsResult(UploadFileRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/files"),
            [],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormRequest.Create(
                new MultipartParam("file", request.File),
                new MultipartParam("filePurpose", request.FilePurpose, "text/plain"),
                new MultipartParam("metadata", request.Metadata, "application/json")),
            JsonResponse.Create<FileDetails>(),
            UploadFileError.Response,
            _auth.OAuth2Auth.ForScopes("write:files"),
            requestOptions,
            cancellationToken);
}
