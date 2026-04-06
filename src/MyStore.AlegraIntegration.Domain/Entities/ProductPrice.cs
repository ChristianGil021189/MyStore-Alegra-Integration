namespace MyStore.AlegraIntegration.Domain.Entities;

public class ProductPrice
{
    public int Id { get; set; }
    public decimal Price { get; set; }
    public string PriceType { get; set; } = null!;
    public bool IsMain { get; set; }
    public bool IsEdited { get; set; }

    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;

    public int PriceListId { get; set; }
    public PriceList PriceList { get; set; } = null!;
}