using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonForecast.Core.Extensions;
using AmazonForecast.Core.Models;

namespace AmazonForecast.Models;

public record CreateExplainabilityExportRequest
{
    /// <summary>
    /// A unique name for the Explainability export.
    /// </summary>
    [JsonPropertyName("ExplainabilityExportName")]
    public required string ExplainabilityExportName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the Explainability to export.
    /// </summary>
    [JsonPropertyName("ExplainabilityArn")]
    public required string ExplainabilityArn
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
    /// Optional metadata to help you categorize and organize your resources. Each tag consists of a key and an optional value, both of which you define. Tag keys and values are case sensitive. The following restrictions apply to tags: For each resource, each tag key must be unique and each tag key must have one value. Maximum number of tags per resource: 50. Maximum key length: 128 Unicode characters in UTF-8. Maximum value length: 256 Unicode characters in UTF-8. Accepted characters: all letters and numbers, spaces representable in UTF-8, and + - = . _ : / @. If your tagging schema is used across ot
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    /// <summary>
    /// The format of the exported data, CSV or PARQUET.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Format")]
    public string? Format { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateExplainabilityExportRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ExplainabilityExportName.ValueEquals(other.ExplainabilityExportName)
            && ExplainabilityArn.ValueEquals(other.ExplainabilityArn)
            && Destination.ValueEquals(other.Destination)
            && Tags.ValueEquals(other.Tags)
            && Format.ValueEquals(other.Format)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ExplainabilityExportName);
        hash.AddValue(ExplainabilityArn);
        hash.AddValue(Destination);
        hash.AddValue(Tags);
        hash.AddValue(Format);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
