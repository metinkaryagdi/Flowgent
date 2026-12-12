using Flowgent.NotificationService.Application.Abstractions;
using Flowgent.NotificationService.Domain.Entities;
using Flowgent.NotificationService.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Flowgent.NotificationService.Infrastructure.Repositories;

public sealed class ProcessedEventRepository : IProcessedEventRepository
{
    private readonly NotificationDbContext _dbContext;

    public ProcessedEventRepository(NotificationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<bool> ExistsAsync(Guid eventId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.ProcessedEvents.AnyAsync(x => x.EventId == eventId, cancellationToken);
    }

    public async Task AddAsync(ProcessedEvent processedEvent, CancellationToken cancellationToken = default)
    {
        await _dbContext.ProcessedEvents.AddAsync(processedEvent, cancellationToken);
    }
}
