using System;
using System.Text.Json.Serialization;
using AmazonForecast.Core.Enum;

namespace AmazonForecast.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListWhatIfAnalyses>))]
public sealed class XAmzTargetListWhatIfAnalyses : OpenStringEnum<XAmzTargetListWhatIfAnalyses>
{
    private XAmzTargetListWhatIfAnalyses(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListWhatIfAnalyses AmazonForecastListWhatIfAnalyses = new(
        "AmazonForecast.ListWhatIfAnalyses");

    public TResult Match<TResult>(Func<TResult> onAmazonForecastListWhatIfAnalyses, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonForecastListWhatIfAnalyses => onAmazonForecastListWhatIfAnalyses(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonForecastListWhatIfAnalyses, Action<string> otherwise)
    {
        if (this == AmazonForecastListWhatIfAnalyses) onAmazonForecastListWhatIfAnalyses();
        else otherwise(Value);
    }
}
