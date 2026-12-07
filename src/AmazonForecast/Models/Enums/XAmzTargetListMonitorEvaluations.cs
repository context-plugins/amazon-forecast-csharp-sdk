using System;
using System.Text.Json.Serialization;
using AmazonForecast.Core.Enum;

namespace AmazonForecast.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListMonitorEvaluations>))]
public sealed class XAmzTargetListMonitorEvaluations : OpenStringEnum<XAmzTargetListMonitorEvaluations>
{
    private XAmzTargetListMonitorEvaluations(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListMonitorEvaluations AmazonForecastListMonitorEvaluations = new(
        "AmazonForecast.ListMonitorEvaluations");

    public TResult Match<TResult>(Func<TResult> onAmazonForecastListMonitorEvaluations,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonForecastListMonitorEvaluations => onAmazonForecastListMonitorEvaluations(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonForecastListMonitorEvaluations, Action<string> otherwise)
    {
        if (this == AmazonForecastListMonitorEvaluations) onAmazonForecastListMonitorEvaluations();
        else otherwise(Value);
    }
}
