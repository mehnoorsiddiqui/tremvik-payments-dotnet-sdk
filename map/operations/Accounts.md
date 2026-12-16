<!-- Generated file — do not edit; regenerated with the SDK. -->

# Accounts — operations

Accessor: `client.Accounts` · Source: `src/TremvikPaymentsApi/Api/Accounts.cs` · 11 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AssignAccountCountries

- **Auth**: `options.OAuth2Auth` (scopes: `write:profile`)
- **Signature**: `AssignAccountCountries(AssignAccountCountriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `Body`
- **Returns**: `AccountCountries`
- **Result**: `Task<ApiResult<AccountCountries, AssignAccountCountriesError>> AssignAccountCountriesAsResult(AssignAccountCountriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AssignAccountCountriesError>` — **Case A (typed)**
- **Error accessors**: `TryGetGenericError([NotNullWhen(true)] out GenericError? value)` [400, 409] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetAssignCountriesError([NotNullWhen(true)] out AssignCountriesError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AssignAccountCountriesRequest` | `src/TremvikPaymentsApi/Requests/Accounts/AssignAccountCountriesRequest.cs` |
| `AccountCountries` | `src/TremvikPaymentsApi/Models/AccountCountries.cs` |
| `AssignAccountCountriesError` | `src/TremvikPaymentsApi/Errors/AssignAccountCountriesError.cs` |
| `GenericError` | `src/TremvikPaymentsApi/Models/GenericError.cs` |
| `AssignCountriesError` | `src/TremvikPaymentsApi/Models/AssignCountriesError.cs` |

### ConnectAccount

- **Auth**: `options.OAuth2Auth`
- **Signature**: `ConnectAccount(ConnectAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ConnectAccountError>> ConnectAccountAsResult(ConnectAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ConnectAccountError>` — **Case A (typed)**
- **Error accessors**: `TryGetGenericError([NotNullWhen(true)] out GenericError? value)` [400, 409] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetConnectAccountRequestValidationError([NotNullWhen(true)] out ConnectAccountRequestValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ConnectAccountRequest` | `src/TremvikPaymentsApi/Requests/Accounts/ConnectAccountRequest.cs` |
| `ShareScopes` | `src/TremvikPaymentsApi/Models/ShareScopes.cs` |
| `ConnectAccountError` | `src/TremvikPaymentsApi/Errors/ConnectAccountError.cs` |
| `GenericError` | `src/TremvikPaymentsApi/Models/GenericError.cs` |
| `ConnectAccountRequestValidationError` | `src/TremvikPaymentsApi/Models/ConnectAccountRequestValidationError.cs` |

### CreateAccount

- **Auth**: `options.OAuth2Auth` (scopes: `write:accounts`)
- **Signature**: `CreateAccount(CreateAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `Account`
- **Result**: `Task<ApiResult<Account, CreateAccountError>> CreateAccountAsResult(CreateAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateAccountError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorDetails([NotNullWhen(true)] out ErrorDetails? value)` [400, 404, 409, 422] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateAccountRequest` | `src/TremvikPaymentsApi/Requests/Accounts/CreateAccountRequest.cs` |
| `CreateAccount` | `src/TremvikPaymentsApi/Models/CreateAccount.cs` |
| `Account` | `src/TremvikPaymentsApi/Models/Account.cs` |
| `CreateAccountError` | `src/TremvikPaymentsApi/Errors/CreateAccountError.cs` |
| `ErrorDetails` | `src/TremvikPaymentsApi/Models/ErrorDetails.cs` |

### DisconnectAccount

- **Auth**: `options.OAuth2Auth` (scopes: `disconnect:profile`)
- **Signature**: `DisconnectAccount(DisconnectAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DisconnectAccountError>> DisconnectAccountAsResult(DisconnectAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DisconnectAccountError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorDetails([NotNullWhen(true)] out ErrorDetails? value)` [400, 404, 409, 422] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisconnectAccountRequest` | `src/TremvikPaymentsApi/Requests/Accounts/DisconnectAccountRequest.cs` |
| `DisconnectAccountError` | `src/TremvikPaymentsApi/Errors/DisconnectAccountError.cs` |
| `ErrorDetails` | `src/TremvikPaymentsApi/Models/ErrorDetails.cs` |

### GetAccount

- **Auth**: `options.OAuth2Auth` (scopes: `read:profile`)
- **Signature**: `GetAccount(GetAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`
- **Returns**: `Account`
- **Result**: `Task<ApiResult<Account, GetAccountError>> GetAccountAsResult(GetAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetAccountError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorDetails([NotNullWhen(true)] out ErrorDetails? value)` [400, 404, 409, 422] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAccountRequest` | `src/TremvikPaymentsApi/Requests/Accounts/GetAccountRequest.cs` |
| `Account` | `src/TremvikPaymentsApi/Models/Account.cs` |
| `GetAccountError` | `src/TremvikPaymentsApi/Errors/GetAccountError.cs` |
| `ErrorDetails` | `src/TremvikPaymentsApi/Models/ErrorDetails.cs` |

### GetAccountCountries

- **Auth**: `options.OAuth2Auth` (scopes: `read:profile`)
- **Signature**: `GetAccountCountries(GetAccountCountriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`
- **Returns**: `AccountCountries`
- **Result**: `Task<ApiResult<AccountCountries, GetAccountCountriesError>> GetAccountCountriesAsResult(GetAccountCountriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetAccountCountriesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAccountCountriesRequest` | `src/TremvikPaymentsApi/Requests/Accounts/GetAccountCountriesRequest.cs` |
| `AccountCountries` | `src/TremvikPaymentsApi/Models/AccountCountries.cs` |
| `GetAccountCountriesError` | `src/TremvikPaymentsApi/Errors/GetAccountCountriesError.cs` |

### GetMerchantProcessingAgreement

- **Auth**: `options.OAuth2Auth` (scopes: `read:profile`)
- **Signature**: `GetMerchantProcessingAgreement(GetMerchantProcessingAgreementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`
- **Returns**: `BinaryContent`
- **Result**: `Task<ApiResult<BinaryContent, GetMerchantProcessingAgreementError>> GetMerchantProcessingAgreementAsResult(GetMerchantProcessingAgreementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetMerchantProcessingAgreementError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetMerchantProcessingAgreementRequest` | `src/TremvikPaymentsApi/Requests/Accounts/GetMerchantProcessingAgreementRequest.cs` |
| `GetMerchantProcessingAgreementError` | `src/TremvikPaymentsApi/Errors/GetMerchantProcessingAgreementError.cs` |

### GetServiceAgreementToken

- **Auth**: `options.OAuth2Auth`
- **Signature**: `GetServiceAgreementToken(GetServiceAgreementTokenRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ServiceAgreementToken`
- **Result**: `Task<ApiResult<ServiceAgreementToken, GetServiceAgreementTokenError>> GetServiceAgreementTokenAsResult(GetServiceAgreementTokenRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetServiceAgreementTokenError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetServiceAgreementTokenRequest` | `src/TremvikPaymentsApi/Requests/Accounts/GetServiceAgreementTokenRequest.cs` |
| `ServiceAgreementToken` | `src/TremvikPaymentsApi/Models/ServiceAgreementToken.cs` |
| `GetServiceAgreementTokenError` | `src/TremvikPaymentsApi/Errors/GetServiceAgreementTokenError.cs` |

### ListAccounts

- **Auth**: `options.OAuth2Auth` (scopes: `read:accounts`)
- **Signature**: `ListAccounts(ListAccountsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `name` ← `Name`, `email` ← `Email`, `type` ← `Type`, `foreignId` ← `ForeignId`, `includeDisconnected` ← `IncludeDisconnected`, `feature` ← `Feature`, `featureStatus` ← `FeatureStatus`, `skip` ← `Skip`, `count` ← `Count`
- **Returns**: `IReadOnlyList<Account>`
- **Result**: `Task<ApiResult<IReadOnlyList<Account>, ListAccountsError>> ListAccountsAsResult(ListAccountsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListAccountsError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorDetails([NotNullWhen(true)] out ErrorDetails? value)` [400, 404, 409, 422] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAccountsRequest` | `src/TremvikPaymentsApi/Requests/Accounts/ListAccountsRequest.cs` |
| `CreateAccountType` | `src/TremvikPaymentsApi/Models/Enums/CreateAccountType.cs` |
| `FeatureId` | `src/TremvikPaymentsApi/Models/Enums/FeatureId.cs` |
| `FeatureStatus` | `src/TremvikPaymentsApi/Models/Enums/FeatureStatus.cs` |
| `Account` | `src/TremvikPaymentsApi/Models/Account.cs` |
| `ListAccountsError` | `src/TremvikPaymentsApi/Errors/ListAccountsError.cs` |
| `ErrorDetails` | `src/TremvikPaymentsApi/Models/ErrorDetails.cs` |

### ListConnectedAccountsForAccount

- **Auth**: `options.OAuth2Auth` (scopes: `read:accounts`)
- **Signature**: `ListConnectedAccountsForAccount(ListConnectedAccountsForAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`
- **Query params (wire ← C#)**: `name` ← `Name`, `email` ← `Email`, `type` ← `Type`, `foreignId` ← `ForeignId`, `includeDisconnected` ← `IncludeDisconnected`, `feature` ← `Feature`, `featureStatus` ← `FeatureStatus`, `skip` ← `Skip`, `count` ← `Count`
- **Returns**: `IReadOnlyList<Account>`
- **Result**: `Task<ApiResult<IReadOnlyList<Account>, ListConnectedAccountsForAccountError>> ListConnectedAccountsForAccountAsResult(ListConnectedAccountsForAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListConnectedAccountsForAccountError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListConnectedAccountsForAccountRequest` | `src/TremvikPaymentsApi/Requests/Accounts/ListConnectedAccountsForAccountRequest.cs` |
| `CreateAccountType` | `src/TremvikPaymentsApi/Models/Enums/CreateAccountType.cs` |
| `FeatureId` | `src/TremvikPaymentsApi/Models/Enums/FeatureId.cs` |
| `FeatureStatus` | `src/TremvikPaymentsApi/Models/Enums/FeatureStatus.cs` |
| `Account` | `src/TremvikPaymentsApi/Models/Account.cs` |
| `ListConnectedAccountsForAccountError` | `src/TremvikPaymentsApi/Errors/ListConnectedAccountsForAccountError.cs` |

### UpdateAccount

- **Auth**: `options.OAuth2Auth` (scopes: `write:profile`)
- **Signature**: `UpdateAccount(UpdateAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `Body`
- **Returns**: `Account`
- **Result**: `Task<ApiResult<Account, UpdateAccountError>> UpdateAccountAsResult(UpdateAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateAccountError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorDetails([NotNullWhen(true)] out ErrorDetails? value)` [400, 404, 409, 422] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateAccountRequest` | `src/TremvikPaymentsApi/Requests/Accounts/UpdateAccountRequest.cs` |
| `PatchAccount` | `src/TremvikPaymentsApi/Models/PatchAccount.cs` |
| `Account` | `src/TremvikPaymentsApi/Models/Account.cs` |
| `UpdateAccountError` | `src/TremvikPaymentsApi/Errors/UpdateAccountError.cs` |
| `ErrorDetails` | `src/TremvikPaymentsApi/Models/ErrorDetails.cs` |

