<!-- Generated file — do not edit; regenerated with the SDK. -->

# WebhooksApi — operations

Accessor: `client.WebhooksApi` · Source: `src/TremvikPaymentsApi/Api/WebhooksApi.cs` · 8 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateWebhook

- **Auth**: `options.OAuth2Auth`
- **Signature**: `CreateWebhook(CreateWebhookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `Webhook`
- **Result**: `Task<ApiResult<Webhook, CreateWebhookError>> CreateWebhookAsResult(CreateWebhookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateWebhookError>` — **Case A (typed)**
- **Error accessors**: `TryGetGenericError([NotNullWhen(true)] out GenericError? value)` [400, 409] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetCreateWebhookValidationError([NotNullWhen(true)] out CreateWebhookValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateWebhookRequest` | `src/TremvikPaymentsApi/Requests/WebhooksApi/CreateWebhookRequest.cs` |
| `CreateWebhook` | `src/TremvikPaymentsApi/Models/CreateWebhook.cs` |
| `Webhook` | `src/TremvikPaymentsApi/Models/Webhook.cs` |
| `CreateWebhookError` | `src/TremvikPaymentsApi/Errors/CreateWebhookError.cs` |
| `GenericError` | `src/TremvikPaymentsApi/Models/GenericError.cs` |
| `CreateWebhookValidationError` | `src/TremvikPaymentsApi/Models/CreateWebhookValidationError.cs` |

### DisableWebhook

- **Auth**: `options.OAuth2Auth`
- **Signature**: `DisableWebhook(DisableWebhookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WebhookId`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DisableWebhookError>> DisableWebhookAsResult(DisableWebhookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DisableWebhookError>` — **Case A (typed)**
- **Error accessors**: `TryGetGenericError([NotNullWhen(true)] out GenericError? value)` [400, 409] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisableWebhookRequest` | `src/TremvikPaymentsApi/Requests/WebhooksApi/DisableWebhookRequest.cs` |
| `DisableWebhookError` | `src/TremvikPaymentsApi/Errors/DisableWebhookError.cs` |
| `GenericError` | `src/TremvikPaymentsApi/Models/GenericError.cs` |

### GetWebhook

- **Auth**: `options.OAuth2Auth`
- **Signature**: `GetWebhook(GetWebhookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WebhookId`
- **Returns**: `Webhook`
- **Result**: `Task<ApiResult<Webhook, GetWebhookError>> GetWebhookAsResult(GetWebhookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetWebhookError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetWebhookRequest` | `src/TremvikPaymentsApi/Requests/WebhooksApi/GetWebhookRequest.cs` |
| `Webhook` | `src/TremvikPaymentsApi/Models/Webhook.cs` |
| `GetWebhookError` | `src/TremvikPaymentsApi/Errors/GetWebhookError.cs` |

### GetWebhookSecret

- **Auth**: `options.OAuth2Auth`
- **Signature**: `GetWebhookSecret(GetWebhookSecretRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WebhookId`
- **Returns**: `WebhookSecret`
- **Result**: `Task<ApiResult<WebhookSecret, GetWebhookSecretError>> GetWebhookSecretAsResult(GetWebhookSecretRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetWebhookSecretError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetWebhookSecretRequest` | `src/TremvikPaymentsApi/Requests/WebhooksApi/GetWebhookSecretRequest.cs` |
| `WebhookSecret` | `src/TremvikPaymentsApi/Models/WebhookSecret.cs` |
| `GetWebhookSecretError` | `src/TremvikPaymentsApi/Errors/GetWebhookSecretError.cs` |

### ListEventTypes

- **Auth**: `options.OAuth2Auth`
- **Signature**: `ListEventTypes(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<EventType>`
- **Result**: `Task<ApiResult<IReadOnlyList<EventType>, ListEventTypesError>> ListEventTypesAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListEventTypesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `EventType` | `src/TremvikPaymentsApi/Models/EventType.cs` |
| `ListEventTypesError` | `src/TremvikPaymentsApi/Errors/ListEventTypesError.cs` |

### ListWebhooks

- **Auth**: `options.OAuth2Auth`
- **Signature**: `ListWebhooks(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<Webhook>`
- **Result**: `Task<ApiResult<IReadOnlyList<Webhook>, ListWebhooksError>> ListWebhooksAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListWebhooksError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `Webhook` | `src/TremvikPaymentsApi/Models/Webhook.cs` |
| `ListWebhooksError` | `src/TremvikPaymentsApi/Errors/ListWebhooksError.cs` |

### PingWebhook

- **Auth**: `options.OAuth2Auth`
- **Signature**: `PingWebhook(PingWebhookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WebhookId`
- **Returns**: `PingResponse`
- **Result**: `Task<ApiResult<PingResponse, PingWebhookError>> PingWebhookAsResult(PingWebhookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PingWebhookError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PingWebhookRequest` | `src/TremvikPaymentsApi/Requests/WebhooksApi/PingWebhookRequest.cs` |
| `PingResponse` | `src/TremvikPaymentsApi/Models/PingResponse.cs` |
| `PingWebhookError` | `src/TremvikPaymentsApi/Errors/PingWebhookError.cs` |

### UpdateWebhook

- **Auth**: `options.OAuth2Auth`
- **Signature**: `UpdateWebhook(UpdateWebhookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WebhookId`, `Body`
- **Returns**: `Webhook`
- **Result**: `Task<ApiResult<Webhook, UpdateWebhookError>> UpdateWebhookAsResult(UpdateWebhookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateWebhookError>` — **Case A (typed)**
- **Error accessors**: `TryGetGenericError([NotNullWhen(true)] out GenericError? value)` [400, 409] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetUpdateWebhookValidationError([NotNullWhen(true)] out UpdateWebhookValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateWebhookRequest` | `src/TremvikPaymentsApi/Requests/WebhooksApi/UpdateWebhookRequest.cs` |
| `UpdateWebhook` | `src/TremvikPaymentsApi/Models/UpdateWebhook.cs` |
| `Webhook` | `src/TremvikPaymentsApi/Models/Webhook.cs` |
| `UpdateWebhookError` | `src/TremvikPaymentsApi/Errors/UpdateWebhookError.cs` |
| `GenericError` | `src/TremvikPaymentsApi/Models/GenericError.cs` |
| `UpdateWebhookValidationError` | `src/TremvikPaymentsApi/Models/UpdateWebhookValidationError.cs` |

