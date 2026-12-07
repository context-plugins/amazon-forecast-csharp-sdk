using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonForecast.Core.Extensions;
using AmazonForecast.Core.Models;

namespace AmazonForecast.Models;

public record ParameterRanges
{
    /// <summary>
    /// Specifies the tunable range for each categorical hyperparameter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CategoricalParameterRanges")]
    public IReadOnlyList<CategoricalParameterRange>? CategoricalParameterRanges { get; init; }

    /// <summary>
    /// Specifies the tunable range for each continuous hyperparameter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ContinuousParameterRanges")]
    public IReadOnlyList<ContinuousParameterRange>? ContinuousParameterRanges { get; init; }

    /// <summary>
    /// Specifies the tunable range for each integer hyperparameter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IntegerParameterRanges")]
    public IReadOnlyList<IntegerParameterRange>? IntegerParameterRanges { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ParameterRanges? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CategoricalParameterRanges.ValueEquals(other.CategoricalParameterRanges)
            && ContinuousParameterRanges.ValueEquals(other.ContinuousParameterRanges)
            && IntegerParameterRanges.ValueEquals(other.IntegerParameterRanges)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CategoricalParameterRanges);
        hash.AddValue(ContinuousParameterRanges);
        hash.AddValue(IntegerParameterRanges);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
