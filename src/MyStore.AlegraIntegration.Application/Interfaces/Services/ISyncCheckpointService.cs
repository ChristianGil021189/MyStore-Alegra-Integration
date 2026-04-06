namespace MyStore.AlegraIntegration.Application.Interfaces.Services;

public interface ISyncCheckpointService
{
    Task<int?> GetLastCompletedStartAsync(
        string processName,
        CancellationToken cancellationToken = default);

    Task SaveLastCompletedStartAsync(
        string processName,
        int lastCompletedStart,
        CancellationToken cancellationToken = default);
}