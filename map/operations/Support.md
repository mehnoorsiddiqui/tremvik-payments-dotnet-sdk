<!-- Generated file — do not edit; regenerated with the SDK. -->

# Support — operations

Accessor: `client.Support` · Source: `src/TremvikPaymentsApi/Api/Support.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateTicket

- **Auth**: `options.OAuth2Auth` (scopes: `write:tickets`)
- **Signature**: `CreateTicket(CreateTicketRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `Body`
- **Returns**: `Ticket`
- **Result**: `Task<ApiResult<Ticket, CreateTicketApiError>> CreateTicketAsResult(CreateTicketRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateTicketApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetGenericError([NotNullWhen(true)] out GenericError? value)` [400, 409] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetCreateTicketError([NotNullWhen(true)] out CreateTicketError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateTicketRequest` | `src/TremvikPaymentsApi/Requests/Support/CreateTicketRequest.cs` |
| `CreateTicket` | `src/TremvikPaymentsApi/Models/CreateTicket.cs` |
| `Ticket` | `src/TremvikPaymentsApi/Models/Ticket.cs` |
| `CreateTicketApiError` | `src/TremvikPaymentsApi/Errors/CreateTicketApiError.cs` |
| `GenericError` | `src/TremvikPaymentsApi/Models/GenericError.cs` |
| `CreateTicketError` | `src/TremvikPaymentsApi/Models/CreateTicketError.cs` |

### GetTicket

- **Auth**: `options.OAuth2Auth` (scopes: `read:tickets`)
- **Signature**: `GetTicket(GetTicketRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `TicketId`, `AccountId`
- **Returns**: `Ticket`
- **Result**: `Task<ApiResult<Ticket, GetTicketError>> GetTicketAsResult(GetTicketRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetTicketError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetTicketRequest` | `src/TremvikPaymentsApi/Requests/Support/GetTicketRequest.cs` |
| `Ticket` | `src/TremvikPaymentsApi/Models/Ticket.cs` |
| `GetTicketError` | `src/TremvikPaymentsApi/Errors/GetTicketError.cs` |

### ListTicketMessages

- **Auth**: `options.OAuth2Auth` (scopes: `read:tickets`)
- **Signature**: `ListTicketMessages(ListTicketMessagesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `TicketId`, `AccountId`
- **Returns**: `IReadOnlyList<TicketMessage>`
- **Result**: `Task<ApiResult<IReadOnlyList<TicketMessage>, ListTicketMessagesError>> ListTicketMessagesAsResult(ListTicketMessagesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListTicketMessagesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTicketMessagesRequest` | `src/TremvikPaymentsApi/Requests/Support/ListTicketMessagesRequest.cs` |
| `TicketMessage` | `src/TremvikPaymentsApi/Models/TicketMessage.cs` |
| `ListTicketMessagesError` | `src/TremvikPaymentsApi/Errors/ListTicketMessagesError.cs` |

### ListTickets

- **Auth**: `options.OAuth2Auth` (scopes: `read:tickets`)
- **Signature**: `ListTickets(ListTicketsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`
- **Query params (wire ← C#)**: `cursor` ← `Cursor`, `count` ← `Count`, `status` ← `Status`, `foreignId` ← `ForeignId`
- **Returns**: `TicketsResponse`
- **Result**: `Task<ApiResult<TicketsResponse, ListTicketsError>> ListTicketsAsResult(ListTicketsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListTicketsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTicketsRequest` | `src/TremvikPaymentsApi/Requests/Support/ListTicketsRequest.cs` |
| `TicketStatus` | `src/TremvikPaymentsApi/Models/Enums/TicketStatus.cs` |
| `TicketsResponse` | `src/TremvikPaymentsApi/Models/TicketsResponse.cs` |
| `ListTicketsError` | `src/TremvikPaymentsApi/Errors/ListTicketsError.cs` |

### UpdateTicket

- **Auth**: `options.OAuth2Auth` (scopes: `write:tickets`)
- **Signature**: `UpdateTicket(UpdateTicketRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `TicketId`, `AccountId`, `Body`
- **Returns**: `Ticket`
- **Result**: `Task<ApiResult<Ticket, UpdateTicketApiError>> UpdateTicketAsResult(UpdateTicketRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateTicketApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetGenericError([NotNullWhen(true)] out GenericError? value)` [400, 409] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetUpdateTicketError([NotNullWhen(true)] out UpdateTicketError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateTicketRequest` | `src/TremvikPaymentsApi/Requests/Support/UpdateTicketRequest.cs` |
| `UpdateTicket` | `src/TremvikPaymentsApi/Models/UpdateTicket.cs` |
| `Ticket` | `src/TremvikPaymentsApi/Models/Ticket.cs` |
| `UpdateTicketApiError` | `src/TremvikPaymentsApi/Errors/UpdateTicketApiError.cs` |
| `GenericError` | `src/TremvikPaymentsApi/Models/GenericError.cs` |
| `UpdateTicketError` | `src/TremvikPaymentsApi/Models/UpdateTicketError.cs` |

