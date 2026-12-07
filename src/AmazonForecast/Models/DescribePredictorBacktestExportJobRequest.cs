using System;
using System.Text.Json.Serialization;
using AmazonForecast.Core.Models;

namespace AmazonForecast.Models;

public record DescribePredictorBacktestExportJobRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the predictor backtest export job.
    /// </summary>
    [JsonPropertyName("PredictorBacktestExportJobArn")]
    public required string PredictorBacktestExportJobArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
