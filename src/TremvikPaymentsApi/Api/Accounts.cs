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
using TremvikPaymentsApi.Requests.Accounts;

namespace TremvikPaymentsApi.Api;

public sealed class Accounts
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Accounts(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Assign account countries
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AccountCountries"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AssignAccountCountriesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Assign the countries of operation for an account.
    /// <para>
    /// This endpoint will always overwrite the previously assigned values.
    /// </para>
    /// <para>
    /// Token scopes needed: <c>write:profile</c>.
    /// </para>
    /// </remarks>
    public Task<AccountCountries> AssignAccountCountries(AssignAccountCountriesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/countries"),
            [],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AccountCountries>(),
            AssignAccountCountriesError.Response,
            _auth.OAuth2Auth.ForScopes("write:profile"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Assign account countries
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="AccountCountries"/> of <see cref="AssignAccountCountriesError"/> instance.</returns>
    /// <remarks>
    /// Assign the countries of operation for an account.
    /// <para>
    /// This endpoint will always overwrite the previously assigned values.
    /// </para>
    /// <para>
    /// Token scopes needed: <c>write:profile</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<AccountCountries, AssignAccountCountriesError>> AssignAccountCountriesAsResult(AssignAccountCountriesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/countries"),
            [],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AccountCountries>(),
            AssignAccountCountriesError.Response,
            _auth.OAuth2Auth.ForScopes("write:profile"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Connect account
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ConnectAccountError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Shares access scopes from the account specified to the caller, establishing a connection
    /// between the two accounts with the specified permissions.
    /// </remarks>
    public Task ConnectAccount(ConnectAccountRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/connections"),
            [],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            VoidResponse.Instance,
            ConnectAccountError.Response,
            _auth.OAuth2Auth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Connect account
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="VoidResponse"/> of <see cref="ConnectAccountError"/> instance.</returns>
    /// <remarks>
    /// Shares access scopes from the account specified to the caller, establishing a connection
    /// between the two accounts with the specified permissions.
    /// </remarks>
    public Task<ApiResult<VoidResponse, ConnectAccountError>> ConnectAccountAsResult(ConnectAccountRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/connections"),
            [],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            VoidResponse.Instance,
            ConnectAccountError.Response,
            _auth.OAuth2Auth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create account
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Account"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateAccountError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// You can create business or individual accounts for your users (i.e., customers, merchants) by passing the required information to Tremvik. Requirements differ per account type and requested features.
    /// <para>
    /// The <c>payments</c> feature is automatically requested for every account. If you request any feature beyond <c>payments</c> (for example, <c>disburse:ach</c>, <c>receive:card</c>), you'll need to:
    ///   + Send Tremvik the user's platform service agreement agreement acceptance. This can be done at account creation, or by patching the account using the <c>serviceAgreement</c> field.
    ///   + Fulfill the verification and vetting requirements for each requested feature. A feature isn't enabled until its requirements pass — check the feature's status to see what's still outstanding.
    /// </para>
    /// <para>
    /// If you're creating a business account, depending on the business type, you'll also need to:
    ///   + Provide business principals after creating the account.
    ///   + Patch the account to indicate that business principal ownership information is complete.
    /// </para>
    /// <para>
    /// tremvik.example/guides/accounts/requirements/identity-verification/). Note that the <c>mode</c> field (for production or sandbox) is only required when creating a Partner account. All other account requests will ignore the mode field and be set to the calling Partner account's mode.
    /// </para>
    /// <para>
    /// Token scopes needed: <c>write:accounts</c>.
    /// </para>
    /// <para>
    /// Errors (400, 404, 409, 422) come back as <c>ErrorDetails</c>.
    /// </para>
    /// </remarks>
    public Task<Account> CreateAccount(CreateAccountRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/accounts"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Account>(),
            CreateAccountError.Response,
            _auth.OAuth2Auth.ForScopes("write:accounts"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create account
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="Account"/> of <see cref="CreateAccountError"/> instance.</returns>
    /// <remarks>
    /// You can create business or individual accounts for your users (i.e., customers, merchants) by passing the required information to Tremvik. Requirements differ per account type and requested features.
    /// <para>
    /// The <c>payments</c> feature is automatically requested for every account. If you request any feature beyond <c>payments</c> (for example, <c>disburse:ach</c>, <c>receive:card</c>), you'll need to:
    ///   + Send Tremvik the user's platform service agreement agreement acceptance. This can be done at account creation, or by patching the account using the <c>serviceAgreement</c> field.
    ///   + Fulfill the verification and vetting requirements for each requested feature. A feature isn't enabled until its requirements pass — check the feature's status to see what's still outstanding.
    /// </para>
    /// <para>
    /// If you're creating a business account, depending on the business type, you'll also need to:
    ///   + Provide business principals after creating the account.
    ///   + Patch the account to indicate that business principal ownership information is complete.
    /// </para>
    /// <para>
    /// tremvik.example/guides/accounts/requirements/identity-verification/). Note that the <c>mode</c> field (for production or sandbox) is only required when creating a Partner account. All other account requests will ignore the mode field and be set to the calling Partner account's mode.
    /// </para>
    /// <para>
    /// Token scopes needed: <c>write:accounts</c>.
    /// </para>
    /// <para>
    /// Errors (400, 404, 409, 422) come back as <c>ErrorDetails</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<Account, CreateAccountError>> CreateAccountAsResult(CreateAccountRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/accounts"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Account>(),
            CreateAccountError.Response,
            _auth.OAuth2Auth.ForScopes("write:accounts"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Disconnect account
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DisconnectAccountError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// This will sever the connection between you and the account specified and it will no longer be listed as
    /// active in the list of accounts. This also means you'll only have read-only access to the account going
    /// forward for reporting purposes.
    /// <para>
    /// Token scopes needed: <c>disconnect:profile</c>.
    /// </para>
    /// <para>
    /// Errors (400, 404, 409, 422) come back as <c>ErrorDetails</c>.
    /// </para>
    /// </remarks>
    public Task DisconnectAccount(DisconnectAccountRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/accounts/{accountId}"),
            [new TemplateParam("accountId", request.AccountId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            VoidResponse.Instance,
            DisconnectAccountError.Response,
            _auth.OAuth2Auth.ForScopes("disconnect:profile"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Disconnect account
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="VoidResponse"/> of <see cref="DisconnectAccountError"/> instance.</returns>
    /// <remarks>
    /// This will sever the connection between you and the account specified and it will no longer be listed as
    /// active in the list of accounts. This also means you'll only have read-only access to the account going
    /// forward for reporting purposes.
    /// <para>
    /// Token scopes needed: <c>disconnect:profile</c>.
    /// </para>
    /// <para>
    /// Errors (400, 404, 409, 422) come back as <c>ErrorDetails</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<VoidResponse, DisconnectAccountError>> DisconnectAccountAsResult(DisconnectAccountRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/accounts/{accountId}"),
            [new TemplateParam("accountId", request.AccountId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            VoidResponse.Instance,
            DisconnectAccountError.Response,
            _auth.OAuth2Auth.ForScopes("disconnect:profile"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get account
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Account"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetAccountError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves details for the account with the specified ID.
    /// <para>
    /// Token scopes needed: <c>read:profile</c>.
    /// </para>
    /// <para>
    /// Errors (400, 404, 409, 422) come back as <c>ErrorDetails</c>.
    /// </para>
    /// </remarks>
    public Task<Account> GetAccount(GetAccountRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/accounts/{accountId}"),
            [new TemplateParam("accountId", request.AccountId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Account>(),
            GetAccountError.Response,
            _auth.OAuth2Auth.ForScopes("read:profile"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get account
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="Account"/> of <see cref="GetAccountError"/> instance.</returns>
    /// <remarks>
    /// Retrieves details for the account with the specified ID.
    /// <para>
    /// Token scopes needed: <c>read:profile</c>.
    /// </para>
    /// <para>
    /// Errors (400, 404, 409, 422) come back as <c>ErrorDetails</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<Account, GetAccountError>> GetAccountAsResult(GetAccountRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/accounts/{accountId}"),
            [new TemplateParam("accountId", request.AccountId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Account>(),
            GetAccountError.Response,
            _auth.OAuth2Auth.ForScopes("read:profile"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get account countries
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AccountCountries"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetAccountCountriesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieve the specified countries of operation for an account.
    /// <para>
    /// Token scopes needed: <c>read:profile</c>.
    /// </para>
    /// </remarks>
    public Task<AccountCountries> GetAccountCountries(GetAccountCountriesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/countries"),
            [],
            [],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AccountCountries>(),
            GetAccountCountriesError.Response,
            _auth.OAuth2Auth.ForScopes("read:profile"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get account countries
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="AccountCountries"/> of <see cref="GetAccountCountriesError"/> instance.</returns>
    /// <remarks>
    /// Retrieve the specified countries of operation for an account.
    /// <para>
    /// Token scopes needed: <c>read:profile</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<AccountCountries, GetAccountCountriesError>> GetAccountCountriesAsResult(GetAccountCountriesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/countries"),
            [],
            [],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AccountCountries>(),
            GetAccountCountriesError.Response,
            _auth.OAuth2Auth.ForScopes("read:profile"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get merchant processing agreement
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BinaryContent"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetMerchantProcessingAgreementError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieve a merchant account's processing agreement.
    /// <para>
    /// Token scopes needed: <c>read:profile</c>.
    /// </para>
    /// </remarks>
    public Task<BinaryContent> GetMerchantProcessingAgreement(GetMerchantProcessingAgreementRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/merchant-agreement"),
            [],
            [],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            BinaryResponse.Instance,
            GetMerchantProcessingAgreementError.Response,
            _auth.OAuth2Auth.ForScopes("read:profile"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get merchant processing agreement
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="BinaryContent"/> of <see cref="GetMerchantProcessingAgreementError"/> instance.</returns>
    /// <remarks>
    /// Retrieve a merchant account's processing agreement.
    /// <para>
    /// Token scopes needed: <c>read:profile</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<BinaryContent, GetMerchantProcessingAgreementError>> GetMerchantProcessingAgreementAsResult(GetMerchantProcessingAgreementRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/merchant-agreement"),
            [],
            [],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            BinaryResponse.Instance,
            GetMerchantProcessingAgreementError.Response,
            _auth.OAuth2Auth.ForScopes("read:profile"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get service agreement token
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ServiceAgreementToken"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetServiceAgreementTokenError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Generates a non-expiring token that can then be used to accept Tremvik's service agreement.
    /// <para>
    /// This token can only be generated via API. Any Tremvik account requesting the receive, disburse, purse,
    /// or card program features must accept Tremvik's service agreement, then have the generated service agreement
    /// token patched to the account.
    /// </para>
    /// </remarks>
    public Task<ServiceAgreementToken> GetServiceAgreementToken(GetServiceAgreementTokenRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/agreements/terms-token"),
            [],
            [],
            [new HeaderParam("origin", request.Origin), new HeaderParam("referer", request.Referer)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ServiceAgreementToken>(),
            GetServiceAgreementTokenError.Response,
            _auth.OAuth2Auth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get service agreement token
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ServiceAgreementToken"/> of <see cref="GetServiceAgreementTokenError"/> instance.</returns>
    /// <remarks>
    /// Generates a non-expiring token that can then be used to accept Tremvik's service agreement.
    /// <para>
    /// This token can only be generated via API. Any Tremvik account requesting the receive, disburse, purse,
    /// or card program features must accept Tremvik's service agreement, then have the generated service agreement
    /// token patched to the account.
    /// </para>
    /// </remarks>
    public Task<ApiResult<ServiceAgreementToken, GetServiceAgreementTokenError>> GetServiceAgreementTokenAsResult(GetServiceAgreementTokenRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/agreements/terms-token"),
            [],
            [],
            [new HeaderParam("origin", request.Origin), new HeaderParam("referer", request.Referer)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ServiceAgreementToken>(),
            GetServiceAgreementTokenError.Response,
            _auth.OAuth2Auth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List accounts
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Account"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListAccountsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// List or search accounts to which the caller is connected.
    /// <para>
    /// All supported query parameters are optional. If none are provided the response will include all connected accounts.
    /// Pagination is supported via the <c>skip</c> and <c>count</c> query parameters. Searching by name and email will overlap and
    /// return results based on relevance. Accounts with AccountType <c>guest</c> will not be included in the response.
    /// </para>
    /// <para>
    /// Token scopes needed: <c>read:accounts</c>.
    /// </para>
    /// <para>
    /// Errors (400, 404, 409, 422) come back as <c>ErrorDetails</c>.
    /// </para>
    /// </remarks>
    public Task<IReadOnlyList<Account>> ListAccounts(ListAccountsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/accounts"),
            [],
            [
                new Param("name", request.Name),
                new Param("email", request.Email),
                new Param("type", request.Type),
                new Param("foreignId", request.ForeignId),
                new Param("includeDisconnected", request.IncludeDisconnected),
                new Param("feature", request.Feature),
                new Param("featureStatus", request.FeatureStatus),
                new Param("skip", request.Skip),
                new Param("count", request.Count),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Account>>(),
            ListAccountsError.Response,
            _auth.OAuth2Auth.ForScopes("read:accounts"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List accounts
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Account"/> of <see cref="ListAccountsError"/> instance.</returns>
    /// <remarks>
    /// List or search accounts to which the caller is connected.
    /// <para>
    /// All supported query parameters are optional. If none are provided the response will include all connected accounts.
    /// Pagination is supported via the <c>skip</c> and <c>count</c> query parameters. Searching by name and email will overlap and
    /// return results based on relevance. Accounts with AccountType <c>guest</c> will not be included in the response.
    /// </para>
    /// <para>
    /// Token scopes needed: <c>read:accounts</c>.
    /// </para>
    /// <para>
    /// Errors (400, 404, 409, 422) come back as <c>ErrorDetails</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<Account>, ListAccountsError>> ListAccountsAsResult(ListAccountsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/accounts"),
            [],
            [
                new Param("name", request.Name),
                new Param("email", request.Email),
                new Param("type", request.Type),
                new Param("foreignId", request.ForeignId),
                new Param("includeDisconnected", request.IncludeDisconnected),
                new Param("feature", request.Feature),
                new Param("featureStatus", request.FeatureStatus),
                new Param("skip", request.Skip),
                new Param("count", request.Count),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Account>>(),
            ListAccountsError.Response,
            _auth.OAuth2Auth.ForScopes("read:accounts"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List connected accounts for account
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Account"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListConnectedAccountsForAccountError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// List or search accounts to which the caller is connected.
    /// <para>
    /// All supported query parameters are optional. If none are provided the response will include all connected accounts.
    /// Pagination is supported via the <c>skip</c> and <c>count</c> query parameters. Searching by name and email will overlap and
    /// return results based on relevance. Accounts with AccountType <c>guest</c> will not be included in the response.
    /// </para>
    /// <para>
    /// Token scopes needed: <c>read:accounts</c>.
    /// </para>
    /// </remarks>
    public Task<IReadOnlyList<Account>> ListConnectedAccountsForAccount(ListConnectedAccountsForAccountRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/connected-accounts"),
            [],
            [
                new Param("name", request.Name),
                new Param("email", request.Email),
                new Param("type", request.Type),
                new Param("foreignId", request.ForeignId),
                new Param("includeDisconnected", request.IncludeDisconnected),
                new Param("feature", request.Feature),
                new Param("featureStatus", request.FeatureStatus),
                new Param("skip", request.Skip),
                new Param("count", request.Count),
            ],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Account>>(),
            ListConnectedAccountsForAccountError.Response,
            _auth.OAuth2Auth.ForScopes("read:accounts"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List connected accounts for account
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Account"/> of <see cref="ListConnectedAccountsForAccountError"/> instance.</returns>
    /// <remarks>
    /// List or search accounts to which the caller is connected.
    /// <para>
    /// All supported query parameters are optional. If none are provided the response will include all connected accounts.
    /// Pagination is supported via the <c>skip</c> and <c>count</c> query parameters. Searching by name and email will overlap and
    /// return results based on relevance. Accounts with AccountType <c>guest</c> will not be included in the response.
    /// </para>
    /// <para>
    /// Token scopes needed: <c>read:accounts</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<Account>, ListConnectedAccountsForAccountError>> ListConnectedAccountsForAccountAsResult(ListConnectedAccountsForAccountRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/connected-accounts"),
            [],
            [
                new Param("name", request.Name),
                new Param("email", request.Email),
                new Param("type", request.Type),
                new Param("foreignId", request.ForeignId),
                new Param("includeDisconnected", request.IncludeDisconnected),
                new Param("feature", request.Feature),
                new Param("featureStatus", request.FeatureStatus),
                new Param("skip", request.Skip),
                new Param("count", request.Count),
            ],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Account>>(),
            ListConnectedAccountsForAccountError.Response,
            _auth.OAuth2Auth.ForScopes("read:accounts"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update account
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Account"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateAccountError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// When <b>can</b> profile data be updated:
    ///   + For unverified accounts, all profile data can be edited.
    ///   + During the verification process, missing or incomplete profile data can be edited.
    ///   + Verified accounts can only add missing profile data.
    /// <para>
    ///   When <b>can't</b> profile data be updated:
    ///   + Verified accounts cannot change any existing profile data.
    /// </para>
    /// <para>
    /// If you need to update information in a locked state, please contact Tremvik support.
    /// </para>
    /// <para>
    /// Token scopes needed: <c>write:profile</c>.
    /// </para>
    /// <para>
    /// Errors (400, 404, 409, 422) come back as <c>ErrorDetails</c>.
    /// </para>
    /// </remarks>
    public Task<Account> UpdateAccount(UpdateAccountRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/accounts/{accountId}"),
            [new TemplateParam("accountId", request.AccountId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Account>(),
            UpdateAccountError.Response,
            _auth.OAuth2Auth.ForScopes("write:profile"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update account
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="Account"/> of <see cref="UpdateAccountError"/> instance.</returns>
    /// <remarks>
    /// When <b>can</b> profile data be updated:
    ///   + For unverified accounts, all profile data can be edited.
    ///   + During the verification process, missing or incomplete profile data can be edited.
    ///   + Verified accounts can only add missing profile data.
    /// <para>
    ///   When <b>can't</b> profile data be updated:
    ///   + Verified accounts cannot change any existing profile data.
    /// </para>
    /// <para>
    /// If you need to update information in a locked state, please contact Tremvik support.
    /// </para>
    /// <para>
    /// Token scopes needed: <c>write:profile</c>.
    /// </para>
    /// <para>
    /// Errors (400, 404, 409, 422) come back as <c>ErrorDetails</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<Account, UpdateAccountError>> UpdateAccountAsResult(UpdateAccountRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/accounts/{accountId}"),
            [new TemplateParam("accountId", request.AccountId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Account>(),
            UpdateAccountError.Response,
            _auth.OAuth2Auth.ForScopes("write:profile"),
            requestOptions,
            cancellationToken);
}
