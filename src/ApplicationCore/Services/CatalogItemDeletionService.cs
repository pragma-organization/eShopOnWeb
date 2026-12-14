using System.Threading;
using System.Threading.Tasks;
using Ardalis.Result;
using Microsoft.eShopWeb.ApplicationCore.Entities;
using Microsoft.eShopWeb.ApplicationCore.Entities.BasketAggregate;
using Microsoft.eShopWeb.ApplicationCore.Exceptions;
using Microsoft.eShopWeb.ApplicationCore.Interfaces;
using Microsoft.eShopWeb.ApplicationCore.Specifications;

namespace Microsoft.eShopWeb.ApplicationCore.Services;

public class CatalogItemDeletionService : ICatalogItemDeletionService
{
    private readonly IRepository<CatalogItem> _itemRepository;
    private readonly IReadRepository<Basket> _basketRepository;

    public CatalogItemDeletionService(IRepository<CatalogItem> itemRepository,
        IReadRepository<Basket> basketRepository)
    {
        _itemRepository = itemRepository;
        _basketRepository = basketRepository;
    }

    public async Task<Result> DeleteCatalogItemAsync(int catalogItemId, CancellationToken cancellationToken = default)
    {
        var itemToDelete = await _itemRepository.GetByIdAsync(catalogItemId, cancellationToken);
        if (itemToDelete is null) return Result.NotFound();

        var basketSpec = new BasketsContainingCatalogItemSpecification(catalogItemId);
        var activeBasketCount = await _basketRepository.CountAsync(basketSpec, cancellationToken);
        if (activeBasketCount > 0)
        {
            throw new CatalogItemInUseException(catalogItemId, activeBasketCount);
        }

        await _itemRepository.DeleteAsync(itemToDelete, cancellationToken);
        return Result.Success();
    }
}
