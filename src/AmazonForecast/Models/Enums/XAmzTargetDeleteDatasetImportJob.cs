using System;
using System.Text.Json.Serialization;
using AmazonForecast.Core.Enum;

namespace AmazonForecast.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteDatasetImportJob>))]
public sealed class XAmzTargetDeleteDatasetImportJob : OpenStringEnum<XAmzTargetDeleteDatasetImportJob>
{
    private XAmzTargetDeleteDatasetImportJob(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteDatasetImportJob AmazonForecastDeleteDatasetImportJob = new(
        "AmazonForecast.DeleteDatasetImportJob");

    public TResult Match<TResult>(Func<TResult> onAmazonForecastDeleteDatasetImportJob,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonForecastDeleteDatasetImportJob => onAmazonForecastDeleteDatasetImportJob(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonForecastDeleteDatasetImportJob, Action<string> otherwise)
    {
        if (this == AmazonForecastDeleteDatasetImportJob) onAmazonForecastDeleteDatasetImportJob();
        else otherwise(Value);
    }
}
