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
using TremvikPaymentsApi.Requests.Support;

namespace TremvikPaymentsApi.Api;

public sealed class Support
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Support(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create ticket
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Ticket"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateTicketApiError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Create a support ticket for a Tremvik account.
    /// <para>
    /// Token scopes needed: <c>write:tickets</c>.
    /// </para>
    /// <para>
    /// If you're creating the ticket on behalf of another account, then you'll need to
    /// specify the <c>write:tickets</c> and <c>read:profile</c> scopes.
    /// </para>
    /// </remarks>
    public Task<Ticket> CreateTicket(CreateTicketRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/tickets"),
            [],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Ticket>(),
            CreateTicketApiError.Response,
            _auth.OAuth2Auth.ForScopes("write:tickets"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create ticket
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="Ticket"/> of <see cref="CreateTicketApiError"/> instance.</returns>
    /// <remarks>
    /// Create a support ticket for a Tremvik account.
    /// <para>
    /// Token scopes needed: <c>write:tickets</c>.
    /// </para>
    /// <para>
    /// If you're creating the ticket on behalf of another account, then you'll need to
    /// specify the <c>write:tickets</c> and <c>read:profile</c> scopes.
    /// </para>
    /// </remarks>
    public Task<ApiResult<Ticket, CreateTicketApiError>> CreateTicketAsResult(CreateTicketRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/tickets"),
            [],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Ticket>(),
            CreateTicketApiError.Response,
            _auth.OAuth2Auth.ForScopes("write:tickets"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get ticket
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Ticket"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetTicketError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieve a support ticket by ID.
    /// <para>
    /// Token scopes needed: <c>read:tickets</c>.
    /// </para>
    /// <para>
    /// If you're retrieving another account's ticket, then you'll need to
    /// specify the <c>read:tickets</c> and <c>read:profile</c> scopes.
    /// </para>
    /// </remarks>
    public Task<Ticket> GetTicket(GetTicketRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/tickets/{ticketId}"),
            [new TemplateParam("ticketId", request.TicketId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Ticket>(),
            GetTicketError.Response,
            _auth.OAuth2Auth.ForScopes("read:tickets"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get ticket
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="Ticket"/> of <see cref="GetTicketError"/> instance.</returns>
    /// <remarks>
    /// Retrieve a support ticket by ID.
    /// <para>
    /// Token scopes needed: <c>read:tickets</c>.
    /// </para>
    /// <para>
    /// If you're retrieving another account's ticket, then you'll need to
    /// specify the <c>read:tickets</c> and <c>read:profile</c> scopes.
    /// </para>
    /// </remarks>
    public Task<ApiResult<Ticket, GetTicketError>> GetTicketAsResult(GetTicketRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/tickets/{ticketId}"),
            [new TemplateParam("ticketId", request.TicketId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Ticket>(),
            GetTicketError.Response,
            _auth.OAuth2Auth.ForScopes("read:tickets"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List ticket messages
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="TicketMessage"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListTicketMessagesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// List all the messages for a support ticket.
    /// <para>
    /// Token scopes needed: <c>read:tickets</c>.
    /// </para>
    /// <para>
    /// If you're listing another account's messages, then you'll need to
    /// specify the <c>read:tickets</c> and <c>read:profile</c> scopes.
    /// </para>
    /// </remarks>
    public Task<IReadOnlyList<TicketMessage>> ListTicketMessages(ListTicketMessagesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/tickets/{ticketId}/messages"),
            [new TemplateParam("ticketId", request.TicketId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<TicketMessage>>(),
            ListTicketMessagesError.Response,
            _auth.OAuth2Auth.ForScopes("read:tickets"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List ticket messages
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="TicketMessage"/> of <see cref="ListTicketMessagesError"/> instance.</returns>
    /// <remarks>
    /// List all the messages for a support ticket.
    /// <para>
    /// Token scopes needed: <c>read:tickets</c>.
    /// </para>
    /// <para>
    /// If you're listing another account's messages, then you'll need to
    /// specify the <c>read:tickets</c> and <c>read:profile</c> scopes.
    /// </para>
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<TicketMessage>, ListTicketMessagesError>> ListTicketMessagesAsResult(ListTicketMessagesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/tickets/{ticketId}/messages"),
            [new TemplateParam("ticketId", request.TicketId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<TicketMessage>>(),
            ListTicketMessagesError.Response,
            _auth.OAuth2Auth.ForScopes("read:tickets"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List tickets
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="TicketsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListTicketsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// List all the support tickets created under a Tremvik account.
    /// <para>
    /// Token scopes needed: <c>read:tickets</c>.
    /// </para>
    /// <para>
    /// If you're listing another account's tickets, then you'll need to
    /// specify the <c>read:tickets</c> and <c>read:profile</c> scopes.
    /// </para>
    /// </remarks>
    public Task<TicketsResponse> ListTickets(ListTicketsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/tickets"),
            [],
            [
                new Param("cursor", request.Cursor),
                new Param("count", request.Count),
                new Param("status", request.Status),
                new Param("foreignId", request.ForeignId),
            ],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<TicketsResponse>(),
            ListTicketsError.Response,
            _auth.OAuth2Auth.ForScopes("read:tickets"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List tickets
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="TicketsResponse"/> of <see cref="ListTicketsError"/> instance.</returns>
    /// <remarks>
    /// List all the support tickets created under a Tremvik account.
    /// <para>
    /// Token scopes needed: <c>read:tickets</c>.
    /// </para>
    /// <para>
    /// If you're listing another account's tickets, then you'll need to
    /// specify the <c>read:tickets</c> and <c>read:profile</c> scopes.
    /// </para>
    /// </remarks>
    public Task<ApiResult<TicketsResponse, ListTicketsError>> ListTicketsAsResult(ListTicketsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/tickets"),
            [],
            [
                new Param("cursor", request.Cursor),
                new Param("count", request.Count),
                new Param("status", request.Status),
                new Param("foreignId", request.ForeignId),
            ],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<TicketsResponse>(),
            ListTicketsError.Response,
            _auth.OAuth2Auth.ForScopes("read:tickets"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update ticket
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Ticket"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateTicketApiError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates a support ticket.
    /// <para>
    /// Token scopes needed: <c>write:tickets</c>.
    /// </para>
    /// <para>
    /// If you're updating the ticket on behalf of another account, then you'll need to
    /// specify the <c>write:tickets</c> and <c>read:profile</c> scopes.
    /// </para>
    /// </remarks>
    public Task<Ticket> UpdateTicket(UpdateTicketRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/tickets/{ticketId}"),
            [new TemplateParam("ticketId", request.TicketId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Ticket>(),
            UpdateTicketApiError.Response,
            _auth.OAuth2Auth.ForScopes("write:tickets"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update ticket
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="Ticket"/> of <see cref="UpdateTicketApiError"/> instance.</returns>
    /// <remarks>
    /// Updates a support ticket.
    /// <para>
    /// Token scopes needed: <c>write:tickets</c>.
    /// </para>
    /// <para>
    /// If you're updating the ticket on behalf of another account, then you'll need to
    /// specify the <c>write:tickets</c> and <c>read:profile</c> scopes.
    /// </para>
    /// </remarks>
    public Task<ApiResult<Ticket, UpdateTicketApiError>> UpdateTicketAsResult(UpdateTicketRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/tickets/{ticketId}"),
            [new TemplateParam("ticketId", request.TicketId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Ticket>(),
            UpdateTicketApiError.Response,
            _auth.OAuth2Auth.ForScopes("write:tickets"),
            requestOptions,
            cancellationToken);
}
