using System.Collections.Generic;
using System.Linq;
using Microsoft.eShopWeb.ApplicationCore.Entities;
using Xunit;

namespace Microsoft.eShopWeb.UnitTests.ApplicationCore.Specifications;

public class CatalogFilterSpecification
{
    [Theory]
    [InlineData(null, null, 5)]
    [InlineData(1, null, 3)]
    [InlineData(2, null, 2)]
    [InlineData(null, 1, 2)]
    [InlineData(null, 3, 1)]
    [InlineData(1, 3, 1)]
    [InlineData(2, 3, 0)]
    public void MatchesExpectedNumberOfItems(int? brandId, int? typeId, int expectedCount)
    {
        var spec = new eShopWeb.ApplicationCore.Specifications.CatalogFilterSpecification(brandId, typeId);

        var result = spec.Evaluate(GetTestItemCollection()).ToList();

        Assert.Equal(expectedCount, result.Count());
    }

    [Fact]
    public void SearchMatchesNameOnly()
    {
        var spec = new eShopWeb.ApplicationCore.Specifications.CatalogFilterSpecification(null, null, searchTerm: "coffee");

        var result = spec.Evaluate(GetSearchAndPriceTestCollection()).Select(i => i.Name).ToList();

        Assert.Equal(new[] { "Coffee Mug" }, result);
    }

    [Fact]
    public void SearchMatchesDescriptionOnly()
    {
        var spec = new eShopWeb.ApplicationCore.Specifications.CatalogFilterSpecification(null, null, searchTerm: "lid");

        var result = spec.Evaluate(GetSearchAndPriceTestCollection()).Select(i => i.Name).ToList();

        Assert.Equal(new[] { "Travel Cup" }, result);
    }

    [Fact]
    public void SearchTrimsTermAndIgnoresCase()
    {
        var spec = new eShopWeb.ApplicationCore.Specifications.CatalogFilterSpecification(null, null, searchTerm: "  MuG ");

        var result = spec.Evaluate(GetSearchAndPriceTestCollection()).Select(i => i.Name).ToList();

        Assert.Equal(new[] { "Coffee Mug", "Tea Cup", "Travel Cup", "Mug Rack", "Kids Mug", "Brand Mug", "Gold Mug" }, result);
    }

    [Theory]
    [InlineData("laptop", 0)]
    [InlineData("   ", 8)]
    public void SearchWithUnmatchedOrBlankTermReturnsExpectedCount(string searchTerm, int expectedCount)
    {
        var spec = new eShopWeb.ApplicationCore.Specifications.CatalogFilterSpecification(null, null, searchTerm: searchTerm);

        var result = spec.Evaluate(GetSearchAndPriceTestCollection()).ToList();

        Assert.Equal(expectedCount, result.Count);
    }

    [Theory]
    [InlineData(12, null, 6)]
    [InlineData(null, 10, 2)]
    [InlineData(10, 12, 5)]
    public void PriceBoundsAreInclusive(int? minPrice, int? maxPrice, int expectedCount)
    {
        var spec = new eShopWeb.ApplicationCore.Specifications.CatalogFilterSpecification(null, null,
            minPrice: minPrice, maxPrice: maxPrice);

        var result = spec.Evaluate(GetSearchAndPriceTestCollection()).ToList();

        Assert.Equal(expectedCount, result.Count);
        Assert.All(result, i => Assert.True((!minPrice.HasValue || i.Price >= minPrice) && (!maxPrice.HasValue || i.Price <= maxPrice)));
    }

    [Fact]
    public void CombinesBrandTypeSearchAndPriceRange()
    {
        var spec = new eShopWeb.ApplicationCore.Specifications.CatalogFilterSpecification(1, 1, "mug", 10m, 15m);

        var result = spec.Evaluate(GetSearchAndPriceTestCollection()).ToList();

        Assert.Equal(3, result.Count);
    }

    private static List<CatalogItem> GetSearchAndPriceTestCollection()
    {
        return new List<CatalogItem>()
            {
                new CatalogItem(1, 1, "Ceramic cup", "Coffee Mug", 8.50m, "FakePath"),
                new CatalogItem(1, 1, "Large mug for tea", "Tea Cup", 10.00m, "FakePath"),
                new CatalogItem(1, 1, "Travel MUG with lid", "Travel Cup", 12.00m, "FakePath"),
                new CatalogItem(1, 1, "Plain plate", "Mug Rack", 15.00m, "FakePath"),
                new CatalogItem(1, 1, "Steel bottle", "Bottle", 12.00m, "FakePath"),
                new CatalogItem(2, 1, "Small cup", "Kids Mug", 12.00m, "FakePath"),
                new CatalogItem(1, 2, "Other brand cup", "Brand Mug", 12.00m, "FakePath"),
                new CatalogItem(1, 1, "Premium cup", "Gold Mug", 19.50m, "FakePath"),
            };
    }

    public List<CatalogItem> GetTestItemCollection()
    {
        return new List<CatalogItem>()
            {
                new CatalogItem(1, 1, "Description", "Name", 0, "FakePath"),
                new CatalogItem(2, 1, "Description", "Name", 0, "FakePath"),
                new CatalogItem(3, 1, "Description", "Name", 0, "FakePath"),
                new CatalogItem(1, 2, "Description", "Name", 0, "FakePath"),
                new CatalogItem(2, 2, "Description", "Name", 0, "FakePath"),
            };
    }
}
