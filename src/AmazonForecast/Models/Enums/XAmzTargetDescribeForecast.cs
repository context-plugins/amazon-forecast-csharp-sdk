using System;
using System.Text.Json.Serialization;
using AmazonForecast.Core.Enum;

namespace AmazonForecast.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeForecast>))]
public sealed class XAmzTargetDescribeForecast : OpenStringEnum<XAmzTargetDescribeForecast>
{
    private XAmzTargetDescribeForecast(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeForecast AmazonForecastDescribeForecast = new(
        "AmazonForecast.DescribeForecast");

    public TResult Match<TResult>(Func<TResult> onAmazonForecastDescribeForecast, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonForecastDescribeForecast => onAmazonForecastDescribeForecast(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonForecastDescribeForecast, Action<string> otherwise)
    {
        if (this == AmazonForecastDescribeForecast) onAmazonForecastDescribeForecast();
        else otherwise(Value);
    }
}
