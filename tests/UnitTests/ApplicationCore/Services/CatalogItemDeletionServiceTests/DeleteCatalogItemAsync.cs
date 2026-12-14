using Ardalis.Result;
using Ardalis.Specification;
using Microsoft.eShopWeb.ApplicationCore.Entities;
using Microsoft.eShopWeb.ApplicationCore.Entities.BasketAggregate;
using Microsoft.eShopWeb.ApplicationCore.Exceptions;
using Microsoft.eShopWeb.ApplicationCore.Interfaces;
using Microsoft.eShopWeb.ApplicationCore.Services;
using NSubstitute;
using Xunit;

namespace Microsoft.eShopWeb.UnitTests.ApplicationCore.Services.CatalogItemDeletionServiceTests;

public class DeleteCatalogItemAsync
{
    private const int CatalogItemId = 7;
    private readonly IRepository<CatalogItem> _mockItemRepo = Substitute.For<IRepository<CatalogItem>>();
    private readonly IReadRepository<Basket> _mockBasketRepo = Substitute.For<IReadRepository<Basket>>();

    [Fact]
    public async Task ReturnsNotFoundAndDoesNotDeleteWhenItemMissing()
    {
        _mockItemRepo.GetByIdAsync(Arg.Any<int>(), Arg.Any<CancellationToken>())
            .Returns((CatalogItem?)null);
        var service = new CatalogItemDeletionService(_mockItemRepo, _mockBasketRepo);

        var result = await service.DeleteCatalogItemAsync(CatalogItemId);

        Assert.Equal(ResultStatus.NotFound, result.Status);
        await _mockBasketRepo.DidNotReceive().CountAsync(Arg.Any<ISpecification<Basket>>(), Arg.Any<CancellationToken>());
        await _mockItemRepo.DidNotReceive().DeleteAsync(Arg.Any<CatalogItem>(), Arg.Any<CancellationToken>());
    }

    [Theory]
    [InlineData(1)]
    [InlineData(3)]
    public async Task ThrowsCatalogItemInUseWhenReferenced(int basketCount)
    {
        var item = new CatalogItem(2, 1, "description", "name", 1.23m, "");
        _mockItemRepo.GetByIdAsync(Arg.Any<int>(), Arg.Any<CancellationToken>())
            .Returns(item);
        _mockBasketRepo.CountAsync(Arg.Any<ISpecification<Basket>>(), Arg.Any<CancellationToken>())
            .Returns(basketCount);
        var service = new CatalogItemDeletionService(_mockItemRepo, _mockBasketRepo);

        var exception = await Assert.ThrowsAsync<CatalogItemInUseException>(() => service.DeleteCatalogItemAsync(CatalogItemId));

        Assert.Equal(CatalogItemId, exception.CatalogItemId);
        Assert.Equal(basketCount, exception.ActiveBasketCount);
        await _mockItemRepo.DidNotReceive().DeleteAsync(Arg.Any<CatalogItem>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task DeletesAndReturnsSuccessWhenUnreferenced()
    {
        var item = new CatalogItem(2, 1, "description", "name", 1.23m, "");
        _mockItemRepo.GetByIdAsync(Arg.Any<int>(), Arg.Any<CancellationToken>())
            .Returns(item);
        _mockBasketRepo.CountAsync(Arg.Any<ISpecification<Basket>>(), Arg.Any<CancellationToken>())
            .Returns(0);
        var service = new CatalogItemDeletionService(_mockItemRepo, _mockBasketRepo);

        var result = await service.DeleteCatalogItemAsync(CatalogItemId);

        Assert.Equal(ResultStatus.Ok, result.Status);
        await _mockItemRepo.Received(1).DeleteAsync(Arg.Is<CatalogItem>(x => ReferenceEquals(x, item)), Arg.Any<CancellationToken>());
    }
}
