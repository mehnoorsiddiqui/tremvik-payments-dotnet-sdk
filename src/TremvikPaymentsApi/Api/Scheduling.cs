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
using TremvikPaymentsApi.Models.AllOf;
using TremvikPaymentsApi.Requests.Scheduling;

namespace TremvikPaymentsApi.Api;

public sealed class Scheduling
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Scheduling(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Cancel schedule
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CancelScheduleError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Describes the schedule to cancel.
    /// <para>
    /// Token scopes needed: <c>write:payments</c>.
    /// </para>
    /// </remarks>
    public Task CancelSchedule(CancelScheduleRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/schedules/{scheduleId}"),
            [new TemplateParam("scheduleId", request.ScheduleId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            VoidResponse.Instance,
            CancelScheduleError.Response,
            _auth.OAuth2Auth.ForScopes("write:payments"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Cancel schedule
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="VoidResponse"/> of <see cref="CancelScheduleError"/> instance.</returns>
    /// <remarks>
    /// Describes the schedule to cancel.
    /// <para>
    /// Token scopes needed: <c>write:payments</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<VoidResponse, CancelScheduleError>> CancelScheduleAsResult(CancelScheduleRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/schedules/{scheduleId}"),
            [new TemplateParam("scheduleId", request.ScheduleId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            VoidResponse.Instance,
            CancelScheduleError.Response,
            _auth.OAuth2Auth.ForScopes("write:payments"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create schedule
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ScheduleResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateScheduleError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Describes the schedule to create or modify.
    /// <para>
    /// Token scopes needed: <c>write:payments</c>.
    /// </para>
    /// </remarks>
    public Task<ScheduleResponse> CreateSchedule(CreateScheduleRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/schedules"),
            [],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ScheduleResponse>(),
            CreateScheduleError.Response,
            _auth.OAuth2Auth.ForScopes("write:payments"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create schedule
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ScheduleResponse"/> of <see cref="CreateScheduleError"/> instance.</returns>
    /// <remarks>
    /// Describes the schedule to create or modify.
    /// <para>
    /// Token scopes needed: <c>write:payments</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<ScheduleResponse, CreateScheduleError>> CreateScheduleAsResult(CreateScheduleRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/schedules"),
            [],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ScheduleResponse>(),
            CreateScheduleError.Response,
            _auth.OAuth2Auth.ForScopes("write:payments"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get scheduled occurrence
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="OccurrencesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetScheduledOccurrenceError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets a specific occurrence.
    /// <para>
    /// Token scopes needed: <c>read:payments</c>.
    /// </para>
    /// </remarks>
    public Task<OccurrencesResponse> GetScheduledOccurrence(GetScheduledOccurrenceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/schedules/{scheduleId}/occurrences/{occurrenceFilter}"),
            [
                new TemplateParam("scheduleId", request.ScheduleId),
                new TemplateParam("occurrenceFilter", request.OccurrenceFilter),
            ],
            [],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<OccurrencesResponse>(),
            GetScheduledOccurrenceError.Response,
            _auth.OAuth2Auth.ForScopes("read:payments"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get scheduled occurrence
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="OccurrencesResponse"/> of <see cref="GetScheduledOccurrenceError"/> instance.</returns>
    /// <remarks>
    /// Gets a specific occurrence.
    /// <para>
    /// Token scopes needed: <c>read:payments</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<OccurrencesResponse, GetScheduledOccurrenceError>> GetScheduledOccurrenceAsResult(GetScheduledOccurrenceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/schedules/{scheduleId}/occurrences/{occurrenceFilter}"),
            [
                new TemplateParam("scheduleId", request.ScheduleId),
                new TemplateParam("occurrenceFilter", request.OccurrenceFilter),
            ],
            [],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<OccurrencesResponse>(),
            GetScheduledOccurrenceError.Response,
            _auth.OAuth2Auth.ForScopes("read:payments"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get schedules
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ScheduleResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetSchedulesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Describes a schedule associated with an account. Requires at least 1 occurrence or recurPayment to be specified.
    /// <para>
    /// Token scopes needed: <c>read:payments</c>.
    /// </para>
    /// </remarks>
    public Task<ScheduleResponse> GetSchedules(GetSchedulesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/schedules/{scheduleId}"),
            [new TemplateParam("scheduleId", request.ScheduleId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ScheduleResponse>(),
            GetSchedulesError.Response,
            _auth.OAuth2Auth.ForScopes("read:payments"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get schedules
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ScheduleResponse"/> of <see cref="GetSchedulesError"/> instance.</returns>
    /// <remarks>
    /// Describes a schedule associated with an account. Requires at least 1 occurrence or recurPayment to be specified.
    /// <para>
    /// Token scopes needed: <c>read:payments</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<ScheduleResponse, GetSchedulesError>> GetSchedulesAsResult(GetSchedulesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/schedules/{scheduleId}"),
            [new TemplateParam("scheduleId", request.ScheduleId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ScheduleResponse>(),
            GetSchedulesError.Response,
            _auth.OAuth2Auth.ForScopes("read:payments"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List schedules
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ScheduleListResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListSchedulesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Describes a list of schedules associated with an account. Append the <c>hydrate=accounts</c> query parameter to include partial account details in the response.
    /// <para>
    /// Token scopes needed: <c>read:payments</c>.
    /// </para>
    /// </remarks>
    public Task<IReadOnlyList<ScheduleListResponse>> ListSchedules(ListSchedulesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/schedules"),
            [],
            [new Param("skip", request.Skip), new Param("count", request.Count), new Param("hydrate", request.Hydrate)],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ScheduleListResponse>>(),
            ListSchedulesError.Response,
            _auth.OAuth2Auth.ForScopes("read:payments"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List schedules
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ScheduleListResponse"/> of <see cref="ListSchedulesError"/> instance.</returns>
    /// <remarks>
    /// Describes a list of schedules associated with an account. Append the <c>hydrate=accounts</c> query parameter to include partial account details in the response.
    /// <para>
    /// Token scopes needed: <c>read:payments</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<ScheduleListResponse>, ListSchedulesError>> ListSchedulesAsResult(ListSchedulesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/schedules"),
            [],
            [new Param("skip", request.Skip), new Param("count", request.Count), new Param("hydrate", request.Hydrate)],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ScheduleListResponse>>(),
            ListSchedulesError.Response,
            _auth.OAuth2Auth.ForScopes("read:payments"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update schedule
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ScheduleResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateScheduleError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Describes the schedule to modify.
    /// <para>
    /// Token scopes needed: <c>write:payments</c>.
    /// </para>
    /// </remarks>
    public Task<ScheduleResponse> UpdateSchedule(UpdateScheduleRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/schedules/{scheduleId}"),
            [new TemplateParam("scheduleId", request.ScheduleId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ScheduleResponse>(),
            UpdateScheduleError.Response,
            _auth.OAuth2Auth.ForScopes("write:payments"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update schedule
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ScheduleResponse"/> of <see cref="UpdateScheduleError"/> instance.</returns>
    /// <remarks>
    /// Describes the schedule to modify.
    /// <para>
    /// Token scopes needed: <c>write:payments</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<ScheduleResponse, UpdateScheduleError>> UpdateScheduleAsResult(UpdateScheduleRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/schedules/{scheduleId}"),
            [new TemplateParam("scheduleId", request.ScheduleId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ScheduleResponse>(),
            UpdateScheduleError.Response,
            _auth.OAuth2Auth.ForScopes("write:payments"),
            requestOptions,
            cancellationToken);
}
