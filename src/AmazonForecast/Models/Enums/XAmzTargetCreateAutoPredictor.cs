using System;
using System.Text.Json.Serialization;
using AmazonForecast.Core.Enum;

namespace AmazonForecast.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetCreateAutoPredictor>))]
public sealed class XAmzTargetCreateAutoPredictor : OpenStringEnum<XAmzTargetCreateAutoPredictor>
{
    private XAmzTargetCreateAutoPredictor(string value) : base(value)
    {
    }

    public static readonly XAmzTargetCreateAutoPredictor AmazonForecastCreateAutoPredictor = new(
        "AmazonForecast.CreateAutoPredictor");

    public TResult Match<TResult>(Func<TResult> onAmazonForecastCreateAutoPredictor, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonForecastCreateAutoPredictor => onAmazonForecastCreateAutoPredictor(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonForecastCreateAutoPredictor, Action<string> otherwise)
    {
        if (this == AmazonForecastCreateAutoPredictor) onAmazonForecastCreateAutoPredictor();
        else otherwise(Value);
    }
}
