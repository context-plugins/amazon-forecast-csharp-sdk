using System;
using System.Text.Json.Serialization;
using AmazonForecast.Core.Models;

namespace AmazonForecast.Models;

public record DescribeMonitorRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the monitor resource to describe.
    /// </summary>
    [JsonPropertyName("MonitorArn")]
    public required string MonitorArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
