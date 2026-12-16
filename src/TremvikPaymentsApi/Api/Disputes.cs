using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using TremvikPaymentsApi.Core;
using TremvikPaymentsApi.Core.Authentication;
using TremvikPaymentsApi.Core.Exceptions;
using TremvikPaymentsApi.Core.Extensions;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Core.Pagination;
using TremvikPaymentsApi.Core.Pagination.States;
using TremvikPaymentsApi.Core.Request;
using TremvikPaymentsApi.Core.Response;
using TremvikPaymentsApi.Errors;
using TremvikPaymentsApi.Models;
using TremvikPaymentsApi.Requests.Disputes;

namespace TremvikPaymentsApi.Api;

public sealed class Disputes
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Disputes(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Accept dispute
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Dispute"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AcceptDisputeError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Accepts liability for a dispute.
    /// <para>
    ///
    /// </para>
    /// <para>
    /// Token scopes needed: <c>read:payments</c>.
    /// </para>
    /// </remarks>
    public Task<Dispute> AcceptDispute(AcceptDisputeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/disputes/{disputeId}/accept"),
            [new TemplateParam("disputeId", request.DisputeId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<Dispute>(),
            AcceptDisputeError.Response,
            _auth.OAuth2Auth.ForScopes("read:payments"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Accept dispute
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="Dispute"/> of <see cref="AcceptDisputeError"/> instance.</returns>
    /// <remarks>
    /// Accepts liability for a dispute.
    /// <para>
    ///
    /// </para>
    /// <para>
    /// Token scopes needed: <c>read:payments</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<Dispute, AcceptDisputeError>> AcceptDisputeAsResult(AcceptDisputeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/disputes/{disputeId}/accept"),
            [new TemplateParam("disputeId", request.DisputeId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<Dispute>(),
            AcceptDisputeError.Response,
            _auth.OAuth2Auth.ForScopes("read:payments"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete dispute evidence file
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteDisputeEvidenceFileError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes dispute evidence by ID.
    /// <para>
    ///
    /// </para>
    /// <para>
    /// Token scopes needed: <c>write:payments</c>.
    /// </para>
    /// </remarks>
    public Task DeleteDisputeEvidenceFile(DeleteDisputeEvidenceFileRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/disputes/{disputeId}/evidence/{evidenceId}"),
            [new TemplateParam("disputeId", request.DisputeId), new TemplateParam("evidenceId", request.EvidenceId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            VoidResponse.Instance,
            DeleteDisputeEvidenceFileError.Response,
            _auth.OAuth2Auth.ForScopes("write:payments"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete dispute evidence file
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="VoidResponse"/> of <see cref="DeleteDisputeEvidenceFileError"/> instance.</returns>
    /// <remarks>
    /// Deletes dispute evidence by ID.
    /// <para>
    ///
    /// </para>
    /// <para>
    /// Token scopes needed: <c>write:payments</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<VoidResponse, DeleteDisputeEvidenceFileError>> DeleteDisputeEvidenceFileAsResult(DeleteDisputeEvidenceFileRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/disputes/{disputeId}/evidence/{evidenceId}"),
            [new TemplateParam("disputeId", request.DisputeId), new TemplateParam("evidenceId", request.EvidenceId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            VoidResponse.Instance,
            DeleteDisputeEvidenceFileError.Response,
            _auth.OAuth2Auth.ForScopes("write:payments"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get dispute
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Dispute"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetDisputeError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get a dispute by ID.
    /// <para>
    ///
    /// </para>
    /// <para>
    /// Token scopes needed: <c>read:payments</c>.
    /// </para>
    /// </remarks>
    public Task<Dispute> GetDispute(GetDisputeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/disputes/{disputeId}"),
            [new TemplateParam("disputeId", request.DisputeId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Dispute>(),
            GetDisputeError.Response,
            _auth.OAuth2Auth.ForScopes("read:payments"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get dispute
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="Dispute"/> of <see cref="GetDisputeError"/> instance.</returns>
    /// <remarks>
    /// Get a dispute by ID.
    /// <para>
    ///
    /// </para>
    /// <para>
    /// Token scopes needed: <c>read:payments</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<Dispute, GetDisputeError>> GetDisputeAsResult(GetDisputeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/disputes/{disputeId}"),
            [new TemplateParam("disputeId", request.DisputeId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Dispute>(),
            GetDisputeError.Response,
            _auth.OAuth2Auth.ForScopes("read:payments"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get dispute evidence
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DisputeEvidenceResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetDisputeEvidenceError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get dispute evidence by ID.
    /// <para>
    ///
    /// </para>
    /// <para>
    /// Token scopes needed: <c>read:payments</c>.
    /// </para>
    /// </remarks>
    public Task<DisputeEvidenceResponse> GetDisputeEvidence(GetDisputeEvidenceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/disputes/{disputeId}/evidence/{evidenceId}"),
            [new TemplateParam("disputeId", request.DisputeId), new TemplateParam("evidenceId", request.EvidenceId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DisputeEvidenceResponse>(),
            GetDisputeEvidenceError.Response,
            _auth.OAuth2Auth.ForScopes("read:payments"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get dispute evidence
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DisputeEvidenceResponse"/> of <see cref="GetDisputeEvidenceError"/> instance.</returns>
    /// <remarks>
    /// Get dispute evidence by ID.
    /// <para>
    ///
    /// </para>
    /// <para>
    /// Token scopes needed: <c>read:payments</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<DisputeEvidenceResponse, GetDisputeEvidenceError>> GetDisputeEvidenceAsResult(GetDisputeEvidenceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/disputes/{disputeId}/evidence/{evidenceId}"),
            [new TemplateParam("disputeId", request.DisputeId), new TemplateParam("evidenceId", request.EvidenceId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DisputeEvidenceResponse>(),
            GetDisputeEvidenceError.Response,
            _auth.OAuth2Auth.ForScopes("read:payments"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get dispute evidence data
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BinaryContent"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetDisputeEvidenceDataError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Downloads dispute evidence data by ID.
    /// <para>
    ///
    /// </para>
    /// <para>
    /// Token scopes needed: <c>read:payments</c>.
    /// </para>
    /// </remarks>
    public Task<BinaryContent> GetDisputeEvidenceData(GetDisputeEvidenceDataRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/disputes/{disputeId}/evidence/{evidenceId}/data"),
            [new TemplateParam("disputeId", request.DisputeId), new TemplateParam("evidenceId", request.EvidenceId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            BinaryResponse.Instance,
            GetDisputeEvidenceDataError.Response,
            _auth.OAuth2Auth.ForScopes("read:payments"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get dispute evidence data
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="BinaryContent"/> of <see cref="GetDisputeEvidenceDataError"/> instance.</returns>
    /// <remarks>
    /// Downloads dispute evidence data by ID.
    /// <para>
    ///
    /// </para>
    /// <para>
    /// Token scopes needed: <c>read:payments</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<BinaryContent, GetDisputeEvidenceDataError>> GetDisputeEvidenceDataAsResult(GetDisputeEvidenceDataRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/disputes/{disputeId}/evidence/{evidenceId}/data"),
            [new TemplateParam("disputeId", request.DisputeId), new TemplateParam("evidenceId", request.EvidenceId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            BinaryResponse.Instance,
            GetDisputeEvidenceDataError.Response,
            _auth.OAuth2Auth.ForScopes("read:payments"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List dispute evidence
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="DisputeEvidenceResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListDisputeEvidenceError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a dispute's public evidence by its ID.
    /// <para>
    ///
    /// </para>
    /// <para>
    /// Token scopes needed: <c>read:payments</c>.
    /// </para>
    /// </remarks>
    public Task<IReadOnlyList<DisputeEvidenceResponse>> ListDisputeEvidence(ListDisputeEvidenceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/disputes/{disputeId}/evidence"),
            [new TemplateParam("disputeId", request.DisputeId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<DisputeEvidenceResponse>>(),
            ListDisputeEvidenceError.Response,
            _auth.OAuth2Auth.ForScopes("read:payments"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List dispute evidence
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="DisputeEvidenceResponse"/> of <see cref="ListDisputeEvidenceError"/> instance.</returns>
    /// <remarks>
    /// Returns a dispute's public evidence by its ID.
    /// <para>
    ///
    /// </para>
    /// <para>
    /// Token scopes needed: <c>read:payments</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<DisputeEvidenceResponse>, ListDisputeEvidenceError>> ListDisputeEvidenceAsResult(ListDisputeEvidenceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/disputes/{disputeId}/evidence"),
            [new TemplateParam("disputeId", request.DisputeId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<DisputeEvidenceResponse>>(),
            ListDisputeEvidenceError.Response,
            _auth.OAuth2Auth.ForScopes("read:payments"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List disputes
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Pageable{T1, T2}"/> of <see cref="DisputePage"/> of <see cref="Dispute"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListDisputesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the list of disputes.
    /// <para>
    ///
    /// </para>
    /// <para>
    /// Token scopes needed: <c>read:payments</c>.
    /// </para>
    /// <para>
    /// Returns one page at a time: pass the page's <c>nextCursor</c> as <c>cursor</c> to get the next one.
    /// </para>
    /// </remarks>
    public Pageable<DisputePage, Dispute> ListDisputes(ListDisputesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecutePaged(
            CursorState.Create<DisputePage>(request.Cursor, (response, _) => response.NextCursor),
            state => new ApiRequest(
                _server.Default("/disputes"),
                [],
                [
                    new Param("startDateTime", request.StartDateTime?.ToIso8601()),
                    new Param("endDateTime", request.EndDateTime?.ToIso8601()),
                    new Param("respondStartDateTime", request.RespondStartDateTime?.ToIso8601()),
                    new Param("respondEndDateTime", request.RespondEndDateTime?.ToIso8601()),
                    new Param("status", request.Status),
                    new Param("merchantAccountId", request.MerchantAccountId),
                    new Param("cardholderAccountId", request.CardholderAccountId),
                    new Param("disputeIds", request.DisputeIds, SerializationFormat.Csv),
                    new Param("paymentIds", request.PaymentIds, SerializationFormat.Csv),
                    new Param("orderBy", request.OrderBy),
                    new Param("cursor", state.Cursor),
                    new Param("limit", request.Limit),
                ],
                [new HeaderParam("Account-Id", request.AccountId)],
                HttpMethod.Get,
                EmptyBody.Instance,
                _auth.OAuth2Auth.ForScopes("read:payments")),
            response => response.Items,
            ResponseMappers.Create(JsonResponse.Create<DisputePage>(), ListDisputesError.Response),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List disputes
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Pageable{T1, T2}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DisputePage"/> of <see cref="ListDisputesError"/> of <see cref="Dispute"/> instance.</returns>
    /// <remarks>
    /// Returns the list of disputes.
    /// <para>
    ///
    /// </para>
    /// <para>
    /// Token scopes needed: <c>read:payments</c>.
    /// </para>
    /// <para>
    /// Returns one page at a time: pass the page's <c>nextCursor</c> as <c>cursor</c> to get the next one.
    /// </para>
    /// </remarks>
    public Pageable<ApiResult<DisputePage, ListDisputesError>, Dispute> ListDisputesAsResult(ListDisputesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecutePagedResult(
            CursorState.Create<DisputePage>(request.Cursor, (response, _) => response.NextCursor),
            state => new ApiRequest(
                _server.Default("/disputes"),
                [],
                [
                    new Param("startDateTime", request.StartDateTime?.ToIso8601()),
                    new Param("endDateTime", request.EndDateTime?.ToIso8601()),
                    new Param("respondStartDateTime", request.RespondStartDateTime?.ToIso8601()),
                    new Param("respondEndDateTime", request.RespondEndDateTime?.ToIso8601()),
                    new Param("status", request.Status),
                    new Param("merchantAccountId", request.MerchantAccountId),
                    new Param("cardholderAccountId", request.CardholderAccountId),
                    new Param("disputeIds", request.DisputeIds, SerializationFormat.Csv),
                    new Param("paymentIds", request.PaymentIds, SerializationFormat.Csv),
                    new Param("orderBy", request.OrderBy),
                    new Param("cursor", state.Cursor),
                    new Param("limit", request.Limit),
                ],
                [new HeaderParam("Account-Id", request.AccountId)],
                HttpMethod.Get,
                EmptyBody.Instance,
                _auth.OAuth2Auth.ForScopes("read:payments")),
            response => response.Items,
            ResponseMappers.Create(JsonResponse.Create<DisputePage>(), ListDisputesError.Response),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Submit dispute evidence
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Dispute"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SubmitDisputeEvidenceError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Submit the evidence associated with a dispute.
    /// <para>
    /// Evidence items must be uploaded using the appropriate endpoint(s) prior to calling this endpoint to submit it. **Evidence can only
    /// be submitted once per dispute.**
    /// </para>
    /// <para>
    ///
    /// </para>
    /// <para>
    /// Token scopes needed: <c>write:payments</c>.
    /// </para>
    /// </remarks>
    public Task<Dispute> SubmitDisputeEvidence(SubmitDisputeEvidenceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/disputes/{disputeId}/evidence/submit"),
            [new TemplateParam("disputeId", request.DisputeId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<Dispute>(),
            SubmitDisputeEvidenceError.Response,
            _auth.OAuth2Auth.ForScopes("write:payments"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Submit dispute evidence
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="Dispute"/> of <see cref="SubmitDisputeEvidenceError"/> instance.</returns>
    /// <remarks>
    /// Submit the evidence associated with a dispute.
    /// <para>
    /// Evidence items must be uploaded using the appropriate endpoint(s) prior to calling this endpoint to submit it. **Evidence can only
    /// be submitted once per dispute.**
    /// </para>
    /// <para>
    ///
    /// </para>
    /// <para>
    /// Token scopes needed: <c>write:payments</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<Dispute, SubmitDisputeEvidenceError>> SubmitDisputeEvidenceAsResult(SubmitDisputeEvidenceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/disputes/{disputeId}/evidence/submit"),
            [new TemplateParam("disputeId", request.DisputeId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<Dispute>(),
            SubmitDisputeEvidenceError.Response,
            _auth.OAuth2Auth.ForScopes("write:payments"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update dispute evidence
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DisputeEvidenceResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateDisputeEvidenceError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates dispute evidence by ID.
    /// <para>
    ///
    /// </para>
    /// <para>
    /// Token scopes needed: <c>write:payments</c>.
    /// </para>
    /// </remarks>
    public Task<DisputeEvidenceResponse> UpdateDisputeEvidence(UpdateDisputeEvidenceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/disputes/{disputeId}/evidence/{evidenceId}"),
            [new TemplateParam("disputeId", request.DisputeId), new TemplateParam("evidenceId", request.EvidenceId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<DisputeEvidenceResponse>(),
            UpdateDisputeEvidenceError.Response,
            _auth.OAuth2Auth.ForScopes("write:payments"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update dispute evidence
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DisputeEvidenceResponse"/> of <see cref="UpdateDisputeEvidenceError"/> instance.</returns>
    /// <remarks>
    /// Updates dispute evidence by ID.
    /// <para>
    ///
    /// </para>
    /// <para>
    /// Token scopes needed: <c>write:payments</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<DisputeEvidenceResponse, UpdateDisputeEvidenceError>> UpdateDisputeEvidenceAsResult(UpdateDisputeEvidenceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/disputes/{disputeId}/evidence/{evidenceId}"),
            [new TemplateParam("disputeId", request.DisputeId), new TemplateParam("evidenceId", request.EvidenceId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<DisputeEvidenceResponse>(),
            UpdateDisputeEvidenceError.Response,
            _auth.OAuth2Auth.ForScopes("write:payments"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Upload dispute evidence file
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="EvidenceUploadResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UploadDisputeEvidenceFileError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Uploads a file as evidence for a dispute.
    /// <para>
    ///
    /// </para>
    /// <para>
    /// Token scopes needed: <c>write:payments</c>.
    /// </para>
    /// </remarks>
    public Task<EvidenceUploadResponse> UploadDisputeEvidenceFile(UploadDisputeEvidenceFileRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/disputes/{disputeId}/evidence-file"),
            [new TemplateParam("disputeId", request.DisputeId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormRequest.Create(
                new MultipartParam("file", request.File),
                new MultipartParam("evidenceType", request.EvidenceType, "text/plain")),
            JsonResponse.Create<EvidenceUploadResponse>(),
            UploadDisputeEvidenceFileError.Response,
            _auth.OAuth2Auth.ForScopes("write:payments"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Upload dispute evidence file
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="EvidenceUploadResponse"/> of <see cref="UploadDisputeEvidenceFileError"/> instance.</returns>
    /// <remarks>
    /// Uploads a file as evidence for a dispute.
    /// <para>
    ///
    /// </para>
    /// <para>
    /// Token scopes needed: <c>write:payments</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<EvidenceUploadResponse, UploadDisputeEvidenceFileError>> UploadDisputeEvidenceFileAsResult(UploadDisputeEvidenceFileRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/disputes/{disputeId}/evidence-file"),
            [new TemplateParam("disputeId", request.DisputeId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormRequest.Create(
                new MultipartParam("file", request.File),
                new MultipartParam("evidenceType", request.EvidenceType, "text/plain")),
            JsonResponse.Create<EvidenceUploadResponse>(),
            UploadDisputeEvidenceFileError.Response,
            _auth.OAuth2Auth.ForScopes("write:payments"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Upload dispute evidence text
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="EvidenceTextResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UploadDisputeEvidenceTextError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Uploads text as evidence for a dispute.
    /// <para>
    ///
    /// </para>
    /// <para>
    /// Token scopes needed: <c>write:payments</c>.
    /// </para>
    /// </remarks>
    public Task<EvidenceTextResponse> UploadDisputeEvidenceText(UploadDisputeEvidenceTextRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/disputes/{disputeId}/evidence-text"),
            [new TemplateParam("disputeId", request.DisputeId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<EvidenceTextResponse>(),
            UploadDisputeEvidenceTextError.Response,
            _auth.OAuth2Auth.ForScopes("write:payments"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Upload dispute evidence text
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="EvidenceTextResponse"/> of <see cref="UploadDisputeEvidenceTextError"/> instance.</returns>
    /// <remarks>
    /// Uploads text as evidence for a dispute.
    /// <para>
    ///
    /// </para>
    /// <para>
    /// Token scopes needed: <c>write:payments</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<EvidenceTextResponse, UploadDisputeEvidenceTextError>> UploadDisputeEvidenceTextAsResult(UploadDisputeEvidenceTextRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/disputes/{disputeId}/evidence-text"),
            [new TemplateParam("disputeId", request.DisputeId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<EvidenceTextResponse>(),
            UploadDisputeEvidenceTextError.Response,
            _auth.OAuth2Auth.ForScopes("write:payments"),
            requestOptions,
            cancellationToken);
}
