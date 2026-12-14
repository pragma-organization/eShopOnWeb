using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.eShopWeb.ApplicationCore.Interfaces;
using MinimalApi.Endpoint;

namespace Microsoft.eShopWeb.PublicApi.CatalogItemEndpoints;

/// <summary>
/// Deletes a Catalog Item
/// </summary>
public class DeleteCatalogItemEndpoint : IEndpoint<IResult, DeleteCatalogItemRequest, ICatalogItemDeletionService>
{
    public void AddRoute(IEndpointRouteBuilder app)
    {
        app.MapDelete("api/catalog-items/{catalogItemId}",
            [Authorize(Roles = BlazorShared.Authorization.Constants.Roles.ADMINISTRATORS, AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)] async
            (int catalogItemId, ICatalogItemDeletionService catalogItemDeletionService) =>
            {
                return await HandleAsync(new DeleteCatalogItemRequest(catalogItemId), catalogItemDeletionService);
            })
            .Produces<DeleteCatalogItemResponse>()
            .WithTags("CatalogItemEndpoints");
    }

    public async Task<IResult> HandleAsync(DeleteCatalogItemRequest request, ICatalogItemDeletionService catalogItemDeletionService)
    {
        var response = new DeleteCatalogItemResponse(request.CorrelationId());

        var result = await catalogItemDeletionService.DeleteCatalogItemAsync(request.CatalogItemId);
        if (result.Status == Ardalis.Result.ResultStatus.NotFound)
            return Results.NotFound();

        return Results.Ok(response);
    }
}
