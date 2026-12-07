using System;
using System.Text.Json.Serialization;
using AmazonForecast.Core.Enum;

namespace AmazonForecast.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListDatasetGroups>))]
public sealed class XAmzTargetListDatasetGroups : OpenStringEnum<XAmzTargetListDatasetGroups>
{
    private XAmzTargetListDatasetGroups(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListDatasetGroups AmazonForecastListDatasetGroups = new(
        "AmazonForecast.ListDatasetGroups");

    public TResult Match<TResult>(Func<TResult> onAmazonForecastListDatasetGroups, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonForecastListDatasetGroups => onAmazonForecastListDatasetGroups(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonForecastListDatasetGroups, Action<string> otherwise)
    {
        if (this == AmazonForecastListDatasetGroups) onAmazonForecastListDatasetGroups();
        else otherwise(Value);
    }
}
