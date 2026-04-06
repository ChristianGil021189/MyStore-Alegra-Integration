namespace MyStore.AlegraIntegration.Domain.Entities;

public sealed class SyncCheckpoint
{
    public int Id { get; set; }
    public string ProcessName { get; set; } = string.Empty;
    public int LastCompletedStart { get; set; }
    public DateTime UpdatedAt { get; set; }
}