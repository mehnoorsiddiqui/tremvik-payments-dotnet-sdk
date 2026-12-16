<!-- Generated file — do not edit; regenerated with the SDK. -->

# Statements — operations

Accessor: `client.Statements` · Source: `src/TremvikPaymentsApi/Api/Statements.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetStatement

- **Auth**: `options.OAuth2Auth` (scopes: `read:profile`)
- **Signature**: `GetStatement(GetStatementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `StatementId`, `AccountId`
- **Returns**: `Statement`
- **Result**: `Task<ApiResult<Statement, GetStatementError>> GetStatementAsResult(GetStatementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetStatementError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetStatementRequest` | `src/TremvikPaymentsApi/Requests/Statements/GetStatementRequest.cs` |
| `Statement` | `src/TremvikPaymentsApi/Models/Statement.cs` |
| `GetStatementError` | `src/TremvikPaymentsApi/Errors/GetStatementError.cs` |

### ListStatements

- **Auth**: `options.OAuth2Auth` (scopes: `read:profile`)
- **Signature**: `ListStatements(ListStatementsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`
- **Query params (wire ← C#)**: `billingPeriodStartDateTime` ← `BillingPeriodStartDateTime`, `billingPeriodEndDateTime` ← `BillingPeriodEndDateTime`, `skip` ← `Skip`, `count` ← `Count`
- **Returns**: `IReadOnlyList<Statement>`
- **Result**: `Task<ApiResult<IReadOnlyList<Statement>, ListStatementsError>> ListStatementsAsResult(ListStatementsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListStatementsError>` — **Case A (typed)**
- **Error accessors**: `TryGetGenericError([NotNullWhen(true)] out GenericError? value)` [400] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListStatementsRequest` | `src/TremvikPaymentsApi/Requests/Statements/ListStatementsRequest.cs` |
| `Statement` | `src/TremvikPaymentsApi/Models/Statement.cs` |
| `ListStatementsError` | `src/TremvikPaymentsApi/Errors/ListStatementsError.cs` |
| `GenericError` | `src/TremvikPaymentsApi/Models/GenericError.cs` |

