using System;
using System.Text.Json.Serialization;
using AmazonForecast.Core.Enum;

namespace AmazonForecast.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListWhatIfForecasts>))]
public sealed class XAmzTargetListWhatIfForecasts : OpenStringEnum<XAmzTargetListWhatIfForecasts>
{
    private XAmzTargetListWhatIfForecasts(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListWhatIfForecasts AmazonForecastListWhatIfForecasts = new(
        "AmazonForecast.ListWhatIfForecasts");

    public TResult Match<TResult>(Func<TResult> onAmazonForecastListWhatIfForecasts, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonForecastListWhatIfForecasts => onAmazonForecastListWhatIfForecasts(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonForecastListWhatIfForecasts, Action<string> otherwise)
    {
        if (this == AmazonForecastListWhatIfForecasts) onAmazonForecastListWhatIfForecasts();
        else otherwise(Value);
    }
}
