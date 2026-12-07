using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonForecast.Core.Extensions;
using AmazonForecast.Core.Models;

namespace AmazonForecast.Models;

public record DataConfig
{
    /// <summary>
    /// The ARN of the dataset group used to train the predictor.
    /// </summary>
    [JsonPropertyName("DatasetGroupArn")]
    public required string DatasetGroupArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Aggregation and filling options for attributes in your dataset group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AttributeConfigs")]
    public IReadOnlyList<AttributeConfig>? AttributeConfigs { get; init; }

    /// <summary>
    /// Additional built-in datasets like Holidays and the Weather Index.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AdditionalDatasets")]
    public IReadOnlyList<AdditionalDataset>? AdditionalDatasets { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DataConfig? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DatasetGroupArn.ValueEquals(other.DatasetGroupArn)
            && AttributeConfigs.ValueEquals(other.AttributeConfigs)
            && AdditionalDatasets.ValueEquals(other.AdditionalDatasets)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DatasetGroupArn);
        hash.AddValue(AttributeConfigs);
        hash.AddValue(AdditionalDatasets);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
