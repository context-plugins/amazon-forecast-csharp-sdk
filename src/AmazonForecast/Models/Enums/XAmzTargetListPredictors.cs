using System;
using System.Text.Json.Serialization;
using AmazonForecast.Core.Enum;

namespace AmazonForecast.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListPredictors>))]
public sealed class XAmzTargetListPredictors : OpenStringEnum<XAmzTargetListPredictors>
{
    private XAmzTargetListPredictors(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListPredictors AmazonForecastListPredictors = new("AmazonForecast.ListPredictors");

    public TResult Match<TResult>(Func<TResult> onAmazonForecastListPredictors, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonForecastListPredictors => onAmazonForecastListPredictors(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonForecastListPredictors, Action<string> otherwise)
    {
        if (this == AmazonForecastListPredictors) onAmazonForecastListPredictors();
        else otherwise(Value);
    }
}
