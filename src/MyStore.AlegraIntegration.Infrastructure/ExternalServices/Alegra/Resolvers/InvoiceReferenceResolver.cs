using Microsoft.EntityFrameworkCore;
using MyStore.AlegraIntegration.Application.Services.Invoices;
using MyStore.AlegraIntegration.Contracts.External.Alegra.Invoices;
using MyStore.AlegraIntegration.Domain.Entities;
using MyStore.AlegraIntegration.Infrastructure.Persistence.Contexts;

namespace MyStore.AlegraIntegration.Infrastructure.ExternalServices.Alegra.Resolvers;

public sealed class InvoiceReferenceResolver : IInvoiceReferenceResolver
{
    private readonly AlegraIntegrationDbContext _dbContext;

    public InvoiceReferenceResolver(AlegraIntegrationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Client?> ResolveClientAsync(
        InvoiceClientDto? clientDto,
        CancellationToken cancellationToken = default)
    {
        if (clientDto is null || string.IsNullOrWhiteSpace(clientDto.Id))
        {
            return null;
        }

        var client = await _dbContext.Set<Client>()
        .Include(x => x.Address)
        .Include(x => x.IdentificationInfo)
        .FirstOrDefaultAsync(x => x.AlegraId == clientDto.Id, cancellationToken);

        if (client is null)
        {
            client = new Client
            {
                AlegraId = clientDto.Id
            };

            _dbContext.Set<Client>().Add(client);
        }

        MapClient(client, clientDto);

        return client;
    }

    public async Task<NumberTemplate?> ResolveNumberTemplateAsync(
        InvoiceNumberTemplateDto? numberTemplateDto,
        CancellationToken cancellationToken = default)
    {
        if (numberTemplateDto is null || string.IsNullOrWhiteSpace(numberTemplateDto.Id))
        {
            return null;
        }

        var entity = await _dbContext.Set<NumberTemplate>()
            .FirstOrDefaultAsync(x => x.AlegraId == numberTemplateDto.Id, cancellationToken);

        if (entity is null)
        {
            entity = new NumberTemplate
            {
                AlegraId = numberTemplateDto.Id
            };

            _dbContext.Set<NumberTemplate>().Add(entity);
        }

        MapNumberTemplate(entity, numberTemplateDto);

        return entity;
    }

    public async Task<Warehouse?> ResolveWarehouseAsync(
        InvoiceWarehouseDto? warehouseDto,
        CancellationToken cancellationToken = default)
    {
        if (warehouseDto is null || string.IsNullOrWhiteSpace(warehouseDto.Id))
        {
            return null;
        }

        var entity = await _dbContext.Set<Warehouse>()
            .FirstOrDefaultAsync(x => x.AlegraId == warehouseDto.Id, cancellationToken);

        if (entity is null)
        {
            entity = new Warehouse
            {
                AlegraId = warehouseDto.Id
            };

            _dbContext.Set<Warehouse>().Add(entity);
        }

        MapWarehouse(entity, warehouseDto);

        return entity;
    }

    public async Task<Station?> ResolveStationAsync(
        InvoiceStationDto? stationDto,
        CancellationToken cancellationToken = default)
    {
        if (stationDto is null || string.IsNullOrWhiteSpace(stationDto.Id))
        {
            return null;
        }

        var entity = await _dbContext.Set<Station>()
            .FirstOrDefaultAsync(x => x.AlegraId == stationDto.Id, cancellationToken);

        if (entity is null)
        {
            entity = new Station
            {
                AlegraId = stationDto.Id
            };

            _dbContext.Set<Station>().Add(entity);
        }

        MapStation(entity, stationDto);

        return entity;
    }

    public async Task<Seller?> ResolveSellerAsync(
        InvoiceSellerDto? sellerDto,
        CancellationToken cancellationToken = default)
    {
        if (sellerDto is null || string.IsNullOrWhiteSpace(sellerDto.Id))
        {
            return null;
        }

        var entity = await _dbContext.Set<Seller>()
            .FirstOrDefaultAsync(x => x.AlegraId == sellerDto.Id, cancellationToken);

        if (entity is null)
        {
            entity = new Seller
            {
                AlegraId = sellerDto.Id
            };

            _dbContext.Set<Seller>().Add(entity);
        }

        MapSeller(entity, sellerDto);

        return entity;
    }

    public async Task<PriceList?> ResolvePriceListAsync(
        InvoicePriceListDto? priceListDto,
        CancellationToken cancellationToken = default)
    {
        if (priceListDto is null || string.IsNullOrWhiteSpace(priceListDto.Id))
        {
            return null;
        }

        var entity = await _dbContext.Set<PriceList>()
            .FirstOrDefaultAsync(x => x.AlegraId == priceListDto.Id, cancellationToken);

        if (entity is null)
        {
            entity = new PriceList
            {
                AlegraId = priceListDto.Id
            };

            _dbContext.Set<PriceList>().Add(entity);
        }

        MapPriceList(entity, priceListDto);

        return entity;
    }

    public async Task<PrintingTemplate?> ResolvePrintingTemplateAsync(
        InvoicePrintingTemplateDto? printingTemplateDto,
        CancellationToken cancellationToken = default)
    {
        if (printingTemplateDto is null || string.IsNullOrWhiteSpace(printingTemplateDto.Id))
        {
            return null;
        }

        var entity = await _dbContext.Set<PrintingTemplate>()
            .FirstOrDefaultAsync(x => x.AlegraId == printingTemplateDto.Id, cancellationToken);

        if (entity is null)
        {
            entity = new PrintingTemplate
            {
                AlegraId = printingTemplateDto.Id
            };

            _dbContext.Set<PrintingTemplate>().Add(entity);
        }

        MapPrintingTemplate(entity, printingTemplateDto);

        return entity;
    }

    private static void MapClient(Client target, InvoiceClientDto source)
    {
        target.AlegraId = source.Id;
        target.Name = source.Name ?? string.Empty;
        target.Identification = source.Identification;
        target.PhonePrimary = source.PhonePrimary;
        target.PhoneSecondary = source.PhoneSecondary;
        target.Fax = source.Fax;
        target.Mobile = source.Mobile;
        target.Email = source.Email;
        target.Regime = source.Regime;
        target.IdentificationType = source.IdentificationType;
        target.BranchOffice = source.BranchOffice;
        target.KindOfPerson = source.KindOfPerson;

        if (source.Address is not null)
        {
            target.Address ??= new ClientAddress();
            target.Address.Address = source.Address.Address;
        }
        else
        {
            target.Address = null;
        }

        var identificationNumber = !string.IsNullOrWhiteSpace(source.IdentificationObject?.Number)
            ? source.IdentificationObject.Number
            : source.Identification;

        var identificationType = !string.IsNullOrWhiteSpace(source.IdentificationObject?.Type)
            ? source.IdentificationObject.Type
            : source.IdentificationType;

        if (!string.IsNullOrWhiteSpace(identificationNumber))
        {
            target.IdentificationInfo ??= new ClientIdentification();
            target.IdentificationInfo.Number = identificationNumber;
            target.IdentificationInfo.Type = identificationType;
        }
        else
        {
            target.IdentificationInfo = null;
        }
    }

    private static void MapNumberTemplate(NumberTemplate target, InvoiceNumberTemplateDto source)
    {
        target.AlegraId = source.Id;
        target.Prefix = source.Prefix;
        target.Number = source.Number ?? string.Empty;
        target.Text = source.Text;
        target.DocumentType = source.DocumentType;
        target.FullNumber = source.FullNumber;
        target.FormattedNumber = source.FormattedNumber;
    }

    private static void MapWarehouse(Warehouse target, InvoiceWarehouseDto source)
    {
        target.AlegraId = source.Id;
        target.Name = source.Name ?? string.Empty;
    }

    private static void MapStation(Station target, InvoiceStationDto source)
    {
        target.AlegraId = source.Id;
        target.Name = source.Name ?? string.Empty;
        target.TradeName = source.TradeName;
        target.Address = source.Address;
        target.City = source.City;
        target.Department = source.Department;
        target.Phone = source.Phone;
        target.Email = source.Email;
    }

    private static void MapSeller(Seller target, InvoiceSellerDto source)
    {
        target.AlegraId = source.Id;
        target.Name = source.Name ?? string.Empty;
        target.Identification = source.Identification;
        target.Observations = source.Observations;
    }

    private static void MapPriceList(PriceList target, InvoicePriceListDto source)
    {
        target.AlegraId = source.Id;
        target.Name = source.Name ?? string.Empty;
    }

    private static void MapPrintingTemplate(PrintingTemplate target, InvoicePrintingTemplateDto source)
    {
        target.AlegraId = source.Id;
        target.Name = source.Name ?? string.Empty;
        target.PageSize = source.PageSize;
        target.SupportedPdfEngine = source.SupportedPdfEngine;
    }
}