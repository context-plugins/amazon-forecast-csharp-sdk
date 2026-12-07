using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonForecast.Core.Extensions;
using AmazonForecast.Core.Models;

namespace AmazonForecast.Models;

public record CreateWhatIfForecastExportRequest
{
    /// <summary>
    /// The name of the what-if forecast to export.
    /// </summary>
    [JsonPropertyName("WhatIfForecastExportName")]
    public required string WhatIfForecastExportName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The list of what-if forecast Amazon Resource Names (ARNs) to export.
    /// </summary>
    [JsonPropertyName("WhatIfForecastArns")]
    public required IReadOnlyList<string> WhatIfForecastArns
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
    /// A list of tags to apply to the what if forecast.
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

    public virtual bool Equals(CreateWhatIfForecastExportRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return WhatIfForecastExportName.ValueEquals(other.WhatIfForecastExportName)
            && WhatIfForecastArns.ValueEquals(other.WhatIfForecastArns)
            && Destination.ValueEquals(other.Destination)
            && Tags.ValueEquals(other.Tags)
            && Format.ValueEquals(other.Format)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(WhatIfForecastExportName);
        hash.AddValue(WhatIfForecastArns);
        hash.AddValue(Destination);
        hash.AddValue(Tags);
        hash.AddValue(Format);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
