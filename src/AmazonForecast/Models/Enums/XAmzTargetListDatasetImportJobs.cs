using System;
using System.Text.Json.Serialization;
using AmazonForecast.Core.Enum;

namespace AmazonForecast.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListDatasetImportJobs>))]
public sealed class XAmzTargetListDatasetImportJobs : OpenStringEnum<XAmzTargetListDatasetImportJobs>
{
    private XAmzTargetListDatasetImportJobs(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListDatasetImportJobs AmazonForecastListDatasetImportJobs = new(
        "AmazonForecast.ListDatasetImportJobs");

    public TResult Match<TResult>(Func<TResult> onAmazonForecastListDatasetImportJobs,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonForecastListDatasetImportJobs => onAmazonForecastListDatasetImportJobs(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonForecastListDatasetImportJobs, Action<string> otherwise)
    {
        if (this == AmazonForecastListDatasetImportJobs) onAmazonForecastListDatasetImportJobs();
        else otherwise(Value);
    }
}
