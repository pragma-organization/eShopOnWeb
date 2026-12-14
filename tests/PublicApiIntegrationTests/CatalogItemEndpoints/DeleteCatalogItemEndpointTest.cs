using BlazorShared.Models;
using Microsoft.eShopWeb;
using Microsoft.eShopWeb.ApplicationCore.Entities.BasketAggregate;
using Microsoft.eShopWeb.Infrastructure.Data;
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
    public async Task ReturnsConflictGivenItemInActiveBasketAndAdminUserToken()
    {
        int itemId;
        using (var scope = ProgramTest.Services.CreateScope())
        {
            var catalogContext = scope.ServiceProvider.GetRequiredService<CatalogContext>();
            var item = new Microsoft.eShopWeb.ApplicationCore.Entities.CatalogItem(2, 1, "test description", $"in-basket {Guid.NewGuid()}", 1.23m, "");
            catalogContext.CatalogItems.Add(item);
            await catalogContext.SaveChangesAsync();

            var basket = new Basket($"buyer-{Guid.NewGuid()}");
            basket.AddItem(item.Id, 1.23m);
            catalogContext.Baskets.Add(basket);
            await catalogContext.SaveChangesAsync();

            itemId = item.Id;
        }

        var adminToken = ApiTokenHelper.GetAdminUserToken();
        var client = ProgramTest.NewClient;
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", adminToken);
        var response = await client.DeleteAsync($"api/catalog-items/{itemId}");

        Assert.AreEqual(HttpStatusCode.Conflict, response.StatusCode);
        var stringResponse = await response.Content.ReadAsStringAsync();
        var model = stringResponse.FromJson<ErrorDetails>();
        Assert.AreEqual(409, model!.StatusCode);

        var getResponse = await ProgramTest.NewClient.GetAsync($"api/catalog-items/{itemId}");
        Assert.AreEqual(HttpStatusCode.OK, getResponse.StatusCode);
    }

    [TestMethod]
    public async Task ReturnsUnauthorizedGivenNoToken()
    {
        var client = ProgramTest.NewClient;
        var response = await client.DeleteAsync("api/catalog-items/0");

        Assert.AreEqual(HttpStatusCode.Unauthorized, response.StatusCode);
    }
}
