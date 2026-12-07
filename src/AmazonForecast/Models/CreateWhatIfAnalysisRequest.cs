using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonForecast.Core.Extensions;
using AmazonForecast.Core.Models;

namespace AmazonForecast.Models;

public record CreateWhatIfAnalysisRequest
{
    /// <summary>
    /// The name of the what-if analysis. Each name must be unique.
    /// </summary>
    [JsonPropertyName("WhatIfAnalysisName")]
    public required string WhatIfAnalysisName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the baseline forecast.
    /// </summary>
    [JsonPropertyName("ForecastArn")]
    public required string ForecastArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TimeSeriesSelector")]
    public TimeSeriesSelector? TimeSeriesSelector { get; init; }

    /// <summary>
    /// A list of tags to apply to the what if forecast.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateWhatIfAnalysisRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return WhatIfAnalysisName.ValueEquals(other.WhatIfAnalysisName)
            && ForecastArn.ValueEquals(other.ForecastArn)
            && TimeSeriesSelector.ValueEquals(other.TimeSeriesSelector)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(WhatIfAnalysisName);
        hash.AddValue(ForecastArn);
        hash.AddValue(TimeSeriesSelector);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
