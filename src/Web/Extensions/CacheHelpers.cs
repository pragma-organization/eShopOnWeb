using System;
using System.Globalization;

namespace Microsoft.eShopWeb.Web.Extensions;

public static class CacheHelpers
{
    public static readonly TimeSpan DefaultCacheDuration = TimeSpan.FromSeconds(30);
    private static readonly string _itemsKeyTemplate = "items-{0}-{1}-{2}-{3}";

    public static string GenerateCatalogItemCacheKey(int pageIndex, int itemsPage, int? brandId, int? typeId,
        string? searchTerm = null, decimal? minPrice = null, decimal? maxPrice = null)
    {
        var key = string.Format(_itemsKeyTemplate, pageIndex, itemsPage, brandId, typeId);
        var term = searchTerm?.Trim().ToLowerInvariant() ?? string.Empty;
        if (term.Length == 0 && !minPrice.HasValue && !maxPrice.HasValue)
        {
            return key;
        }

        // The free-text term goes last so a '-' inside it cannot shift the price segments.
        return string.Format(CultureInfo.InvariantCulture, "{0}-{1}-{2}-{3}", key, minPrice, maxPrice, term);
    }

    public static string GenerateBrandsCacheKey()
    {
        return "brands";
    }

    public static string GenerateTypesCacheKey()
    {
        return "types";
    }
}
