using Microsoft.eShopWeb.ApplicationCore.Entities;
using Xunit;

namespace Microsoft.eShopWeb.UnitTests.ApplicationCore.Specifications;

public class CatalogFilterPaginatedSpecification
{
    [Fact]
    public void ReturnsAllCatalogItems()
    {
        var spec = new eShopWeb.ApplicationCore.Specifications.CatalogFilterPaginatedSpecification(0, 10, null, null);

        var result = spec.Evaluate(GetTestCollection());

        Assert.NotNull(result);
        Assert.Equal(4, result.ToList().Count);
    }

    [Fact]
    public void Returns2CatalogItemsWithSameBrandAndTypeId()
    {
        var spec = new eShopWeb.ApplicationCore.Specifications.CatalogFilterPaginatedSpecification(0, 10, 1, 1);

        var result = spec.Evaluate(GetTestCollection()).ToList();

        Assert.NotNull(result);
        Assert.Equal(2, result.ToList().Count);
    }

    [Theory]
    [InlineData("coffee", new[] { "Coffee Mug" })]
    [InlineData("lid", new[] { "Travel Cup" })]
    [InlineData("  MuG ", new[] { "Coffee Mug", "Tea Cup", "Travel Cup", "Mug Rack", "Kids Mug", "Brand Mug", "Gold Mug" })]
    [InlineData("laptop", new string[0])]
    public void SearchMatchesNameOrDescriptionIgnoringCase(string searchTerm, string[] expectedNames)
    {
        var spec = new eShopWeb.ApplicationCore.Specifications.CatalogFilterPaginatedSpecification(0, 10, null, null, searchTerm);

        var result = spec.Evaluate(GetSearchAndPriceTestCollection()).Select(i => i.Name).ToList();

        Assert.Equal(expectedNames, result);
    }

    [Theory]
    [InlineData(12, null, new[] { "Travel Cup", "Mug Rack", "Bottle", "Kids Mug", "Brand Mug", "Gold Mug" })]
    [InlineData(null, 10, new[] { "Coffee Mug", "Tea Cup" })]
    [InlineData(10, 12, new[] { "Tea Cup", "Travel Cup", "Bottle", "Kids Mug", "Brand Mug" })]
    public void PriceBoundsAreInclusive(int? minPrice, int? maxPrice, string[] expectedNames)
    {
        var spec = new eShopWeb.ApplicationCore.Specifications.CatalogFilterPaginatedSpecification(0, 10, null, null,
            minPrice: minPrice, maxPrice: maxPrice);

        var result = spec.Evaluate(GetSearchAndPriceTestCollection()).Select(i => i.Name).ToList();

        Assert.Equal(expectedNames, result);
    }

    [Fact]
    public void AppliesAllFiltersBeforeSkipAndTake()
    {
        var spec = new eShopWeb.ApplicationCore.Specifications.CatalogFilterPaginatedSpecification(1, 2, 1, 1, "mug", 10m, 15m);

        var result = spec.Evaluate(GetSearchAndPriceTestCollection()).Select(i => i.Name).ToList();

        Assert.Equal(new[] { "Travel Cup", "Mug Rack" }, result);
    }

    private static List<CatalogItem> GetSearchAndPriceTestCollection()
    {
        return new List<CatalogItem>()
            {
                new CatalogItem(1, 1, "Ceramic cup", "Coffee Mug", 8.50m, "TestUri"),
                new CatalogItem(1, 1, "Large mug for tea", "Tea Cup", 10.00m, "TestUri"),
                new CatalogItem(1, 1, "Travel MUG with lid", "Travel Cup", 12.00m, "TestUri"),
                new CatalogItem(1, 1, "Plain plate", "Mug Rack", 15.00m, "TestUri"),
                new CatalogItem(1, 1, "Steel bottle", "Bottle", 12.00m, "TestUri"),
                new CatalogItem(2, 1, "Small cup", "Kids Mug", 12.00m, "TestUri"),
                new CatalogItem(1, 2, "Other brand cup", "Brand Mug", 12.00m, "TestUri"),
                new CatalogItem(1, 1, "Premium cup", "Gold Mug", 19.50m, "TestUri"),
            };
    }

    private List<CatalogItem> GetTestCollection()
    {
        var catalogItemList = new List<CatalogItem>();

        catalogItemList.Add(new CatalogItem(1, 1, "Item 1", "Item 1", 1.00m, "TestUri1"));
        catalogItemList.Add(new CatalogItem(1, 1, "Item 1.5", "Item 1.5", 1.50m, "TestUri1"));
        catalogItemList.Add(new CatalogItem(2, 2, "Item 2", "Item 2", 2.00m, "TestUri2"));
        catalogItemList.Add(new CatalogItem(3, 3, "Item 3", "Item 3", 3.00m, "TestUri3"));

        return catalogItemList;
    }
}
