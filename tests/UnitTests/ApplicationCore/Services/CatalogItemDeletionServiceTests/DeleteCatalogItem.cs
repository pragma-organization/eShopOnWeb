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

public class DeleteCatalogItem
{
    private const int CatalogItemId = 7;
    private readonly IRepository<CatalogItem> _mockItemRepo = Substitute.For<IRepository<CatalogItem>>();
    private readonly IReadRepository<Basket> _mockBasketRepo = Substitute.For<IReadRepository<Basket>>();

    private CatalogItemDeletionService CreateService() => new(_mockItemRepo, _mockBasketRepo);

    private static CatalogItem CreateCatalogItem() => new(2, 1, "description", "name", 1.5m, string.Empty);

    [Fact]
    public async Task ReturnsNotFoundWhenCatalogItemDoesNotExist()
    {
        _mockItemRepo.GetByIdAsync(Arg.Any<int>(), Arg.Any<CancellationToken>())
            .Returns((CatalogItem?)null);

        var result = await CreateService().DeleteCatalogItemAsync(CatalogItemId);

        Assert.Equal(ResultStatus.NotFound, result.Status);
        await _mockItemRepo.DidNotReceive().DeleteAsync(Arg.Any<CatalogItem>(), Arg.Any<CancellationToken>());
        await _mockBasketRepo.DidNotReceive().CountAsync(Arg.Any<ISpecification<Basket>>(), Arg.Any<CancellationToken>());
    }

    [Theory]
    [InlineData(1)]
    [InlineData(3)]
    public async Task ThrowsCatalogItemInUseExceptionWhenBasketsContainCatalogItem(int activeBasketCount)
    {
        _mockItemRepo.GetByIdAsync(Arg.Any<int>(), Arg.Any<CancellationToken>())
            .Returns(CreateCatalogItem());
        _mockBasketRepo.CountAsync(Arg.Any<ISpecification<Basket>>(), Arg.Any<CancellationToken>())
            .Returns(activeBasketCount);

        var ex = await Assert.ThrowsAsync<CatalogItemInUseException>(
            () => CreateService().DeleteCatalogItemAsync(CatalogItemId));

        Assert.Equal(CatalogItemId, ex.CatalogItemId);
        Assert.Equal(activeBasketCount, ex.ActiveBasketCount);
        Assert.Contains($"Catalog item {CatalogItemId} ", ex.Message);
        Assert.Contains($" {activeBasketCount} active basket(s)", ex.Message);
        await _mockItemRepo.DidNotReceive().DeleteAsync(Arg.Any<CatalogItem>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task DeletesCatalogItemWhenNoBasketContainsIt()
    {
        var item = CreateCatalogItem();
        _mockItemRepo.GetByIdAsync(Arg.Any<int>(), Arg.Any<CancellationToken>())
            .Returns(item);
        _mockBasketRepo.CountAsync(Arg.Any<ISpecification<Basket>>(), Arg.Any<CancellationToken>())
            .Returns(0);

        var result = await CreateService().DeleteCatalogItemAsync(CatalogItemId);

        Assert.Equal(ResultStatus.Ok, result.Status);
        await _mockItemRepo.Received(1).DeleteAsync(item, Arg.Any<CancellationToken>());
    }
}
