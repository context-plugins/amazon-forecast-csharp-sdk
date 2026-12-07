using System;
using System.Text.Json.Serialization;
using AmazonForecast.Core.Models;

namespace AmazonForecast.Models;

public record MonitorConfig
{
    /// <summary>
    /// The name of the monitor resource.
    /// </summary>
    [JsonPropertyName("MonitorName")]
    public required string MonitorName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
