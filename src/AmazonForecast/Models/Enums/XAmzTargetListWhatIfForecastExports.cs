using System;
using System.Text.Json.Serialization;
using AmazonForecast.Core.Enum;

namespace AmazonForecast.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListWhatIfForecastExports>))]
public sealed class XAmzTargetListWhatIfForecastExports : OpenStringEnum<XAmzTargetListWhatIfForecastExports>
{
    private XAmzTargetListWhatIfForecastExports(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListWhatIfForecastExports AmazonForecastListWhatIfForecastExports = new(
        "AmazonForecast.ListWhatIfForecastExports");

    public TResult Match<TResult>(Func<TResult> onAmazonForecastListWhatIfForecastExports,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonForecastListWhatIfForecastExports => onAmazonForecastListWhatIfForecastExports(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonForecastListWhatIfForecastExports, Action<string> otherwise)
    {
        if (this == AmazonForecastListWhatIfForecastExports) onAmazonForecastListWhatIfForecastExports();
        else otherwise(Value);
    }
}
