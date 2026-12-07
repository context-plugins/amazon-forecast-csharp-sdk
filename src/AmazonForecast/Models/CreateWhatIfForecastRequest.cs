using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonForecast.Core.Extensions;
using AmazonForecast.Core.Models;

namespace AmazonForecast.Models;

public record CreateWhatIfForecastRequest
{
    /// <summary>
    /// The name of the what-if forecast. Names must be unique within each what-if analysis.
    /// </summary>
    [JsonPropertyName("WhatIfForecastName")]
    public required string WhatIfForecastName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the what-if analysis.
    /// </summary>
    [JsonPropertyName("WhatIfAnalysisArn")]
    public required string WhatIfAnalysisArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The transformations that are applied to the baseline time series. Each transformation contains an action and a set of conditions. An action is applied only when all conditions are met. If no conditions are provided, the action is applied to all items.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TimeSeriesTransformations")]
    public IReadOnlyList<TimeSeriesTransformation>? TimeSeriesTransformations { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TimeSeriesReplacementsDataSource")]
    public TimeSeriesReplacementsDataSource? TimeSeriesReplacementsDataSource { get; init; }

    /// <summary>
    /// A list of tags to apply to the what if forecast.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateWhatIfForecastRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return WhatIfForecastName.ValueEquals(other.WhatIfForecastName)
            && WhatIfAnalysisArn.ValueEquals(other.WhatIfAnalysisArn)
            && TimeSeriesTransformations.ValueEquals(other.TimeSeriesTransformations)
            && TimeSeriesReplacementsDataSource.ValueEquals(other.TimeSeriesReplacementsDataSource)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(WhatIfForecastName);
        hash.AddValue(WhatIfAnalysisArn);
        hash.AddValue(TimeSeriesTransformations);
        hash.AddValue(TimeSeriesReplacementsDataSource);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
