using System;
using System.Text.Json.Serialization;
using AmazonForecast.Core.Enum;

namespace AmazonForecast.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListExplainabilityExports>))]
public sealed class XAmzTargetListExplainabilityExports : OpenStringEnum<XAmzTargetListExplainabilityExports>
{
    private XAmzTargetListExplainabilityExports(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListExplainabilityExports AmazonForecastListExplainabilityExports = new(
        "AmazonForecast.ListExplainabilityExports");

    public TResult Match<TResult>(Func<TResult> onAmazonForecastListExplainabilityExports,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonForecastListExplainabilityExports => onAmazonForecastListExplainabilityExports(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonForecastListExplainabilityExports, Action<string> otherwise)
    {
        if (this == AmazonForecastListExplainabilityExports) onAmazonForecastListExplainabilityExports();
        else otherwise(Value);
    }
}
