using System;
using System.Text.Json.Serialization;
using AmazonForecast.Core.Enum;

namespace AmazonForecast.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteResourceTree>))]
public sealed class XAmzTargetDeleteResourceTree : OpenStringEnum<XAmzTargetDeleteResourceTree>
{
    private XAmzTargetDeleteResourceTree(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteResourceTree AmazonForecastDeleteResourceTree = new(
        "AmazonForecast.DeleteResourceTree");

    public TResult Match<TResult>(Func<TResult> onAmazonForecastDeleteResourceTree, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonForecastDeleteResourceTree => onAmazonForecastDeleteResourceTree(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonForecastDeleteResourceTree, Action<string> otherwise)
    {
        if (this == AmazonForecastDeleteResourceTree) onAmazonForecastDeleteResourceTree();
        else otherwise(Value);
    }
}
