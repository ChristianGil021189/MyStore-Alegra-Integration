using Microsoft.AspNetCore.Mvc;
using MyStore.AlegraIntegration.Application.Interfaces.Services;
using MyStore.AlegraIntegration.Application.Models.Products;

namespace MyStore.AlegraIntegration.Api.Controllers.Integrations;

[ApiController]
[Route("api/integrations/alegra/products")]
public sealed class AlegraProductsController : ControllerBase
{
    private readonly IProductSyncService _productSyncService;

    public AlegraProductsController(IProductSyncService productSyncService)
    {
        _productSyncService = productSyncService;
    }

    [HttpPost("sync")]
    public async Task<IActionResult> Sync(
        [FromBody] ProductSyncRequest? request,
        CancellationToken cancellationToken)
    {
        var result = await _productSyncService.SyncAsync(
            request ?? new ProductSyncRequest(),
            cancellationToken);

        return Ok(result);
    }
}