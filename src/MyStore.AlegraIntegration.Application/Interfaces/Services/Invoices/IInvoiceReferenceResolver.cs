using MyStore.AlegraIntegration.Contracts.External.Alegra.Invoices;
using MyStore.AlegraIntegration.Domain.Entities;

namespace MyStore.AlegraIntegration.Application.Services.Invoices;

public interface IInvoiceReferenceResolver
{
    Task<Client?> ResolveClientAsync(InvoiceClientDto? clientDto, CancellationToken cancellationToken = default);

    Task<NumberTemplate?> ResolveNumberTemplateAsync(
        InvoiceNumberTemplateDto? numberTemplateDto,
        CancellationToken cancellationToken = default);

    Task<Warehouse?> ResolveWarehouseAsync(
        InvoiceWarehouseDto? warehouseDto,
        CancellationToken cancellationToken = default);

    Task<Station?> ResolveStationAsync(
        InvoiceStationDto? stationDto,
        CancellationToken cancellationToken = default);

    Task<Seller?> ResolveSellerAsync(
        InvoiceSellerDto? sellerDto,
        CancellationToken cancellationToken = default);

    Task<PriceList?> ResolvePriceListAsync(
        InvoicePriceListDto? priceListDto,
        CancellationToken cancellationToken = default);

    Task<PrintingTemplate?> ResolvePrintingTemplateAsync(
        InvoicePrintingTemplateDto? printingTemplateDto,
        CancellationToken cancellationToken = default);
}