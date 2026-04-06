using MyStore.AlegraIntegration.Application.Interfaces.External.Alegra;
using MyStore.AlegraIntegration.Application.Interfaces.Services;
using MyStore.AlegraIntegration.Application.Interfaces.Services.Products;
using MyStore.AlegraIntegration.Application.Models.Products;
using MyStore.AlegraIntegration.Contracts.External.Alegra.Products;

namespace MyStore.AlegraIntegration.Application.Services;

public sealed class ProductSyncService : IProductSyncService
{
    private const int DefaultPageSize = 30;
    private const string ProcessName = "AlegraProductsSync";

    private readonly IAlegraProductApiClient _alegraProductApiClient;
    private readonly IProductPersistenceService _productPersistenceService;
    private readonly ISyncCheckpointService _syncCheckpointService;

    public ProductSyncService(
        IAlegraProductApiClient alegraProductApiClient,
        IProductPersistenceService productPersistenceService,
        ISyncCheckpointService syncCheckpointService)
    {
        _alegraProductApiClient = alegraProductApiClient;
        _productPersistenceService = productPersistenceService;
        _syncCheckpointService = syncCheckpointService;
    }

    public async Task<ProductSyncResult> SyncAsync(
        ProductSyncRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var result = new ProductSyncResult();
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
            IReadOnlyCollection<ProductDto> page;

            try
            {
                page = await _alegraProductApiClient.GetProductsAsync(
                    start,
                    pageSize,
                    cancellationToken);
            }
            catch (Exception ex)
            {
                result.Errors.Add(new ProductSyncError
                {
                    AlegraProductId = $"PAGE_START_{start}",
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

            foreach (var product in page)
            {
                result.AttemptedCount++;

                try
                {
                    await _productPersistenceService.PersistAsync(product, cancellationToken);
                    result.SuccessfulCount++;
                }
                catch (Exception ex)
                {
                    _productPersistenceService.ClearTracking();

                    result.FailedCount++;
                    result.Errors.Add(new ProductSyncError
                    {
                        AlegraProductId = product.Id,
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