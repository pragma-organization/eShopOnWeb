using System.Linq;
using Ardalis.Specification;
using Microsoft.eShopWeb.ApplicationCore.Entities.BasketAggregate;

namespace Microsoft.eShopWeb.ApplicationCore.Specifications;

public sealed class BasketsContainingCatalogItemSpecification : Specification<Basket>
{
    public BasketsContainingCatalogItemSpecification(int catalogItemId)
    {
        Query
            .Where(b => b.Items.Any(i => i.CatalogItemId == catalogItemId));
    }
}
