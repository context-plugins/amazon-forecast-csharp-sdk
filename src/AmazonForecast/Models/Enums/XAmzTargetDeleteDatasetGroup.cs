using System;
using System.Text.Json.Serialization;
using AmazonForecast.Core.Enum;

namespace AmazonForecast.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteDatasetGroup>))]
public sealed class XAmzTargetDeleteDatasetGroup : OpenStringEnum<XAmzTargetDeleteDatasetGroup>
{
    private XAmzTargetDeleteDatasetGroup(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteDatasetGroup AmazonForecastDeleteDatasetGroup = new(
        "AmazonForecast.DeleteDatasetGroup");

    public TResult Match<TResult>(Func<TResult> onAmazonForecastDeleteDatasetGroup, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonForecastDeleteDatasetGroup => onAmazonForecastDeleteDatasetGroup(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonForecastDeleteDatasetGroup, Action<string> otherwise)
    {
        if (this == AmazonForecastDeleteDatasetGroup) onAmazonForecastDeleteDatasetGroup();
        else otherwise(Value);
    }
}
