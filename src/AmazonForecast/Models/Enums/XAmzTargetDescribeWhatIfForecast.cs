using System;
using System.Text.Json.Serialization;
using AmazonForecast.Core.Enum;

namespace AmazonForecast.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeWhatIfForecast>))]
public sealed class XAmzTargetDescribeWhatIfForecast : OpenStringEnum<XAmzTargetDescribeWhatIfForecast>
{
    private XAmzTargetDescribeWhatIfForecast(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeWhatIfForecast AmazonForecastDescribeWhatIfForecast = new(
        "AmazonForecast.DescribeWhatIfForecast");

    public TResult Match<TResult>(Func<TResult> onAmazonForecastDescribeWhatIfForecast,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonForecastDescribeWhatIfForecast => onAmazonForecastDescribeWhatIfForecast(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonForecastDescribeWhatIfForecast, Action<string> otherwise)
    {
        if (this == AmazonForecastDescribeWhatIfForecast) onAmazonForecastDescribeWhatIfForecast();
        else otherwise(Value);
    }
}
