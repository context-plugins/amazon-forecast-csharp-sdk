using AmazonForecast.Models.Enums;

namespace AmazonForecast.Requests.MonitorApi;

/// <summary>
/// The inputs of the DescribeMonitor operation.
/// </summary>
public sealed record DescribeMonitorOperationRequest
{
    public required XAmzTargetDescribeMonitor XAmzTarget { get; init; }
}
