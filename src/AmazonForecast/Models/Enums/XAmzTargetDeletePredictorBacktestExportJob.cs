using System;
using System.Text.Json.Serialization;
using AmazonForecast.Core.Enum;

namespace AmazonForecast.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeletePredictorBacktestExportJob>))]
public sealed class XAmzTargetDeletePredictorBacktestExportJob : OpenStringEnum<XAmzTargetDeletePredictorBacktestExportJob>
{
    private XAmzTargetDeletePredictorBacktestExportJob(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeletePredictorBacktestExportJob AmazonForecastDeletePredictorBacktestExportJob = new(
        "AmazonForecast.DeletePredictorBacktestExportJob");

    public TResult Match<TResult>(Func<TResult> onAmazonForecastDeletePredictorBacktestExportJob,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonForecastDeletePredictorBacktestExportJob => onAmazonForecastDeletePredictorBacktestExportJob(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonForecastDeletePredictorBacktestExportJob, Action<string> otherwise)
    {
        if (this == AmazonForecastDeletePredictorBacktestExportJob) onAmazonForecastDeletePredictorBacktestExportJob();
        else otherwise(Value);
    }
}
