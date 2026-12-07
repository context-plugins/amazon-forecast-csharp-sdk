using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonForecast.Core.Extensions;
using AmazonForecast.Core.Models;

namespace AmazonForecast.Models;

public record DescribeWhatIfForecastExportResponse
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the what-if forecast export.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WhatIfForecastExportArn")]
    public string? WhatIfForecastExportArn { get; init; }

    /// <summary>
    /// The name of the what-if forecast export.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WhatIfForecastExportName")]
    public string? WhatIfForecastExportName { get; init; }

    /// <summary>
    /// An array of Amazon Resource Names (ARNs) that represent all of the what-if forecasts exported in this resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WhatIfForecastArns")]
    public IReadOnlyList<string>? WhatIfForecastArns { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Destination")]
    public DataDestination? Destination { get; init; }

    /// <summary>
    /// If an error occurred, an informational message about the error.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Message")]
    public string? Message { get; init; }

    /// <summary>
    /// The status of the what-if forecast. States include: ACTIVE CREATE_PENDING, CREATE_IN_PROGRESS, CREATE_FAILED CREATE_STOPPING, CREATE_STOPPED DELETE_PENDING, DELETE_IN_PROGRESS, DELETE_FAILED The Status of the what-if forecast export must be ACTIVE before you can access the forecast export.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public string? Status { get; init; }

    /// <summary>
    /// When the what-if forecast export was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreationTime")]
    public DateTimeOffset? CreationTime { get; init; }

    /// <summary>
    /// The approximate time remaining to complete the what-if forecast export, in minutes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EstimatedTimeRemainingInMinutes")]
    public int? EstimatedTimeRemainingInMinutes { get; init; }

    /// <summary>
    /// The last time the resource was modified. The timestamp depends on the status of the job: CREATE_PENDING - The CreationTime. CREATE_IN_PROGRESS - The current timestamp. CREATE_STOPPING - The current timestamp. CREATE_STOPPED - When the job stopped. ACTIVE or CREATE_FAILED - When the job finished or failed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastModificationTime")]
    public DateTimeOffset? LastModificationTime { get; init; }

    /// <summary>
    /// The format of the exported data, CSV or PARQUET.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Format")]
    public string? Format { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeWhatIfForecastExportResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return WhatIfForecastExportArn.ValueEquals(other.WhatIfForecastExportArn)
            && WhatIfForecastExportName.ValueEquals(other.WhatIfForecastExportName)
            && WhatIfForecastArns.ValueEquals(other.WhatIfForecastArns)
            && Destination.ValueEquals(other.Destination)
            && Message.ValueEquals(other.Message)
            && Status.ValueEquals(other.Status)
            && CreationTime.ValueEquals(other.CreationTime)
            && EstimatedTimeRemainingInMinutes.ValueEquals(other.EstimatedTimeRemainingInMinutes)
            && LastModificationTime.ValueEquals(other.LastModificationTime)
            && Format.ValueEquals(other.Format)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(WhatIfForecastExportArn);
        hash.AddValue(WhatIfForecastExportName);
        hash.AddValue(WhatIfForecastArns);
        hash.AddValue(Destination);
        hash.AddValue(Message);
        hash.AddValue(Status);
        hash.AddValue(CreationTime);
        hash.AddValue(EstimatedTimeRemainingInMinutes);
        hash.AddValue(LastModificationTime);
        hash.AddValue(Format);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
