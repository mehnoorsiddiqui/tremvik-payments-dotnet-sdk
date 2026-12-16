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
using TremvikPaymentsApi.Requests.FeePlans;

namespace TremvikPaymentsApi.Api;

public sealed class FeePlans
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal FeePlans(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create fee plan agreements
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="FeePlanAgreement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateFeePlanAgreementsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates the subscription of a fee plan to a merchant account. Merchants are required to accept the fee plan terms prior to activation.
    /// <para>
    /// Token scopes needed: <c>write:profile</c>.
    /// </para>
    /// </remarks>
    public Task<FeePlanAgreement> CreateFeePlanAgreements(CreateFeePlanAgreementsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/fee-plan-agreements"),
            [],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<FeePlanAgreement>(),
            CreateFeePlanAgreementsError.Response,
            _auth.OAuth2Auth.ForScopes("write:profile"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create fee plan agreements
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="FeePlanAgreement"/> of <see cref="CreateFeePlanAgreementsError"/> instance.</returns>
    /// <remarks>
    /// Creates the subscription of a fee plan to a merchant account. Merchants are required to accept the fee plan terms prior to activation.
    /// <para>
    /// Token scopes needed: <c>write:profile</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<FeePlanAgreement, CreateFeePlanAgreementsError>> CreateFeePlanAgreementsAsResult(CreateFeePlanAgreementsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/fee-plan-agreements"),
            [],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<FeePlanAgreement>(),
            CreateFeePlanAgreementsError.Response,
            _auth.OAuth2Auth.ForScopes("write:profile"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get residual
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Residual"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetResidualError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get a residual associated with an account.
    /// <para>
    /// Token scopes needed: <c>read:profile</c>.
    /// </para>
    /// </remarks>
    public Task<Residual> GetResidual(GetResidualRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/residuals/{residualId}"),
            [new TemplateParam("residualId", request.ResidualId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Residual>(),
            GetResidualError.Response,
            _auth.OAuth2Auth.ForScopes("read:profile"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get residual
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="Residual"/> of <see cref="GetResidualError"/> instance.</returns>
    /// <remarks>
    /// Get a residual associated with an account.
    /// <para>
    /// Token scopes needed: <c>read:profile</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<Residual, GetResidualError>> GetResidualAsResult(GetResidualRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/residuals/{residualId}"),
            [new TemplateParam("residualId", request.ResidualId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Residual>(),
            GetResidualError.Response,
            _auth.OAuth2Auth.ForScopes("read:profile"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List fee plan agreements
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="FeePlanAgreement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListFeePlanAgreementsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// List all fee plan agreements associated with an account.
    /// <para>
    /// Token scopes needed: <c>read:profile</c>.
    /// </para>
    /// </remarks>
    public Task<IReadOnlyList<FeePlanAgreement>> ListFeePlanAgreements(ListFeePlanAgreementsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/fee-plan-agreements"),
            [],
            [
                new Param("skip", request.Skip),
                new Param("count", request.Count),
                new Param("agreementId", request.AgreementId, SerializationFormat.Csv),
                new Param("status", request.Status, SerializationFormat.Csv),
            ],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<FeePlanAgreement>>(),
            ListFeePlanAgreementsError.Response,
            _auth.OAuth2Auth.ForScopes("read:profile"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List fee plan agreements
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="FeePlanAgreement"/> of <see cref="ListFeePlanAgreementsError"/> instance.</returns>
    /// <remarks>
    /// List all fee plan agreements associated with an account.
    /// <para>
    /// Token scopes needed: <c>read:profile</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<FeePlanAgreement>, ListFeePlanAgreementsError>> ListFeePlanAgreementsAsResult(ListFeePlanAgreementsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/fee-plan-agreements"),
            [],
            [
                new Param("skip", request.Skip),
                new Param("count", request.Count),
                new Param("agreementId", request.AgreementId, SerializationFormat.Csv),
                new Param("status", request.Status, SerializationFormat.Csv),
            ],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<FeePlanAgreement>>(),
            ListFeePlanAgreementsError.Response,
            _auth.OAuth2Auth.ForScopes("read:profile"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List fee plans
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="FeePlan"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListFeePlansError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// List all fee plans available for use by an account. This is intended to be used by an account when
    /// selecting a fee plan to apply to a connected account.
    /// <para>
    /// Token scopes needed: <c>read:profile</c>.
    /// </para>
    /// </remarks>
    public Task<IReadOnlyList<FeePlan>> ListFeePlans(ListFeePlansRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/fee-plans"),
            [],
            [new Param("planIds", request.PlanIds, SerializationFormat.Csv)],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<FeePlan>>(),
            ListFeePlansError.Response,
            _auth.OAuth2Auth.ForScopes("read:profile"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List fee plans
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="FeePlan"/> of <see cref="ListFeePlansError"/> instance.</returns>
    /// <remarks>
    /// List all fee plans available for use by an account. This is intended to be used by an account when
    /// selecting a fee plan to apply to a connected account.
    /// <para>
    /// Token scopes needed: <c>read:profile</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<FeePlan>, ListFeePlansError>> ListFeePlansAsResult(ListFeePlansRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/fee-plans"),
            [],
            [new Param("planIds", request.PlanIds, SerializationFormat.Csv)],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<FeePlan>>(),
            ListFeePlansError.Response,
            _auth.OAuth2Auth.ForScopes("read:profile"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List fee revenue
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="IncurredFee"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListFeeRevenueError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Used by a partner. Retrieve revenue generated from merchant fees.
    /// <para>
    /// Token scopes needed: <c>read:profile</c>.
    /// </para>
    /// </remarks>
    public Task<IReadOnlyList<IncurredFee>> ListFeeRevenue(ListFeeRevenueRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/fee-revenue"),
            [],
            [
                new Param("skip", request.Skip),
                new Param("count", request.Count),
                new Param("paymentId", request.PaymentId),
                new Param("disputeId", request.DisputeId),
                new Param("residualId", request.ResidualId),
                new Param("startDateTime", request.StartDateTime),
                new Param("endDateTime", request.EndDateTime),
            ],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<IncurredFee>>(),
            ListFeeRevenueError.Response,
            _auth.OAuth2Auth.ForScopes("read:profile"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List fee revenue
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="IncurredFee"/> of <see cref="ListFeeRevenueError"/> instance.</returns>
    /// <remarks>
    /// Used by a partner. Retrieve revenue generated from merchant fees.
    /// <para>
    /// Token scopes needed: <c>read:profile</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<IncurredFee>, ListFeeRevenueError>> ListFeeRevenueAsResult(ListFeeRevenueRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/fee-revenue"),
            [],
            [
                new Param("skip", request.Skip),
                new Param("count", request.Count),
                new Param("paymentId", request.PaymentId),
                new Param("disputeId", request.DisputeId),
                new Param("residualId", request.ResidualId),
                new Param("startDateTime", request.StartDateTime),
                new Param("endDateTime", request.EndDateTime),
            ],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<IncurredFee>>(),
            ListFeeRevenueError.Response,
            _auth.OAuth2Auth.ForScopes("read:profile"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List fees fetch
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="IncurredFee"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListFeesFetchError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// List fees associated with an account.
    /// <para>
    /// Token scopes needed: <c>read:payments</c>.
    /// </para>
    /// </remarks>
    public Task<IReadOnlyList<IncurredFee>> ListFeesFetch(ListFeesFetchOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/fees/search"),
            [],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyList<IncurredFee>>(),
            ListFeesFetchError.Response,
            _auth.OAuth2Auth.ForScopes("read:payments"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List fees fetch
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="IncurredFee"/> of <see cref="ListFeesFetchError"/> instance.</returns>
    /// <remarks>
    /// List fees associated with an account.
    /// <para>
    /// Token scopes needed: <c>read:payments</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<IncurredFee>, ListFeesFetchError>> ListFeesFetchAsResult(ListFeesFetchOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/fees/search"),
            [],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyList<IncurredFee>>(),
            ListFeesFetchError.Response,
            _auth.OAuth2Auth.ForScopes("read:payments"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List partner pricing agreements
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PartnerPricingAgreement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListPartnerPricingAgreementsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// List all partner pricing agreements associated with an account.
    /// <para>
    /// Token scopes needed: <c>read:profile</c>.
    /// </para>
    /// </remarks>
    public Task<IReadOnlyList<PartnerPricingAgreement>> ListPartnerPricingAgreements(ListPartnerPricingAgreementsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/partner-pricing-agreements"),
            [],
            [
                new Param("skip", request.Skip),
                new Param("count", request.Count),
                new Param("agreementId", request.AgreementId, SerializationFormat.Csv),
                new Param("status", request.Status, SerializationFormat.Csv),
            ],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PartnerPricingAgreement>>(),
            ListPartnerPricingAgreementsError.Response,
            _auth.OAuth2Auth.ForScopes("read:profile"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List partner pricing agreements
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PartnerPricingAgreement"/> of <see cref="ListPartnerPricingAgreementsError"/> instance.</returns>
    /// <remarks>
    /// List all partner pricing agreements associated with an account.
    /// <para>
    /// Token scopes needed: <c>read:profile</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<PartnerPricingAgreement>, ListPartnerPricingAgreementsError>> ListPartnerPricingAgreementsAsResult(ListPartnerPricingAgreementsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/partner-pricing-agreements"),
            [],
            [
                new Param("skip", request.Skip),
                new Param("count", request.Count),
                new Param("agreementId", request.AgreementId, SerializationFormat.Csv),
                new Param("status", request.Status, SerializationFormat.Csv),
            ],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PartnerPricingAgreement>>(),
            ListPartnerPricingAgreementsError.Response,
            _auth.OAuth2Auth.ForScopes("read:profile"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List residual fees
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="IncurredFee"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListResidualFeesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// List all fees associated with a residual.
    /// <para>
    /// Token scopes needed: <c>read:profile</c>.
    /// </para>
    /// </remarks>
    public Task<IReadOnlyList<IncurredFee>> ListResidualFees(ListResidualFeesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/residuals/{residualId}/fees"),
            [new TemplateParam("residualId", request.ResidualId)],
            [
                new Param("skip", request.Skip),
                new Param("count", request.Count),
                new Param("startDateTime", request.StartDateTime),
                new Param("endDateTime", request.EndDateTime),
            ],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<IncurredFee>>(),
            ListResidualFeesError.Response,
            _auth.OAuth2Auth.ForScopes("read:profile"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List residual fees
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="IncurredFee"/> of <see cref="ListResidualFeesError"/> instance.</returns>
    /// <remarks>
    /// List all fees associated with a residual.
    /// <para>
    /// Token scopes needed: <c>read:profile</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<IncurredFee>, ListResidualFeesError>> ListResidualFeesAsResult(ListResidualFeesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/residuals/{residualId}/fees"),
            [new TemplateParam("residualId", request.ResidualId)],
            [
                new Param("skip", request.Skip),
                new Param("count", request.Count),
                new Param("startDateTime", request.StartDateTime),
                new Param("endDateTime", request.EndDateTime),
            ],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<IncurredFee>>(),
            ListResidualFeesError.Response,
            _auth.OAuth2Auth.ForScopes("read:profile"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List residuals
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Residual"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListResidualsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// List all residuals associated with an account.
    /// <para>
    /// Token scopes needed: <c>read:profile</c>.
    /// </para>
    /// </remarks>
    public Task<IReadOnlyList<Residual>> ListResiduals(ListResidualsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/residuals"),
            [],
            [
                new Param("skip", request.Skip),
                new Param("count", request.Count),
                new Param("startDateTime", request.StartDateTime),
                new Param("endDateTime", request.EndDateTime),
            ],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Residual>>(),
            ListResidualsError.Response,
            _auth.OAuth2Auth.ForScopes("read:profile"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List residuals
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Residual"/> of <see cref="ListResidualsError"/> instance.</returns>
    /// <remarks>
    /// List all residuals associated with an account.
    /// <para>
    /// Token scopes needed: <c>read:profile</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<Residual>, ListResidualsError>> ListResidualsAsResult(ListResidualsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/residuals"),
            [],
            [
                new Param("skip", request.Skip),
                new Param("count", request.Count),
                new Param("startDateTime", request.StartDateTime),
                new Param("endDateTime", request.EndDateTime),
            ],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Residual>>(),
            ListResidualsError.Response,
            _auth.OAuth2Auth.ForScopes("read:profile"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Retrieve fees
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="IncurredFee"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RetrieveFeesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieve fees assessed to an account.
    /// <para>
    /// Token scopes needed: <c>read:payments</c>.
    /// </para>
    /// </remarks>
    public Task<IReadOnlyList<IncurredFee>> RetrieveFees(RetrieveFeesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/fees"),
            [],
            [
                new Param("paymentId", request.PaymentId),
                new Param("disputeId", request.DisputeId),
                new Param("residualId", request.ResidualId),
                new Param("startDateTime", request.StartDateTime),
                new Param("endDateTime", request.EndDateTime),
                new Param("skip", request.Skip),
                new Param("count", request.Count),
            ],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<IncurredFee>>(),
            RetrieveFeesError.Response,
            _auth.OAuth2Auth.ForScopes("read:payments"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Retrieve fees
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="IncurredFee"/> of <see cref="RetrieveFeesError"/> instance.</returns>
    /// <remarks>
    /// Retrieve fees assessed to an account.
    /// <para>
    /// Token scopes needed: <c>read:payments</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<IncurredFee>, RetrieveFeesError>> RetrieveFeesAsResult(RetrieveFeesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/fees"),
            [],
            [
                new Param("paymentId", request.PaymentId),
                new Param("disputeId", request.DisputeId),
                new Param("residualId", request.ResidualId),
                new Param("startDateTime", request.StartDateTime),
                new Param("endDateTime", request.EndDateTime),
                new Param("skip", request.Skip),
                new Param("count", request.Count),
            ],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<IncurredFee>>(),
            RetrieveFeesError.Response,
            _auth.OAuth2Auth.ForScopes("read:payments"),
            requestOptions,
            cancellationToken);
}
