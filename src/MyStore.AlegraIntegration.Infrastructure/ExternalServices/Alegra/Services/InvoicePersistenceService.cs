using Microsoft.EntityFrameworkCore;
using MyStore.AlegraIntegration.Application.Services.Invoices;
using MyStore.AlegraIntegration.Contracts.External.Alegra.Invoices;
using MyStore.AlegraIntegration.Domain.Entities;
using MyStore.AlegraIntegration.Infrastructure.Persistence.Contexts;

namespace MyStore.AlegraIntegration.Infrastructure.ExternalServices.Alegra.Services;

public sealed class InvoicePersistenceService : IInvoicePersistenceService
{
    private readonly AlegraIntegrationDbContext _dbContext;
    private readonly IInvoiceReferenceResolver _referenceResolver;
    private readonly IInvoiceDomainMapper _domainMapper;

    public InvoicePersistenceService(
        AlegraIntegrationDbContext dbContext,
        IInvoiceReferenceResolver referenceResolver,
        IInvoiceDomainMapper domainMapper)
    {
        _dbContext = dbContext;
        _referenceResolver = referenceResolver;
        _domainMapper = domainMapper;
    }

    public async Task PersistAsync(InvoiceDto invoiceDto, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(invoiceDto);

        await using var transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);

        var existingInvoice = await _dbContext.Set<SalesInvoice>()
            .Include(x => x.Items)
            .Include(x => x.Payments)
            .FirstOrDefaultAsync(x => x.AlegraId == invoiceDto.Id, cancellationToken);

        var client = await _referenceResolver.ResolveClientAsync(invoiceDto.Client, cancellationToken);
        var numberTemplate = await _referenceResolver.ResolveNumberTemplateAsync(invoiceDto.NumberTemplate, cancellationToken);
        var warehouse = await _referenceResolver.ResolveWarehouseAsync(invoiceDto.Warehouse, cancellationToken);
        var station = await _referenceResolver.ResolveStationAsync(invoiceDto.Station, cancellationToken);
        var seller = await _referenceResolver.ResolveSellerAsync(invoiceDto.Seller, cancellationToken);
        var priceList = await _referenceResolver.ResolvePriceListAsync(invoiceDto.PriceList, cancellationToken);
        var printingTemplate = await _referenceResolver.ResolvePrintingTemplateAsync(invoiceDto.PrintingTemplate, cancellationToken);

        SalesInvoice invoice;

        if (existingInvoice is null)
        {
            invoice = _domainMapper.CreateSalesInvoice(invoiceDto);

            SetReferences(invoice, client, numberTemplate, warehouse, station, seller, priceList, printingTemplate);

            await _dbContext.Set<SalesInvoice>().AddAsync(invoice, cancellationToken);
        }
        else
        {
            invoice = existingInvoice;

            _domainMapper.MapToExistingSalesInvoice(invoice, invoiceDto);

            SetReferences(invoice, client, numberTemplate, warehouse, station, seller, priceList, printingTemplate);

            if (invoice.Items.Count > 0)
            {
                _dbContext.Set<SalesInvoiceItem>().RemoveRange(invoice.Items);
            }

            if (invoice.Payments.Count > 0)
            {
                _dbContext.Set<SalesInvoicePayment>().RemoveRange(invoice.Payments);
            }
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        var items = _domainMapper.MapItems(invoiceDto, invoice.Id);
        var payments = _domainMapper.MapPayments(invoiceDto, invoice.Id);

        if (items.Count > 0)
        {
            await _dbContext.Set<SalesInvoiceItem>().AddRangeAsync(items, cancellationToken);
        }

        if (payments.Count > 0)
        {
            await _dbContext.Set<SalesInvoicePayment>().AddRangeAsync(payments, cancellationToken);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
    }

    public void ClearTracking()
    {
        _dbContext.ChangeTracker.Clear();
    }

    private static void SetReferences(
        SalesInvoice invoice,
        Client? client,
        NumberTemplate? numberTemplate,
        Warehouse? warehouse,
        Station? station,
        Seller? seller,
        PriceList? priceList,
        PrintingTemplate? printingTemplate)
    {
        invoice.Client = client!;
        invoice.NumberTemplate = numberTemplate!;
        invoice.Warehouse = warehouse!;
        invoice.Station = station!;
        invoice.Seller = seller!;
        invoice.PriceList = priceList!;
        invoice.PrintingTemplate = printingTemplate!;
    }
}
