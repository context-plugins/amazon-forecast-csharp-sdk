using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonForecast.Core.Extensions;
using AmazonForecast.Core.Models;

namespace AmazonForecast.Models;

public record UpdateDatasetGroupRequest
{
    /// <summary>
    /// The ARN of the dataset group.
    /// </summary>
    [JsonPropertyName("DatasetGroupArn")]
    public required string DatasetGroupArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// An array of the Amazon Resource Names (ARNs) of the datasets to add to the dataset group.
    /// </summary>
    [JsonPropertyName("DatasetArns")]
    public required IReadOnlyList<string> DatasetArns
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UpdateDatasetGroupRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DatasetGroupArn.ValueEquals(other.DatasetGroupArn)
            && DatasetArns.ValueEquals(other.DatasetArns)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DatasetGroupArn);
        hash.AddValue(DatasetArns);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
