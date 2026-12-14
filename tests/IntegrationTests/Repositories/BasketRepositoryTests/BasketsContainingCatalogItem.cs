using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.eShopWeb.ApplicationCore.Entities.BasketAggregate;
using Microsoft.eShopWeb.ApplicationCore.Specifications;
using Microsoft.eShopWeb.Infrastructure.Data;
using Xunit;

namespace Microsoft.eShopWeb.IntegrationTests.Repositories.BasketRepositoryTests;

public class BasketsContainingCatalogItem
{
    private const int TargetCatalogItemId = 42;
    private const int OtherCatalogItemId = 43;
    private readonly EfRepository<Basket> _basketRepository;

    public BasketsContainingCatalogItem()
    {
        var dbOptions = new DbContextOptionsBuilder<CatalogContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        _basketRepository = new EfRepository<Basket>(new CatalogContext(dbOptions));
    }

    [Fact]
    public async Task MatchesOnlyBasketsHoldingTheCatalogItem()
    {
        var targetOnly = new Basket("buyer-target");
        targetOnly.AddItem(TargetCatalogItemId, 1.5m);
        var targetAndOther = new Basket("buyer-target-and-other");
        targetAndOther.AddItem(TargetCatalogItemId, 1.5m);
        targetAndOther.AddItem(OtherCatalogItemId, 2.5m);
        var empty = new Basket("buyer-empty");
        var otherOnly = new Basket("buyer-other");
        otherOnly.AddItem(OtherCatalogItemId, 2.5m);
        await _basketRepository.AddAsync(targetOnly);
        await _basketRepository.AddAsync(targetAndOther);
        await _basketRepository.AddAsync(empty);
        await _basketRepository.AddAsync(otherOnly);
        var spec = new BasketsContainingCatalogItemSpecification(TargetCatalogItemId);

        var count = await _basketRepository.CountAsync(spec);
        var baskets = await _basketRepository.ListAsync(spec);

        Assert.Equal(2, count);
        Assert.Equal(
            new[] { targetOnly.Id, targetAndOther.Id }.OrderBy(id => id),
            baskets.Select(b => b.Id).OrderBy(id => id));
    }
}
