<!-- Generated file — do not edit; regenerated with the SDK. -->

# SpendTransactions — operations

Accessor: `client.SpendTransactions` · Source: `src/TremvikPaymentsApi/Api/SpendTransactions.cs` · 7 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetSpendCardActivity

- **Auth**: `options.OAuth2Auth` (scopes: `read:spend-cards`)
- **Signature**: `GetSpendCardActivity(GetSpendCardActivityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `Id`
- **Returns**: `SpendCardActivity`
- **Result**: `Task<ApiResult<SpendCardActivity, GetSpendCardActivityError>> GetSpendCardActivityAsResult(GetSpendCardActivityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetSpendCardActivityError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetSpendCardActivityRequest` | `src/TremvikPaymentsApi/Requests/SpendTransactions/GetSpendCardActivityRequest.cs` |
| `SpendCardActivity` | `src/TremvikPaymentsApi/Models/SpendCardActivity.cs` |
| `GetSpendCardActivityError` | `src/TremvikPaymentsApi/Errors/GetSpendCardActivityError.cs` |

### GetSpendCardAuthorization

- **Auth**: `options.OAuth2Auth` (scopes: `read:spend-cards`)
- **Signature**: `GetSpendCardAuthorization(GetSpendCardAuthorizationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `AuthorizationId`
- **Returns**: `SpendCardAuthorization`
- **Result**: `Task<ApiResult<SpendCardAuthorization, GetSpendCardAuthorizationError>> GetSpendCardAuthorizationAsResult(GetSpendCardAuthorizationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetSpendCardAuthorizationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetSpendCardAuthorizationRequest` | `src/TremvikPaymentsApi/Requests/SpendTransactions/GetSpendCardAuthorizationRequest.cs` |
| `SpendCardAuthorization` | `src/TremvikPaymentsApi/Models/SpendCardAuthorization.cs` |
| `GetSpendCardAuthorizationError` | `src/TremvikPaymentsApi/Errors/GetSpendCardAuthorizationError.cs` |

### GetSpendCardTransaction

- **Auth**: `options.OAuth2Auth` (scopes: `read:spend-cards`)
- **Signature**: `GetSpendCardTransaction(GetSpendCardTransactionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `CardTransactionId`
- **Returns**: `SpendCardTransaction`
- **Result**: `Task<ApiResult<SpendCardTransaction, GetSpendCardTransactionError>> GetSpendCardTransactionAsResult(GetSpendCardTransactionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetSpendCardTransactionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetSpendCardTransactionRequest` | `src/TremvikPaymentsApi/Requests/SpendTransactions/GetSpendCardTransactionRequest.cs` |
| `SpendCardTransaction` | `src/TremvikPaymentsApi/Models/SpendCardTransaction.cs` |
| `GetSpendCardTransactionError` | `src/TremvikPaymentsApi/Errors/GetSpendCardTransactionError.cs` |

### ListSpendCardActivity

- **Auth**: `options.OAuth2Auth` (scopes: `read:spend-cards`)
- **Signature**: `ListSpendCardActivity(ListSpendCardActivityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`
- **Query params (wire ← C#)**: `skip` ← `Skip`, `count` ← `Count`, `spendCardId` ← `SpendCardId`, `authorizedUserAccountId` ← `AuthorizedUserAccountId`, `statuses` ← `Statuses` (comma-separated), `startDateTime` ← `StartDateTime`, `endDateTime` ← `EndDateTime`
- **Returns**: `IReadOnlyList<SpendCardActivity>`
- **Result**: `Task<ApiResult<IReadOnlyList<SpendCardActivity>, ListSpendCardActivityError>> ListSpendCardActivityAsResult(ListSpendCardActivityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListSpendCardActivityError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListSpendCardActivityRequest` | `src/TremvikPaymentsApi/Requests/SpendTransactions/ListSpendCardActivityRequest.cs` |
| `SpendAuthorizationStatus` | `src/TremvikPaymentsApi/Models/Enums/SpendAuthorizationStatus.cs` |
| `SpendCardActivity` | `src/TremvikPaymentsApi/Models/SpendCardActivity.cs` |
| `ListSpendCardActivityError` | `src/TremvikPaymentsApi/Errors/ListSpendCardActivityError.cs` |

### ListSpendCardAuthorizationEvents

- **Auth**: `options.OAuth2Auth` (scopes: `read:spend-cards`)
- **Signature**: `ListSpendCardAuthorizationEvents(ListSpendCardAuthorizationEventsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `AuthorizationId`
- **Query params (wire ← C#)**: `skip` ← `Skip`, `count` ← `Count`
- **Returns**: `IReadOnlyList<SpendCardAuthorizationEvent>`
- **Result**: `Task<ApiResult<IReadOnlyList<SpendCardAuthorizationEvent>, ListSpendCardAuthorizationEventsError>> ListSpendCardAuthorizationEventsAsResult(ListSpendCardAuthorizationEventsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListSpendCardAuthorizationEventsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListSpendCardAuthorizationEventsRequest` | `src/TremvikPaymentsApi/Requests/SpendTransactions/ListSpendCardAuthorizationEventsRequest.cs` |
| `SpendCardAuthorizationEvent` | `src/TremvikPaymentsApi/Models/SpendCardAuthorizationEvent.cs` |
| `ListSpendCardAuthorizationEventsError` | `src/TremvikPaymentsApi/Errors/ListSpendCardAuthorizationEventsError.cs` |

### ListSpendCardAuthorizations

- **Auth**: `options.OAuth2Auth` (scopes: `read:spend-cards`)
- **Signature**: `ListSpendCardAuthorizations(ListSpendCardAuthorizationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`
- **Query params (wire ← C#)**: `skip` ← `Skip`, `count` ← `Count`, `spendCardId` ← `SpendCardId`, `authorizedUserAccountId` ← `AuthorizedUserAccountId`, `startDateTime` ← `StartDateTime`, `endDateTime` ← `EndDateTime`, `statuses` ← `Statuses` (comma-separated)
- **Returns**: `IReadOnlyList<SpendCardAuthorization>`
- **Result**: `Task<ApiResult<IReadOnlyList<SpendCardAuthorization>, ListSpendCardAuthorizationsError>> ListSpendCardAuthorizationsAsResult(ListSpendCardAuthorizationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListSpendCardAuthorizationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListSpendCardAuthorizationsRequest` | `src/TremvikPaymentsApi/Requests/SpendTransactions/ListSpendCardAuthorizationsRequest.cs` |
| `SpendAuthorizationStatus` | `src/TremvikPaymentsApi/Models/Enums/SpendAuthorizationStatus.cs` |
| `SpendCardAuthorization` | `src/TremvikPaymentsApi/Models/SpendCardAuthorization.cs` |
| `ListSpendCardAuthorizationsError` | `src/TremvikPaymentsApi/Errors/ListSpendCardAuthorizationsError.cs` |

### ListSpendCardTransactions

- **Auth**: `options.OAuth2Auth` (scopes: `read:spend-cards`)
- **Signature**: `ListSpendCardTransactions(ListSpendCardTransactionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`
- **Query params (wire ← C#)**: `skip` ← `Skip`, `count` ← `Count`, `spendCardId` ← `SpendCardId`, `authorizedUserAccountId` ← `AuthorizedUserAccountId`, `merchantName` ← `MerchantName`, `startDateTime` ← `StartDateTime`, `endDateTime` ← `EndDateTime`
- **Returns**: `IReadOnlyList<SpendCardTransaction>`
- **Result**: `Task<ApiResult<IReadOnlyList<SpendCardTransaction>, ListSpendCardTransactionsError>> ListSpendCardTransactionsAsResult(ListSpendCardTransactionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListSpendCardTransactionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListSpendCardTransactionsRequest` | `src/TremvikPaymentsApi/Requests/SpendTransactions/ListSpendCardTransactionsRequest.cs` |
| `SpendCardTransaction` | `src/TremvikPaymentsApi/Models/SpendCardTransaction.cs` |
| `ListSpendCardTransactionsError` | `src/TremvikPaymentsApi/Errors/ListSpendCardTransactionsError.cs` |

