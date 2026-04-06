namespace MyStore.AlegraIntegration.Application.Models.Invoices;

public sealed class SalesInvoiceSyncRequest
{
    public int Start { get; set; } = 0;
    public int Limit { get; set; } = 30;
    public bool UseCheckpoint { get; set; }
}