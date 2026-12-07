using System;
using System.Text.Json.Serialization;
using AmazonForecast.Core.Enum;

namespace AmazonForecast.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeDatasetGroup>))]
public sealed class XAmzTargetDescribeDatasetGroup : OpenStringEnum<XAmzTargetDescribeDatasetGroup>
{
    private XAmzTargetDescribeDatasetGroup(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeDatasetGroup AmazonForecastDescribeDatasetGroup = new(
        "AmazonForecast.DescribeDatasetGroup");

    public TResult Match<TResult>(Func<TResult> onAmazonForecastDescribeDatasetGroup,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonForecastDescribeDatasetGroup => onAmazonForecastDescribeDatasetGroup(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonForecastDescribeDatasetGroup, Action<string> otherwise)
    {
        if (this == AmazonForecastDescribeDatasetGroup) onAmazonForecastDescribeDatasetGroup();
        else otherwise(Value);
    }
}
