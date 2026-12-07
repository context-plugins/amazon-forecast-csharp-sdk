using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonForecast.Core.Extensions;
using AmazonForecast.Core.Models;

namespace AmazonForecast.Models;

public record TimeSeriesTransformation
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Action")]
    public ActionModel? Action { get; init; }

    /// <summary>
    /// An array of conditions that define which members of the related time series are transformed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TimeSeriesConditions")]
    public IReadOnlyList<TimeSeriesCondition>? TimeSeriesConditions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(TimeSeriesTransformation? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Action.ValueEquals(other.Action)
            && TimeSeriesConditions.ValueEquals(other.TimeSeriesConditions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Action);
        hash.AddValue(TimeSeriesConditions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
