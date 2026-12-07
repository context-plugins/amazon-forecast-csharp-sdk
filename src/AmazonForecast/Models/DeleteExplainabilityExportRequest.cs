using System;
using System.Text.Json.Serialization;
using AmazonForecast.Core.Models;

namespace AmazonForecast.Models;

public record DeleteExplainabilityExportRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the Explainability export to delete.
    /// </summary>
    [JsonPropertyName("ExplainabilityExportArn")]
    public required string ExplainabilityExportArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
