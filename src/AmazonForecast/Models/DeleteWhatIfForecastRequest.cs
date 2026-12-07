using System;
using System.Text.Json.Serialization;
using AmazonForecast.Core.Models;

namespace AmazonForecast.Models;

public record DeleteWhatIfForecastRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the what-if forecast that you want to delete.
    /// </summary>
    [JsonPropertyName("WhatIfForecastArn")]
    public required string WhatIfForecastArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
