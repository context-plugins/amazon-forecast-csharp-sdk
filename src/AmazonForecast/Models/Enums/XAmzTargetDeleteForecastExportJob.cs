using System;
using System.Text.Json.Serialization;
using AmazonForecast.Core.Enum;

namespace AmazonForecast.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteForecastExportJob>))]
public sealed class XAmzTargetDeleteForecastExportJob : OpenStringEnum<XAmzTargetDeleteForecastExportJob>
{
    private XAmzTargetDeleteForecastExportJob(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteForecastExportJob AmazonForecastDeleteForecastExportJob = new(
        "AmazonForecast.DeleteForecastExportJob");

    public TResult Match<TResult>(Func<TResult> onAmazonForecastDeleteForecastExportJob,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonForecastDeleteForecastExportJob => onAmazonForecastDeleteForecastExportJob(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonForecastDeleteForecastExportJob, Action<string> otherwise)
    {
        if (this == AmazonForecastDeleteForecastExportJob) onAmazonForecastDeleteForecastExportJob();
        else otherwise(Value);
    }
}
