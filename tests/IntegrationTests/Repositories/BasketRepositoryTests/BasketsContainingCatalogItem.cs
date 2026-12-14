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
    private const int OtherCatalogItemId = 7;
    private readonly CatalogContext _catalogContext;
    private readonly EfRepository<Basket> _basketRepository;

    public BasketsContainingCatalogItem()
    {
        var dbOptions = new DbContextOptionsBuilder<CatalogContext>()
            .UseInMemoryDatabase(databaseName: $"BasketsContainingCatalogItem-{Guid.NewGuid()}")
            .Options;
        _catalogContext = new CatalogContext(dbOptions);
        _basketRepository = new EfRepository<Basket>(_catalogContext);
    }

    [Fact]
    public async Task ReturnsOnlyBasketsContainingCatalogItem()
    {
        var onlyTarget = new Basket("only-target");
        onlyTarget.AddItem(TargetCatalogItemId, 1m);
        var targetAndOther = new Basket("target-and-other");
        targetAndOther.AddItem(TargetCatalogItemId, 1m);
        targetAndOther.AddItem(OtherCatalogItemId, 2m);
        var empty = new Basket("empty");
        var onlyOther = new Basket("only-other");
        onlyOther.AddItem(OtherCatalogItemId, 2m);
        _catalogContext.Baskets.AddRange(onlyTarget, targetAndOther, empty, onlyOther);
        await _catalogContext.SaveChangesAsync();

        var spec = new BasketsContainingCatalogItemSpecification(TargetCatalogItemId);
        var count = await _basketRepository.CountAsync(spec);
        var baskets = await _basketRepository.ListAsync(spec);

        Assert.Equal(2, count);
        Assert.Equal(
            new[] { onlyTarget.Id, targetAndOther.Id }.OrderBy(id => id),
            baskets.Select(b => b.Id).OrderBy(id => id));
    }
}
