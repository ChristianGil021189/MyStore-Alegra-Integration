using MyStore.AlegraIntegration.Contracts.External.Alegra.Invoices;
using MyStore.AlegraIntegration.Domain.Entities;

namespace MyStore.AlegraIntegration.Application.Services.Invoices;

public interface IInvoiceDomainMapper
{
    SalesInvoice CreateSalesInvoice(InvoiceDto invoiceDto);

    void MapToExistingSalesInvoice(SalesInvoice target, InvoiceDto source);

    IReadOnlyCollection<SalesInvoiceItem> MapItems(InvoiceDto invoiceDto, int salesInvoiceId);

    IReadOnlyCollection<SalesInvoicePayment> MapPayments(InvoiceDto invoiceDto, int salesInvoiceId);
}