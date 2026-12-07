<!-- Generated file — do not edit; regenerated with the SDK. -->

# Forecasts — operations

Accessor: `client.Forecasts` · Source: `src/AmazonForecast/Api/Forecasts.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateForecast

- **Auth**: `options.Sigv4`
- **Signature**: `CreateForecast(CreateForecastOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateForecastError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateForecastOperationRequest` | `src/AmazonForecast/Requests/Forecasts/CreateForecastOperationRequest.cs` |
| `XAmzTargetAmazonForecastServiceForecastsApi` | `src/AmazonForecast/Models/Enums/XAmzTargetAmazonForecastServiceForecastsApi.cs` |
| `CreateForecastError` | `src/AmazonForecast/Errors/CreateForecastError.cs` |

### DeleteForecast

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteForecast(DeleteForecastOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteForecastError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteForecastOperationRequest` | `src/AmazonForecast/Requests/Forecasts/DeleteForecastOperationRequest.cs` |
| `XAmzTargetDeleteForecast` | `src/AmazonForecast/Models/Enums/XAmzTargetDeleteForecast.cs` |
| `DeleteForecastError` | `src/AmazonForecast/Errors/DeleteForecastError.cs` |

### DescribeForecast

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeForecast(DescribeForecastOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeForecastError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeForecastOperationRequest` | `src/AmazonForecast/Requests/Forecasts/DescribeForecastOperationRequest.cs` |
| `XAmzTargetDescribeForecast` | `src/AmazonForecast/Models/Enums/XAmzTargetDescribeForecast.cs` |
| `DescribeForecastError` | `src/AmazonForecast/Errors/DescribeForecastError.cs` |

### ListForecasts

- **Auth**: `options.Sigv4`
- **Signature**: `ListForecasts(ListForecastsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListForecastsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListForecastsOperationRequest` | `src/AmazonForecast/Requests/Forecasts/ListForecastsOperationRequest.cs` |
| `XAmzTargetListForecasts` | `src/AmazonForecast/Models/Enums/XAmzTargetListForecasts.cs` |
| `ListForecastsError` | `src/AmazonForecast/Errors/ListForecastsError.cs` |

