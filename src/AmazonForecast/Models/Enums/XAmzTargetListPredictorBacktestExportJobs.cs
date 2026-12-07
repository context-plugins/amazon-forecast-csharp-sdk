using System;
using System.Text.Json.Serialization;
using AmazonForecast.Core.Enum;

namespace AmazonForecast.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListPredictorBacktestExportJobs>))]
public sealed class XAmzTargetListPredictorBacktestExportJobs : OpenStringEnum<XAmzTargetListPredictorBacktestExportJobs>
{
    private XAmzTargetListPredictorBacktestExportJobs(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListPredictorBacktestExportJobs AmazonForecastListPredictorBacktestExportJobs = new(
        "AmazonForecast.ListPredictorBacktestExportJobs");

    public TResult Match<TResult>(Func<TResult> onAmazonForecastListPredictorBacktestExportJobs,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonForecastListPredictorBacktestExportJobs => onAmazonForecastListPredictorBacktestExportJobs(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonForecastListPredictorBacktestExportJobs, Action<string> otherwise)
    {
        if (this == AmazonForecastListPredictorBacktestExportJobs) onAmazonForecastListPredictorBacktestExportJobs();
        else otherwise(Value);
    }
}
