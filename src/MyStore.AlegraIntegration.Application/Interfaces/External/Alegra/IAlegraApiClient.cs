namespace MyStore.AlegraIntegration.Application.Interfaces.External.Alegra;

public interface IAlegraApiClient
{
    Task<string> GetAsync(string relativePath, CancellationToken cancellationToken = default);
}