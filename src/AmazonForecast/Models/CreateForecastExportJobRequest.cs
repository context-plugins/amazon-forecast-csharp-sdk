using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonForecast.Core.Extensions;
using AmazonForecast.Core.Models;

namespace AmazonForecast.Models;

public record CreateForecastExportJobRequest
{
    /// <summary>
    /// The name for the forecast export job.
    /// </summary>
    [JsonPropertyName("ForecastExportJobName")]
    public required string ForecastExportJobName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the forecast that you want to export.
    /// </summary>
    [JsonPropertyName("ForecastArn")]
    public required string ForecastArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("Destination")]
    public required DataDestination Destination
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The optional metadata that you apply to the forecast export job to help you categorize and organize them. Each tag consists of a key and an optional value, both of which you define. The following basic restrictions apply to tags: Maximum number of tags per resource - 50. For each resource, each tag key must be unique, and each tag key can have only one value. Maximum key length - 128 Unicode characters in UTF-8. Maximum value length - 256 Unicode characters in UTF-8. If your tagging schema is used across multiple services and resources, remember that other services may have restrictions on all
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    /// <summary>
    /// The format of the exported data, CSV or PARQUET. The default value is CSV.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Format")]
    public string? Format { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateForecastExportJobRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ForecastExportJobName.ValueEquals(other.ForecastExportJobName)
            && ForecastArn.ValueEquals(other.ForecastArn)
            && Destination.ValueEquals(other.Destination)
            && Tags.ValueEquals(other.Tags)
            && Format.ValueEquals(other.Format)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ForecastExportJobName);
        hash.AddValue(ForecastArn);
        hash.AddValue(Destination);
        hash.AddValue(Tags);
        hash.AddValue(Format);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
