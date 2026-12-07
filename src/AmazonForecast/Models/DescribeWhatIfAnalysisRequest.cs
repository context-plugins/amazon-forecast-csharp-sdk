using System;
using System.Text.Json.Serialization;
using AmazonForecast.Core.Models;

namespace AmazonForecast.Models;

public record DescribeWhatIfAnalysisRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the what-if analysis that you are interested in.
    /// </summary>
    [JsonPropertyName("WhatIfAnalysisArn")]
    public required string WhatIfAnalysisArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
