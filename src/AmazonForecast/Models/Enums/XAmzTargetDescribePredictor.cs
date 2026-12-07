using System;
using System.Text.Json.Serialization;
using AmazonForecast.Core.Enum;

namespace AmazonForecast.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribePredictor>))]
public sealed class XAmzTargetDescribePredictor : OpenStringEnum<XAmzTargetDescribePredictor>
{
    private XAmzTargetDescribePredictor(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribePredictor AmazonForecastDescribePredictor = new(
        "AmazonForecast.DescribePredictor");

    public TResult Match<TResult>(Func<TResult> onAmazonForecastDescribePredictor, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonForecastDescribePredictor => onAmazonForecastDescribePredictor(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonForecastDescribePredictor, Action<string> otherwise)
    {
        if (this == AmazonForecastDescribePredictor) onAmazonForecastDescribePredictor();
        else otherwise(Value);
    }
}
