using MyStore.AlegraIntegration.Application.Interfaces.External.Alegra;
using MyStore.AlegraIntegration.Application.Interfaces.Services;
using MyStore.AlegraIntegration.Application.Models.Invoices;
using MyStore.AlegraIntegration.Application.Services.Invoices;
using MyStore.AlegraIntegration.Contracts.External.Alegra.Invoices;

namespace MyStore.AlegraIntegration.Application.Services;

public sealed class SalesInvoiceSyncService : ISalesInvoiceSyncService
{
    private const int DefaultPageSize = 30;
    private const string ProcessName = "AlegraInvoicesSync";

    private readonly IAlegraInvoiceApiClient _alegraInvoiceApiClient;
    private readonly IInvoicePersistenceService _invoicePersistenceService;
    private readonly ISyncCheckpointService _syncCheckpointService;

    public SalesInvoiceSyncService(
        IAlegraInvoiceApiClient alegraInvoiceApiClient,
        IInvoicePersistenceService invoicePersistenceService,
        ISyncCheckpointService syncCheckpointService)
    {
        _alegraInvoiceApiClient = alegraInvoiceApiClient;
        _invoicePersistenceService = invoicePersistenceService;
        _syncCheckpointService = syncCheckpointService;
    }

    public async Task<SalesInvoiceSyncResult> SyncAsync(
        SalesInvoiceSyncRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var result = new SalesInvoiceSyncResult();
        var pageSize = request.Limit <= 0 || request.Limit > DefaultPageSize
            ? DefaultPageSize
            : request.Limit;

        var start = request.Start;

        if (start <= 0 && request.UseCheckpoint)
        {
            var checkpoint = await _syncCheckpointService.GetLastCompletedStartAsync(
                ProcessName,
                cancellationToken);

            if (checkpoint.HasValue)
            {
                start = checkpoint.Value + pageSize;
            }
        }

        if (start < 0)
        {
            start = 0;
        }

        while (true)
        {
            IReadOnlyCollection<InvoiceDto> page;

            try
            {
                page = await _alegraInvoiceApiClient.GetInvoicesAsync(
                    start,
                    pageSize,
                    cancellationToken);
            }
            catch (Exception ex)
            {
                result.Errors.Add(new SalesInvoiceSyncError
                {
                    AlegraInvoiceId = $"PAGE_START_{start}",
                    Message = ex.InnerException?.Message ?? ex.Message
                });

                result.LastCompletedStart = start == 0 ? 0 : start - pageSize;
                result.NextSuggestedStart = start;
                result.HasMoreData = true;

                return result;
            }

            if (page.Count == 0)
            {
                result.LastCompletedStart = start == 0 ? 0 : start - pageSize;
                result.NextSuggestedStart = start;
                result.HasMoreData = false;

                return result;
            }

            foreach (var invoice in page)
            {
                result.AttemptedCount++;

                try
                {
                    await _invoicePersistenceService.PersistAsync(invoice, cancellationToken);
                    result.SuccessfulCount++;
                }
                catch (Exception ex)
                {
                    _invoicePersistenceService.ClearTracking();

                    result.FailedCount++;
                    result.Errors.Add(new SalesInvoiceSyncError
                    {
                        AlegraInvoiceId = invoice.Id,
                        Message = ex.InnerException?.Message ?? ex.Message
                    });
                }
            }

            await _syncCheckpointService.SaveLastCompletedStartAsync(
                ProcessName,
                start,
                cancellationToken);

            result.LastCompletedStart = start;

            if (page.Count < pageSize)
            {
                result.NextSuggestedStart = start + page.Count;
                result.HasMoreData = false;

                return result;
            }

            start += pageSize;
            result.NextSuggestedStart = start;
            result.HasMoreData = true;
        }
    }
}