using System;
using System.Text.Json.Serialization;
using AmazonForecast.Core.Enum;

namespace AmazonForecast.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeForecastExportJob>))]
public sealed class XAmzTargetDescribeForecastExportJob : OpenStringEnum<XAmzTargetDescribeForecastExportJob>
{
    private XAmzTargetDescribeForecastExportJob(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeForecastExportJob AmazonForecastDescribeForecastExportJob = new(
        "AmazonForecast.DescribeForecastExportJob");

    public TResult Match<TResult>(Func<TResult> onAmazonForecastDescribeForecastExportJob,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonForecastDescribeForecastExportJob => onAmazonForecastDescribeForecastExportJob(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonForecastDescribeForecastExportJob, Action<string> otherwise)
    {
        if (this == AmazonForecastDescribeForecastExportJob) onAmazonForecastDescribeForecastExportJob();
        else otherwise(Value);
    }
}
