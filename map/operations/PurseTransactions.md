<!-- Generated file — do not edit; regenerated with the SDK. -->

# PurseTransactions — operations

Accessor: `client.PurseTransactions` · Source: `src/TremvikPaymentsApi/Api/PurseTransactions.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetPurseTransaction

- **Auth**: `options.OAuth2Auth` (scopes: `read:purses`)
- **Signature**: `GetPurseTransaction(GetPurseTransactionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PurseId`, `TransactionId`, `AccountId`
- **Returns**: `PurseTransaction`
- **Result**: `Task<ApiResult<PurseTransaction, GetPurseTransactionError>> GetPurseTransactionAsResult(GetPurseTransactionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetPurseTransactionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetPurseTransactionRequest` | `src/TremvikPaymentsApi/Requests/PurseTransactions/GetPurseTransactionRequest.cs` |
| `PurseTransaction` | `src/TremvikPaymentsApi/Models/PurseTransaction.cs` |
| `GetPurseTransactionError` | `src/TremvikPaymentsApi/Errors/GetPurseTransactionError.cs` |

### ListPurseTransactions

- **Auth**: `options.OAuth2Auth` (scopes: `read:purses`)
- **Signature**: `ListPurseTransactions(ListPurseTransactionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PurseId`, `AccountId`
- **Query params (wire ← C#)**: `skip` ← `Skip`, `count` ← `Count`, `transactionType` ← `TransactionType`, `transactionTypes` ← `TransactionTypes` (comma-separated), `sourceType` ← `SourceType`, `sourceId` ← `SourceId`, `status` ← `Status`, `createdStartDateTime` ← `CreatedStartDateTime`, `createdEndDateTime` ← `CreatedEndDateTime`, `completedStartDateTime` ← `CompletedStartDateTime`, `completedEndDateTime` ← `CompletedEndDateTime`, `remitId` ← `RemitId`
- **Returns**: `IReadOnlyList<PurseTransaction>`
- **Result**: `Task<ApiResult<IReadOnlyList<PurseTransaction>, ListPurseTransactionsError>> ListPurseTransactionsAsResult(ListPurseTransactionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListPurseTransactionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 429, 500, 504] · `TryGetListPurseTransactionsValidationError([NotNullWhen(true)] out ListPurseTransactionsValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListPurseTransactionsRequest` | `src/TremvikPaymentsApi/Requests/PurseTransactions/ListPurseTransactionsRequest.cs` |
| `PurseTransactionType` | `src/TremvikPaymentsApi/Models/Enums/PurseTransactionType.cs` |
| `PurseTransactionSourceType` | `src/TremvikPaymentsApi/Models/Enums/PurseTransactionSourceType.cs` |
| `PurseTransactionStatus` | `src/TremvikPaymentsApi/Models/Enums/PurseTransactionStatus.cs` |
| `PurseTransaction` | `src/TremvikPaymentsApi/Models/PurseTransaction.cs` |
| `ListPurseTransactionsError` | `src/TremvikPaymentsApi/Errors/ListPurseTransactionsError.cs` |
| `ListPurseTransactionsValidationError` | `src/TremvikPaymentsApi/Models/ListPurseTransactionsValidationError.cs` |

