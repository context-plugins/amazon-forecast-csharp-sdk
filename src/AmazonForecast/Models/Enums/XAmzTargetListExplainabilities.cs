using System;
using System.Text.Json.Serialization;
using AmazonForecast.Core.Enum;

namespace AmazonForecast.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListExplainabilities>))]
public sealed class XAmzTargetListExplainabilities : OpenStringEnum<XAmzTargetListExplainabilities>
{
    private XAmzTargetListExplainabilities(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListExplainabilities AmazonForecastListExplainabilities = new(
        "AmazonForecast.ListExplainabilities");

    public TResult Match<TResult>(Func<TResult> onAmazonForecastListExplainabilities,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonForecastListExplainabilities => onAmazonForecastListExplainabilities(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonForecastListExplainabilities, Action<string> otherwise)
    {
        if (this == AmazonForecastListExplainabilities) onAmazonForecastListExplainabilities();
        else otherwise(Value);
    }
}
