using System.Threading;
using System.Threading.Tasks;
using Ardalis.Result;

namespace Microsoft.eShopWeb.ApplicationCore.Interfaces;

public interface ICatalogItemDeletionService
{
    Task<Result> DeleteCatalogItemAsync(int catalogItemId, CancellationToken cancellationToken = default);
}
