using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonForecast.Core.Extensions;
using AmazonForecast.Core.Models;

namespace AmazonForecast.Models;

public record PredictorBaseline
{
    /// <summary>
    /// The initial accuracy metrics for the predictor. Use these metrics as a baseline for comparison purposes as you use your predictor and the metrics change.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BaselineMetrics")]
    public IReadOnlyList<BaselineMetric>? BaselineMetrics { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PredictorBaseline? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return BaselineMetrics.ValueEquals(other.BaselineMetrics)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(BaselineMetrics);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
