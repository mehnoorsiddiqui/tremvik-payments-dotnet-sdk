<!-- Generated file — do not edit; regenerated with the SDK. -->

# PaymentMethods — operations

Accessor: `client.PaymentMethods` · Source: `src/TremvikPaymentsApi/Api/PaymentMethods.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetPaymentMethod

- **Auth**: `options.OAuth2Auth` (scopes: `read:payment-methods`)
- **Signature**: `GetPaymentMethod(GetPaymentMethodRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PaymentMethodId`, `AccountId`
- **Returns**: `PaymentMethod`
- **Result**: `Task<ApiResult<PaymentMethod, GetPaymentMethodError>> GetPaymentMethodAsResult(GetPaymentMethodRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetPaymentMethodError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetPaymentMethodRequest` | `src/TremvikPaymentsApi/Requests/PaymentMethods/GetPaymentMethodRequest.cs` |
| `PaymentMethod` | `src/TremvikPaymentsApi/Models/OneOf/PaymentMethod.cs` |
| `GetPaymentMethodError` | `src/TremvikPaymentsApi/Errors/GetPaymentMethodError.cs` |

### ListPaymentMethods

- **Auth**: `options.OAuth2Auth` (scopes: `read:payment-methods`)
- **Signature**: `ListPaymentMethods(ListPaymentMethodsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`
- **Query params (wire ← C#)**: `sourceId` ← `SourceId`, `paymentMethodType` ← `PaymentMethodType`
- **Returns**: `IReadOnlyList<PaymentMethod>`
- **Result**: `Task<ApiResult<IReadOnlyList<PaymentMethod>, ListPaymentMethodsError>> ListPaymentMethodsAsResult(ListPaymentMethodsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListPaymentMethodsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListPaymentMethodsRequest` | `src/TremvikPaymentsApi/Requests/PaymentMethods/ListPaymentMethodsRequest.cs` |
| `PaymentMethodType` | `src/TremvikPaymentsApi/Models/Enums/PaymentMethodType.cs` |
| `PaymentMethod` | `src/TremvikPaymentsApi/Models/OneOf/PaymentMethod.cs` |
| `ListPaymentMethodsError` | `src/TremvikPaymentsApi/Errors/ListPaymentMethodsError.cs` |

