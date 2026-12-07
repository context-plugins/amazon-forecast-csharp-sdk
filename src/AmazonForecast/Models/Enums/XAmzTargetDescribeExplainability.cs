using System;
using System.Text.Json.Serialization;
using AmazonForecast.Core.Enum;

namespace AmazonForecast.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeExplainability>))]
public sealed class XAmzTargetDescribeExplainability : OpenStringEnum<XAmzTargetDescribeExplainability>
{
    private XAmzTargetDescribeExplainability(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeExplainability AmazonForecastDescribeExplainability = new(
        "AmazonForecast.DescribeExplainability");

    public TResult Match<TResult>(Func<TResult> onAmazonForecastDescribeExplainability,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonForecastDescribeExplainability => onAmazonForecastDescribeExplainability(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonForecastDescribeExplainability, Action<string> otherwise)
    {
        if (this == AmazonForecastDescribeExplainability) onAmazonForecastDescribeExplainability();
        else otherwise(Value);
    }
}
