using System;
using System.Text.Json.Serialization;
using AmazonForecast.Core.Enum;

namespace AmazonForecast.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeWhatIfAnalysis>))]
public sealed class XAmzTargetDescribeWhatIfAnalysis : OpenStringEnum<XAmzTargetDescribeWhatIfAnalysis>
{
    private XAmzTargetDescribeWhatIfAnalysis(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeWhatIfAnalysis AmazonForecastDescribeWhatIfAnalysis = new(
        "AmazonForecast.DescribeWhatIfAnalysis");

    public TResult Match<TResult>(Func<TResult> onAmazonForecastDescribeWhatIfAnalysis,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonForecastDescribeWhatIfAnalysis => onAmazonForecastDescribeWhatIfAnalysis(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonForecastDescribeWhatIfAnalysis, Action<string> otherwise)
    {
        if (this == AmazonForecastDescribeWhatIfAnalysis) onAmazonForecastDescribeWhatIfAnalysis();
        else otherwise(Value);
    }
}
