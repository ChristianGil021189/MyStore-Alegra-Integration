using Microsoft.AspNetCore.Mvc;
using MyStore.AlegraIntegration.Application.Interfaces.Services;
using MyStore.AlegraIntegration.Application.Models.Invoices;

namespace MyStore.AlegraIntegration.Api.Controllers.Integrations;

[ApiController]
[Route("api/integrations/alegra/invoices")]
public sealed class AlegraInvoicesController : ControllerBase
{
    private readonly ISalesInvoiceSyncService _salesInvoiceSyncService;

    public AlegraInvoicesController(ISalesInvoiceSyncService salesInvoiceSyncService)
    {
        _salesInvoiceSyncService = salesInvoiceSyncService;
    }

    [HttpPost("sync")]
    public async Task<IActionResult> Sync(
        [FromBody] SalesInvoiceSyncRequest? request,
        CancellationToken cancellationToken)
    {
        var result = await _salesInvoiceSyncService.SyncAsync(
            request ?? new SalesInvoiceSyncRequest(),
            cancellationToken);

        return Ok(result);
    }
}