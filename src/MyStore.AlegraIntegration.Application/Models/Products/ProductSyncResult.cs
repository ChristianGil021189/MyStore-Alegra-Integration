namespace MyStore.AlegraIntegration.Application.Models.Products;

public sealed class ProductSyncResult
{
    public int AttemptedCount { get; set; }
    public int SuccessfulCount { get; set; }
    public int FailedCount { get; set; }
    public int LastCompletedStart { get; set; }
    public int NextSuggestedStart { get; set; }
    public bool HasMoreData { get; set; }
    public List<ProductSyncError> Errors { get; set; } = new();
}