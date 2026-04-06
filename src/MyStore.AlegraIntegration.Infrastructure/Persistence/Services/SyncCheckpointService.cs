using Microsoft.EntityFrameworkCore;
using MyStore.AlegraIntegration.Application.Interfaces.Services;
using MyStore.AlegraIntegration.Domain.Entities;
using MyStore.AlegraIntegration.Infrastructure.Persistence.Contexts;

namespace MyStore.AlegraIntegration.Infrastructure.Persistence.Services;

public sealed class SyncCheckpointService : ISyncCheckpointService
{
    private readonly IDbContextFactory<AlegraIntegrationDbContext> _dbContextFactory;

    public SyncCheckpointService(IDbContextFactory<AlegraIntegrationDbContext> dbContextFactory)
    {
        _dbContextFactory = dbContextFactory;
    }

    public async Task<int?> GetLastCompletedStartAsync(
        string processName,
        CancellationToken cancellationToken = default)
    {
        await using var dbContext = await _dbContextFactory.CreateDbContextAsync(cancellationToken);

        var checkpoint = await dbContext.Set<SyncCheckpoint>()
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.ProcessName == processName, cancellationToken);

        return checkpoint?.LastCompletedStart;
    }

    public async Task SaveLastCompletedStartAsync(
        string processName,
        int lastCompletedStart,
        CancellationToken cancellationToken = default)
    {
        await using var dbContext = await _dbContextFactory.CreateDbContextAsync(cancellationToken);

        var checkpoint = await dbContext.Set<SyncCheckpoint>()
            .FirstOrDefaultAsync(x => x.ProcessName == processName, cancellationToken);

        if (checkpoint is null)
        {
            checkpoint = new SyncCheckpoint
            {
                ProcessName = processName,
                LastCompletedStart = lastCompletedStart,
                UpdatedAt = DateTime.UtcNow
            };

            await dbContext.Set<SyncCheckpoint>().AddAsync(checkpoint, cancellationToken);
        }
        else
        {
            checkpoint.LastCompletedStart = lastCompletedStart;
            checkpoint.UpdatedAt = DateTime.UtcNow;
        }

        await dbContext.SaveChangesAsync(cancellationToken);
    }
}