using Ardalis.Specification;
using Microsoft.eShopWeb.ApplicationCore.Entities;

namespace Microsoft.eShopWeb.ApplicationCore.Specifications;

public class CatalogFilterPaginatedSpecification : Specification<CatalogItem>
{
    public CatalogFilterPaginatedSpecification(int skip, int take, int? brandId, int? typeId,
        string? searchTerm = null, decimal? minPrice = null, decimal? maxPrice = null)
        : base()
    {
        if (take == 0)
        {
            take = int.MaxValue;
        }
        Query
            .Where(i => (!brandId.HasValue || i.CatalogBrandId == brandId) &&
            (!typeId.HasValue || i.CatalogTypeId == typeId));

        var term = searchTerm?.Trim().ToLower() ?? string.Empty;
        if (term.Length > 0)
        {
            Query.Where(i => i.Name.ToLower().Contains(term) || i.Description.ToLower().Contains(term));
        }
        if (minPrice is decimal min)
        {
            Query.Where(i => i.Price >= min);
        }
        if (maxPrice is decimal max)
        {
            Query.Where(i => i.Price <= max);
        }

        Query.Skip(skip).Take(take);
    }
}
