<!-- Generated file — do not edit; regenerated with the SDK. -->

# Onboarding — operations

Accessor: `client.Onboarding` · Source: `src/TremvikPaymentsApi/Api/Onboarding.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateOnboardingInvite

- **Auth**: `options.OAuth2Auth` (scopes: `write:accounts`)
- **Signature**: `CreateOnboardingInvite(CreateOnboardingInviteRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `OnboardingInvite`
- **Result**: `Task<ApiResult<OnboardingInvite, CreateOnboardingInviteError>> CreateOnboardingInviteAsResult(CreateOnboardingInviteRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateOnboardingInviteError>` — **Case A (typed)**
- **Error accessors**: `TryGetGenericError([NotNullWhen(true)] out GenericError? value)` [400, 409] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetOnboardingInviteError([NotNullWhen(true)] out OnboardingInviteError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateOnboardingInviteRequest` | `src/TremvikPaymentsApi/Requests/Onboarding/CreateOnboardingInviteRequest.cs` |
| `OnboardingInviteRequest` | `src/TremvikPaymentsApi/Models/OnboardingInviteRequest.cs` |
| `OnboardingInvite` | `src/TremvikPaymentsApi/Models/OnboardingInvite.cs` |
| `CreateOnboardingInviteError` | `src/TremvikPaymentsApi/Errors/CreateOnboardingInviteError.cs` |
| `GenericError` | `src/TremvikPaymentsApi/Models/GenericError.cs` |
| `OnboardingInviteError` | `src/TremvikPaymentsApi/Models/OnboardingInviteError.cs` |

### GetOnboardingInvite

- **Auth**: `options.OAuth2Auth` (scopes: `read:accounts`)
- **Signature**: `GetOnboardingInvite(GetOnboardingInviteRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Code`
- **Returns**: `OnboardingInvite`
- **Result**: `Task<ApiResult<OnboardingInvite, GetOnboardingInviteError>> GetOnboardingInviteAsResult(GetOnboardingInviteRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetOnboardingInviteError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetOnboardingInviteRequest` | `src/TremvikPaymentsApi/Requests/Onboarding/GetOnboardingInviteRequest.cs` |
| `OnboardingInvite` | `src/TremvikPaymentsApi/Models/OnboardingInvite.cs` |
| `GetOnboardingInviteError` | `src/TremvikPaymentsApi/Errors/GetOnboardingInviteError.cs` |

### ListOnboardingInvites

- **Auth**: `options.OAuth2Auth` (scopes: `read:accounts`)
- **Signature**: `ListOnboardingInvites(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<OnboardingInvite>`
- **Result**: `Task<ApiResult<IReadOnlyList<OnboardingInvite>, ListOnboardingInvitesError>> ListOnboardingInvitesAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListOnboardingInvitesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OnboardingInvite` | `src/TremvikPaymentsApi/Models/OnboardingInvite.cs` |
| `ListOnboardingInvitesError` | `src/TremvikPaymentsApi/Errors/ListOnboardingInvitesError.cs` |

### RevokeOnboardingInvite

- **Auth**: `options.OAuth2Auth` (scopes: `write:accounts`)
- **Signature**: `RevokeOnboardingInvite(RevokeOnboardingInviteRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Code`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, RawError>> RevokeOnboardingInviteAsResult(RevokeOnboardingInviteRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `RevokeOnboardingInviteRequest` | `src/TremvikPaymentsApi/Requests/Onboarding/RevokeOnboardingInviteRequest.cs` |

