using Microsoft.eShopWeb.Web;
using Microsoft.eShopWeb.Web.Extensions;
using Xunit;

namespace Microsoft.eShopWeb.UnitTests.Web.Extensions.CacheHelpersTests;

public class GenerateCatalogItemCacheKey
{
    [Fact]
    public void ReturnsCatalogItemCacheKey()
    {
        var pageIndex = 0;
        int? brandId = null;
        int? typeId = null;

        var result = CacheHelpers.GenerateCatalogItemCacheKey(pageIndex, Constants.ITEMS_PER_PAGE, brandId, typeId);

        Assert.Equal("items-0-10--", result);
    }

    [Fact]
    public void NoFiltersOrBlankTermGiveUnfilteredKey()
    {
        var unfiltered = CacheHelpers.GenerateCatalogItemCacheKey(0, Constants.ITEMS_PER_PAGE, null, null);

        Assert.Equal(unfiltered, CacheHelpers.GenerateCatalogItemCacheKey(0, Constants.ITEMS_PER_PAGE, null, null, null, null, null));
        Assert.Equal(unfiltered, CacheHelpers.GenerateCatalogItemCacheKey(0, Constants.ITEMS_PER_PAGE, null, null, "   "));
    }

    [Fact]
    public void DifferentSearchTermsGiveDifferentKeys()
    {
        var mug = CacheHelpers.GenerateCatalogItemCacheKey(0, Constants.ITEMS_PER_PAGE, null, null, "mug");
        var cup = CacheHelpers.GenerateCatalogItemCacheKey(0, Constants.ITEMS_PER_PAGE, null, null, "cup");

        Assert.NotEqual(mug, cup);
    }

    [Fact]
    public void DifferentMinPricesGiveDifferentKeys()
    {
        var ten = CacheHelpers.GenerateCatalogItemCacheKey(0, Constants.ITEMS_PER_PAGE, null, null, minPrice: 10m);
        var twelve = CacheHelpers.GenerateCatalogItemCacheKey(0, Constants.ITEMS_PER_PAGE, null, null, minPrice: 12m);

        Assert.NotEqual(ten, twelve);
    }

    [Fact]
    public void DifferentMaxPricesGiveDifferentKeys()
    {
        var ten = CacheHelpers.GenerateCatalogItemCacheKey(0, Constants.ITEMS_PER_PAGE, null, null, maxPrice: 10m);
        var twelve = CacheHelpers.GenerateCatalogItemCacheKey(0, Constants.ITEMS_PER_PAGE, null, null, maxPrice: 12m);

        Assert.NotEqual(ten, twelve);
    }

    [Fact]
    public void SameValueAsMinPriceOrMaxPriceGivesDifferentKeys()
    {
        var min = CacheHelpers.GenerateCatalogItemCacheKey(0, Constants.ITEMS_PER_PAGE, null, null, minPrice: 10m);
        var max = CacheHelpers.GenerateCatalogItemCacheKey(0, Constants.ITEMS_PER_PAGE, null, null, maxPrice: 10m);

        Assert.NotEqual(min, max);
    }

    [Fact]
    public void SearchTermIsTrimmedAndCaseInsensitive()
    {
        var padded = CacheHelpers.GenerateCatalogItemCacheKey(0, Constants.ITEMS_PER_PAGE, null, null, " MUG ");
        var plain = CacheHelpers.GenerateCatalogItemCacheKey(0, Constants.ITEMS_PER_PAGE, null, null, "mug");

        Assert.Equal(plain, padded);
    }
}
