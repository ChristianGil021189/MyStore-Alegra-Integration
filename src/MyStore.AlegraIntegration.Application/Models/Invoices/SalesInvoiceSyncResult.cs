namespace MyStore.AlegraIntegration.Application.Models.Invoices;

public sealed class SalesInvoiceSyncResult
{
    public int AttemptedCount { get; set; }
    public int SuccessfulCount { get; set; }
    public int FailedCount { get; set; }
    public int LastCompletedStart { get; set; }
    public int NextSuggestedStart { get; set; }
    public bool HasMoreData { get; set; }

    public List<SalesInvoiceSyncError> Errors { get; set; } = [];
}

public sealed class SalesInvoiceSyncError
{
    public string AlegraInvoiceId { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
}