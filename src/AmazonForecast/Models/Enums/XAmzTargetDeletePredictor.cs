using System;
using System.Text.Json.Serialization;
using AmazonForecast.Core.Enum;

namespace AmazonForecast.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeletePredictor>))]
public sealed class XAmzTargetDeletePredictor : OpenStringEnum<XAmzTargetDeletePredictor>
{
    private XAmzTargetDeletePredictor(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeletePredictor AmazonForecastDeletePredictor = new(
        "AmazonForecast.DeletePredictor");

    public TResult Match<TResult>(Func<TResult> onAmazonForecastDeletePredictor, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonForecastDeletePredictor => onAmazonForecastDeletePredictor(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonForecastDeletePredictor, Action<string> otherwise)
    {
        if (this == AmazonForecastDeletePredictor) onAmazonForecastDeletePredictor();
        else otherwise(Value);
    }
}
