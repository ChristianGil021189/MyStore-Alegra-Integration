using MyStore.AlegraIntegration.Application.Services.Invoices;
using MyStore.AlegraIntegration.Contracts.External.Alegra.Invoices;
using MyStore.AlegraIntegration.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace MyStore.AlegraIntegration.Infrastructure.ExternalServices.Alegra.Mappers;

public sealed class InvoiceDomainMapper : IInvoiceDomainMapper
{
    public SalesInvoice CreateSalesInvoice(InvoiceDto invoiceDto)
    {
        ArgumentNullException.ThrowIfNull(invoiceDto);

        return new SalesInvoice
        {
            AlegraId = invoiceDto.Id,
            Date = ParseRequiredDate(invoiceDto.Date, "Invoice date"),
            DueDate = ParseOptionalDate(invoiceDto.DueDate),
            IssuedAt = ParseIssuedAt(invoiceDto.DateTime),
            Observations = invoiceDto.Observations,
            Annotation = invoiceDto.Anotation,
            TermsConditions = invoiceDto.TermsConditions,
            Status = invoiceDto.Status ?? string.Empty,
            Subtotal = invoiceDto.Subtotal ?? 0,
            Discount = invoiceDto.Discount ?? 0,
            Tax = invoiceDto.Tax ?? 0,
            Total = invoiceDto.Total ?? 0,
            TotalPaid = invoiceDto.TotalPaid ?? 0,
            Balance = invoiceDto.Balance ?? 0,
            DecimalPrecision = ParseDecimalPrecision(invoiceDto.DecimalPrecision),
            Term = invoiceDto.Term,
            Type = invoiceDto.Type,
            PaymentForm = invoiceDto.PaymentForm,
            PaymentMethod = invoiceDto.PaymentMethod,
            BarCodeContent = invoiceDto.BarCodeContent,
            CostCenter = invoiceDto.CostCenter
        };
    }

    public void MapToExistingSalesInvoice(SalesInvoice target, InvoiceDto source)
    {
        ArgumentNullException.ThrowIfNull(target);
        ArgumentNullException.ThrowIfNull(source);

        target.Date = ParseRequiredDate(source.Date, "Invoice date");
        target.DueDate = ParseOptionalDate(source.DueDate);
        target.IssuedAt = ParseIssuedAt(source.DateTime);
        target.Observations = source.Observations;
        target.Annotation = source.Anotation;
        target.TermsConditions = source.TermsConditions;
        target.Status = source.Status ?? string.Empty;
        target.Subtotal = source.Subtotal ?? 0;
        target.Discount = source.Discount ?? 0;
        target.Tax = source.Tax ?? 0;
        target.Total = source.Total ?? 0;
        target.TotalPaid = source.TotalPaid ?? 0;
        target.Balance = source.Balance ?? 0;
        target.DecimalPrecision = ParseDecimalPrecision(source.DecimalPrecision);
        target.Term = source.Term;
        target.Type = source.Type;
        target.PaymentForm = source.PaymentForm;
        target.PaymentMethod = source.PaymentMethod;
        target.BarCodeContent = source.BarCodeContent;
        target.CostCenter = source.CostCenter;
    }

    public IReadOnlyCollection<SalesInvoiceItem> MapItems(InvoiceDto invoiceDto, int salesInvoiceId)
    {
        ArgumentNullException.ThrowIfNull(invoiceDto);

        if (invoiceDto.Items is null || invoiceDto.Items.Count == 0)
        {
            return [];
        }

        return invoiceDto.Items
            .Select(item => new SalesInvoiceItem
            {
                SalesInvoiceId = salesInvoiceId,
                AlegraId = item.Id,
                Name = item.Name ?? string.Empty,
                Description = item.Description,
                Price = item.Price ?? 0,
                Discount = item.Discount ?? 0,
                Reference = item.Reference ?? throw new InvalidOperationException(
                    $"Invoice item from invoice '{invoiceDto.Id}' does not contain reference."),
                Quantity = item.Quantity ?? 0,
                ProductKey = item.ProductKey,
                Unit = item.Unit,
                Total = item.Total ?? 0
            })
            .ToList();
    }

    public IReadOnlyCollection<SalesInvoicePayment> MapPayments(InvoiceDto invoiceDto, int salesInvoiceId)
    {
        ArgumentNullException.ThrowIfNull(invoiceDto);

        if (invoiceDto.Payments is null || invoiceDto.Payments.Count == 0)
        {
            return [];
        }

        return invoiceDto.Payments
            .Select(payment => new SalesInvoicePayment
            {
                SalesInvoiceId = salesInvoiceId,
                AlegraId = payment.Id,
                Prefix = payment.Prefix,
                Number = payment.Number ?? string.Empty,
                PaymentDate = ParsePaymentDate(payment.Date),
                Amount = payment.Amount ?? 0,
                PaymentMethod = payment.PaymentMethod,
                Observations = payment.Observations,
                Annotation = payment.Anotation,
                Status = payment.Status
            })
            .ToList();
    }

    private static DateTime ParseIssuedAt(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new InvalidOperationException("Invoice DateTime is required.");
        }

        if (DateTime.TryParse(
                value,
                CultureInfo.InvariantCulture,
                DateTimeStyles.AllowWhiteSpaces,
                out var result))
        {
            return result;
        }

        throw new InvalidOperationException($"Invoice DateTime '{value}' is not valid.");
    }

    private static DateTime ParsePaymentDate(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new InvalidOperationException("Payment date is required.");
        }

        if (DateTime.TryParseExact(
                value,
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out var result))
        {
            return result;
        }

        if (DateTime.TryParse(
                value,
                CultureInfo.InvariantCulture,
                DateTimeStyles.AllowWhiteSpaces,
                out result))
        {
            return result;
        }

        throw new InvalidOperationException($"Payment date '{value}' is not valid.");
    }

    private static DateTime ParseRequiredDate(string? value, string fieldName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new InvalidOperationException($"{fieldName} is required.");
        }

        if (DateTime.TryParse(value, out var result))
        {
            return result;
        }

        throw new InvalidOperationException($"{fieldName} '{value}' is not valid.");
    }

    private static DateTime? ParseOptionalDate(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        if (DateTime.TryParse(value, out var result))
        {
            return result;
        }

        throw new InvalidOperationException($"Date '{value}' is not valid.");
    }

    private static int ParseDecimalPrecision(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return 0;
        }

        if (int.TryParse(value, out var result))
        {
            return result;
        }

        return 0;
    }
}

