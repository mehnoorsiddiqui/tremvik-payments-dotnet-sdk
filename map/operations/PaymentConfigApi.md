<!-- Generated file — do not edit; regenerated with the SDK. -->

# PaymentConfigApi — operations

Accessor: `client.PaymentConfigApi` · Source: `src/TremvikPaymentsApi/Api/PaymentConfigApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreatePaymentConfig

- **Auth**: `options.OAuth2Auth`
- **Signature**: `CreatePaymentConfig(CreatePaymentConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `Body`
- **Returns**: `PaymentConfig`
- **Result**: `Task<ApiResult<PaymentConfig, CreatePaymentConfigError>> CreatePaymentConfigAsResult(CreatePaymentConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreatePaymentConfigError>` — **Case A (typed)**
- **Error accessors**: `TryGetGenericError([NotNullWhen(true)] out GenericError? value)` [400] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetPaymentConfigValidationError([NotNullWhen(true)] out PaymentConfigValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreatePaymentConfigRequest` | `src/TremvikPaymentsApi/Requests/PaymentConfigApi/CreatePaymentConfigRequest.cs` |
| `CreatePaymentConfig` | `src/TremvikPaymentsApi/Models/CreatePaymentConfig.cs` |
| `PaymentConfig` | `src/TremvikPaymentsApi/Models/PaymentConfig.cs` |
| `CreatePaymentConfigError` | `src/TremvikPaymentsApi/Errors/CreatePaymentConfigError.cs` |
| `GenericError` | `src/TremvikPaymentsApi/Models/GenericError.cs` |
| `PaymentConfigValidationError` | `src/TremvikPaymentsApi/Models/PaymentConfigValidationError.cs` |

### GetPaymentConfig

- **Auth**: `options.OAuth2Auth`
- **Signature**: `GetPaymentConfig(GetPaymentConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`
- **Returns**: `PaymentConfig`
- **Result**: `Task<ApiResult<PaymentConfig, GetPaymentConfigError>> GetPaymentConfigAsResult(GetPaymentConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetPaymentConfigError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetPaymentConfigRequest` | `src/TremvikPaymentsApi/Requests/PaymentConfigApi/GetPaymentConfigRequest.cs` |
| `PaymentConfig` | `src/TremvikPaymentsApi/Models/PaymentConfig.cs` |
| `GetPaymentConfigError` | `src/TremvikPaymentsApi/Errors/GetPaymentConfigError.cs` |

### UpdatePaymentConfig

- **Auth**: `options.OAuth2Auth`
- **Signature**: `UpdatePaymentConfig(UpdatePaymentConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `Body`
- **Returns**: `PaymentConfig`
- **Result**: `Task<ApiResult<PaymentConfig, UpdatePaymentConfigError>> UpdatePaymentConfigAsResult(UpdatePaymentConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdatePaymentConfigError>` — **Case A (typed)**
- **Error accessors**: `TryGetGenericError([NotNullWhen(true)] out GenericError? value)` [400] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetPaymentConfigValidationError([NotNullWhen(true)] out PaymentConfigValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdatePaymentConfigRequest` | `src/TremvikPaymentsApi/Requests/PaymentConfigApi/UpdatePaymentConfigRequest.cs` |
| `PutPaymentConfig` | `src/TremvikPaymentsApi/Models/PutPaymentConfig.cs` |
| `PaymentConfig` | `src/TremvikPaymentsApi/Models/PaymentConfig.cs` |
| `UpdatePaymentConfigError` | `src/TremvikPaymentsApi/Errors/UpdatePaymentConfigError.cs` |
| `GenericError` | `src/TremvikPaymentsApi/Models/GenericError.cs` |
| `PaymentConfigValidationError` | `src/TremvikPaymentsApi/Models/PaymentConfigValidationError.cs` |

