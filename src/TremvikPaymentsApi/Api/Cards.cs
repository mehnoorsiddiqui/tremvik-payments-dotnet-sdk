using System;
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
using TremvikPaymentsApi.Requests.Cards;

namespace TremvikPaymentsApi.Api;

public sealed class Cards
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Cards(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Disable card
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DisableCardError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Disables a card associated with a Tremvik account.
    /// <para>
    /// Token scopes needed: <c>write:cards</c>.
    /// </para>
    /// </remarks>
    public Task DisableCard(DisableCardRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/cards/{cardId}"),
            [new TemplateParam("cardId", request.CardId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            VoidResponse.Instance,
            DisableCardError.Response,
            _auth.OAuth2Auth.ForScopes("write:cards"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Disable card
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="VoidResponse"/> of <see cref="DisableCardError"/> instance.</returns>
    /// <remarks>
    /// Disables a card associated with a Tremvik account.
    /// <para>
    /// Token scopes needed: <c>write:cards</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<VoidResponse, DisableCardError>> DisableCardAsResult(DisableCardRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/cards/{cardId}"),
            [new TemplateParam("cardId", request.CardId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            VoidResponse.Instance,
            DisableCardError.Response,
            _auth.OAuth2Auth.ForScopes("write:cards"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get card
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Card"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetCardError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Fetch a specific card associated with a Tremvik account.
    /// <para>
    ///
    /// </para>
    /// <para>
    /// Token scopes needed: <c>read:cards</c>.
    /// </para>
    /// </remarks>
    public Task<Card> GetCard(GetCardRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/cards/{cardId}"),
            [new TemplateParam("cardId", request.CardId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Card>(),
            GetCardError.Response,
            _auth.OAuth2Auth.ForScopes("read:cards"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get card
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="Card"/> of <see cref="GetCardError"/> instance.</returns>
    /// <remarks>
    /// Fetch a specific card associated with a Tremvik account.
    /// <para>
    ///
    /// </para>
    /// <para>
    /// Token scopes needed: <c>read:cards</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<Card, GetCardError>> GetCardAsResult(GetCardRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/cards/{cardId}"),
            [new TemplateParam("cardId", request.CardId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Card>(),
            GetCardError.Response,
            _auth.OAuth2Auth.ForScopes("read:cards"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get card metadata
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CardMetadata"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetCardMetadataError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Look up metadata for a card without linking it to a Tremvik account.
    ///
    /// Only use this endpoint if you have provided Tremvik with a copy of your PCI attestation of compliance.
    /// <para>
    /// Token scopes needed: <c>read:card-metadata</c>.
    /// </para>
    /// </remarks>
    public Task<CardMetadata> GetCardMetadata(GetCardMetadataRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/card-metadata"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CardMetadata>(),
            GetCardMetadataError.Response,
            _auth.OAuth2Auth.ForScopes("read:card-metadata"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get card metadata
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CardMetadata"/> of <see cref="GetCardMetadataError"/> instance.</returns>
    /// <remarks>
    /// Look up metadata for a card without linking it to a Tremvik account.
    ///
    /// Only use this endpoint if you have provided Tremvik with a copy of your PCI attestation of compliance.
    /// <para>
    /// Token scopes needed: <c>read:card-metadata</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<CardMetadata, GetCardMetadataError>> GetCardMetadataAsResult(GetCardMetadataRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/card-metadata"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CardMetadata>(),
            GetCardMetadataError.Response,
            _auth.OAuth2Auth.ForScopes("read:card-metadata"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Link card
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Card"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="LinkCardApiError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Link a card to an existing Tremvik account.
    /// <para>
    ///
    /// </para>
    /// <para>
    /// Only use this endpoint if you have provided Tremvik with a copy of your PCI attestation of compliance.
    /// </para>
    /// <para>
    /// During card linking, the provided data will be verified by submitting a $0 authorization (account verification) request.
    /// If <c>merchantAccountId</c> is provided, the authorization request will contain that account's statement descriptor and address.
    /// Otherwise, the platform account's profile will be used. If no statement descriptor has been set, the authorization will
    /// use the account's name instead.
    /// </para>
    /// <para>
    /// It is strongly recommended that callers include the <c>X-Response-Mode</c> header, set to <c>payment-method</c>, if the newly linked
    /// card is intended to be used right away. If this header is not included, the caller will need to poll the List Payment
    /// Methods
    /// endpoint to wait for the new payment methods to be available for use.
    /// </para>
    /// <para>
    /// Token scopes needed: <c>write:cards</c>.
    /// </para>
    /// <para>
    /// Limits: <c>holderName</c> is at most 26 characters (what card networks carry) and <c>billingAddress.city</c> at most 24. A longer value is refused with a <c>422</c> naming the field; shorten it before sending.
    /// </para>
    /// </remarks>
    public Task<Card> LinkCard(LinkCardRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/cards"),
            [],
            [],
            [
                new HeaderParam("Account-Id", request.AccountId),
                new HeaderParam("x-response-mode", request.XResponseMode),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Card>(),
            LinkCardApiError.Response,
            _auth.OAuth2Auth.ForScopes("write:cards"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Link card
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="Card"/> of <see cref="LinkCardApiError"/> instance.</returns>
    /// <remarks>
    /// Link a card to an existing Tremvik account.
    /// <para>
    ///
    /// </para>
    /// <para>
    /// Only use this endpoint if you have provided Tremvik with a copy of your PCI attestation of compliance.
    /// </para>
    /// <para>
    /// During card linking, the provided data will be verified by submitting a $0 authorization (account verification) request.
    /// If <c>merchantAccountId</c> is provided, the authorization request will contain that account's statement descriptor and address.
    /// Otherwise, the platform account's profile will be used. If no statement descriptor has been set, the authorization will
    /// use the account's name instead.
    /// </para>
    /// <para>
    /// It is strongly recommended that callers include the <c>X-Response-Mode</c> header, set to <c>payment-method</c>, if the newly linked
    /// card is intended to be used right away. If this header is not included, the caller will need to poll the List Payment
    /// Methods
    /// endpoint to wait for the new payment methods to be available for use.
    /// </para>
    /// <para>
    /// Token scopes needed: <c>write:cards</c>.
    /// </para>
    /// <para>
    /// Limits: <c>holderName</c> is at most 26 characters (what card networks carry) and <c>billingAddress.city</c> at most 24. A longer value is refused with a <c>422</c> naming the field; shorten it before sending.
    /// </para>
    /// </remarks>
    public Task<ApiResult<Card, LinkCardApiError>> LinkCardAsResult(LinkCardRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/cards"),
            [],
            [],
            [
                new HeaderParam("Account-Id", request.AccountId),
                new HeaderParam("x-response-mode", request.XResponseMode),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Card>(),
            LinkCardApiError.Response,
            _auth.OAuth2Auth.ForScopes("write:cards"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List cards
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Pageable{T1, T2}"/> of <see cref="CardPage"/> of <see cref="Card"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListCardsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// List all the active cards associated with a Tremvik account.
    /// <para>
    ///
    /// </para>
    /// <para>
    /// Token scopes needed: <c>read:cards</c>.
    /// </para>
    /// <para>
    /// Returns one page at a time. The next page's URL is in the answer's <c>Link</c> header, as <c>&lt;url&gt;; rel="next"</c>; there is no <c>Link</c> header after the last page. The page body has no cursor: follow the link as it is.
    /// </para>
    /// </remarks>
    public Pageable<CardPage, Card> ListCards(ListCardsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecutePaged(
            LinkState.Create<CardPage>(
                _server.Default("/cards"),
                [new Param("cursor", request.Cursor), new Param("limit", request.Limit)],
                (_, headers) => headers.GetLinkHeaderUrl("Link", "next")),
            state => new ApiRequest(
                state.Url,
                [],
                state.Query,
                [new HeaderParam("Account-Id", request.AccountId)],
                HttpMethod.Get,
                EmptyBody.Instance,
                _auth.OAuth2Auth.ForScopes("read:cards")),
            response => response.Items,
            ResponseMappers.Create(JsonResponse.Create<CardPage>(), ListCardsError.Response),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List cards
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Pageable{T1, T2}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CardPage"/> of <see cref="ListCardsError"/> of <see cref="Card"/> instance.</returns>
    /// <remarks>
    /// List all the active cards associated with a Tremvik account.
    /// <para>
    ///
    /// </para>
    /// <para>
    /// Token scopes needed: <c>read:cards</c>.
    /// </para>
    /// <para>
    /// Returns one page at a time. The next page's URL is in the answer's <c>Link</c> header, as <c>&lt;url&gt;; rel="next"</c>; there is no <c>Link</c> header after the last page. The page body has no cursor: follow the link as it is.
    /// </para>
    /// </remarks>
    public Pageable<ApiResult<CardPage, ListCardsError>, Card> ListCardsAsResult(ListCardsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecutePagedResult(
            LinkState.Create<CardPage>(
                _server.Default("/cards"),
                [new Param("cursor", request.Cursor), new Param("limit", request.Limit)],
                (_, headers) => headers.GetLinkHeaderUrl("Link", "next")),
            state => new ApiRequest(
                state.Url,
                [],
                state.Query,
                [new HeaderParam("Account-Id", request.AccountId)],
                HttpMethod.Get,
                EmptyBody.Instance,
                _auth.OAuth2Auth.ForScopes("read:cards")),
            response => response.Items,
            ResponseMappers.Create(JsonResponse.Create<CardPage>(), ListCardsError.Response),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update card
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Card"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateCardApiError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Update a linked card and/or resubmit it for verification.
    /// <para>
    /// If a value is provided for CVV, a new verification ($0 authorization) will be submitted for the card. Updating the expiration
    /// date or
    /// address will update the information stored on file for the card but will not be verified.
    /// </para>
    /// <para>
    ///
    /// </para>
    /// <para>
    /// Only use this endpoint if you have provided Tremvik with a copy of your PCI attestation of compliance.
    /// </para>
    /// <para>
    /// Token scopes needed: <c>write:cards</c>.
    /// </para>
    /// <para>
    /// Limits: <c>holderName</c> is at most 26 characters (what card networks carry) and <c>billingAddress.city</c> at most 24. A longer value is refused with a <c>422</c> naming the field; shorten it before sending.
    /// </para>
    /// </remarks>
    public Task<Card> UpdateCard(UpdateCardRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/cards/{cardId}"),
            [new TemplateParam("cardId", request.CardId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Card>(),
            UpdateCardApiError.Response,
            _auth.OAuth2Auth.ForScopes("write:cards"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update card
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="Card"/> of <see cref="UpdateCardApiError"/> instance.</returns>
    /// <remarks>
    /// Update a linked card and/or resubmit it for verification.
    /// <para>
    /// If a value is provided for CVV, a new verification ($0 authorization) will be submitted for the card. Updating the expiration
    /// date or
    /// address will update the information stored on file for the card but will not be verified.
    /// </para>
    /// <para>
    ///
    /// </para>
    /// <para>
    /// Only use this endpoint if you have provided Tremvik with a copy of your PCI attestation of compliance.
    /// </para>
    /// <para>
    /// Token scopes needed: <c>write:cards</c>.
    /// </para>
    /// <para>
    /// Limits: <c>holderName</c> is at most 26 characters (what card networks carry) and <c>billingAddress.city</c> at most 24. A longer value is refused with a <c>422</c> naming the field; shorten it before sending.
    /// </para>
    /// </remarks>
    public Task<ApiResult<Card, UpdateCardApiError>> UpdateCardAsResult(UpdateCardRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/cards/{cardId}"),
            [new TemplateParam("cardId", request.CardId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Card>(),
            UpdateCardApiError.Response,
            _auth.OAuth2Auth.ForScopes("write:cards"),
            requestOptions,
            cancellationToken);
}
