using System;
using System.Text.Json.Serialization;
using AmazonForecast.Core.Enum;

namespace AmazonForecast.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetAccuracyMetrics>))]
public sealed class XAmzTargetGetAccuracyMetrics : OpenStringEnum<XAmzTargetGetAccuracyMetrics>
{
    private XAmzTargetGetAccuracyMetrics(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetAccuracyMetrics AmazonForecastGetAccuracyMetrics = new(
        "AmazonForecast.GetAccuracyMetrics");

    public TResult Match<TResult>(Func<TResult> onAmazonForecastGetAccuracyMetrics, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonForecastGetAccuracyMetrics => onAmazonForecastGetAccuracyMetrics(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonForecastGetAccuracyMetrics, Action<string> otherwise)
    {
        if (this == AmazonForecastGetAccuracyMetrics) onAmazonForecastGetAccuracyMetrics();
        else otherwise(Value);
    }
}
