using System;
using System.Text.Json.Serialization;
using AmazonForecast.Core.Models;

namespace AmazonForecast.Models;

public record GetAccuracyMetricsRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the predictor to get metrics for.
    /// </summary>
    [JsonPropertyName("PredictorArn")]
    public required string PredictorArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
