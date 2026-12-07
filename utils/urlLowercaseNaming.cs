using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ApplicationModels;
using System.Text.RegularExpressions;

public static class UrlLowercaseNaming
{
    public static void Slugify(this MvcOptions options)
    {
        options.Conventions.Add(
            new RouteTokenTransformerConvention(
                new SlugifyParameterTransformer()
            )
        );
    }
}

public class SlugifyParameterTransformer : IOutboundParameterTransformer
{
    public string? TransformOutbound(object? value)
    {
        if (value == null)
            return null;

        return Regex.Replace(
            value.ToString()!,
            "([a-z])([A-Z])",
            "$1-$2"
        ).ToLowerInvariant();
    }
}