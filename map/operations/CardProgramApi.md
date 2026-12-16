<!-- Generated file — do not edit; regenerated with the SDK. -->

# CardProgramApi — operations

Accessor: `client.CardProgramApi` · Source: `src/TremvikPaymentsApi/Api/CardProgramApi.cs` · 9 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateAuthorizationSimulation

- **Auth**: `options.OAuth2Auth` (scopes: `write:spend-cards`)
- **Signature**: `CreateAuthorizationSimulation(CreateAuthorizationSimulationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `Body`
- **Returns**: `SpendCardAuthorization`
- **Result**: `Task<ApiResult<SpendCardAuthorization, CreateAuthorizationSimulationError>> CreateAuthorizationSimulationAsResult(CreateAuthorizationSimulationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateAuthorizationSimulationError>` — **Case A (typed)**
- **Error accessors**: `TryGetGenericError([NotNullWhen(true)] out GenericError? value)` [400, 409] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetAuthorizationSimulationValidationError([NotNullWhen(true)] out AuthorizationSimulationValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateAuthorizationSimulationRequest` | `src/TremvikPaymentsApi/Requests/CardProgramApi/CreateAuthorizationSimulationRequest.cs` |
| `CreateAuthorizationSimulation` | `src/TremvikPaymentsApi/Models/CreateAuthorizationSimulation.cs` |
| `SpendCardAuthorization` | `src/TremvikPaymentsApi/Models/SpendCardAuthorization.cs` |
| `CreateAuthorizationSimulationError` | `src/TremvikPaymentsApi/Errors/CreateAuthorizationSimulationError.cs` |
| `GenericError` | `src/TremvikPaymentsApi/Models/GenericError.cs` |
| `AuthorizationSimulationValidationError` | `src/TremvikPaymentsApi/Models/AuthorizationSimulationValidationError.cs` |

### CreateClearingSimulation

- **Auth**: `options.OAuth2Auth` (scopes: `write:spend-cards`)
- **Signature**: `CreateClearingSimulation(CreateClearingSimulationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `AuthorizationId`, `Body`
- **Returns**: `SpendCardAuthorization`
- **Result**: `Task<ApiResult<SpendCardAuthorization, CreateClearingSimulationError>> CreateClearingSimulationAsResult(CreateClearingSimulationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateClearingSimulationError>` — **Case A (typed)**
- **Error accessors**: `TryGetGenericError([NotNullWhen(true)] out GenericError? value)` [400, 409] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetClearingSimulationValidationError([NotNullWhen(true)] out ClearingSimulationValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateClearingSimulationRequest` | `src/TremvikPaymentsApi/Requests/CardProgramApi/CreateClearingSimulationRequest.cs` |
| `CreateClearingSimulation` | `src/TremvikPaymentsApi/Models/CreateClearingSimulation.cs` |
| `SpendCardAuthorization` | `src/TremvikPaymentsApi/Models/SpendCardAuthorization.cs` |
| `CreateClearingSimulationError` | `src/TremvikPaymentsApi/Errors/CreateClearingSimulationError.cs` |
| `GenericError` | `src/TremvikPaymentsApi/Models/GenericError.cs` |
| `ClearingSimulationValidationError` | `src/TremvikPaymentsApi/Models/ClearingSimulationValidationError.cs` |

### CreateReversalSimulation

- **Auth**: `options.OAuth2Auth` (scopes: `write:spend-cards`)
- **Signature**: `CreateReversalSimulation(CreateReversalSimulationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `AuthorizationId`
- **Returns**: `SpendCardAuthorization`
- **Result**: `Task<ApiResult<SpendCardAuthorization, CreateReversalSimulationError>> CreateReversalSimulationAsResult(CreateReversalSimulationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateReversalSimulationError>` — **Case A (typed)**
- **Error accessors**: `TryGetGenericError([NotNullWhen(true)] out GenericError? value)` [400, 409] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateReversalSimulationRequest` | `src/TremvikPaymentsApi/Requests/CardProgramApi/CreateReversalSimulationRequest.cs` |
| `SpendCardAuthorization` | `src/TremvikPaymentsApi/Models/SpendCardAuthorization.cs` |
| `CreateReversalSimulationError` | `src/TremvikPaymentsApi/Errors/CreateReversalSimulationError.cs` |
| `GenericError` | `src/TremvikPaymentsApi/Models/GenericError.cs` |

### GetFullSpendCard

- **Auth**: `options.OAuth2Auth` (scopes: `read-private:spend-cards`)
- **Signature**: `GetFullSpendCard(GetFullSpendCardRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `SpendCardId`
- **Returns**: `FullSpendCard`
- **Result**: `Task<ApiResult<FullSpendCard, GetFullSpendCardError>> GetFullSpendCardAsResult(GetFullSpendCardRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetFullSpendCardError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetFullSpendCardRequest` | `src/TremvikPaymentsApi/Requests/CardProgramApi/GetFullSpendCardRequest.cs` |
| `FullSpendCard` | `src/TremvikPaymentsApi/Models/FullSpendCard.cs` |
| `GetFullSpendCardError` | `src/TremvikPaymentsApi/Errors/GetFullSpendCardError.cs` |

### GetSpendCard

- **Auth**: `options.OAuth2Auth` (scopes: `read:spend-cards`)
- **Signature**: `GetSpendCard(GetSpendCardRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `SpendCardId`
- **Returns**: `SpendCard`
- **Result**: `Task<ApiResult<SpendCard, GetSpendCardError>> GetSpendCardAsResult(GetSpendCardRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetSpendCardError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetSpendCardRequest` | `src/TremvikPaymentsApi/Requests/CardProgramApi/GetSpendCardRequest.cs` |
| `SpendCard` | `src/TremvikPaymentsApi/Models/SpendCard.cs` |
| `GetSpendCardError` | `src/TremvikPaymentsApi/Errors/GetSpendCardError.cs` |

### ListSpendCards

- **Auth**: `options.OAuth2Auth` (scopes: `read:spend-cards`)
- **Signature**: `ListSpendCards(ListSpendCardsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`
- **Query params (wire ← C#)**: `skip` ← `Skip`, `count` ← `Count`, `states` ← `States` (comma-separated), `authorizedUserAccountId` ← `AuthorizedUserAccountId`
- **Returns**: `IReadOnlyList<SpendCard>`
- **Result**: `Task<ApiResult<IReadOnlyList<SpendCard>, ListSpendCardsError>> ListSpendCardsAsResult(ListSpendCardsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListSpendCardsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListSpendCardsRequest` | `src/TremvikPaymentsApi/Requests/CardProgramApi/ListSpendCardsRequest.cs` |
| `SpendCardState` | `src/TremvikPaymentsApi/Models/Enums/SpendCardState.cs` |
| `SpendCard` | `src/TremvikPaymentsApi/Models/SpendCard.cs` |
| `ListSpendCardsError` | `src/TremvikPaymentsApi/Errors/ListSpendCardsError.cs` |

### ListSpendMerchantCategories

- **Auth**: `options.OAuth2Auth` (scopes: `read:spend-cards`)
- **Signature**: `ListSpendMerchantCategories(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `MerchantCategories`
- **Result**: `Task<ApiResult<MerchantCategories, ListSpendMerchantCategoriesError>> ListSpendMerchantCategoriesAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListSpendMerchantCategoriesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MerchantCategories` | `src/TremvikPaymentsApi/Models/MerchantCategories.cs` |
| `ListSpendMerchantCategoriesError` | `src/TremvikPaymentsApi/Errors/ListSpendMerchantCategoriesError.cs` |

### RequestCard

- **Auth**: `options.OAuth2Auth` (scopes: `write:spend-cards`)
- **Signature**: `RequestCard(RequestCardRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `Body`
- **Returns**: `SpendCard`
- **Result**: `Task<ApiResult<SpendCard, RequestCardApiError>> RequestCardAsResult(RequestCardRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RequestCardApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetGenericError([NotNullWhen(true)] out GenericError? value)` [400] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetRequestCardError([NotNullWhen(true)] out RequestCardError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RequestCardRequest` | `src/TremvikPaymentsApi/Requests/CardProgramApi/RequestCardRequest.cs` |
| `RequestCard` | `src/TremvikPaymentsApi/Models/RequestCard.cs` |
| `SpendCard` | `src/TremvikPaymentsApi/Models/SpendCard.cs` |
| `RequestCardApiError` | `src/TremvikPaymentsApi/Errors/RequestCardApiError.cs` |
| `GenericError` | `src/TremvikPaymentsApi/Models/GenericError.cs` |
| `RequestCardError` | `src/TremvikPaymentsApi/Models/RequestCardError.cs` |

### UpdateSpendCard

- **Auth**: `options.OAuth2Auth` (scopes: `write:spend-cards`)
- **Signature**: `UpdateSpendCard(UpdateSpendCardRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `SpendCardId`, `Body`
- **Returns**: `SpendCard`
- **Result**: `Task<ApiResult<SpendCard, UpdateSpendCardApiError>> UpdateSpendCardAsResult(UpdateSpendCardRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateSpendCardApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetGenericError([NotNullWhen(true)] out GenericError? value)` [400, 409] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetUpdateSpendCardError([NotNullWhen(true)] out UpdateSpendCardError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateSpendCardRequest` | `src/TremvikPaymentsApi/Requests/CardProgramApi/UpdateSpendCardRequest.cs` |
| `UpdateSpendCard` | `src/TremvikPaymentsApi/Models/UpdateSpendCard.cs` |
| `SpendCard` | `src/TremvikPaymentsApi/Models/SpendCard.cs` |
| `UpdateSpendCardApiError` | `src/TremvikPaymentsApi/Errors/UpdateSpendCardApiError.cs` |
| `GenericError` | `src/TremvikPaymentsApi/Models/GenericError.cs` |
| `UpdateSpendCardError` | `src/TremvikPaymentsApi/Models/UpdateSpendCardError.cs` |

