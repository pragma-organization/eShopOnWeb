using BlazorShared.Models;
using Microsoft.eShopWeb;
using Microsoft.eShopWeb.ApplicationCore.Entities.BasketAggregate;
using Microsoft.eShopWeb.Infrastructure.Data;
using Microsoft.eShopWeb.PublicApi.Middleware;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Net;
using System.Net.Http.Headers;
using System.Threading.Tasks;

namespace PublicApiIntegrationTests.CatalogItemEndpoints;

[TestClass]
public class DeleteCatalogItemEndpointTest
{
    [TestMethod]
    public async Task ReturnsSuccessGivenValidIdAndAdminUserToken()
    {
        var adminToken = ApiTokenHelper.GetAdminUserToken();
        var client = ProgramTest.NewClient;
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", adminToken);
        var response = await client.DeleteAsync("api/catalog-items/12");
        response.EnsureSuccessStatusCode();
        var stringResponse = await response.Content.ReadAsStringAsync();
        var model = stringResponse.FromJson<DeleteCatalogItemResponse>();

        Assert.AreEqual("Deleted", model!.Status);
    }

    [TestMethod]
    public async Task ReturnsNotFoundGivenInvalidIdAndAdminUserToken()
    {
        var adminToken = ApiTokenHelper.GetAdminUserToken();
        var client = ProgramTest.NewClient;
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", adminToken);
        var response = await client.DeleteAsync("api/catalog-items/0");

        Assert.AreEqual(HttpStatusCode.NotFound, response.StatusCode);
    }

    [TestMethod]
    public async Task ReturnsConflictGivenCatalogItemInBasketAndAdminUserToken()
    {
        int catalogItemId;
        using (var scope = ProgramTest.Services.CreateScope())
        {
            var catalogContext = scope.ServiceProvider.GetRequiredService<CatalogContext>();
            var catalogItem = new Microsoft.eShopWeb.ApplicationCore.Entities.CatalogItem(
                2, 1, "in-use description", $"in-use-{Guid.NewGuid()}", 1.23m, string.Empty);
            catalogContext.CatalogItems.Add(catalogItem);
            await catalogContext.SaveChangesAsync();
            catalogItemId = catalogItem.Id;

            var basket = new Basket($"in-use-buyer-{Guid.NewGuid()}");
            basket.AddItem(catalogItemId, catalogItem.Price);
            catalogContext.Baskets.Add(basket);
            await catalogContext.SaveChangesAsync();
        }

        var adminToken = ApiTokenHelper.GetAdminUserToken();
        var client = ProgramTest.NewClient;
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", adminToken);
        var response = await client.DeleteAsync($"api/catalog-items/{catalogItemId}");

        Assert.AreEqual(HttpStatusCode.Conflict, response.StatusCode);
        var stringResponse = await response.Content.ReadAsStringAsync();
        var error = stringResponse.FromJson<ErrorDetails>();
        Assert.AreEqual(409, error!.StatusCode);
        StringAssert.Contains(error.Message, catalogItemId.ToString());

        var getResponse = await client.GetAsync($"api/catalog-items/{catalogItemId}");
        Assert.AreEqual(HttpStatusCode.OK, getResponse.StatusCode);
    }
}
