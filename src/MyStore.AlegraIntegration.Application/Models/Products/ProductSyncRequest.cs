namespace MyStore.AlegraIntegration.Application.Models.Products;

public sealed class ProductSyncRequest
{
    public int Start { get; set; }
    public int Limit { get; set; }
    public bool UseCheckpoint { get; set; } = true;
}