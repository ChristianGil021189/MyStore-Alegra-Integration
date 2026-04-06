namespace MyStore.AlegraIntegration.Contracts.External.Alegra.Products;

public class ProductPriceDto
{
    public string IdPriceList { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string Type { get; set; } = null!;
    public decimal? Price { get; set; }
    public ProductCurrencyDto Currency { get; set; } = null!;
    public bool Main { get; set; }
    public bool Edited { get; set; }
}