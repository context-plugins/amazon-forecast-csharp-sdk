using System;
using System.Text.Json.Serialization;
using AmazonForecast.Core.Enum;

namespace AmazonForecast.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteMonitor>))]
public sealed class XAmzTargetDeleteMonitor : OpenStringEnum<XAmzTargetDeleteMonitor>
{
    private XAmzTargetDeleteMonitor(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteMonitor AmazonForecastDeleteMonitor = new("AmazonForecast.DeleteMonitor");

    public TResult Match<TResult>(Func<TResult> onAmazonForecastDeleteMonitor, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonForecastDeleteMonitor => onAmazonForecastDeleteMonitor(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonForecastDeleteMonitor, Action<string> otherwise)
    {
        if (this == AmazonForecastDeleteMonitor) onAmazonForecastDeleteMonitor();
        else otherwise(Value);
    }
}
