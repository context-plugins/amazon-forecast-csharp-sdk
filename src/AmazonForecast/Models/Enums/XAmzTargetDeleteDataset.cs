using System;
using System.Text.Json.Serialization;
using AmazonForecast.Core.Enum;

namespace AmazonForecast.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteDataset>))]
public sealed class XAmzTargetDeleteDataset : OpenStringEnum<XAmzTargetDeleteDataset>
{
    private XAmzTargetDeleteDataset(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteDataset AmazonForecastDeleteDataset = new("AmazonForecast.DeleteDataset");

    public TResult Match<TResult>(Func<TResult> onAmazonForecastDeleteDataset, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonForecastDeleteDataset => onAmazonForecastDeleteDataset(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonForecastDeleteDataset, Action<string> otherwise)
    {
        if (this == AmazonForecastDeleteDataset) onAmazonForecastDeleteDataset();
        else otherwise(Value);
    }
}
