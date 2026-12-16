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
using TremvikPaymentsApi.Core.Request;
using TremvikPaymentsApi.Core.Response;
using TremvikPaymentsApi.Errors;
using TremvikPaymentsApi.Models;
using TremvikPaymentsApi.Requests.BankAccounts;

namespace TremvikPaymentsApi.Api;

public sealed class BankAccounts
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal BankAccounts(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Complete bank account verification
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BankAccountVerification"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CompleteBankAccountVerificationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Finalize the instant trial-deposit verification by submitting the verification code displayed in the user's bank account.
    /// <para>
    /// Upon successful verification, the bank account status will be updated to <c>verified</c> and eligible for ACH debit transactions.
    /// </para>
    /// <para>
    /// The following formats are accepted:
    /// - <c>MV0000</c>
    /// - <c>mv0000</c>
    /// - <c>0000</c>
    /// </para>
    /// <para>
    /// Token scopes needed: <c>write:bank-accounts</c>.
    /// </para>
    /// </remarks>
    public Task<BankAccountVerification> CompleteBankAccountVerification(CompleteBankAccountVerificationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/bank-accounts/{bankAccountId}/verify"),
            [new TemplateParam("bankAccountId", request.BankAccountId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BankAccountVerification>(),
            CompleteBankAccountVerificationError.Response,
            _auth.OAuth2Auth.ForScopes("write:bank-accounts"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Complete bank account verification
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="BankAccountVerification"/> of <see cref="CompleteBankAccountVerificationError"/> instance.</returns>
    /// <remarks>
    /// Finalize the instant trial-deposit verification by submitting the verification code displayed in the user's bank account.
    /// <para>
    /// Upon successful verification, the bank account status will be updated to <c>verified</c> and eligible for ACH debit transactions.
    /// </para>
    /// <para>
    /// The following formats are accepted:
    /// - <c>MV0000</c>
    /// - <c>mv0000</c>
    /// - <c>0000</c>
    /// </para>
    /// <para>
    /// Token scopes needed: <c>write:bank-accounts</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<BankAccountVerification, CompleteBankAccountVerificationError>> CompleteBankAccountVerificationAsResult(CompleteBankAccountVerificationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/bank-accounts/{bankAccountId}/verify"),
            [new TemplateParam("bankAccountId", request.BankAccountId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BankAccountVerification>(),
            CompleteBankAccountVerificationError.Response,
            _auth.OAuth2Auth.ForScopes("write:bank-accounts"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Complete trial deposits
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CompletedTrialDeposits"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CompleteTrialDepositsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Complete the trial-deposit validation process by passing the amounts of the two payments within three tries.
    /// <para>
    /// Token scopes needed: <c>write:bank-accounts</c>.
    /// </para>
    /// </remarks>
    public Task<CompletedTrialDeposits> CompleteTrialDeposits(CompleteTrialDepositsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/bank-accounts/{bankAccountId}/trial-deposits/confirm"),
            [new TemplateParam("bankAccountId", request.BankAccountId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CompletedTrialDeposits>(),
            CompleteTrialDepositsError.Response,
            _auth.OAuth2Auth.ForScopes("write:bank-accounts"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Complete trial deposits
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CompletedTrialDeposits"/> of <see cref="CompleteTrialDepositsError"/> instance.</returns>
    /// <remarks>
    /// Complete the trial-deposit validation process by passing the amounts of the two payments within three tries.
    /// <para>
    /// Token scopes needed: <c>write:bank-accounts</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<CompletedTrialDeposits, CompleteTrialDepositsError>> CompleteTrialDepositsAsResult(CompleteTrialDepositsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/bank-accounts/{bankAccountId}/trial-deposits/confirm"),
            [new TemplateParam("bankAccountId", request.BankAccountId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CompletedTrialDeposits>(),
            CompleteTrialDepositsError.Response,
            _auth.OAuth2Auth.ForScopes("write:bank-accounts"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create bank account attestation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BankAccountAttestation"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateBankAccountAttestationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Submit a new authorization attestation for a bank account in an <c>errored</c> status due to an R29 ACH return (<c>Corporate Customer Advises Not Authorized</c>).
    /// <para>
    ///   After obtaining new authorization from the receiver, submit an attestation with the date the authorization was obtained and a brief description of how the authorization was obtained. If the attestation is accepted, the bank account transitions from <c>errored</c> to <c>verified</c>.
    /// </para>
    /// <para>
    ///   Constraints
    /// </para>
    /// <list type="bullet">
    ///   <item><description>The bank account's current errored status must be the result of an R29 return.</description></item>
    ///   <item><description><c>attestedAt</c> must be on or after the date of the bank account's most recent R29 return and cannot be a future date.</description></item>
    ///   <item><description>Only one attestation may be submitted for a bank account. Use the Get attestation eligibility endpoint to confirm eligibility before submitting an attestation.</description></item>
    /// </list>
    /// <para>
    ///   This endpoint is available only to allowlisted partners. Contact Tremvik Support for more information.
    /// </para>
    /// </remarks>
    public Task<BankAccountAttestation> CreateBankAccountAttestation(CreateBankAccountAttestationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/bank-accounts/{bankAccountId}/attestations"),
            [new TemplateParam("bankAccountId", request.BankAccountId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BankAccountAttestation>(),
            CreateBankAccountAttestationError.Response,
            _auth.OAuth2Auth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create bank account attestation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="BankAccountAttestation"/> of <see cref="CreateBankAccountAttestationError"/> instance.</returns>
    /// <remarks>
    /// Submit a new authorization attestation for a bank account in an <c>errored</c> status due to an R29 ACH return (<c>Corporate Customer Advises Not Authorized</c>).
    /// <para>
    ///   After obtaining new authorization from the receiver, submit an attestation with the date the authorization was obtained and a brief description of how the authorization was obtained. If the attestation is accepted, the bank account transitions from <c>errored</c> to <c>verified</c>.
    /// </para>
    /// <para>
    ///   Constraints
    /// </para>
    /// <list type="bullet">
    ///   <item><description>The bank account's current errored status must be the result of an R29 return.</description></item>
    ///   <item><description><c>attestedAt</c> must be on or after the date of the bank account's most recent R29 return and cannot be a future date.</description></item>
    ///   <item><description>Only one attestation may be submitted for a bank account. Use the Get attestation eligibility endpoint to confirm eligibility before submitting an attestation.</description></item>
    /// </list>
    /// <para>
    ///   This endpoint is available only to allowlisted partners. Contact Tremvik Support for more information.
    /// </para>
    /// </remarks>
    public Task<ApiResult<BankAccountAttestation, CreateBankAccountAttestationError>> CreateBankAccountAttestationAsResult(CreateBankAccountAttestationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/bank-accounts/{bankAccountId}/attestations"),
            [new TemplateParam("bankAccountId", request.BankAccountId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BankAccountAttestation>(),
            CreateBankAccountAttestationError.Response,
            _auth.OAuth2Auth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Disable bank account
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DisableBankAccountError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Discontinue using a specified bank account linked to a Tremvik account.
    /// <para>
    /// Token scopes needed: <c>write:bank-accounts</c>.
    /// </para>
    /// </remarks>
    public Task DisableBankAccount(DisableBankAccountRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/bank-accounts/{bankAccountId}"),
            [new TemplateParam("bankAccountId", request.BankAccountId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            VoidResponse.Instance,
            DisableBankAccountError.Response,
            _auth.OAuth2Auth.ForScopes("write:bank-accounts"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Disable bank account
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="VoidResponse"/> of <see cref="DisableBankAccountError"/> instance.</returns>
    /// <remarks>
    /// Discontinue using a specified bank account linked to a Tremvik account.
    /// <para>
    /// Token scopes needed: <c>write:bank-accounts</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<VoidResponse, DisableBankAccountError>> DisableBankAccountAsResult(DisableBankAccountRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/bank-accounts/{bankAccountId}"),
            [new TemplateParam("bankAccountId", request.BankAccountId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            VoidResponse.Instance,
            DisableBankAccountError.Response,
            _auth.OAuth2Auth.ForScopes("write:bank-accounts"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get bank account
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BankAccount"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetBankAccountError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieve bank account details (i.e. routing number or account type) associated with a specific Tremvik account.
    /// <para>
    ///
    /// </para>
    /// <para>
    /// Token scopes needed: <c>read:bank-accounts</c>.
    /// </para>
    /// </remarks>
    public Task<BankAccount> GetBankAccount(GetBankAccountRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/bank-accounts/{bankAccountId}"),
            [new TemplateParam("bankAccountId", request.BankAccountId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<BankAccount>(),
            GetBankAccountError.Response,
            _auth.OAuth2Auth.ForScopes("read:bank-accounts"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get bank account
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="BankAccount"/> of <see cref="GetBankAccountError"/> instance.</returns>
    /// <remarks>
    /// Retrieve bank account details (i.e. routing number or account type) associated with a specific Tremvik account.
    /// <para>
    ///
    /// </para>
    /// <para>
    /// Token scopes needed: <c>read:bank-accounts</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<BankAccount, GetBankAccountError>> GetBankAccountAsResult(GetBankAccountRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/bank-accounts/{bankAccountId}"),
            [new TemplateParam("bankAccountId", request.BankAccountId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<BankAccount>(),
            GetBankAccountError.Response,
            _auth.OAuth2Auth.ForScopes("read:bank-accounts"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get bank account attestation eligibility
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BankAccountAttestationEligibility"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetBankAccountAttestationEligibilityError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Check whether a bank account is currently eligible for a new authorization attestation without submitting one.
    /// <list type="bullet">
    ///   <item><description><c>enabled</c> indicates whether the calling account has access to the attestations feature. If <c>enabled</c> is <c>false</c>, <c>eligible</c> is always <c>false</c>.</description></item>
    ///   <item><description>When <c>enabled</c> is <c>true</c>, <c>eligible</c> indicates whether the bank account currently meets the eligibility requirements for a new attestation: the bank account must be <c>errored</c> due to an R29 return, with no prior attestations.</description></item>
    /// </list>
    /// <para>
    /// This endpoint always returns <c>200</c>, including when the bank account is not eligible. Check the <c>eligible</c> field to determine eligibility.
    /// </para>
    /// <para>
    /// Token scopes needed: <c>read:bank-accounts</c>.
    /// </para>
    /// </remarks>
    public Task<BankAccountAttestationEligibility> GetBankAccountAttestationEligibility(GetBankAccountAttestationEligibilityRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/bank-accounts/{bankAccountId}/attestations-eligibility"),
            [new TemplateParam("bankAccountId", request.BankAccountId)],
            [new Param("attestedAt", request.AttestedAt?.ToDate())],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<BankAccountAttestationEligibility>(),
            GetBankAccountAttestationEligibilityError.Response,
            _auth.OAuth2Auth.ForScopes("read:bank-accounts"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get bank account attestation eligibility
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="BankAccountAttestationEligibility"/> of <see cref="GetBankAccountAttestationEligibilityError"/> instance.</returns>
    /// <remarks>
    /// Check whether a bank account is currently eligible for a new authorization attestation without submitting one.
    /// <list type="bullet">
    ///   <item><description><c>enabled</c> indicates whether the calling account has access to the attestations feature. If <c>enabled</c> is <c>false</c>, <c>eligible</c> is always <c>false</c>.</description></item>
    ///   <item><description>When <c>enabled</c> is <c>true</c>, <c>eligible</c> indicates whether the bank account currently meets the eligibility requirements for a new attestation: the bank account must be <c>errored</c> due to an R29 return, with no prior attestations.</description></item>
    /// </list>
    /// <para>
    /// This endpoint always returns <c>200</c>, including when the bank account is not eligible. Check the <c>eligible</c> field to determine eligibility.
    /// </para>
    /// <para>
    /// Token scopes needed: <c>read:bank-accounts</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<BankAccountAttestationEligibility, GetBankAccountAttestationEligibilityError>> GetBankAccountAttestationEligibilityAsResult(GetBankAccountAttestationEligibilityRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/bank-accounts/{bankAccountId}/attestations-eligibility"),
            [new TemplateParam("bankAccountId", request.BankAccountId)],
            [new Param("attestedAt", request.AttestedAt?.ToDate())],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<BankAccountAttestationEligibility>(),
            GetBankAccountAttestationEligibilityError.Response,
            _auth.OAuth2Auth.ForScopes("read:bank-accounts"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get bank account verification
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BankAccountVerification"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetBankAccountVerificationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieve the current status and details of an instant verification, including whether the verification method was instant (Realtime or FedNow) or same-day
    /// ACH. This helps track the verification process in real-time and provides details in case of exceptions.
    /// <para>
    /// The status will indicate the following:
    /// </para>
    /// <list type="bullet">
    ///   <item><description><c>new</c>: Verification initiated, credit pending to the payment network</description></item>
    ///   <item><description><c>sent-credit</c>: Credit sent, available for verification</description></item>
    ///   <item><description><c>failed</c>: Verification failed, description provided, user needs to add a new bank account</description></item>
    ///   <item><description><c>expired</c>: Verification expired after 14 days, initiate another verification</description></item>
    ///   <item><description><c>max-attempts-exceeded</c>: Five incorrect code attempts exhausted, initiate another verification</description></item>
    /// </list>
    /// <para>
    /// Token scopes needed: <c>read:bank-accounts</c>.
    /// </para>
    /// </remarks>
    public Task<BankAccountVerification> GetBankAccountVerification(GetBankAccountVerificationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/bank-accounts/{bankAccountId}/verify"),
            [new TemplateParam("bankAccountId", request.BankAccountId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<BankAccountVerification>(),
            GetBankAccountVerificationError.Response,
            _auth.OAuth2Auth.ForScopes("read:bank-accounts"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get bank account verification
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="BankAccountVerification"/> of <see cref="GetBankAccountVerificationError"/> instance.</returns>
    /// <remarks>
    /// Retrieve the current status and details of an instant verification, including whether the verification method was instant (Realtime or FedNow) or same-day
    /// ACH. This helps track the verification process in real-time and provides details in case of exceptions.
    /// <para>
    /// The status will indicate the following:
    /// </para>
    /// <list type="bullet">
    ///   <item><description><c>new</c>: Verification initiated, credit pending to the payment network</description></item>
    ///   <item><description><c>sent-credit</c>: Credit sent, available for verification</description></item>
    ///   <item><description><c>failed</c>: Verification failed, description provided, user needs to add a new bank account</description></item>
    ///   <item><description><c>expired</c>: Verification expired after 14 days, initiate another verification</description></item>
    ///   <item><description><c>max-attempts-exceeded</c>: Five incorrect code attempts exhausted, initiate another verification</description></item>
    /// </list>
    /// <para>
    /// Token scopes needed: <c>read:bank-accounts</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<BankAccountVerification, GetBankAccountVerificationError>> GetBankAccountVerificationAsResult(GetBankAccountVerificationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/bank-accounts/{bankAccountId}/verify"),
            [new TemplateParam("bankAccountId", request.BankAccountId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<BankAccountVerification>(),
            GetBankAccountVerificationError.Response,
            _auth.OAuth2Auth.ForScopes("read:bank-accounts"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Initiate bank account verification
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BankAccountVerificationCreated"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="InitiateBankAccountVerificationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Instant trial-deposit verification offers a quick and efficient way to verify bank account ownership.
    /// <para>
    /// Send a $0.01 credit with a unique verification code via Realtime, FedNow, or same-day ACH, depending on the receiving bank's features. This
    /// feature provides a faster alternative to traditional methods, allowing verification in a single session.
    /// </para>
    /// <para>
    /// It is recommended to use the <c>X-Response-Mode: network-response</c> header to synchronously receive the outcome of the instant credit in the
    ///   response payload.
    /// </para>
    /// <para>
    /// Possible verification methods:
    ///   - <c>instant</c>: Real-time verification credit sent via Realtime or FedNow
    ///   - <c>ach</c>: Verification credit sent via same-day ACH
    /// </para>
    /// <para>
    /// Possible statuses:
    ///   - <c>new</c>: Verification initiated, credit pending
    ///   - <c>sent-credit</c>: Credit sent, available for verification in the external bank account
    ///   - <c>failed</c>: Verification failed due to credit rejection/return, details in <c>exceptionDetails</c>
    /// </para>
    /// <para>
    /// Token scopes needed: <c>write:bank-accounts</c>.
    /// </para>
    /// </remarks>
    public Task<BankAccountVerificationCreated> InitiateBankAccountVerification(InitiateBankAccountVerificationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/bank-accounts/{bankAccountId}/verify"),
            [new TemplateParam("bankAccountId", request.BankAccountId)],
            [],
            [
                new HeaderParam("Account-Id", request.AccountId),
                new HeaderParam("x-response-mode", request.XResponseMode),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<BankAccountVerificationCreated>(),
            InitiateBankAccountVerificationError.Response,
            _auth.OAuth2Auth.ForScopes("write:bank-accounts"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Initiate bank account verification
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="BankAccountVerificationCreated"/> of <see cref="InitiateBankAccountVerificationError"/> instance.</returns>
    /// <remarks>
    /// Instant trial-deposit verification offers a quick and efficient way to verify bank account ownership.
    /// <para>
    /// Send a $0.01 credit with a unique verification code via Realtime, FedNow, or same-day ACH, depending on the receiving bank's features. This
    /// feature provides a faster alternative to traditional methods, allowing verification in a single session.
    /// </para>
    /// <para>
    /// It is recommended to use the <c>X-Response-Mode: network-response</c> header to synchronously receive the outcome of the instant credit in the
    ///   response payload.
    /// </para>
    /// <para>
    /// Possible verification methods:
    ///   - <c>instant</c>: Real-time verification credit sent via Realtime or FedNow
    ///   - <c>ach</c>: Verification credit sent via same-day ACH
    /// </para>
    /// <para>
    /// Possible statuses:
    ///   - <c>new</c>: Verification initiated, credit pending
    ///   - <c>sent-credit</c>: Credit sent, available for verification in the external bank account
    ///   - <c>failed</c>: Verification failed due to credit rejection/return, details in <c>exceptionDetails</c>
    /// </para>
    /// <para>
    /// Token scopes needed: <c>write:bank-accounts</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<BankAccountVerificationCreated, InitiateBankAccountVerificationError>> InitiateBankAccountVerificationAsResult(InitiateBankAccountVerificationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/bank-accounts/{bankAccountId}/verify"),
            [new TemplateParam("bankAccountId", request.BankAccountId)],
            [],
            [
                new HeaderParam("Account-Id", request.AccountId),
                new HeaderParam("x-response-mode", request.XResponseMode),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<BankAccountVerificationCreated>(),
            InitiateBankAccountVerificationError.Response,
            _auth.OAuth2Auth.ForScopes("write:bank-accounts"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Initiate trial deposits
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="InitiateTrialDepositsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Trial-deposits help confirm bank account ownership, helping reduce fraud and the risk of unauthorized activity.
    /// Use this method to initiate the trial-deposit verification, sending two small credit payments to the bank account
    /// you want to confirm.
    /// <para>
    /// If you request trial-deposits before 4:15PM ET, they will appear that same day. If you request trial-deposits any
    /// time after 4:15PM ET, they will appear the next banking day. When the two credits are initiated, Tremvik simultaneously
    /// initiates a debit to recoup the trial-deposits.
    /// </para>
    /// <para>
    /// Trial-deposits initiated for a <c>sandbox</c> bank account will always be <c>$0.00</c> / <c>$0.00</c> and instantly verifiable once initiated.
    /// </para>
    /// <para>
    /// You can simulate trial-deposit verification in test mode.
    /// </para>
    /// <para>
    /// Token scopes needed: <c>write:bank-accounts</c>.
    /// </para>
    /// </remarks>
    public Task InitiateTrialDeposits(InitiateTrialDepositsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/bank-accounts/{bankAccountId}/trial-deposits"),
            [new TemplateParam("bankAccountId", request.BankAccountId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            VoidResponse.Instance,
            InitiateTrialDepositsError.Response,
            _auth.OAuth2Auth.ForScopes("write:bank-accounts"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Initiate trial deposits
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="VoidResponse"/> of <see cref="InitiateTrialDepositsError"/> instance.</returns>
    /// <remarks>
    /// Trial-deposits help confirm bank account ownership, helping reduce fraud and the risk of unauthorized activity.
    /// Use this method to initiate the trial-deposit verification, sending two small credit payments to the bank account
    /// you want to confirm.
    /// <para>
    /// If you request trial-deposits before 4:15PM ET, they will appear that same day. If you request trial-deposits any
    /// time after 4:15PM ET, they will appear the next banking day. When the two credits are initiated, Tremvik simultaneously
    /// initiates a debit to recoup the trial-deposits.
    /// </para>
    /// <para>
    /// Trial-deposits initiated for a <c>sandbox</c> bank account will always be <c>$0.00</c> / <c>$0.00</c> and instantly verifiable once initiated.
    /// </para>
    /// <para>
    /// You can simulate trial-deposit verification in test mode.
    /// </para>
    /// <para>
    /// Token scopes needed: <c>write:bank-accounts</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<VoidResponse, InitiateTrialDepositsError>> InitiateTrialDepositsAsResult(InitiateTrialDepositsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/bank-accounts/{bankAccountId}/trial-deposits"),
            [new TemplateParam("bankAccountId", request.BankAccountId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            VoidResponse.Instance,
            InitiateTrialDepositsError.Response,
            _auth.OAuth2Auth.ForScopes("write:bank-accounts"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Link bank account
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BankAccount"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="LinkBankAccountError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Link a bank account to an existing Tremvik account.
    /// <para>
    /// It is strongly recommended that callers include the <c>X-Response-Mode</c> header, set to <c>payment-method</c>, if the newly linked
    /// bank account is intended to be used right away. If this header is not included, the caller will need to poll the List Payment
    /// Methods
    /// endpoint to wait for the new payment methods to be available for use.
    /// </para>
    /// <para>
    /// Token scopes needed: <c>write:bank-accounts</c>.
    /// </para>
    /// </remarks>
    public Task<BankAccount> LinkBankAccount(LinkBankAccountRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/bank-accounts"),
            [],
            [],
            [
                new HeaderParam("Account-Id", request.AccountId),
                new HeaderParam("x-response-mode", request.XResponseMode),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BankAccount>(),
            LinkBankAccountError.Response,
            _auth.OAuth2Auth.ForScopes("write:bank-accounts"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Link bank account
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="BankAccount"/> of <see cref="LinkBankAccountError"/> instance.</returns>
    /// <remarks>
    /// Link a bank account to an existing Tremvik account.
    /// <para>
    /// It is strongly recommended that callers include the <c>X-Response-Mode</c> header, set to <c>payment-method</c>, if the newly linked
    /// bank account is intended to be used right away. If this header is not included, the caller will need to poll the List Payment
    /// Methods
    /// endpoint to wait for the new payment methods to be available for use.
    /// </para>
    /// <para>
    /// Token scopes needed: <c>write:bank-accounts</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<BankAccount, LinkBankAccountError>> LinkBankAccountAsResult(LinkBankAccountRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/bank-accounts"),
            [],
            [],
            [
                new HeaderParam("Account-Id", request.AccountId),
                new HeaderParam("x-response-mode", request.XResponseMode),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BankAccount>(),
            LinkBankAccountError.Response,
            _auth.OAuth2Auth.ForScopes("write:bank-accounts"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List bank account attestations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BankAccountAttestationSummary"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListBankAccountAttestationsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// List the attestations submitted for a bank account.
    /// </remarks>
    public Task<IReadOnlyList<BankAccountAttestationSummary>> ListBankAccountAttestations(ListBankAccountAttestationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/bank-accounts/{bankAccountId}/attestations"),
            [new TemplateParam("bankAccountId", request.BankAccountId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BankAccountAttestationSummary>>(),
            ListBankAccountAttestationsError.Response,
            _auth.OAuth2Auth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List bank account attestations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BankAccountAttestationSummary"/> of <see cref="ListBankAccountAttestationsError"/> instance.</returns>
    /// <remarks>
    /// List the attestations submitted for a bank account.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<BankAccountAttestationSummary>, ListBankAccountAttestationsError>> ListBankAccountAttestationsAsResult(ListBankAccountAttestationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/bank-accounts/{bankAccountId}/attestations"),
            [new TemplateParam("bankAccountId", request.BankAccountId)],
            [],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BankAccountAttestationSummary>>(),
            ListBankAccountAttestationsError.Response,
            _auth.OAuth2Auth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List bank accounts
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BankAccount"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListBankAccountsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// List all the bank accounts associated with a particular Tremvik account.
    /// <para>
    ///
    /// </para>
    /// <para>
    /// Token scopes needed: <c>read:bank-accounts</c>.
    /// </para>
    /// </remarks>
    public Task<IReadOnlyList<BankAccount>> ListBankAccounts(ListBankAccountsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/bank-accounts"),
            [],
            [],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BankAccount>>(),
            ListBankAccountsError.Response,
            _auth.OAuth2Auth.ForScopes("read:bank-accounts"),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List bank accounts
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BankAccount"/> of <see cref="ListBankAccountsError"/> instance.</returns>
    /// <remarks>
    /// List all the bank accounts associated with a particular Tremvik account.
    /// <para>
    ///
    /// </para>
    /// <para>
    /// Token scopes needed: <c>read:bank-accounts</c>.
    /// </para>
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<BankAccount>, ListBankAccountsError>> ListBankAccountsAsResult(ListBankAccountsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/bank-accounts"),
            [],
            [],
            [new HeaderParam("Account-Id", request.AccountId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BankAccount>>(),
            ListBankAccountsError.Response,
            _auth.OAuth2Auth.ForScopes("read:bank-accounts"),
            requestOptions,
            cancellationToken);
}
