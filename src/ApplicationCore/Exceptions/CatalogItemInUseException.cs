using System;

namespace Microsoft.eShopWeb.ApplicationCore.Exceptions;

public class CatalogItemInUseException : Exception
{
    public CatalogItemInUseException(int catalogItemId, int activeBasketCount)
        : base($"Catalog item {catalogItemId} cannot be deleted because it is referenced by {activeBasketCount} active basket(s).")
    {
        CatalogItemId = catalogItemId;
        ActiveBasketCount = activeBasketCount;
    }

    public int CatalogItemId { get; }

    public int ActiveBasketCount { get; }
}
