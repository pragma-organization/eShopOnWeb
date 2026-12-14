using BlazorShared.Models;
using Microsoft.eShopWeb;
using Microsoft.eShopWeb.PublicApi.CatalogItemEndpoints;
using Microsoft.eShopWeb.Web.ViewModels;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net;
using System.Threading.Tasks;

namespace PublicApiIntegrationTests.CatalogItemEndpoints;

[TestClass]
public class CatalogItemListPagedEndpoint
{
    [TestMethod]
    public async Task ReturnsFirst10CatalogItems()
    {
        var client = ProgramTest.NewClient;
        var response = await client.GetAsync("/api/catalog-items?pageSize=10");
        response.EnsureSuccessStatusCode();
        var stringResponse = await response.Content.ReadAsStringAsync();
        var model = stringResponse.FromJson<CatalogIndexViewModel>();

        Assert.AreEqual(10, model!.CatalogItems.Count());
    }

    [TestMethod]
    public async Task ReturnsCorrectCatalogItemsGivenPageIndex1()
    {

        var pageSize = 10;
        var pageIndex = 1;

        var client = ProgramTest.NewClient;
        var response = await client.GetAsync($"/api/catalog-items");
        response.EnsureSuccessStatusCode();
        var stringResponse = await response.Content.ReadAsStringAsync();
        var model = stringResponse.FromJson<ListPagedCatalogItemResponse>();
        var totalItem = model!.CatalogItems.Count();

        var response2 = await client.GetAsync($"/api/catalog-items?pageSize={pageSize}&pageIndex={pageIndex}");
        response.EnsureSuccessStatusCode();
        var stringResponse2 = await response2.Content.ReadAsStringAsync();
        var model2 = stringResponse2.FromJson<ListPagedCatalogItemResponse>();

        var totalExpected = totalItem - (pageSize * pageIndex);

        Assert.AreEqual(totalExpected, model2!.CatalogItems.Count());
    }

    [TestMethod]
    public async Task SearchTermMugReturnsOnlyMatchingItems()
    {
        var client = ProgramTest.NewClient;
        var response = await client.GetAsync("/api/catalog-items?searchTerm=mug");

        Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        var model = (await response.Content.ReadAsStringAsync()).FromJson<ListPagedCatalogItemResponse>();
        var names = model!.CatalogItems.Select(i => i.Name).OrderBy(n => n, StringComparer.Ordinal).ToList();
        CollectionAssert.AreEqual(new[] { ".NET Black & White Mug", "Cup<T> White Mug" }, names);
        Assert.IsTrue(model.CatalogItems.All(i =>
            i.Name.Contains("mug", StringComparison.OrdinalIgnoreCase) ||
            i.Description.Contains("mug", StringComparison.OrdinalIgnoreCase)));
    }

    [TestMethod]
    public async Task PriceRangeFiltersAndComputesPageCount()
    {
        var client = ProgramTest.NewClient;
        var response = await client.GetAsync("/api/catalog-items?minPrice=10&maxPrice=15");
        response.EnsureSuccessStatusCode();
        var model = (await response.Content.ReadAsStringAsync()).FromJson<ListPagedCatalogItemResponse>();
        var itemCount = model!.CatalogItems.Count;

        Assert.IsTrue(itemCount > 0);
        Assert.IsTrue(model.CatalogItems.All(i => i.Price >= 10m && i.Price <= 15m));
        Assert.IsFalse(model.CatalogItems.Any(i => i.Price == 8.50m || i.Price == 19.50m));

        var pagedResponse = await client.GetAsync("/api/catalog-items?minPrice=10&maxPrice=15&pageSize=5");
        pagedResponse.EnsureSuccessStatusCode();
        var pagedModel = (await pagedResponse.Content.ReadAsStringAsync()).FromJson<ListPagedCatalogItemResponse>();

        Assert.AreEqual((int)Math.Ceiling(itemCount / 5m), pagedModel!.PageCount);
    }

    [DataTestMethod]
    [DataRow("minPrice=20&maxPrice=10")]
    [DataRow("minPrice=-1")]
    [DataRow("maxPrice=-1")]
    public async Task InvalidPriceBoundsReturnBadRequest(string query)
    {
        var client = ProgramTest.NewClient;
        var response = await client.GetAsync($"/api/catalog-items?{query}");

        Assert.AreEqual(HttpStatusCode.BadRequest, response.StatusCode);
        var error = (await response.Content.ReadAsStringAsync()).FromJson<ErrorDetails>();
        Assert.AreEqual(400, error!.StatusCode);
        Assert.IsFalse(string.IsNullOrWhiteSpace(error.Message));
    }

    [DataTestMethod]
    [DataRow("catalog-items")]
    [DataRow("catalog-brands")]
    [DataRow("catalog-types")]
    [DataRow("catalog-items/1")]
    public async Task SuccessFullMutipleParallelCall(string endpointName)
    {
        var client = ProgramTest.NewClient;
        var tasks = new List<Task<HttpResponseMessage>>();

        for (int i = 0; i < 100; i++)
        {
            var task = client.GetAsync($"/api/{endpointName}");
            tasks.Add(task);
        }
        await Task.WhenAll(tasks.ToList());
        var totalKO = tasks.Count(t => t.Result.StatusCode != HttpStatusCode.OK);

        Assert.AreEqual(0, totalKO);
    }
}
