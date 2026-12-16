<!-- Generated file — do not edit; regenerated with the SDK. -->

# BankAccounts — operations

Accessor: `client.BankAccounts` · Source: `src/TremvikPaymentsApi/Api/BankAccounts.cs` · 12 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CompleteBankAccountVerification

- **Auth**: `options.OAuth2Auth` (scopes: `write:bank-accounts`)
- **Signature**: `CompleteBankAccountVerification(CompleteBankAccountVerificationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `BankAccountId`, `AccountId`, `Body`
- **Returns**: `BankAccountVerification`
- **Result**: `Task<ApiResult<BankAccountVerification, CompleteBankAccountVerificationError>> CompleteBankAccountVerificationAsResult(CompleteBankAccountVerificationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CompleteBankAccountVerificationError>` — **Case A (typed)**
- **Error accessors**: `TryGetGenericError([NotNullWhen(true)] out GenericError? value)` [400, 409, 422] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CompleteBankAccountVerificationRequest` | `src/TremvikPaymentsApi/Requests/BankAccounts/CompleteBankAccountVerificationRequest.cs` |
| `CompleteBankAccountVerification` | `src/TremvikPaymentsApi/Models/CompleteBankAccountVerification.cs` |
| `BankAccountVerification` | `src/TremvikPaymentsApi/Models/BankAccountVerification.cs` |
| `CompleteBankAccountVerificationError` | `src/TremvikPaymentsApi/Errors/CompleteBankAccountVerificationError.cs` |
| `GenericError` | `src/TremvikPaymentsApi/Models/GenericError.cs` |

### CompleteTrialDeposits

- **Auth**: `options.OAuth2Auth` (scopes: `write:bank-accounts`)
- **Signature**: `CompleteTrialDeposits(CompleteTrialDepositsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `BankAccountId`, `AccountId`, `Body`
- **Returns**: `CompletedTrialDeposits`
- **Result**: `Task<ApiResult<CompletedTrialDeposits, CompleteTrialDepositsError>> CompleteTrialDepositsAsResult(CompleteTrialDepositsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CompleteTrialDepositsError>` — **Case A (typed)**
- **Error accessors**: `TryGetGenericError([NotNullWhen(true)] out GenericError? value)` [400, 409] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetTrialDepositValidationError([NotNullWhen(true)] out TrialDepositValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CompleteTrialDepositsRequest` | `src/TremvikPaymentsApi/Requests/BankAccounts/CompleteTrialDepositsRequest.cs` |
| `CompleteTrialDeposits` | `src/TremvikPaymentsApi/Models/CompleteTrialDeposits.cs` |
| `CompletedTrialDeposits` | `src/TremvikPaymentsApi/Models/CompletedTrialDeposits.cs` |
| `CompleteTrialDepositsError` | `src/TremvikPaymentsApi/Errors/CompleteTrialDepositsError.cs` |
| `GenericError` | `src/TremvikPaymentsApi/Models/GenericError.cs` |
| `TrialDepositValidationError` | `src/TremvikPaymentsApi/Models/TrialDepositValidationError.cs` |

### CreateBankAccountAttestation

- **Auth**: `options.OAuth2Auth`
- **Signature**: `CreateBankAccountAttestation(CreateBankAccountAttestationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `BankAccountId`, `AccountId`, `Body`
- **Returns**: `BankAccountAttestation`
- **Result**: `Task<ApiResult<BankAccountAttestation, CreateBankAccountAttestationError>> CreateBankAccountAttestationAsResult(CreateBankAccountAttestationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateBankAccountAttestationError>` — **Case A (typed)**
- **Error accessors**: `TryGetGenericError([NotNullWhen(true)] out GenericError? value)` [400, 409] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetBankAccountAttestationValidationError([NotNullWhen(true)] out BankAccountAttestationValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateBankAccountAttestationRequest` | `src/TremvikPaymentsApi/Requests/BankAccounts/CreateBankAccountAttestationRequest.cs` |
| `CreateBankAccountAttestation` | `src/TremvikPaymentsApi/Models/CreateBankAccountAttestation.cs` |
| `BankAccountAttestation` | `src/TremvikPaymentsApi/Models/BankAccountAttestation.cs` |
| `CreateBankAccountAttestationError` | `src/TremvikPaymentsApi/Errors/CreateBankAccountAttestationError.cs` |
| `GenericError` | `src/TremvikPaymentsApi/Models/GenericError.cs` |
| `BankAccountAttestationValidationError` | `src/TremvikPaymentsApi/Models/BankAccountAttestationValidationError.cs` |

### DisableBankAccount

- **Auth**: `options.OAuth2Auth` (scopes: `write:bank-accounts`)
- **Signature**: `DisableBankAccount(DisableBankAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `BankAccountId`, `AccountId`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DisableBankAccountError>> DisableBankAccountAsResult(DisableBankAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DisableBankAccountError>` — **Case A (typed)**
- **Error accessors**: `TryGetGenericError([NotNullWhen(true)] out GenericError? value)` [400, 409] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisableBankAccountRequest` | `src/TremvikPaymentsApi/Requests/BankAccounts/DisableBankAccountRequest.cs` |
| `DisableBankAccountError` | `src/TremvikPaymentsApi/Errors/DisableBankAccountError.cs` |
| `GenericError` | `src/TremvikPaymentsApi/Models/GenericError.cs` |

### GetBankAccount

- **Auth**: `options.OAuth2Auth` (scopes: `read:bank-accounts`)
- **Signature**: `GetBankAccount(GetBankAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `BankAccountId`, `AccountId`
- **Returns**: `BankAccount`
- **Result**: `Task<ApiResult<BankAccount, GetBankAccountError>> GetBankAccountAsResult(GetBankAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetBankAccountError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetBankAccountRequest` | `src/TremvikPaymentsApi/Requests/BankAccounts/GetBankAccountRequest.cs` |
| `BankAccount` | `src/TremvikPaymentsApi/Models/BankAccount.cs` |
| `GetBankAccountError` | `src/TremvikPaymentsApi/Errors/GetBankAccountError.cs` |

### GetBankAccountAttestationEligibility

- **Auth**: `options.OAuth2Auth` (scopes: `read:bank-accounts`)
- **Signature**: `GetBankAccountAttestationEligibility(GetBankAccountAttestationEligibilityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `BankAccountId`, `AccountId`
- **Query params (wire ← C#)**: `attestedAt` ← `AttestedAt`
- **Returns**: `BankAccountAttestationEligibility`
- **Result**: `Task<ApiResult<BankAccountAttestationEligibility, GetBankAccountAttestationEligibilityError>> GetBankAccountAttestationEligibilityAsResult(GetBankAccountAttestationEligibilityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetBankAccountAttestationEligibilityError>` — **Case A (typed)**
- **Error accessors**: `TryGetGenericError([NotNullWhen(true)] out GenericError? value)` [400] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetBankAccountAttestationEligibilityRequest` | `src/TremvikPaymentsApi/Requests/BankAccounts/GetBankAccountAttestationEligibilityRequest.cs` |
| `BankAccountAttestationEligibility` | `src/TremvikPaymentsApi/Models/BankAccountAttestationEligibility.cs` |
| `GetBankAccountAttestationEligibilityError` | `src/TremvikPaymentsApi/Errors/GetBankAccountAttestationEligibilityError.cs` |
| `GenericError` | `src/TremvikPaymentsApi/Models/GenericError.cs` |

### GetBankAccountVerification

- **Auth**: `options.OAuth2Auth` (scopes: `read:bank-accounts`)
- **Signature**: `GetBankAccountVerification(GetBankAccountVerificationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `BankAccountId`, `AccountId`
- **Returns**: `BankAccountVerification`
- **Result**: `Task<ApiResult<BankAccountVerification, GetBankAccountVerificationError>> GetBankAccountVerificationAsResult(GetBankAccountVerificationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetBankAccountVerificationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetBankAccountVerificationRequest` | `src/TremvikPaymentsApi/Requests/BankAccounts/GetBankAccountVerificationRequest.cs` |
| `BankAccountVerification` | `src/TremvikPaymentsApi/Models/BankAccountVerification.cs` |
| `GetBankAccountVerificationError` | `src/TremvikPaymentsApi/Errors/GetBankAccountVerificationError.cs` |

### InitiateBankAccountVerification

- **Auth**: `options.OAuth2Auth` (scopes: `write:bank-accounts`)
- **Signature**: `InitiateBankAccountVerification(InitiateBankAccountVerificationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `BankAccountId`, `AccountId`
- **Returns**: `BankAccountVerificationCreated`
- **Result**: `Task<ApiResult<BankAccountVerificationCreated, InitiateBankAccountVerificationError>> InitiateBankAccountVerificationAsResult(InitiateBankAccountVerificationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<InitiateBankAccountVerificationError>` — **Case A (typed)**
- **Error accessors**: `TryGetGenericError([NotNullWhen(true)] out GenericError? value)` [400, 409] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `InitiateBankAccountVerificationRequest` | `src/TremvikPaymentsApi/Requests/BankAccounts/InitiateBankAccountVerificationRequest.cs` |
| `BankAccountResponseMode` | `src/TremvikPaymentsApi/Models/Enums/BankAccountResponseMode.cs` |
| `BankAccountVerificationCreated` | `src/TremvikPaymentsApi/Models/BankAccountVerificationCreated.cs` |
| `InitiateBankAccountVerificationError` | `src/TremvikPaymentsApi/Errors/InitiateBankAccountVerificationError.cs` |
| `GenericError` | `src/TremvikPaymentsApi/Models/GenericError.cs` |

### InitiateTrialDeposits

- **Auth**: `options.OAuth2Auth` (scopes: `write:bank-accounts`)
- **Signature**: `InitiateTrialDeposits(InitiateTrialDepositsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `BankAccountId`, `AccountId`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, InitiateTrialDepositsError>> InitiateTrialDepositsAsResult(InitiateTrialDepositsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<InitiateTrialDepositsError>` — **Case A (typed)**
- **Error accessors**: `TryGetGenericError([NotNullWhen(true)] out GenericError? value)` [400, 409] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `InitiateTrialDepositsRequest` | `src/TremvikPaymentsApi/Requests/BankAccounts/InitiateTrialDepositsRequest.cs` |
| `InitiateTrialDepositsError` | `src/TremvikPaymentsApi/Errors/InitiateTrialDepositsError.cs` |
| `GenericError` | `src/TremvikPaymentsApi/Models/GenericError.cs` |

### LinkBankAccount

- **Auth**: `options.OAuth2Auth` (scopes: `write:bank-accounts`)
- **Signature**: `LinkBankAccount(LinkBankAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `Body`
- **Returns**: `BankAccount`
- **Result**: `Task<ApiResult<BankAccount, LinkBankAccountError>> LinkBankAccountAsResult(LinkBankAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<LinkBankAccountError>` — **Case A (typed)**
- **Error accessors**: `TryGetGenericError([NotNullWhen(true)] out GenericError? value)` [400, 409] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetBankAccountValidationError([NotNullWhen(true)] out BankAccountValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `LinkBankAccountRequest` | `src/TremvikPaymentsApi/Requests/BankAccounts/LinkBankAccountRequest.cs` |
| `BankAccountResponseMode` | `src/TremvikPaymentsApi/Models/Enums/BankAccountResponseMode.cs` |
| `LinkBankAccount` | `src/TremvikPaymentsApi/Models/AnyOf/LinkBankAccount.cs` |
| `BankAccount` | `src/TremvikPaymentsApi/Models/BankAccount.cs` |
| `LinkBankAccountError` | `src/TremvikPaymentsApi/Errors/LinkBankAccountError.cs` |
| `GenericError` | `src/TremvikPaymentsApi/Models/GenericError.cs` |
| `BankAccountValidationError` | `src/TremvikPaymentsApi/Models/BankAccountValidationError.cs` |

### ListBankAccountAttestations

- **Auth**: `options.OAuth2Auth`
- **Signature**: `ListBankAccountAttestations(ListBankAccountAttestationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `BankAccountId`, `AccountId`
- **Returns**: `IReadOnlyList<BankAccountAttestationSummary>`
- **Result**: `Task<ApiResult<IReadOnlyList<BankAccountAttestationSummary>, ListBankAccountAttestationsError>> ListBankAccountAttestationsAsResult(ListBankAccountAttestationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListBankAccountAttestationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListBankAccountAttestationsRequest` | `src/TremvikPaymentsApi/Requests/BankAccounts/ListBankAccountAttestationsRequest.cs` |
| `BankAccountAttestationSummary` | `src/TremvikPaymentsApi/Models/BankAccountAttestationSummary.cs` |
| `ListBankAccountAttestationsError` | `src/TremvikPaymentsApi/Errors/ListBankAccountAttestationsError.cs` |

### ListBankAccounts

- **Auth**: `options.OAuth2Auth` (scopes: `read:bank-accounts`)
- **Signature**: `ListBankAccounts(ListBankAccountsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`
- **Returns**: `IReadOnlyList<BankAccount>`
- **Result**: `Task<ApiResult<IReadOnlyList<BankAccount>, ListBankAccountsError>> ListBankAccountsAsResult(ListBankAccountsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListBankAccountsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListBankAccountsRequest` | `src/TremvikPaymentsApi/Requests/BankAccounts/ListBankAccountsRequest.cs` |
| `BankAccount` | `src/TremvikPaymentsApi/Models/BankAccount.cs` |
| `ListBankAccountsError` | `src/TremvikPaymentsApi/Errors/ListBankAccountsError.cs` |

