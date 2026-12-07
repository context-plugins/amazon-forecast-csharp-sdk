using AmazonForecast.Models.Enums;

namespace AmazonForecast.Requests.DatasetGroups;

/// <summary>
/// The inputs of the UpdateDatasetGroup operation.
/// </summary>
public sealed record UpdateDatasetGroupOperationRequest
{
    public required XAmzTargetUpdateDatasetGroup XAmzTarget { get; init; }
}
