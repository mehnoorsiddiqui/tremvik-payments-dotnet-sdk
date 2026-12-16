<!-- Generated file — do not edit; regenerated with the SDK. -->

# FeePlans — operations

Accessor: `client.FeePlans` · Source: `src/TremvikPaymentsApi/Api/FeePlans.cs` · 10 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateFeePlanAgreements

- **Auth**: `options.OAuth2Auth` (scopes: `write:profile`)
- **Signature**: `CreateFeePlanAgreements(CreateFeePlanAgreementsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `Body`
- **Returns**: `FeePlanAgreement`
- **Result**: `Task<ApiResult<FeePlanAgreement, CreateFeePlanAgreementsError>> CreateFeePlanAgreementsAsResult(CreateFeePlanAgreementsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateFeePlanAgreementsError>` — **Case A (typed)**
- **Error accessors**: `TryGetGenericError([NotNullWhen(true)] out GenericError? value)` [400, 409] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetFeePlanAgreementError([NotNullWhen(true)] out FeePlanAgreementError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateFeePlanAgreementsRequest` | `src/TremvikPaymentsApi/Requests/FeePlans/CreateFeePlanAgreementsRequest.cs` |
| `CreateFeePlanAgreement` | `src/TremvikPaymentsApi/Models/CreateFeePlanAgreement.cs` |
| `FeePlanAgreement` | `src/TremvikPaymentsApi/Models/FeePlanAgreement.cs` |
| `CreateFeePlanAgreementsError` | `src/TremvikPaymentsApi/Errors/CreateFeePlanAgreementsError.cs` |
| `GenericError` | `src/TremvikPaymentsApi/Models/GenericError.cs` |
| `FeePlanAgreementError` | `src/TremvikPaymentsApi/Models/FeePlanAgreementError.cs` |

### GetResidual

- **Auth**: `options.OAuth2Auth` (scopes: `read:profile`)
- **Signature**: `GetResidual(GetResidualRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResidualId`, `AccountId`
- **Returns**: `Residual`
- **Result**: `Task<ApiResult<Residual, GetResidualError>> GetResidualAsResult(GetResidualRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetResidualError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetResidualRequest` | `src/TremvikPaymentsApi/Requests/FeePlans/GetResidualRequest.cs` |
| `Residual` | `src/TremvikPaymentsApi/Models/Residual.cs` |
| `GetResidualError` | `src/TremvikPaymentsApi/Errors/GetResidualError.cs` |

### ListFeePlanAgreements

- **Auth**: `options.OAuth2Auth` (scopes: `read:profile`)
- **Signature**: `ListFeePlanAgreements(ListFeePlanAgreementsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`
- **Query params (wire ← C#)**: `skip` ← `Skip`, `count` ← `Count`, `agreementId` ← `AgreementId` (comma-separated), `status` ← `Status` (comma-separated)
- **Returns**: `IReadOnlyList<FeePlanAgreement>`
- **Result**: `Task<ApiResult<IReadOnlyList<FeePlanAgreement>, ListFeePlanAgreementsError>> ListFeePlanAgreementsAsResult(ListFeePlanAgreementsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListFeePlanAgreementsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListFeePlanAgreementsRequest` | `src/TremvikPaymentsApi/Requests/FeePlans/ListFeePlanAgreementsRequest.cs` |
| `FeePlanAgreementStatus` | `src/TremvikPaymentsApi/Models/Enums/FeePlanAgreementStatus.cs` |
| `FeePlanAgreement` | `src/TremvikPaymentsApi/Models/FeePlanAgreement.cs` |
| `ListFeePlanAgreementsError` | `src/TremvikPaymentsApi/Errors/ListFeePlanAgreementsError.cs` |

### ListFeePlans

- **Auth**: `options.OAuth2Auth` (scopes: `read:profile`)
- **Signature**: `ListFeePlans(ListFeePlansRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`
- **Query params (wire ← C#)**: `planIds` ← `PlanIds` (comma-separated)
- **Returns**: `IReadOnlyList<FeePlan>`
- **Result**: `Task<ApiResult<IReadOnlyList<FeePlan>, ListFeePlansError>> ListFeePlansAsResult(ListFeePlansRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListFeePlansError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListFeePlansRequest` | `src/TremvikPaymentsApi/Requests/FeePlans/ListFeePlansRequest.cs` |
| `FeePlan` | `src/TremvikPaymentsApi/Models/FeePlan.cs` |
| `ListFeePlansError` | `src/TremvikPaymentsApi/Errors/ListFeePlansError.cs` |

### ListFeeRevenue

- **Auth**: `options.OAuth2Auth` (scopes: `read:profile`)
- **Signature**: `ListFeeRevenue(ListFeeRevenueRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`
- **Query params (wire ← C#)**: `skip` ← `Skip`, `count` ← `Count`, `paymentId` ← `PaymentId`, `disputeId` ← `DisputeId`, `residualId` ← `ResidualId`, `startDateTime` ← `StartDateTime`, `endDateTime` ← `EndDateTime`
- **Returns**: `IReadOnlyList<IncurredFee>`
- **Result**: `Task<ApiResult<IReadOnlyList<IncurredFee>, ListFeeRevenueError>> ListFeeRevenueAsResult(ListFeeRevenueRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListFeeRevenueError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListFeeRevenueRequest` | `src/TremvikPaymentsApi/Requests/FeePlans/ListFeeRevenueRequest.cs` |
| `IncurredFee` | `src/TremvikPaymentsApi/Models/IncurredFee.cs` |
| `ListFeeRevenueError` | `src/TremvikPaymentsApi/Errors/ListFeeRevenueError.cs` |

### ListFeesFetch

- **Auth**: `options.OAuth2Auth` (scopes: `read:payments`)
- **Signature**: `ListFeesFetch(ListFeesFetchOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`
- **Returns**: `IReadOnlyList<IncurredFee>`
- **Result**: `Task<ApiResult<IReadOnlyList<IncurredFee>, ListFeesFetchError>> ListFeesFetchAsResult(ListFeesFetchOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListFeesFetchError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListFeesFetchOperationRequest` | `src/TremvikPaymentsApi/Requests/FeePlans/ListFeesFetchOperationRequest.cs` |
| `ListFeesFetchRequest` | `src/TremvikPaymentsApi/Models/ListFeesFetchRequest.cs` |
| `IncurredFee` | `src/TremvikPaymentsApi/Models/IncurredFee.cs` |
| `ListFeesFetchError` | `src/TremvikPaymentsApi/Errors/ListFeesFetchError.cs` |

### ListPartnerPricingAgreements

- **Auth**: `options.OAuth2Auth` (scopes: `read:profile`)
- **Signature**: `ListPartnerPricingAgreements(ListPartnerPricingAgreementsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`
- **Query params (wire ← C#)**: `skip` ← `Skip`, `count` ← `Count`, `agreementId` ← `AgreementId` (comma-separated), `status` ← `Status` (comma-separated)
- **Returns**: `IReadOnlyList<PartnerPricingAgreement>`
- **Result**: `Task<ApiResult<IReadOnlyList<PartnerPricingAgreement>, ListPartnerPricingAgreementsError>> ListPartnerPricingAgreementsAsResult(ListPartnerPricingAgreementsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListPartnerPricingAgreementsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListPartnerPricingAgreementsRequest` | `src/TremvikPaymentsApi/Requests/FeePlans/ListPartnerPricingAgreementsRequest.cs` |
| `FeePlanAgreementStatus` | `src/TremvikPaymentsApi/Models/Enums/FeePlanAgreementStatus.cs` |
| `PartnerPricingAgreement` | `src/TremvikPaymentsApi/Models/AllOf/PartnerPricingAgreement.cs` |
| `ListPartnerPricingAgreementsError` | `src/TremvikPaymentsApi/Errors/ListPartnerPricingAgreementsError.cs` |

### ListResidualFees

- **Auth**: `options.OAuth2Auth` (scopes: `read:profile`)
- **Signature**: `ListResidualFees(ListResidualFeesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResidualId`, `AccountId`
- **Query params (wire ← C#)**: `skip` ← `Skip`, `count` ← `Count`, `startDateTime` ← `StartDateTime`, `endDateTime` ← `EndDateTime`
- **Returns**: `IReadOnlyList<IncurredFee>`
- **Result**: `Task<ApiResult<IReadOnlyList<IncurredFee>, ListResidualFeesError>> ListResidualFeesAsResult(ListResidualFeesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListResidualFeesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListResidualFeesRequest` | `src/TremvikPaymentsApi/Requests/FeePlans/ListResidualFeesRequest.cs` |
| `IncurredFee` | `src/TremvikPaymentsApi/Models/IncurredFee.cs` |
| `ListResidualFeesError` | `src/TremvikPaymentsApi/Errors/ListResidualFeesError.cs` |

### ListResiduals

- **Auth**: `options.OAuth2Auth` (scopes: `read:profile`)
- **Signature**: `ListResiduals(ListResidualsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`
- **Query params (wire ← C#)**: `skip` ← `Skip`, `count` ← `Count`, `startDateTime` ← `StartDateTime`, `endDateTime` ← `EndDateTime`
- **Returns**: `IReadOnlyList<Residual>`
- **Result**: `Task<ApiResult<IReadOnlyList<Residual>, ListResidualsError>> ListResidualsAsResult(ListResidualsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListResidualsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListResidualsRequest` | `src/TremvikPaymentsApi/Requests/FeePlans/ListResidualsRequest.cs` |
| `Residual` | `src/TremvikPaymentsApi/Models/Residual.cs` |
| `ListResidualsError` | `src/TremvikPaymentsApi/Errors/ListResidualsError.cs` |

### RetrieveFees

- **Auth**: `options.OAuth2Auth` (scopes: `read:payments`)
- **Signature**: `RetrieveFees(RetrieveFeesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`
- **Query params (wire ← C#)**: `paymentId` ← `PaymentId`, `disputeId` ← `DisputeId`, `residualId` ← `ResidualId`, `startDateTime` ← `StartDateTime`, `endDateTime` ← `EndDateTime`, `skip` ← `Skip`, `count` ← `Count`
- **Returns**: `IReadOnlyList<IncurredFee>`
- **Result**: `Task<ApiResult<IReadOnlyList<IncurredFee>, RetrieveFeesError>> RetrieveFeesAsResult(RetrieveFeesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RetrieveFeesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RetrieveFeesRequest` | `src/TremvikPaymentsApi/Requests/FeePlans/RetrieveFeesRequest.cs` |
| `IncurredFee` | `src/TremvikPaymentsApi/Models/IncurredFee.cs` |
| `RetrieveFeesError` | `src/TremvikPaymentsApi/Errors/RetrieveFeesError.cs` |

