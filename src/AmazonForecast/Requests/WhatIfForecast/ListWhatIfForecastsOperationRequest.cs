using AmazonForecast.Models.Enums;

namespace AmazonForecast.Requests.WhatIfForecast;

/// <summary>
/// The inputs of the ListWhatIfForecasts operation.
/// </summary>
public sealed record ListWhatIfForecastsOperationRequest
{
    public required XAmzTargetListWhatIfForecasts XAmzTarget { get; init; }
}
